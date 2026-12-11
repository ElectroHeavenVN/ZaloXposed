package io.github.electroheavenvn.zaloxposed.hooks.ads;

import android.view.View;

import org.luckypray.dexkit.query.FindMethod;
import org.luckypray.dexkit.query.enums.StringMatchType;
import org.luckypray.dexkit.query.matchers.FieldMatcher;
import org.luckypray.dexkit.query.matchers.MethodMatcher;

import java.lang.reflect.Field;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.util.List;

import io.github.electroheavenvn.zaloxposed.hooks.BaseHook;
import io.github.electroheavenvn.zaloxposed.hooks.BaseJavaHook;
import io.github.electroheavenvn.zaloxposed.utilities.Config;
import io.github.electroheavenvn.zaloxposed.utilities.DexKitCache;
import io.github.electroheavenvn.zaloxposed.utilities.Logger;
import io.github.electroheavenvn.zaloxposed.utilities.Utils;

public class HideAdsHook extends BaseJavaHook
{ 
    @Override
    public void installHooks() throws Throwable { }

    @Override
    public void installHooksOnWorkerThread()
    {
        List<Method> methods = DexKitCache.GetMethods("HideAdsHook_InflateModuleView", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                .paramCount(2)
                .paramTypes("android.view.ViewGroup", "int")
                .addUsingString("TAB_MSG_ITEM_MINI_CHAT_KEY", StringMatchType.Equals)
                .addUsingString("TAB_MSG_ITEM_KEY", StringMatchType.Equals)
                .addUsingField(FieldMatcher.create().name("warning_low_storage_banner"))
                .addUsingField(FieldMatcher.create().name("latest_mention_description_footer"))
            )), classLoader);
        if (methods.isEmpty())
        {
            Logger.e("Target method not found 1");
            return;
        }
        for (Method method : methods)
        {
            doHook(method, chain ->
            {
                Object result = chain.proceed(); 
                int viewType = (Integer)chain.getArg(1);
                if (
                    (Config.getHideMediaBox() && viewType == 2) || 
                    (Config.getHideBizBox() && viewType == 3) || 
                    (Config.getHideZInstantAds() && viewType == 25)
                )
                {
                    for (Field field : Utils.GetAllFields(result.getClass()))
                    {
                        if (View.class != field.getType())
                            continue;
                        Utils.HideView((View)field.get(result));
                    }
                }
                return result;
            });
        }
        methods = DexKitCache.GetMethods("HideAdsHook_FeedItemZInstantAds", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .declaredClass("com.zing.zalo.social.presentation.timeline.view.TimelineView")
                .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                .returnType("void")
                .paramCount(2)
                .paramTypes(null, "android.view.View")
            )), classLoader);
        if (methods.isEmpty())
        {
            Logger.e("Target method not found 2");
            return;
        }
        for (Method method : methods)
        {
            doHook(method, chain ->
            {
                Object result = chain.proceed();
                if (Config.getHideFeedItemZInstantAds())
                {
                    View view = (View)chain.getArg(1);
                    if (view == null)
                        return result;
                    Class<?> viewClass = view.getClass();
                    if (viewClass.getName().equals("com.zing.zalo.social.presentation.timeline.components.ads.FeedItemZInstantAds"))
                        Utils.HideView(view);
                }
                return result;
            });
        }
        methods = DexKitCache.GetMethods("HideAdsHook_GetServiceMapPath", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .modifiers(Modifier.PUBLIC | Modifier.STATIC)
                .returnType("java.lang.String")
                .paramCount(1)
                    .addUsingString("/group/ads", StringMatchType.Equals)
                    .addUsingString("/api/qos/uploadcalllog", StringMatchType.Equals)
                    .addUsingString("/zpads/inboxnative/getads", StringMatchType.Equals)
                    .addUsingString("/api/qos/zinstant", StringMatchType.Equals)
                    .addUsingString("/api/qos/uploaddetaillog", StringMatchType.Equals)
                    .addUsingString("/api/qos/uploadactionlog", StringMatchType.Equals)
                    .addUsingString("/api/qos/uploadv3", StringMatchType.Equals)
                    .addUsingString("/api/qos/uploadv2", StringMatchType.Equals)
                    .addUsingString("/zalocloudqos", StringMatchType.Equals)
            )), classLoader);
        if (methods.isEmpty())
        {
            Logger.e("Target method not found 3");
            return;
        }
        for (Method method : methods)
        {
            doHook(method, chain ->
            {
                Object value = chain.proceed();
                if (!Config.getBlockAdsEndpoints())
                    return value;
                String endpoint = value.toString();
                //203.0.113.1: TEST-NET-3
                // https://ads-platform.zalo.me/zpads/inboxnative/getads
                if (endpoint.contains("/zpads/"))
                    return "https://203.0.113.1/abc";
                //https://group.api.zaloapp.com/group/ads
                if (endpoint.contains("/group/ads"))
                    return "https://203.0.113.1/abc";
                return value;
            });
        }
    }
}