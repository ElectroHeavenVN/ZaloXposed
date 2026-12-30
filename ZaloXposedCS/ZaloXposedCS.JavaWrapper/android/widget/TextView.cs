using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaWrapper.android.view;

namespace EHVN.ZaloXposedCS.JavaWrapper.android.widget;

public unsafe class TextView : View
{
    public TextView(JNIEnv* env, jobject javaObject, string expectedClassName = "android.widget.TextView") : base(env, javaObject, expectedClassName) { }

    protected TextView() { }
}
