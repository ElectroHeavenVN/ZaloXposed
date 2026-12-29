using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaWrapper.android.view;

namespace EHVN.ZaloXposedCS.JavaWrapper.android.widget;

/// <summary>
/// android.widget.LinearLayout
/// </summary>
public unsafe class LinearLayout(JNIEnv* env, jobject javaObject, string expectedClassName = "android.widget.LinearLayout") : ViewGroup(env, javaObject, expectedClassName)
{
}
