using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using System;

namespace EHVN.ZaloXposedCS.JavaWrapper.java.lang;

public unsafe class Class(JNIEnv* env, jobject javaObject) : JavaClassWrapper(env, javaObject, "java.lang.Class")
{
    public string getName()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(clazz, "getName", "()Ljava/lang/String;");
        return helper.ToString(env->CallObjectMethod(javaObject, m)) ?? "";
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
            return new Class(env, result);
        }
    }
}
