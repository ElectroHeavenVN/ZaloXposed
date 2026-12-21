package io.github.electroheavenvn.zaloxposed.hooks.ui;

import android.util.SparseArray;

import org.json.JSONArray;
import org.json.JSONObject;
import org.luckypray.dexkit.query.FindMethod;
import org.luckypray.dexkit.query.enums.StringMatchType;
import org.luckypray.dexkit.query.matchers.MethodMatcher;

import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.util.ArrayList;
import java.util.List;

import io.github.electroheavenvn.zaloxposed.hooks.BaseHook;
import io.github.electroheavenvn.zaloxposed.hooks.BaseJavaHook;
import io.github.electroheavenvn.zaloxposed.utilities.Config;
import io.github.electroheavenvn.zaloxposed.utilities.DexKitCache;
import io.github.electroheavenvn.zaloxposed.utilities.Logger;

public class ExtendedGridMenuHook extends BaseJavaHook
{
    @Override
    public void installHooks() throws Throwable
    {
        List<Method> methods = DexKitCache.GetMethods("ExtendedGridMenu_1", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                .paramCount(8)
                .addUsingString("CHAT_TYPO_FEATURE_ENABLE", StringMatchType.Equals)
            )), classLoader);
        Class<?> clazz;
        List<Method> sparseArrayMethods;
        if (!methods.isEmpty())
        {
            if (methods.size() > 1)
                Logger.w("Multiple target methods found 1");
            clazz = methods.get(0).getDeclaringClass();
            sparseArrayMethods = DexKitCache.GetMethods("ExtendedGridMenu_2", () -> bridge.findMethod(FindMethod.create()
                .matcher(MethodMatcher.create()
                    .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                    .paramCount(0)
                    .returnType("android.util.SparseArray")
                    .declaredClass(clazz)
                )), classLoader);
        }
        else
        {
            sparseArrayMethods = new ArrayList<>();
            clazz = null;
        }
        for (Method method : methods)
        {
            doHook(method, chain ->
            {
                if (!Config.getEnableExtendedGridMenu())
                    return chain.proceed();
                Object result = chain.proceed();
                if (result != null)
                    return result;
                ArrayList<SparseArray<?>> arrays = new ArrayList<>();
                for (Method sparseArr : sparseArrayMethods)
                {
                    SparseArray<?> arr = (SparseArray<?>)sparseArr.invoke(chain.getThisObject());
                    arrays.add(arr);
                }
                int num = (int) chain.getArg(0);
                for (SparseArray<?> arr : arrays)
                {
                    Object elem = arr.get(num, null);
                    if (elem != null)
                        return elem;
                }
                return null;
            });
        }
        doHook(JSONObject.class.getMethod("optJSONObject", String.class), chain ->
        {
            if (!Config.getEnableExtendedGridMenu())
                return chain.proceed();
            String key = (String) chain.getArg(0);
            if (key.equals("chat_1_1") || key.equals("chat_group") || key.equals("community"))
            {
                StackTraceElement[] stackTrace = Thread.currentThread().getStackTrace();
                boolean calledFromClazz = false;
                if (clazz != null)
                {
                    for (StackTraceElement element : stackTrace)
                    {
                        String className = element.getClassName();
                        if (className.equals(clazz.getName()))
                        {
                            calledFromClazz = true;
                            break;
                        }
                    }
                }
                if (!calledFromClazz)
                    return chain.proceed();
                JSONObject obj = (JSONObject)chain.proceed();
                if (obj == null)
                    obj = new JSONObject();
                JSONObject attach = obj.optJSONObject("attach");
                if (attach == null)
                    attach = new JSONObject();
                JSONArray sectionMore = attach.optJSONArray("section_more");
                if (sectionMore == null)
                    sectionMore = new JSONArray();
                for (int i = 1; i <= 50; i++)
                    sectionMore.put(i);
                boolean isChatDirect = key.equals("chat_1_1");
                // boolean isChatGroup = key.equals("chat_group");
                // boolean isChatCommunityGroup = key.equals("community");
                sectionMore.put(101);
                if (isChatDirect)
                    sectionMore.put(102);
                else
                {
                    sectionMore.put(104);
                    sectionMore.put(105);
                }
                attach.put("section_more", sectionMore);
                obj.put("attach", attach);
                return obj;
            }
            return chain.proceed();
        });
    }

    @Override
    public void installHooksOnWorkerThread() throws Throwable { }
}