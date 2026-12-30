using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;
using System;

namespace EHVN.ZaloXposedCS.JavaWrapper.java.lang;

/// <summary>
/// java.lang.Class
/// </summary>
public unsafe class Class(JNIEnv* env, jobject javaObject) : JavaObject(env, javaObject, "java.lang.Class")
{
    static Class() => RegisterConverter(source => new Class(source.env, source.javaObject));

    public string getName()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getName", "()Ljava/lang/String;");
        return helper.ToString(env->CallObjectMethod(javaObject, m)) ?? "";
    }

    public Field getDeclaredField(string name)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getDeclaredField", "(Ljava/lang/String;)Ljava/lang/reflect/Field;");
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
        jmethodID m = env->GetMethodID(javaClass, "getDeclaredConstructor", "([Ljava/lang/Class;)Ljava/lang/reflect/Constructor;");
        jobjectArray paramClasses = env->NewObjectArray(parameterTypes.Length, javaClass, default);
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
        jmethodID m = env->GetMethodID(javaClass, "getDeclaredMethod", "(Ljava/lang/String;[Ljava/lang/Class;)Ljava/lang/reflect/Method;");
        jobjectArray paramClasses = env->NewObjectArray(parameterTypes.Length, javaClass, default);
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

    public Field[] getDeclaredFields()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getDeclaredFields", "()[Ljava/lang/reflect/Field;");
        jobjectArray result = (jobjectArray)env->CallObjectMethod(javaObject, m);
        JniHelper.ThrowIfException(env);    // SecurityException
        int length = env->GetArrayLength(result);
        Field[] fields = new Field[length];
        for (int i = 0; i < length; ++i)
        {
            jobject fieldObj = env->GetObjectArrayElement(result, i);
            fields[i] = new Field(env, fieldObj);
        }
        return fields;
    }

    public Class[] getInterfaces()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getInterfaces", "()[Ljava/lang/Class;");
        jobjectArray result = (jobjectArray)env->CallObjectMethod(javaObject, m);
        int length = env->GetArrayLength(result);
        Class[] interfaces = new Class[length];
        for (int i = 0; i < length; ++i)
        {
            jobject interfaceObj = env->GetObjectArrayElement(result, i);
            interfaces[i] = new Class(env, interfaceObj);
        }
        return interfaces;
    }

    public Class getSuperclass()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getSuperclass", "()Ljava/lang/Class;");
        jobject result = env->CallObjectMethod(javaObject, m);
        return new Class(env, result);
    }

    public Constructor[] getDeclaredConstructors()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getDeclaredConstructors", "()[Ljava/lang/reflect/Constructor;");
        jobjectArray result = (jobjectArray)env->CallObjectMethod(javaObject, m);
        JniHelper.ThrowIfException(env);    // SecurityException
        int length = env->GetArrayLength(result);
        Constructor[] constructors = new Constructor[length];
        for (int i = 0; i < length; ++i)
        {
            jobject constructorObj = env->GetObjectArrayElement(result, i);
            constructors[i] = new Constructor(env, constructorObj);
        }
        return constructors;
    }

    public Method[] getDeclaredMethods()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getDeclaredMethods", "()[Ljava/lang/reflect/Method;");
        jobjectArray result = (jobjectArray)env->CallObjectMethod(javaObject, m);
        JniHelper.ThrowIfException(env);    // SecurityException
        int length = env->GetArrayLength(result);
        Method[] methods = new Method[length];
        for (int i = 0; i < length; ++i)
        {
            jobject methodObj = env->GetObjectArrayElement(result, i);
            methods[i] = new Method(env, methodObj);
        }
        return methods;
    }

    public Method getMethod(string name, params Class[] parameterTypes)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getMethod", "(Ljava/lang/String;[Ljava/lang/Class;)Ljava/lang/reflect/Method;");
        jobjectArray paramClasses = env->NewObjectArray(parameterTypes.Length, javaClass, default);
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

    public string getDescriptor()
    {
        string name = getName();
        if (string.IsNullOrEmpty(name))
            return "";
        return name switch
        {
            "void" => "V",
            "boolean" => "Z",
            "byte" => "B",
            "char" => "C",
            "short" => "S",
            "int" => "I",
            "long" => "J",
            "float" => "F",
            "double" => "D",
            _ => name.StartsWith('[') ? name.Replace('.', '/') : $"L{name.Replace('.', '/')};"
        };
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

    public static implicit operator jclass(Class? wrapper) => (wrapper == null || wrapper.javaObject == default) ? default : (jclass)wrapper.javaObject;
}
