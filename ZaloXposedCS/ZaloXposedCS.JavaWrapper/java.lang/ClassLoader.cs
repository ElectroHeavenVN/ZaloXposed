using EHVN.ZaloXposedCS.JavaNativeBridge;

namespace EHVN.ZaloXposedCS.JavaWrapper.java.lang;

/// <summary>
/// java.lang.ClassLoader
/// </summary>
public unsafe class ClassLoader(JNIEnv* env, jobject javaObject) : JavaClassWrapper(env, javaObject, "java.lang.ClassLoader")
{
}
