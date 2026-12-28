using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;

namespace EHVN.ZaloXposedCS.JavaWrapper.java.lang;

/// <summary>
/// java.lang.ClassLoader
/// </summary>
public unsafe class ClassLoader(JNIEnv* env, jobject javaObject) : JavaObject(env, javaObject, "java.lang.ClassLoader")
{
    public static ClassLoader getSystemClassLoader(JNIEnv* env)
    {
        using JniHelper helper = new JniHelper(env);
        jclass classLoaderClass = env->FindClass("java/lang/ClassLoader");
        jmethodID m = env->GetStaticMethodID(classLoaderClass, "getSystemClassLoader", "()Ljava/lang/ClassLoader;");
        jobject result = env->CallStaticObjectMethod(classLoaderClass, m);
        return new ClassLoader(env, result);
    }
}
