package io.github.electroheavenvn.zaloxposed.hooks.custommenu;

import android.annotation.SuppressLint;
import android.content.Context;
import android.view.View;
import android.widget.LinearLayout;
import android.widget.RelativeLayout;

import org.luckypray.dexkit.query.FindField;
import org.luckypray.dexkit.query.FindMethod;
import org.luckypray.dexkit.query.enums.StringMatchType;
import org.luckypray.dexkit.query.matchers.FieldMatcher;
import org.luckypray.dexkit.query.matchers.MethodMatcher;

import java.lang.reflect.Field;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.util.List;

import io.github.electroheavenvn.zaloxposed.MorpheConstants;
import io.github.electroheavenvn.zaloxposed.settingsmenu.Button;
import io.github.electroheavenvn.zaloxposed.settingsmenu.ISettingItem;
import io.github.electroheavenvn.zaloxposed.settingsmenu.Separator;
import io.github.electroheavenvn.zaloxposed.settingsmenu.SettingCategory;
import io.github.electroheavenvn.zaloxposed.settingsmenu.SettingFeature;
import io.github.electroheavenvn.zaloxposed.settingsmenu.SettingSubCategory;
import io.github.electroheavenvn.zaloxposed.settingsmenu.SettingsMenu;
import io.github.electroheavenvn.zaloxposed.settingsmenu.TextLabel;
import io.github.electroheavenvn.zaloxposed.utilities.DexKitCache;
import io.github.electroheavenvn.zaloxposed.utilities.Logger;
import io.github.electroheavenvn.zaloxposed.utilities.S;

public final class SettingV2ViewDefacer extends SettingViewsDefacerBase
{
    private static Class<?> settingPrivateV2View;

    @SuppressLint("StaticFieldLeak")
    private static LinearLayout rootLayout = null;

    private static void createCustomMenu(Object zaloView)
    {
        Context context = rootLayout.getContext();
        List<ISettingItem> items = SettingsMenu.getSettingItems();
        for (int i = 0; i < items.size(); i++)
        {
            try 
            {
                ISettingItem item = items.get(i);
                if (item instanceof SettingSubCategory)
                    continue;
                if (item instanceof Separator)
                {
                    rootLayout.addView(createSeparator(context));
                    continue;
                }
                if (item instanceof SettingFeature feature)
                {
                    feature.onLoad(context);
                    if (i > 0 && feature instanceof Button)
                        rootLayout.addView(createSeparator(context));
                    boolean hideDivider = true;
                    if (i + 1 < items.size())
                    {
                        ISettingItem itemNext = items.get(i + 1);
                        if (itemNext instanceof SettingFeature && !(itemNext instanceof Button) && !(item instanceof TextLabel))
                            hideDivider = false;
                    }
                    View view = ProcessSettingFeature(rootLayout, feature, hideDivider);
                    rootLayout.addView(view);
                    continue;
                }
                if (item instanceof SettingCategory && i > 0 && items.get(i - 1) instanceof SettingFeature)
                    rootLayout.addView(createSeparator(context));
                RelativeLayout listItemSetting = ListItemSettingHelper.CreateNew(context);
                rootLayout.addView(listItemSetting);
                ListItemSettingHelper.HideDivider(listItemSetting);
                if (i + 1 < items.size())
                {
                    ISettingItem nextItem = items.get(i + 1);
                    if (!(nextItem instanceof Separator) && !(nextItem instanceof Button))
                        ListItemSettingHelper.ShowDivider(listItemSetting);
                }
                ListItemSettingHelper.SetTitle(listItemSetting, item.getTitle());
                ListItemSettingHelper.SetSubtitle(listItemSetting, item.getDescription());
                final int index = i;
                ListItemSettingHelper.SetOnClickListener(listItemSetting, v -> openSubCategory(zaloView, index));
                if (item instanceof SettingCategory)
                    ListItemSettingHelper.SetShowChevronRight(listItemSetting, true);
            }
            catch (Exception e) { Logger.e(e); }
        }
        for (int i = 0; i < 5; i++)
            rootLayout.addView(createSeparator(context));
    }

