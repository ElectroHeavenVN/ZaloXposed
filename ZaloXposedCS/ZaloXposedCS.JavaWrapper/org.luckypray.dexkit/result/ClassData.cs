using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.result;

public unsafe class ClassData(JNIEnv* env, jobject javaObject) : JavaClassWrapper(env, javaObject, "org.luckypray.dexkit.result.ClassData")
{
    public string getDescriptor()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(clazz, "getDescriptor", "()Ljava/lang/String;");
        return helper.ToString(env->CallObjectMethod(javaObject, m)) ?? "";
    }

    public Class getInstance(ClassLoader classLoader)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(clazz, "getInstance", "(Ljava/lang/ClassLoader;)Ljava/lang/Object;");
        return new Class(env, env->CallObjectMethod(javaObject, m, classLoader));
    }
}
