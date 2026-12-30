using EHVN.ZaloXposedCS.JavaNativeBridge;

namespace EHVN.ZaloXposedCS.JavaWrapper.android.view;

/// <summary>
/// android.view.ViewGroup
/// </summary>
public unsafe class ViewGroup : View
{
    static ViewGroup() => RegisterConverter(source => new ViewGroup(source.env, source.javaObject));

    public ViewGroup(JNIEnv* env, jobject javaObject, string expectedClassName = "android.view.ViewGroup") : base(env, javaObject, expectedClassName) { }

    protected ViewGroup() { }
}
