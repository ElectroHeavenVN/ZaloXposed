package io.github.electroheavenvn.zaloxposed.hooks.custommenu;

import android.annotation.SuppressLint;
import android.os.Bundle;
import android.view.View;
import android.view.ViewGroup;
import android.widget.FrameLayout;

import org.luckypray.dexkit.query.FindClass;
import org.luckypray.dexkit.query.FindField;
import org.luckypray.dexkit.query.FindMethod;
import org.luckypray.dexkit.query.enums.StringMatchType;
import org.luckypray.dexkit.query.matchers.ClassMatcher;
import org.luckypray.dexkit.query.matchers.FieldMatcher;
import org.luckypray.dexkit.query.matchers.MethodMatcher;

import java.lang.reflect.Field;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.util.ArrayList;
import java.util.List;

import io.github.electroheavenvn.zaloxposed.MorpheConstants;
import io.github.electroheavenvn.zaloxposed.hooks.BaseJavaHook;
import io.github.electroheavenvn.zaloxposed.hooks.ResourceHook;
import io.github.electroheavenvn.zaloxposed.settingsmenu.SettingItemID;
import io.github.electroheavenvn.zaloxposed.utilities.DexKitCache;
import io.github.electroheavenvn.zaloxposed.utilities.ResourceHelper;
import io.github.electroheavenvn.zaloxposed.utilities.Logger;
import io.github.electroheavenvn.zaloxposed.utilities.S;
import io.github.electroheavenvn.zaloxposed.utilities.Utils;

public class TabMeViewHook extends BaseJavaHook
{
    private static final String ZALOXPOSED_SETTINGS_1ST_ENTRYPOINT_MARKER = "zalo_xposed_settings";
    private static final int ZALOXPOSED_SETTINGS_MENU_ICON_DRAWABLE_ID = -666777;
    private static final int ZALOXPOSED_SETTINGS_2ND_ENTRYPOINT_ITEM_ID = 0x67676767;
    private static Method openView;
    private static Field activityHost;
    @SuppressLint("StaticFieldLeak")
    private static View backupEntryButton;
    @SuppressLint("StaticFieldLeak")
    private static View settingsButton;

