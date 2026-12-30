using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using EHVN.ZaloXposedCS.JavaWrapper.android.view;

namespace EHVN.ZaloXposedCS.JavaWrapper.android.widget;

/// <summary>
/// android.widget.LinearLayout
/// </summary>
public unsafe class LinearLayout(JNIEnv* env, jobject javaObject, string expectedClassName = "android.widget.LinearLayout") : ViewGroup(env, javaObject, expectedClassName)
{
    static LinearLayout() => RegisterConverter(source => new LinearLayout(source.env, source.javaObject));

    public void setVisibility(int visibility)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "setVisibility", "(I)V");
        env->CallVoidMethod(javaObject, m, visibility);
    }
}
