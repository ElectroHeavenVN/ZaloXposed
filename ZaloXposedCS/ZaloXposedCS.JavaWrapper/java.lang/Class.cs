using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;
using System;

namespace EHVN.ZaloXposedCS.JavaWrapper.java.lang;

/// <summary>
/// java.lang.Class
/// </summary>
public unsafe class Class(JNIEnv* env, jobject javaObject) : JavaClassWrapper(env, javaObject, "java.lang.Class")
{
    public string getName()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(clazz, "getName", "()Ljava/lang/String;");
        return helper.ToString(env->CallObjectMethod(javaObject, m)) ?? "";
    }

    public Field getDeclaredField(string name)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(clazz, "getDeclaredField", "(Ljava/lang/String;)Ljava/lang/reflect/Field;");
        fixed (char* namePtr = name)
        {
            jstring jname = env->NewString((ushort*)namePtr, name.Length);
            if (jname == default)
                throw new OutOfMemoryException("Failed to allocate Java string");
            jobject result = env->CallObjectMethod(javaObject, m, jname);
            JniHelper.ThrowIfException(env);    // NoSuchFieldException
            return new Field(env, result);
        }
    }

    public Constructor getDeclaredConstructor(params Class[] parameterTypes)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(clazz, "getDeclaredConstructor", "([Ljava/lang/Class;)Ljava/lang/reflect/Constructor;");
        jobjectArray paramClasses = env->NewObjectArray(parameterTypes.Length, clazz, default);
        for (int i = 0; i < parameterTypes.Length; ++i)
        {
            env->SetObjectArrayElement(paramClasses, i, parameterTypes[i]);
            JniHelper.ThrowIfException(env);
        }
        jobject result = env->CallObjectMethod(javaObject, m, paramClasses);
        JniHelper.ThrowIfException(env);    // NoSuchMethodException, SecurityException
        return new Constructor(env, result);
    }

    public Method getDeclaredMethod(string name, params Class[] parameterTypes)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(clazz, "getDeclaredMethod", "(Ljava/lang/String;[Ljava/lang/Class;)Ljava/lang/reflect/Method;");
        jobjectArray paramClasses = env->NewObjectArray(parameterTypes.Length, clazz, default);
        for (int i = 0; i < parameterTypes.Length; ++i)
        {
            env->SetObjectArrayElement(paramClasses, i, parameterTypes[i]);
            JniHelper.ThrowIfException(env);
        }
        fixed (char* namePtr = name)
        {
            jstring jname = env->NewString((ushort*)namePtr, name.Length);
            if (jname == default)
                throw new OutOfMemoryException("Failed to allocate Java string");
            jobject result = env->CallObjectMethod(javaObject, m, jname, paramClasses);
            JniHelper.ThrowIfException(env);    // NoSuchMethodException, SecurityException
            return new Method(env, result);
        }
    }

    public static Class forName(JNIEnv* env, string name, bool initialize, ClassLoader loader)
    {
        using JniHelper helper = new JniHelper(env);
        jclass classClass = env->FindClass("java/lang/Class");
        jmethodID m = env->GetStaticMethodID(classClass, "forName", "(Ljava/lang/String;ZLjava/lang/ClassLoader;)Ljava/lang/Class;");
        fixed (char* namePtr = name)
        {
            jstring jname = env->NewString((ushort*)namePtr, name.Length);
            if (jname == default)
                throw new OutOfMemoryException("Failed to allocate Java string");
            jobject result = env->CallStaticObjectMethod(classClass, m, jname, initialize, loader);
            JniHelper.ThrowIfException(env);    // ClassNotFoundException
            return new Class(env, result);
        }
    }

    public static Class forName(JNIEnv* env, string name)
    {
        using JniHelper helper = new JniHelper(env);
        jclass classClass = env->FindClass("java/lang/Class");
        jmethodID m = env->GetStaticMethodID(classClass, "forName", "(Ljava/lang/String;)Ljava/lang/Class;");
        fixed (char* namePtr = name)
        {
            jstring jname = env->NewString((ushort*)namePtr, name.Length);
            if (jname == default)
                throw new OutOfMemoryException("Failed to allocate Java string");
            jobject result = env->CallStaticObjectMethod(classClass, m, jname);
            return new Class(env, result);
        }
    }
}