    @Override
    @SuppressWarnings("unchecked")
    public void installHooks() throws Throwable
    {
        ResourceHook.map(ZALOXPOSED_SETTINGS_MENU_ICON_DRAWABLE_ID, "extension_24px", "zds_oic_premium_crown_color_24");
        Class<?> tabMeViewClass = Class.forName("com.zing.zalo.ui.maintab.me.TabMeView", false, classLoader);
        Class<?> zaloViewActionBar = DexKitCache.GetClass("ZaloXposedSettings_ZaloViewActionBar", () -> bridge.findClass(FindClass.create()
            .matcher(ClassMatcher.create()
                .modifiers(Modifier.PUBLIC)
                .addInterface("android.content.ComponentCallbacks")
                .addInterface("android.view.View$OnCreateContextMenuListener")
                .addUsingString("Can't access ViewModels from detached fragment: ", StringMatchType.Equals)
                .addUsingString("Called getViewLifecycleOwner() but onCreateView() returned null", StringMatchType.Equals)
                .addUsingString("Can't access the ZaloView View's LifecycleOwner when getView() is null i.e., before onCreateView() or after onDestroyView()", StringMatchType.Equals)
                .addUsingString("Reuse ZaloView instance - Restarter must be created only during owner's initialization stage", StringMatchType.Equals)
                .addUsingString("not attached to an activity", StringMatchType.Contains)
            )), classLoader);
        if (zaloViewActionBar == null)
            return;
        activityHost = DexKitCache.GetField("ZaloXposedSettings_ZaloViewActionBar_ActivityHost", () -> bridge.findField(FindField.create()
            .matcher(FieldMatcher.create()
                .modifiers(Modifier.PUBLIC)
                .declaredClass(zaloViewActionBar)
                .type(ClassMatcher.create()
                    .modifiers(Modifier.PUBLIC | Modifier.INTERFACE)
                    .addMethod(MethodMatcher.create().name("getAssets"))
                    .addMethod(MethodMatcher.create().name("getCurrentFocus"))
                    .addMethod(MethodMatcher.create().name("getIntent"))
                    .addMethod(MethodMatcher.create().name("getLayoutInflater"))
                    .addMethod(MethodMatcher.create().name("getRequestedOrientation"))
                    .addMethod(MethodMatcher.create().name("runOnUiThread"))
                    .addMethod(MethodMatcher.create().name("startActivityForResult"))
                    .addMethod(MethodMatcher.create().name("isDestroyed"))
                    .addInterface("com.zing.zalo.activity.RequestPermissionInterface"))
            )), classLoader);
        if (activityHost == null)
            return;
        openView = DexKitCache.GetMethod("ZaloXposedSettings_TabMeView_OpenView", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .declaredClass(activityHost.getType())
                .returnType("void")
                .paramCount(3)
                .paramTypes(Class.class, Bundle.class, int.class)
            )), classLoader);
        if (openView == null)
            return;
        installTopSearchBarBackupEntry();
        List<Method> methods = DexKitCache.GetMethods("ZaloXposedSettings_TabMeView_EnableFullZInstant", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .declaredClass("com.zing.zalo.ui.maintab.me.TabMeView")
                .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                .returnType("boolean")
                .addUsingString("features@tabme@fullzins@enable", StringMatchType.Equals)
                .addUsingNumber(0)
                .addUsingNumber(1)
            )), classLoader);
        if (methods.isEmpty())
        {
            Logger.e("Target method not found 1");
            return;
        }
        for (Method method : methods)
            doHook(method, 10, chain -> false);
        methods = DexKitCache.GetMethods("ZaloXposedSettings_TabMeView_GetItemList", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .declaredClass("com.zing.zalo.ui.maintab.me.TabMeView")
                .modifiers(Modifier.STATIC)
                .returnType("java.util.ArrayList")
                .addUsingString("tab_me_privacy", StringMatchType.Equals)
                .addUsingString("tab_me_tool_storage", StringMatchType.Equals)
                .addUsingString("tab_me_account_and_security", StringMatchType.Equals)
                .addUsingString("tab_me_business_tools", StringMatchType.Equals)
            )), classLoader);
        if (methods.isEmpty())
        {
            Logger.e("Target method not found 2");
            return;
        }
        for (Method method : methods)
        {
            doHook(method, 10, chain ->
            {
                Object result = chain.proceed();
                if (!(result instanceof ArrayList))
                    return result;
                try
                {
                    String moduleName = MorpheConstants.getModuleName();
                    Object separatorItem = null;
                    ArrayList<Object> items = (ArrayList<Object>)result;
                    for (Object item : items)
                    {
                        if (item != null && item.toString().contains("SettingData(id=")
                            && ZALOXPOSED_SETTINGS_1ST_ENTRYPOINT_MARKER.equals(TabMeSettingItemHelper.GetTracking(item)))
                            return items;
                    }
                    for (int i = items.size() - 1; i >= 0; i--)
                    {
                        Object item = items.get(i);
                        if (item == null || item.toString().contains("SettingData(id="))
                            continue;
                        separatorItem = Utils.Clone(item);
                        break;
                    }
                    Object customItem = TabMeSettingItemHelper.CreateNew(SettingItemID.PRIVACY, ZALOXPOSED_SETTINGS_MENU_ICON_DRAWABLE_ID, moduleName);
                    TabMeSettingItemHelper.SetDescription(customItem, S.tr("moduleSettingsDesc", moduleName));
                    TabMeSettingItemHelper.SetTracking(customItem, ZALOXPOSED_SETTINGS_1ST_ENTRYPOINT_MARKER);
                    items.add(2, customItem);
                    items.add(3, separatorItem);
                    return items;
                }
                catch (Throwable t) { Logger.e(t); }
                return result;
            });
        }
        Method onClick = DexKitCache.GetMethod("ZaloXposedSettings_OnClickSettingData", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .modifiers(Modifier.PUBLIC)
                .paramCount(1)
                .returnType("void")
                .addUsingString("STR_SOURCE_START_VIEW", StringMatchType.Equals)
                .addUsingString("EXTRA_FEATURE_ID", StringMatchType.Equals)
                .addUsingString("https://h5.zdn.vn/zapps/220259427665569271/", StringMatchType.Equals)
                .addUsingString("features@business_account@zinstant@business_tool@enable", StringMatchType.Equals)
                .addUsingString("EXTRA_SOURCE_OPEN_MA", StringMatchType.Equals)
                .addUsingString("features@business_account@item_promotion@open_action@action_name", StringMatchType.Equals)
                .addUsingString("tab_me_open_item", StringMatchType.Equals)
                .addUsingNumber(1350)
            )), classLoader);
        if (onClick == null)
            return;
        doHook(onClick, 10, chain ->
        {
            Object tabMeItem = chain.getArg(0);
            if (tabMeItem == null)
                return chain.proceed();
            try
            {
                if (!ZALOXPOSED_SETTINGS_1ST_ENTRYPOINT_MARKER.equals(TabMeSettingItemHelper.GetTracking(tabMeItem)))
                    return chain.proceed();
                Object tabMeViewInst = null;
                for (Field field : onClick.getDeclaringClass().getFields())
                {
                    Object obj = field.get(chain.getThisObject());
                    if (obj == null)
                        continue;
                    if (tabMeViewClass.isAssignableFrom(obj.getClass()))
                    {
                        tabMeViewInst = obj;
                        break;
                    }
                }
                if (tabMeViewInst == null)
                    return chain.proceed();
                Object activityHostInst = activityHost.get(tabMeViewInst);
                if (activityHostInst != null)
                {
                    ZaloXposedSettingsMenu.isOpening = true;
                    Class<?> settingV2ViewClass = Class.forName("com.zing.zalo.ui.settings.SettingV2View", false, classLoader);
                    openView.invoke(activityHostInst, settingV2ViewClass, null, 1);
                }
                return null;
            }
            catch (Throwable t) { Logger.e(t); }
            return chain.proceed();
        });
        Method getPrivacySettingsFromServer = DexKitCache.GetMethod("ZaloXposedSettings_GetPrivacySettingsFromServer", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                .paramCount(0)
                .returnType("void")
                .addUsingField(FieldMatcher.create().name("str_getPrivacySettings_fromServer_fail").type(int.class))
                .addUsingNumber(254)
            )), classLoader);
        if (getPrivacySettingsFromServer == null)
            return;
        doHook(getPrivacySettingsFromServer, 10, chain ->
        {
            if (ZaloXposedSettingsMenu.isOpening || ZaloXposedSettingsMenu.isOpenSettingMenu)
                return null;
            return chain.proceed();
        });
    }

    private void installTopSearchBarBackupEntry() throws Throwable
    {
        int menuItemLayout = ResourceHelper.GetLayout("action_menu_item_layout");
        if (menuItemLayout == 0)
        {
            Logger.e("Backup entry: cannot resolve action_menu_item_layout");
            return;
        }
        Method addItem = DexKitCache.GetMethod("ZaloXposedSettings_ActionBarMenu_AddItem", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .declaredClass("com.zing.zalo.zview.actionbar.ActionBarMenu")
                .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                .returnType("com.zing.zalo.zview.actionbar.ActionBarMenuItem")
                .paramCount(3)
                .paramTypes("int", "int", "int")
                .addUsingNumber(48.0f)
                .addInvoke("Landroid/view/View;->getContext()Landroid/content/Context;")
            )), classLoader);
        if (addItem == null)
            return;
        Method onCreateActionBarMenu = DexKitCache.GetMethod("ZaloXposedSettings_MainTabView_OnCreateActionBarMenu", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .declaredClass("com.zing.zalo.ui.maintab.MainTabView")
                .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                .returnType("void")
                .paramCount(1)
                .paramTypes("com.zing.zalo.zview.actionbar.ActionBarMenu")
                .usingNumbers(12.0f, 12, 26)
                .addUsingField(FieldMatcher.create().name("action_menu_item_layout"))
                .addUsingField(FieldMatcher.create().name("action_bar_new_post_btn"))
                .addUsingField(FieldMatcher.create().name("action_bar_new_chat_btn"))
                .addUsingField(FieldMatcher.create().name("action_bar_add_friend_btn"))
                .addUsingField(FieldMatcher.create().name("action_bar_qrcode"))
                .addUsingField(FieldMatcher.create().name("action_bar_group_call_btn"))
                .addUsingField(FieldMatcher.create().name("action_bar_menu_notification_item"))
                .addInvoke("Landroid/view/View;->setVisibility(I)V")
                .addInvoke("Landroid/view/View;->setId(I)V")
                .addInvoke("Landroid/view/ViewGroup;->addView(Landroid/view/View;Landroid/view/ViewGroup$LayoutParams;)V")
            )), classLoader);
        if (onCreateActionBarMenu == null)
            return;
        doHook(onCreateActionBarMenu, 10, chain ->
        {
            Object result = chain.proceed();
            try
            {
                Object mainTabView = chain.getThisObject();
                ViewGroup actionBarMenu = (ViewGroup)chain.getArg(0);
                if (actionBarMenu == null)
                    return result;
                if (actionBarMenu.findViewWithTag(ZALOXPOSED_SETTINGS_2ND_ENTRYPOINT_ITEM_ID) != null)
                    return result;
                View view = actionBarMenu.findViewWithTag(5);
                if (view == null)
                    return result;
                settingsButton = view;
                FrameLayout item = (FrameLayout)addItem.invoke(actionBarMenu, ZALOXPOSED_SETTINGS_2ND_ENTRYPOINT_ITEM_ID, menuItemLayout, ZALOXPOSED_SETTINGS_MENU_ICON_DRAWABLE_ID);
                if (item == null)
                    return result;
                backupEntryButton = item;
                int gearIndex = actionBarMenu.indexOfChild(settingsButton);
                actionBarMenu.removeView(backupEntryButton);
                actionBarMenu.addView(backupEntryButton, gearIndex + 1);
                backupEntryButton.setVisibility(settingsButton.getVisibility());
                backupEntryButton.setOnClickListener(v ->
                {
                    try
                    {
                        Object activityHostInst = activityHost.get(mainTabView);
                        if (activityHostInst == null)
                            return;
                        ZaloXposedSettingsMenu.isOpening = true;
                        Class<?> settingV2ViewClass = Class.forName("com.zing.zalo.ui.settings.SettingV2View", false, classLoader);
                        openView.invoke(activityHostInst, settingV2ViewClass, null, 1);
                    }
                    catch (Throwable t) { Logger.e(t); }
                });
            }
            catch (Throwable t) { Logger.e(t); }
            return result;
        });
        doHook(View.class.getDeclaredMethod("setVisibility", int.class), 10, chain ->
        {
            Object result = chain.proceed();
            try
            {
                if (chain.getThisObject() != settingsButton || backupEntryButton == null)
                    return result;
                int visibility = (Integer)chain.getArg(0);
                backupEntryButton.setVisibility(visibility);
            }
            catch (Throwable t) { Logger.e(t); }
            return result;
        });
    }
}