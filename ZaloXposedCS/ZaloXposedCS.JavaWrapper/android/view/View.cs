using EHVN.ZaloXposedCS.JavaNativeBridge;

namespace EHVN.ZaloXposedCS.JavaWrapper.android.view;

/// <summary>
/// android.view.View
/// </summary>
public unsafe class View : JavaObject
{
    static View() => RegisterConverter(source => new View(source.env, source.javaObject));

    public View(JNIEnv* env, jobject javaObject, string expectedClassName = "android.view.View") : base(env, javaObject, expectedClassName) { }

    protected View() { }

    public const int VISIBLE = 0;
    public const int INVISIBLE = 4;
    public const int GONE = 8;
}
