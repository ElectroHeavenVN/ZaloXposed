using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;

namespace EHVN.ZaloXposedCS.JavaWrapper.android.content;

/// <summary>
/// android.content.ContextWrapper
/// </summary>
public unsafe class ContextWrapper(JNIEnv* env, jobject javaObject, string expectedClassName = "android.content.ContextWrapper") : Context(env, javaObject, expectedClassName)
{
    public Context? getBaseContext()
    {
        using JniHelper jniHelper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getBaseContext", "()Landroid/content/Context;");
        jobject result = env->CallObjectMethod(javaObject, m);
        if (result.IsNull)
            return null;
        return new Context(env, result);
    }
}
