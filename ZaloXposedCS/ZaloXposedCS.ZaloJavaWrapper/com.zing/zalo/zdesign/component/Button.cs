using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using EHVN.ZaloXposedCS.JavaWrapper;
using EHVN.ZaloXposedCS.JavaWrapper.android.content;
using EHVN.ZaloXposedCS.JavaWrapper.android.view;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using System;
using AndroidButton = EHVN.ZaloXposedCS.JavaWrapper.android.widget.Button;

namespace EHVN.ZaloXposedCS.ZaloJavaWrapper.com.zing.zalo.zdesign.component;

/// <summary>
/// com.zing.zalo.zdesign.component.Button
/// Should extend RobotoButton -> AppCompatButton -> Button
/// </summary>
public unsafe class Button : AndroidButton
{
    static Class? buttonClass;
    static Class? viewOnClickListenerClass;
    CSharpFunctionalInterfaceBridge.JavaProxy? onClickListenerProxy;

    static Button() => RegisterConverter(source => new Button(source.GetEnv(), source));

    public Button(JNIEnv* env, jobject javaObject, string expectedClassName = "com.zing.zalo.zdesign.component.Button") : base(env, javaObject, expectedClassName) { }

    protected Button() { }

    public Button(JNIEnv* env, Context context)
    {
        ArgumentNullException.ThrowIfNull(context);
        Class buttonClassLocal = buttonClass ?? throw new InvalidOperationException("Button class not loaded. Call Load() first.");
        using JniHelper helper = new JniHelper(env);
        jmethodID ctor = env->GetMethodID(buttonClassLocal, "<init>", "(Landroid/content/Context;)V");
        jobject buttonInst = env->NewObject(buttonClassLocal, ctor, context);
        JniHelper.ThrowIfException(env);
        if (buttonInst == default)
            throw new InvalidOperationException("Failed to create Button.");
        Load(env, buttonInst, "com.zing.zalo.zdesign.component.Button");
    }

    internal static void Load(JNIEnv* env, ClassLoader classLoader)
    {
        buttonClass = Class.forName(env, "com.zing.zalo.zdesign.component.Button", false, classLoader);
        viewOnClickListenerClass = Class.forName(env, "android.view.View$OnClickListener", false, classLoader);
    }

    public void setText(string text)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setText", "(Ljava/lang/CharSequence;)V");
        jstring result = env->NewStringUTF(text);
        env->CallVoidMethod(javaObject, m, result);
        JniHelper.ThrowIfException(env);
    }

    public void setSupportiveIcon(JavaObject? drawable)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setSupportiveIcon", "(Landroid/graphics/drawable/Drawable;)V");
        env->CallVoidMethod(javaObject, m, drawable);
        JniHelper.ThrowIfException(env);
    }

    public void setSupportiveIcon(int resId)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setSupportiveIcon", "(I)V");
        env->CallVoidMethod(javaObject, m, resId);
        JniHelper.ThrowIfException(env);
    }

    public void setSupportiveIconSize(int px)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setSupportiveIconSize", "(I)V");
        env->CallVoidMethod(javaObject, m, px);
        JniHelper.ThrowIfException(env);
    }

    public void setSupportiveIconPadding(int px)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setSupportiveIconPadding", "(I)V");
        env->CallVoidMethod(javaObject, m, px);
        JniHelper.ThrowIfException(env);
    }

    public void setSupportiveIconTintColor(JavaObject? colorStateList)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setSupportiveIconTintColor", "(Landroid/content/res/ColorStateList;)V");
        env->CallVoidMethod(javaObject, m, colorStateList);
        JniHelper.ThrowIfException(env);
    }

    public void setForceTintSupportiveIcon(bool force)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setForceTintSupportiveIcon", "(Z)V");
        env->CallVoidMethod(javaObject, m, force);
        JniHelper.ThrowIfException(env);
    }

    public void setBtnType(int type)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setBtnType", "(I)V");
        env->CallVoidMethod(javaObject, m, type);
        JniHelper.ThrowIfException(env);
    }

    public void setBtnTypeSize(int size)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setBtnTypeSize", "(I)V");
        env->CallVoidMethod(javaObject, m, size);
        JniHelper.ThrowIfException(env);
    }

    public int getBtnType()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getBtnType", "()I");
        int result = env->CallIntMethod(javaObject, m);
        JniHelper.ThrowIfException(env);
        return result;
    }

    public int getBtnTypeSize()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getBtnTypeSize", "()I");
        int result = env->CallIntMethod(javaObject, m);
        JniHelper.ThrowIfException(env);
        return result;
    }

    public void setIdTracking(string id)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setIdTracking", "(Ljava/lang/String;)V");
        jstring result = env->NewStringUTF(id);
        env->CallVoidMethod(javaObject, m, result);
        JniHelper.ThrowIfException(env);
    }

    // TODO: setTrackingExtraData

    public void setOnClickListener(Action<View> onClickListener)
    {
        ArgumentNullException.ThrowIfNull(onClickListener);
        Class listenerInterface = viewOnClickListenerClass
            ?? throw new InvalidOperationException("Button class not loaded. Call Load() first.");
        CSharpFunctionalInterfaceBridge.JavaProxy proxy = CSharpFunctionalInterfaceBridge.CreateProxy(env, listenerInterface, onClickListener);
        try
        {
            using JniHelper helper = new JniHelper(env);
            jmethodID m = env->GetMethodID(javaClass, "setOnClickListener", "(Landroid/view/View$OnClickListener;)V");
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

    public void setEnabled(bool enabled)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setEnabled", "(Z)V");
        env->CallVoidMethod(javaObject, m, enabled);
        JniHelper.ThrowIfException(env);
    }

    public bool isEnabled()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "isEnabled", "()Z");
        bool result = env->CallBooleanMethod(javaObject, m);
        JniHelper.ThrowIfException(env);
        return result;
    }

    public override void Dispose()
    {
        onClickListenerProxy?.Dispose();
        onClickListenerProxy = null;
        base.Dispose();
    }
}
