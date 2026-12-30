using EHVN.ZaloXposedCS.JavaNativeBridge;

namespace EHVN.ZaloXposedCS.JavaWrapper.android.widget;

public unsafe class Button : TextView
{
    public Button(JNIEnv* env, jobject javaObject, string expectedClassName = "android.widget.Button") : base(env, javaObject, expectedClassName) { }

    protected Button() { }
}
