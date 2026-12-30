using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using EHVN.ZaloXposedCS.JavaWrapper;
using EHVN.ZaloXposedCS.JavaWrapper.android.content;
using EHVN.ZaloXposedCS.JavaWrapper.android.view;
using EHVN.ZaloXposedCS.JavaWrapper.android.widget;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using System;

namespace EHVN.ZaloXposedCS.ZaloJavaWrapper.com.zing.zalo.ui.settings.widget;

public unsafe class ListItemSetting : RelativeLayout
{
    static Class? listItemSettingClass;
    static Class? listItemClass;
    static Class? zAppCompatImageViewClass;
    static Class? viewOnClickListenerClass;
    CSharpFunctionalInterfaceBridge.JavaProxy? onClickListenerProxy;

    public ListItemSetting(JNIEnv* env, jobject javaObject) : base(env, javaObject, "com.zing.zalo.ui.settings.widget.ListItemSetting") { }

    public ListItemSetting(JNIEnv* env, Context context)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID ctor = env->GetMethodID(listItemSettingClass, "<init>", "(Landroid/content/Context;)V");
        jobject listItemSettingInst = env->NewObject(listItemSettingClass, ctor, context);
        if (listItemSettingInst == default)
            throw new InvalidOperationException("Failed to create Button.");
        jmethodID m = env->GetMethodID(listItemSettingClass, "onFinishInflate", "()V");
        env->CallVoidMethod(listItemSettingInst, m);
        JniHelper.ThrowIfException(env);
        setIDTracking("");
        Load(env, listItemSettingInst, "com.zing.zalo.ui.settings.widget.ListItemSetting");
    }

    public void setTitle(string title)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setTitle", "(Ljava/lang/CharSequence;)V");
        jstring result = env->NewStringUTF(title);
        env->CallVoidMethod(javaObject, m, result);
        JniHelper.ThrowIfException(env);
    }

    public void setSubtitle(string subtitle)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setSubtitle", "(Ljava/lang/CharSequence;)V");
        jstring result = env->NewStringUTF(subtitle);
        env->CallVoidMethod(javaObject, m, result);
        JniHelper.ThrowIfException(env);
    }

    public void setSwitch(bool isChecked)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setSwitch", "(Z)V");
        env->CallVoidMethod(javaObject, m, isChecked);
        JniHelper.ThrowIfException(env);
    }

    public void setOnClickListener(Action<View> onClickListener)
    {
        ArgumentNullException.ThrowIfNull(onClickListener);
        Class listenerInterface = viewOnClickListenerClass ?? throw new InvalidOperationException("ListItemSetting class not loaded. Call Load() first.");
        var proxy = CSharpFunctionalInterfaceBridge.CreateProxy(env, listenerInterface, onClickListener);
        try
        {
            using JniHelper helper = new JniHelper(env);
            jmethodID m = env->GetMethodID(javaClass, "setOnClickListener", "(Landroid/view/View$OnClickListener;)V");
            JniHelper.ThrowIfException(env);
            env->CallVoidMethod(javaObject, m, proxy);
            JniHelper.ThrowIfException(env);
        }
        catch
        {
            proxy.Dispose();
            throw;
        }
        onClickListenerProxy?.Dispose();
        onClickListenerProxy = proxy;
    }

    public void setIDTracking(string id)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setIdTracking", "(Ljava/lang/String;)V");
        jstring result = env->NewStringUTF(id);
        env->CallVoidMethod(javaObject, m, result);
        JniHelper.ThrowIfException(env);
    }

    public void hideDivider()
    {
        //if (listItemClass == null)
            //throw new InvalidOperationException("ListItemSetting class not loaded. Call Load() first.");
        using JniHelper helper = new JniHelper(env);
        //jmethodID m = listItemClass.GetMethodID("getDivider", "()Landroid/widget/LinearLayout;");
        jmethodID m = env->GetMethodID(javaClass, "getDivider", "()Landroid/widget/LinearLayout;");
        jobject result = env->CallObjectMethod(this, m);
        JniHelper.ThrowIfException(env);
        if (result != default)
        {
            LinearLayout divider = new LinearLayout(env, result);
            divider.setVisibility(GONE);
        }
    }

    public void showDivider()
    {
        //if (listItemClass == null)
            //throw new InvalidOperationException("ListItemSetting class not loaded. Call Load() first.");
        using JniHelper helper = new JniHelper(env);
        //jmethodID getDividerMethod = listItemClass.GetMethodID("getDivider", "()Landroid/widget/LinearLayout;");
        jmethodID m = env->GetMethodID(javaClass, "getDivider", "()Landroid/widget/LinearLayout;");
        jobject result = env->CallObjectMethod(this, m);
        JniHelper.ThrowIfException(env);
        if (result != default)
        {
            LinearLayout divider = new LinearLayout(env, result);
            divider.setVisibility(VISIBLE);
        }
    }

    public void setStateSetting(string state)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setStateSetting", "(Ljava/lang/String;)V");
        jstring result = env->NewStringUTF(state);
        env->CallVoidMethod(javaObject, m, result);
        JniHelper.ThrowIfException(env);
    }

    public void setTitleMaxLine(int maxLine)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setTitleMaxLine", "(I)V");
        env->CallVoidMethod(javaObject, m, maxLine);
        JniHelper.ThrowIfException(env);
    }

    public void setSubtitleMaxLine(int maxLine)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setSubtitleMaxLine", "(I)V");
        env->CallVoidMethod(javaObject, m, maxLine);
        JniHelper.ThrowIfException(env);
    }

    public void setTitleColor(int color)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setTitleColor", "(I)V");
        env->CallVoidMethod(javaObject, m, color);
        JniHelper.ThrowIfException(env);
    }

    public void setSubtitleColor(int color)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setSubtitleColor", "(I)V");
        env->CallVoidMethod(javaObject, m, color);
        JniHelper.ThrowIfException(env);
    }

    public void setTitleStyleBold(bool bold)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setTitleStyleBold", "(Z)V");
        env->CallVoidMethod(javaObject, m, bold);
        JniHelper.ThrowIfException(env);
    }

    public void setTitleFontStyle(int fontStyle)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setTitleFontStyle", "(I)V");
        env->CallVoidMethod(javaObject, m, fontStyle);
        JniHelper.ThrowIfException(env);
    }

    public void setSubtitleFontStyle(int fontStyle)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setSubtitleFontStyle", "(I)V");
        env->CallVoidMethod(javaObject, m, fontStyle);
        JniHelper.ThrowIfException(env);
    }

    public void setTitleDisableScaleText(bool disable)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setTitleDisableScaleText", "(Z)V");
        env->CallVoidMethod(javaObject, m, disable);
        JniHelper.ThrowIfException(env);
    }

    public void setSubtitleDisableScaleText(bool disable)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setSubtitleDisableScaleText", "(Z)V");
        env->CallVoidMethod(javaObject, m, disable);
        JniHelper.ThrowIfException(env);
    }

    public void setBracket(string value)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setBracket", "(Ljava/lang/CharSequence;)V");
        jstring result = env->NewStringUTF(value);
        env->CallVoidMethod(javaObject, m, result);
        JniHelper.ThrowIfException(env);
    }

    public void setCheckBox(bool isChecked)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setCheckBox", "(Z)V");
        env->CallVoidMethod(javaObject, m, isChecked);
        JniHelper.ThrowIfException(env);
    }

    public void setCheckBoxRight(bool isChecked)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setCheckBoxRight", "(Z)V");
        env->CallVoidMethod(javaObject, m, isChecked);
        JniHelper.ThrowIfException(env);
    }

    public void setTick(bool visible)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setTick", "(Z)V");
        env->CallVoidMethod(javaObject, m, visible);
        JniHelper.ThrowIfException(env);
    }

    public void setDisableSwitch(bool disabled)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setDisableSwitch", "(Z)V");
        env->CallVoidMethod(javaObject, m, disabled);
        JniHelper.ThrowIfException(env);
    }

    public void setShowChevronRight(bool show)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setShowChevronRight", "(Z)V");
        env->CallVoidMethod(javaObject, m, show);
        JniHelper.ThrowIfException(env);
    }

    public void setMarginLeftDivider(int margin)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setMarginLeftDivider", "(I)V");
        env->CallVoidMethod(javaObject, m, margin);
        JniHelper.ThrowIfException(env);
    }

    public void setMessageItemStateUnread(bool unread)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setMessageItemStateUnread", "(Z)V");
        env->CallVoidMethod(javaObject, m, unread);
        JniHelper.ThrowIfException(env);
    }

    public void setLeadingItemVisibility(int visibility)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setLeadingItemVisibility", "(I)V");
        env->CallVoidMethod(javaObject, m, visibility);
        JniHelper.ThrowIfException(env);
    }

    public void setTrailingItemVisibility(int visibility)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setTrailingItemVisibility", "(I)V");
        env->CallVoidMethod(javaObject, m, visibility);
        JniHelper.ThrowIfException(env);
    }

    public void setBottomItemVisibility(int visibility)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setBottomItemVisibility", "(I)V");
        env->CallVoidMethod(javaObject, m, visibility);
        JniHelper.ThrowIfException(env);
    }

    public void setTopItemVisibility(int visibility)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setTopItemVisibility", "(I)V");
        env->CallVoidMethod(javaObject, m, visibility);
        JniHelper.ThrowIfException(env);
    }

    public void setAboveItemVisibility(int visibility)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setAboveItemVisibility", "(I)V");
        env->CallVoidMethod(javaObject, m, visibility);
        JniHelper.ThrowIfException(env);
    }

    public void setBelowItemVisibility(int visibility)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setBelowItemVisibility", "(I)V");
        env->CallVoidMethod(javaObject, m, visibility);
        JniHelper.ThrowIfException(env);
    }

    public void setTitlePrefixViewVisibility(int visibility)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setTitlePrefixViewVisibility", "(I)V");
        env->CallVoidMethod(javaObject, m, visibility);
        JniHelper.ThrowIfException(env);
    }

    public void setTrailingItemFirstLineVisibility(int visibility)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setTrailingItemFirstLineVisibility", "(I)V");
        env->CallVoidMethod(javaObject, m, visibility);
        JniHelper.ThrowIfException(env);
    }

    //TODO: setTvState(RobotoTextView)
    //TODO: setSwitch(com.zing.zalo.zdesign.component.Switch)
    //TODO: setIconTick(ZAppCompatImageView)

    public void setIconSetting(ImageView imageView)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setIconSetting", "(Landroidx/appcompat/widget/ZAppCompatImageView;)V");
        env->CallVoidMethod(javaObject, m, imageView);
        JniHelper.ThrowIfException(env);
        if (imageView.getParent() == null)
        {
            jmethodID m2 = env->GetMethodID(javaClass, "setLeadingItem", "(Landroid/view/View;)V");
            env->CallVoidMethod(javaObject, m2, imageView);
            JniHelper.ThrowIfException(env);
        }
    }

    // TODO: SetLeadingItem(this ListItemSetting listItemSetting, View view) (in extension method)

    //TODO: setIconRemind(AppCompatImageView)
    //TODO: setCheckBox(com.zing.zalo.zdesign.component.CheckBox)

    public void setLlRight(LinearLayout linearLayout)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setLlRight", "(Landroid/widget/LinearLayout;)V");
        env->CallVoidMethod(javaObject, m, linearLayout);
        JniHelper.ThrowIfException(env);
    }

    public void setEnabled(bool enabled)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setEnabled", "(Z)V");
        env->CallVoidMethod(javaObject, m, enabled);
        JniHelper.ThrowIfException(env);
    }

    public string getTitle()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getTitle", "()Ljava/lang/CharSequence;");
        jobject result = env->CallObjectMethod(javaObject, m);
        JniHelper.ThrowIfException(env);
        if (result == default)
            return "";
        return helper.ToString(result) ?? "";
    }

    public string getSubtitle()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getSubtitle", "()Ljava/lang/CharSequence;");
        jobject result = env->CallObjectMethod(javaObject, m);
        JniHelper.ThrowIfException(env);
        if (result == default)
            return "";
        return helper.ToString(result) ?? "";
    }

    public string getBracket()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getBracket", "()Ljava/lang/CharSequence;");
        jobject result = env->CallObjectMethod(javaObject, m);
        JniHelper.ThrowIfException(env);
        if (result == default)
            return "";
        return helper.ToString(result) ?? "";
    }

    public string getViewIdTracking()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getViewIdTracking", "()Ljava/lang/String;");
        jobject result = env->CallObjectMethod(javaObject, m);
        JniHelper.ThrowIfException(env);
        if (result == default)
            return "";
        return helper.ToString(result) ?? "";
    }

    public bool getDisableSwitch()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getDisableSwitch", "()Z");
        bool result = env->CallBooleanMethod(javaObject, m);
        JniHelper.ThrowIfException(env);
        return result;
    }

    public bool isEnabled()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "isEnabled", "()Z");
        bool result = env->CallBooleanMethod(javaObject, m);
        JniHelper.ThrowIfException(env);
        return result;
    }

    public ImageView? getIconSetting()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getIconSetting", "()Landroidx/appcompat/widget/ZAppCompatImageView;");
        jobject result = env->CallObjectMethod(javaObject, m);
        JniHelper.ThrowIfException(env);
        if (result == default)
            return null;
        return new ImageView(env, result);
    }

    //TODO: getIconTick(), getSwitch(), getCheckBox(), getTvState()

    public LinearLayout? getLlRight()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getLlRight", "()Landroid/widget/LinearLayout;");
        jobject result = env->CallObjectMethod(javaObject, m);
        JniHelper.ThrowIfException(env);
        if (result == default)
            return null;
        return new LinearLayout(env, result);
    }

    public ImageView? getIconRemind()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getIconRemind", "()Landroidx/appcompat/widget/AppCompatImageView;");
        jobject result = env->CallObjectMethod(javaObject, m);
        JniHelper.ThrowIfException(env);
        if (result == default)
            return null;
        return new ImageView(env, result);
    }

    public static ImageView? CreateIconSetting(Context context)
    {
        JNIEnv* env = context.GetEnv();
        using JniHelper helper = new JniHelper(env);
        jmethodID ctor = env->GetMethodID(zAppCompatImageViewClass, "<init>", "(Landroid/content/Context;Landroid/util/AttributeSet;I)V");
        jobject iconSettingInst = env->NewObject(zAppCompatImageViewClass, ctor, context, default, 0);
        JniHelper.ThrowIfException(env);
        if (iconSettingInst == default)
            return null;
        return new ImageView(env, iconSettingInst);
    }

    internal static void Load(JNIEnv* env, ClassLoader classLoader)
    {
        listItemSettingClass = Class.forName(env, "com.zing.zalo.ui.settings.widget.ListItemSetting", false, classLoader);
        listItemClass = Class.forName(env, "com.zing.zalo.zdesign.component.ListItem", false, classLoader);
        zAppCompatImageViewClass = Class.forName(env, "androidx.appcompat.widget.ZAppCompatImageView", false, classLoader);
        viewOnClickListenerClass = Class.forName(env, "android.view.View$OnClickListener", false, classLoader);
    }

    public override void Dispose()
    {
        onClickListenerProxy?.Dispose();
        onClickListenerProxy = null;
        base.Dispose();
    }
}
