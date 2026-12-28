using EHVN.ZaloXposedCS.JavaNativeBridge;

namespace EHVN.ZaloXposedCS.JavaWrapper.android.content;

/// <summary>
/// android.content.Context
/// </summary>
public unsafe class Context(JNIEnv* env, jobject javaObject) : JavaObject(env, javaObject, "android.content.Context")
{
    static Context() => RegisterConverter(source => new Context(source.env, source.javaObject));
}
