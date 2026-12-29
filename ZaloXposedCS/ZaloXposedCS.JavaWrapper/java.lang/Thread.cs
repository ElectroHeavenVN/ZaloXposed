using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;

namespace EHVN.ZaloXposedCS.JavaWrapper.java.lang;

public unsafe class Thread(JNIEnv* env, jobject javaObject) : JavaObject(env, javaObject, "java.lang.Thread")
{
    public static Thread currentThread(JNIEnv* env)
    {
        using JniHelper helper = new JniHelper(env);
        jclass threadClass = env->FindClass("java/lang/Thread");
        jmethodID m = env->GetStaticMethodID(threadClass, "currentThread", "()Ljava/lang/Thread;");
        jobject result = env->CallStaticObjectMethod(threadClass, m);
        return new Thread(env, result);
    }

    public ClassLoader? getContextClassLoader()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getContextClassLoader", "()Ljava/lang/ClassLoader;");
        jobject result = env->CallObjectMethod(javaObject, m);
        if (result.IsNull)
            return null;
        return new ClassLoader(env, result);
    }
}
