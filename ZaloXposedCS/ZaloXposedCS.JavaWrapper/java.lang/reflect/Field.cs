using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using System;

namespace EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;

/// <summary>
/// java.lang.reflect.Field
/// </summary>
public unsafe class Field(JNIEnv* env, jobject javaObject) : AccessibleObject(env, javaObject, "java.lang.reflect.Field")
{
    public Class getDeclaringClass()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getDeclaringClass", "()Ljava/lang/Class;");
        return new Class(env, env->CallObjectMethod(javaObject, m));
    }

    public string getName()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getName", "()Ljava/lang/String;");
        return helper.ToString(env->CallObjectMethod(javaObject, m)) ?? "";
    }

    public Class getType()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getType", "()Ljava/lang/Class;");
        return new Class(env, env->CallObjectMethod(javaObject, m));
    }

    public JavaObject? get(JavaObject? inst)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "get", "(Ljava/lang/Object;)Ljava/lang/Object;");
        jobject result = env->CallObjectMethod(javaObject, m, inst);
        JniHelper.ThrowIfException(env);    //IllegalArgumentException, IllegalAccessException
        if (result == default)
            return null;
        return new JavaObject(env, result);
    }

    public Modifier getModifiers()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getModifiers", "()I");
        int result = env->CallIntMethod(javaObject, m);
        return (Modifier)result;
    }

    public string getSignature() => getType().getDescriptor();
    public string getDescriptor() => $"{getDeclaringClass().getDescriptor()}->{getName()}:{getSignature()}";

    public static implicit operator jfieldID(Field? wrapper) => (wrapper == null || wrapper.javaObject == default) ? default : wrapper.env->FromReflectedField(wrapper.javaObject);
}
