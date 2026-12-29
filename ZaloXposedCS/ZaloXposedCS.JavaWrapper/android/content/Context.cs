using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;

namespace EHVN.ZaloXposedCS.JavaWrapper.android.content;

/// <summary>
/// android.content.Context
/// </summary>
public unsafe class Context(JNIEnv* env, jobject javaObject, string expectedClassName = "android.content.Context") : JavaObject(env, javaObject, expectedClassName)
{
    static Context() => RegisterConverter(source => new Context(source.env, source.javaObject));

    public void startActivity(Intent intent)
    {
        using JniHelper jniHelper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "startActivity", "(Landroid/content/Intent;)V");
        env->CallVoidMethod(javaObject, m, intent);
    }
}
