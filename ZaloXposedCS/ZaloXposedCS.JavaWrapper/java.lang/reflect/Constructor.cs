using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;

namespace EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;

/// <summary>
/// java.lang.reflect.Constructor
/// </summary>
public unsafe class Constructor(JNIEnv* env, jobject javaObject) : Executable(env, javaObject, "java.lang.reflect.Constructor")
{
    public override Class getDeclaringClass()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(clazz, "getDeclaringClass", "()Ljava/lang/Class;");
        return new Class(env, env->CallObjectMethod(javaObject, m));
    }

    public override string getName()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(clazz, "getName", "()Ljava/lang/String;");
        return helper.ToString(env->CallObjectMethod(javaObject, m)) ?? "";
    }

    public override Class[] getParameterTypes()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(clazz, "getParameterTypes", "()[Ljava/lang/Class;");
        jobjectArray result = (jobjectArray)env->CallObjectMethod(javaObject, m);
        int length = env->GetArrayLength(result);
        Class[] parameterTypes = new Class[length];
        for (int i = 0; i < length; i++)
        {
            jobject obj = env->GetObjectArrayElement(result, i);
            parameterTypes[i] = new Class(env, obj);
        }
        return parameterTypes;
    }
}
