using EHVN.ZaloXposedCS.JavaNativeBridge;

namespace EHVN.ZaloXposedCS.JavaWrapper.android.view;

/// <summary>
/// android.view.View
/// </summary>
public unsafe class View(JNIEnv* env, jobject javaObject, string expectedClassName = "android.view.View") : JavaObject(env, javaObject, expectedClassName)
{
}
