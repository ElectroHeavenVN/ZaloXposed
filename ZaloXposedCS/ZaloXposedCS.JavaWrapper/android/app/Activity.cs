using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaWrapper.android.content;

namespace EHVN.ZaloXposedCS.JavaWrapper.android.app;

// Should extend ContextThemeWrapper -> ContextWrapper -> Context
/// <summary>
/// android.app.Activity
/// </summary>
public unsafe class Activity(JNIEnv* env, jobject javaObject, string expectedClassName = "android.app.Activity") : ContextWrapper(env, javaObject, expectedClassName)
{
    static Activity() => RegisterConverter(source => new Activity(source.env, source.javaObject));
}