    @Override
    public void installDefacerHooks() throws Throwable
    {
        settingPrivateV2View = Class.forName("com.zing.zalo.ui.settings.SettingPrivateV2View", false, classLoader);
        Method inflate = DexKitCache.GetMethod("ZaloXposedSettings_SettingV2View_Inflate", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .declaredClass("com.zing.zalo.ui.settings.SettingV2View")
                .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                .returnType("android.view.View")
                .paramCount(3)
                .paramTypes("android.view.LayoutInflater", "android.widget.LinearLayout", "android.os.Bundle")
            )), classLoader);
        if (inflate == null)
            return;
        doHook(inflate, 10, chain ->
        {
            Object result = chain.proceed();
            if (ZaloXposedSettingsMenu.isOpening)
            {
                rootLayout = (LinearLayout)chain.getArg(1);
                ZaloXposedSettingsMenu.isOpening = false;
                ZaloXposedSettingsMenu.isOpenSettingMenu = true;
            }
            else
            {
                rootLayout = null;
                ZaloXposedSettingsMenu.isOpenSettingMenu = false;
            }
            return result;
        });
        Method initUI = DexKitCache.GetMethod("ZaloXposedSettings_SettingV2View_InitUI", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .declaredClass("com.zing.zalo.ui.settings.SettingV2View")
                .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                .returnType("void")
                .paramCount(0)
                .addUsingString("WARNING_FULL_STORAGE_ENABLED_${UserID}", StringMatchType.Equals)
            )), classLoader);
        if (initUI == null)
            return;
        doHook(initUI, 10, chain ->
        {
            Object result = chain.proceed();
            if (!isOpenZaloXposedSettings(chain.getThisObject()))
                return result;
            if (rootLayout == null)
                return result;
            try
            {
                // Hide all existing children
                int count = rootLayout.getChildCount();
                for (int i = 0; i < count; i++)
                {
                    View child = rootLayout.getChildAt(i);
                    child.setVisibility(View.GONE);
                }
                createCustomMenu(chain.getThisObject());
            }
            catch (Exception e) { Logger.e(e); }
            return result;
        });
        Method setActionBarTitle = DexKitCache.GetMethod("ZaloXposedSettings_SettingV2View_SetActionBarTitle", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .declaredClass("com.zing.zalo.ui.settings.SettingV2View")
                .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                .returnType("void")
                .paramCount(0)
                .addUsingField(FieldMatcher.create().name("setting_title"))
                .addInvoke("Lcom/zing/zalo/zdesign/component/header/ZdsActionBar;->setMiddleTitle(Ljava/lang/String;)V")
            )), classLoader);
        if (setActionBarTitle == null)
            return;
        Field actionBarField = DexKitCache.GetField("ZaloXposedSettings_SettingV2View_ActionBar", () -> bridge.findField(FindField.create()
            .matcher(FieldMatcher.create()
                .declaredClass("com.zing.zalo.ui.zviews.ZaloViewNewActionBar")
                .modifiers(Modifier.PUBLIC)
                .type("com.zing.zalo.zdesign.component.header.ZdsActionBar")
        )), classLoader);
        doHook(setActionBarTitle, 10, chain ->
        {
            Object result = chain.proceed();
            if (!isOpenZaloXposedSettings(chain.getThisObject()))
                return result;
            if (actionBarField == null)
                return result;
            try
            {
                Object actionBar = actionBarField.get(chain.getThisObject());
                if (actionBar == null)
                    return result;
                Method setMiddleTitle = actionBar.getClass().getMethod("setMiddleTitle", String.class);
                String moduleName = MorpheConstants.getModuleName();
                setMiddleTitle.invoke(actionBar, S.tr("moduleSettingsHeaderTitle", moduleName));
            }
            catch (Exception t) { Logger.e(t); }
            return result;
        });
    }

    private static void openSubCategory(Object zaloViewInst, int categoryIndex)
    {
        ZaloXposedSettingsMenu.categoryIndex = categoryIndex;
        if (!openAnotherSettingView(zaloViewInst, settingPrivateV2View))
            ZaloXposedSettingsMenu.categoryIndex = -1;
    }
}