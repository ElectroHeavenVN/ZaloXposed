using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using EHVN.ZaloXposedCS.JavaWrapper.android.view;

namespace EHVN.ZaloXposedCS.JavaWrapper.android.widget;

public unsafe class ImageView : View
{
    public ImageView(JNIEnv* env, jobject javaObject, string expectedClassName = "android.widget.ImageView") : base(env, javaObject, expectedClassName) { }

    protected ImageView() { }

    public /*ViewParent*/JavaObject? getParent()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getParent", "()Landroid/view/ViewParent;");
        jobject result = env->CallObjectMethod(javaObject, m, null);
        if (result == default)
            return null;
        return new JavaObject(env, result);
    }
}
