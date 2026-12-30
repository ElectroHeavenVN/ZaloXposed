using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using System;

namespace EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;

/// <summary>
/// java.lang.reflect.Method
/// </summary>
public unsafe class Method(JNIEnv* env, jobject javaObject) : Executable(env, javaObject, "java.lang.reflect.Method")
{
    public override Class getDeclaringClass()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getDeclaringClass", "()Ljava/lang/Class;");
        return new Class(env, env->CallObjectMethod(javaObject, m));
    }

    public override string getName()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getName", "()Ljava/lang/String;");
        return helper.ToString(env->CallObjectMethod(javaObject, m)) ?? "";
    }

    public JavaObject? invoke(JavaObject? inst, params JavaObject[] args)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "invoke", "(Ljava/lang/Object;[Ljava/lang/Object;)Ljava/lang/Object;");
        jclass objectClass = env->FindClass("java/lang/Object");
        jobjectArray argArray = env->NewObjectArray(args.Length, objectClass, default);
        for (int i = 0; i < args.Length; i++)
            env->SetObjectArrayElement(argArray, i, args[i]);
        jobject result = env->CallObjectMethod(javaObject, m, inst, argArray);
        JniHelper.ThrowIfException(env);    //IllegalAccessException, IllegalArgumentException, InvocationTargetException
        if (result == default)
            return null;
        return new JavaObject(env, result);
    }

    public override Class[] getParameterTypes()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getParameterTypes", "()[Ljava/lang/Class;");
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

    public Class getReturnType()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getReturnType", "()Ljava/lang/Class;");
        jobject result = env->CallObjectMethod(javaObject, m);
        return new Class(env, result);
    }

    public static implicit operator jmethodID(Method? wrapper) => (wrapper == null || wrapper.javaObject == default) ? default : wrapper.env->FromReflectedMethod(wrapper.javaObject);
}
