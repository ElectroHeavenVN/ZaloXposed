using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaWrapper.android.view;

namespace EHVN.ZaloXposedCS.JavaWrapper.android.widget;

/// <summary>
/// android.widget.RelativeLayout
/// </summary>
public unsafe class RelativeLayout : ViewGroup
{
    static RelativeLayout() => RegisterConverter(source => new RelativeLayout(source.env, source.javaObject));

    public RelativeLayout(JNIEnv* env, jobject javaObject, string expectedClassName = "android.widget.RelativeLayout") : base(env, javaObject, expectedClassName) { }

    protected RelativeLayout() { }
}
