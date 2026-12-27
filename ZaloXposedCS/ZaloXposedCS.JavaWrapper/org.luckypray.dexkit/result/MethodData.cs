using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.result;

public unsafe class MethodData : JavaClassWrapper
{
    public MethodData(JNIEnv* env, jobject javaObject) : base(env, javaObject, "org.luckypray.dexkit.result.MethodData") { }

    public string getDescriptor()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(clazz, "getDescriptor", "()Ljava/lang/String;");
        return helper.ToString(env->CallObjectMethod(javaObject, m)) ?? "";
    }

    public Constructor getConstructorInstance(ClassLoader classLoader)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(clazz, "getConstructorInstance", "(Ljava/lang/ClassLoader;)Ljava/lang/reflect/Constructor;");
        return new Constructor(env, env->CallObjectMethod(javaObject, m, classLoader));
    }

    public Method getMethodInstance(ClassLoader classLoader)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(clazz, "getMethodInstance", "(Ljava/lang/ClassLoader;)Ljava/lang/reflect/Method;");
        return new Method(env, env->CallObjectMethod(javaObject, m, classLoader));
    }
}
