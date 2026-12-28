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
        jmethodID m = env->GetMethodID(clazz, "getDeclaringClass", "()Ljava/lang/Class;");
        return new Class(env, env->CallObjectMethod(javaObject, m));
    }

    public string getName()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(clazz, "getName", "()Ljava/lang/String;");
        return helper.ToString(env->CallObjectMethod(javaObject, m)) ?? "";
    }

    public Class getType()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(clazz, "getType", "()Ljava/lang/Class;");
        return new Class(env, env->CallObjectMethod(javaObject, m));
    }

    public string getSignature() => getType().getDescriptor();
    public string getDescriptor() => $"{getDeclaringClass().getDescriptor()}->{getName()}:{getSignature()}";

    public static implicit operator jfieldID(Field wrapper) => wrapper.javaObject == default ? default : wrapper.env->FromReflectedField(wrapper.javaObject);
}
