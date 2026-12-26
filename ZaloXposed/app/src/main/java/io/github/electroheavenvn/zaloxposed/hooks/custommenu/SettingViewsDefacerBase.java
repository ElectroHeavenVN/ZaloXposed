package io.github.electroheavenvn.zaloxposed.hooks.custommenu;

import android.content.Context;
import android.content.res.ColorStateList;
import android.graphics.Color;
import android.os.Bundle;
import android.view.Gravity;
import android.view.View;
import android.view.ViewGroup;
import android.view.inputmethod.InputMethodManager;
import android.widget.Button;
import android.widget.LinearLayout;
import android.widget.RelativeLayout;
import android.widget.TextView;

import org.luckypray.dexkit.query.FindClass;
import org.luckypray.dexkit.query.FindMethod;
import org.luckypray.dexkit.query.enums.StringMatchType;
import org.luckypray.dexkit.query.matchers.ClassMatcher;
import org.luckypray.dexkit.query.matchers.MethodMatcher;

import java.lang.reflect.Method;
import java.lang.reflect.Modifier;

import io.github.electroheavenvn.zaloxposed.hooks.BaseJavaHook;
import io.github.electroheavenvn.zaloxposed.settingsmenu.ListSelectionSettingFeature;
import io.github.electroheavenvn.zaloxposed.settingsmenu.SettingFeature;
import io.github.electroheavenvn.zaloxposed.settingsmenu.TextLabel;
import io.github.electroheavenvn.zaloxposed.utilities.DexKitCache;
import io.github.electroheavenvn.zaloxposed.utilities.Logger;
import io.github.electroheavenvn.zaloxposed.utilities.ResourceHelper;
import io.github.electroheavenvn.zaloxposed.utilities.Utils;

public abstract class SettingViewsDefacerBase extends BaseJavaHook
{
    private static Class<?> zaloView;
    private static Method getViewManager;
    private static Method openView;
    private static Class<?> zaloViewManager;

    public abstract void installDefacerHooks() throws Throwable;

    @Override
    public void installHooks() throws Throwable { }

    @Override
    public void installHooksOnWorkerThread() throws Throwable
    {
        loadViewManagerReflection();
        installDefacerHooks();
    }

    private void loadViewManagerReflection()
    {
        zaloViewManager = DexKitCache.GetClass("ZaloXposedSettings_ZaloViewManager", () -> bridge.findClass(FindClass.create()
            .matcher(ClassMatcher.create()
                .modifiers(Modifier.PUBLIC)
                .className("com.zing.zalo.zview", StringMatchType.StartsWith)
                .addMethod(MethodMatcher.create()
                    .declaredClass("com.zing.zalo.zview.", StringMatchType.StartsWith)
                    .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                    .returnType("void")
                    .paramCount(4)
                    .paramTypes(Class.class, Bundle.class, int.class, boolean.class)
                    .addUsingNumber(0))
                .addUsingString("ZaloViewManager", StringMatchType.Equals)
                .addUsingString("Cannot show ZaloView, return. mParentZaloView.mInnerView is null", StringMatchType.Equals)
                .addUsingString("did not call through to super.", StringMatchType.Contains)
                .addUsingString("Cannot create ZaloView", StringMatchType.Contains)
            )), classLoader);
        if (zaloViewManager != null)
        {
            openView = DexKitCache.GetMethod("ZaloXposedSettings_ZaloViewManager_OpenView", () -> bridge.findMethod(FindMethod.create()
                .matcher(MethodMatcher.create()
                    .declaredClass(zaloViewManager)
                    .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                    .returnType("void")
                    .paramCount(4)
                    .paramTypes(Class.class, Bundle.class, int.class, boolean.class)
                    .addUsingNumber(0)
                )), classLoader);
        }
        zaloView = DexKitCache.GetClass("ZaloXposedSettings_ZaloView", () -> bridge.findClass(FindClass.create()
            .matcher(ClassMatcher.create()
                .modifiers(Modifier.PUBLIC)
                .addUsingString("ZaloView ", StringMatchType.Equals)
                .addUsingString("not attached to", StringMatchType.Contains)
                .addUsingString("Can't access ViewModels from detached fragment: ", StringMatchType.Equals)
                .addUsingString("Called getViewLifecycleOwner() but onCreateView() returned null", StringMatchType.Equals)
                .addUsingString("Can't access the ZaloView View's LifecycleOwner when getView() is null i.e., before onCreateView() or after onDestroyView()", StringMatchType.Equals)
            )), classLoader);
        if (zaloView != null)
        {
            getViewManager = DexKitCache.GetMethod("ZaloXposedSettings_ZaloView_GetViewManager", () -> bridge.findMethod(FindMethod.create()
                .matcher(MethodMatcher.create()
                    .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                    .paramCount(0)
                    .returnType(zaloViewManager)
                    .declaredClass(zaloView)
                    .addUsingString("ZaloView ", StringMatchType.Equals)
                    .addUsingString(" not associated with a zalo view manager.", StringMatchType.Equals)
                )), classLoader);
        }
    }

    protected static ColorStateList textColor = null;

