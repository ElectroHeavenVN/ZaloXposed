using EHVN.ZaloXposedCS.JavaNativeBridge;

namespace EHVN.ZaloXposedCS.JavaWrapper.android.view;

/// <summary>
/// android.view.ViewGroup
/// </summary>
public unsafe class ViewGroup(JNIEnv* env, jobject javaObject, string expectedClassName = "android.view.ViewGroup") : View(env, javaObject, expectedClassName)
{
}