    protected static View ProcessSettingFeature(LinearLayout rootLayout, SettingFeature feature, boolean hideDivider) throws Exception
    {
        Context context = rootLayout.getContext();
        RelativeLayout listItemSetting = ListItemSettingHelper.CreateNew(context);
        if (textColor == null)
        {
            TextView listItemSettingTitle = findTitleTextView(listItemSetting);
            if (listItemSettingTitle != null)
                textColor = listItemSettingTitle.getTextColors();
        }
        if (hideDivider)
            ListItemSettingHelper.HideDivider(listItemSetting);
        else
            ListItemSettingHelper.ShowDivider(listItemSetting);
        ListItemSettingHelper.SetTitle(listItemSetting, feature.getTitle());
        ListItemSettingHelper.SetSubtitle(listItemSetting, feature.getDescription());
        switch (feature.getConfigType())
        {
            case OPTION:
            case NEW_SETTING_VIEW:
                ListItemSettingHelper.SetShowChevronRight(listItemSetting, true);
                ListItemSettingHelper.SetOnClickListener(listItemSetting, view -> feature.onOptionClicked(view.getContext()));
                break;
            case OPEN_LINK:
                Button button = ZButtonHelper.CreateNew(context);
                ZButtonHelper.ApplyStyle(button, ResourceHelper.GetResourceIdByName("ButtonSmall_SecondaryNeutral"));
                ZButtonHelper.SetSupportiveIcon(button, ResourceHelper.GetResourceIdByName("zds_ic_open_out_app_line_16"));
                int color = ResourceHelper.GetAttrColor(context, "icon_02", 0xFF808080);
                ZButtonHelper.SetSupportiveIconTintColor(button, ColorStateList.valueOf(color));
                ListItemSettingHelper.SetOnClickListener(listItemSetting, view -> feature.onOptionClicked(view.getContext()));
                ListItemSettingHelper.GetLlRight(listItemSetting).addView(button);
                break;
            case SWITCH:
                ListItemSettingHelper.SetSwitch(listItemSetting, (boolean)feature.getCurrentState());
                ListItemSettingHelper.SetCheckedChangeListener(listItemSetting, value -> feature.onCheckedChanged(context, value));
                break;
            case CHECKBOX:
                ListItemSettingHelper.SetCheckBox(listItemSetting, (boolean)feature.getCurrentState());
                ListItemSettingHelper.SetCheckedChangeListener(listItemSetting, value -> feature.onCheckedChanged(context, value));
                break;
            case LIST:
            {
                ListSelectionSettingFeature listFeature = (ListSelectionSettingFeature)feature;
                ListItemSettingHelper.SetStateSetting(listItemSetting, listFeature.getSelectedTitle());
                ListItemSettingHelper.SetOnClickListener(listItemSetting, v ->
                    BottomSheetListSelectionHelper.Show(v.getContext(), listFeature, () ->
                    {
                        try
                        {
                            ListItemSettingHelper.SetStateSetting(listItemSetting, listFeature.getSelectedTitle());
                        }
                        catch (Exception e) { Logger.e(e); }
                    }));
                break;
            }
            case BUTTON:
            {
                int pad16 = dp(context, 16);
                Button btn = ZButtonHelper.CreateNew(context);
                ZButtonHelper.SetText(btn, feature.getTitle());
                ZButtonHelper.SetOnClickListener(btn, view -> feature.onOptionClicked(view.getContext()));
                LinearLayout.LayoutParams lp = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MATCH_PARENT, ViewGroup.LayoutParams.WRAP_CONTENT);
                lp.setMargins(pad16, dp(context, 8), pad16, 0);
                btn.setLayoutParams(lp);
                return btn;
            }
            case TEXT:
            {
                TextView textView = new TextView(context);
                textView.setLayoutParams(new LinearLayout.LayoutParams(
                    LinearLayout.LayoutParams.MATCH_PARENT, LinearLayout.LayoutParams.WRAP_CONTENT));
                textView.setText(feature.getTitle());
                textView.setTextSize(13);
                int pad16 = dp(context, 16);
                textView.setPadding(pad16, dp(context, 8), pad16, dp(context, 8));
                if (textColor != null)
                    textView.setTextColor(textColor);
                textView.setAlpha(0.7f);
                if (feature instanceof TextLabel textFeature && textFeature.isCentered())
                    textView.setGravity(Gravity.CENTER);
                return textView;
            }
        }
        listItemSetting.setEnabled(feature.getEnabled());
        return listItemSetting;
    }

    protected static void hideKeyboard(View view)
    {
        InputMethodManager imm = (InputMethodManager)view.getContext().getSystemService(Context.INPUT_METHOD_SERVICE);
        if (imm != null)
            imm.hideSoftInputFromWindow(view.getWindowToken(), 0);
    }

    protected static TextView findTitleTextView(View view)
    {
        if (view instanceof TextView)
            return (TextView)view;
        if (view instanceof ViewGroup group)
        {
            for (int i = 0; i < group.getChildCount(); i++)
            {
                TextView found = findTitleTextView(group.getChildAt(i));
                if (found != null)
                    return found;
            }
        }
        return null;
    }

    protected static View createSeparator(Context context)
    {
        View separator = new View(context);
        LinearLayout.LayoutParams params = new LinearLayout.LayoutParams(
            LinearLayout.LayoutParams.MATCH_PARENT,
            (int)(10 * context.getResources().getDisplayMetrics().density)
        );
        separator.setLayoutParams(params);
        separator.setBackgroundColor(Color.TRANSPARENT);
        return separator;
    }

    protected static int dp(Context context, int value)
    {
        return (int)(value * context.getResources().getDisplayMetrics().density);
    }

    protected static boolean isOpenZaloXposedSettings(Object zaloViewInst)
    {
        if (zaloViewInst == null || !zaloView.isInstance(zaloViewInst))
            return false;
        return ZaloXposedSettingsMenu.isOpenSettingMenu;
    }

    protected static boolean openAnotherSettingView(Object zaloViewInst, Class<?> targetSettingViewClass)
    {
        if (zaloViewInst == null || !zaloView.isInstance(zaloViewInst))
            return false;
        try
        {
            Object viewManager = getViewManager.invoke(zaloViewInst);
            openView.invoke(viewManager, targetSettingViewClass, null, 1, true);
            return true;
        }
        catch (Throwable t) { Logger.e(t); }
        return false;
    }
}