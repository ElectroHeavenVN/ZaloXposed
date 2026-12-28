using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;

namespace EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;

/// <summary>
/// java.lang.reflect.Constructor
/// </summary>
public unsafe class Constructor(JNIEnv* env, jobject javaObject) : JavaClassWrapper(env, javaObject, "java.lang.reflect.Constructor")
{
    public string getName()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(clazz, "getName", "()Ljava/lang/String;");
        return helper.ToString(env->CallObjectMethod(javaObject, m)) ?? "";
    }

    public void setAccessible(bool flag)
    {
        jmethodID m = env->GetMethodID(clazz, "setAccessible", "(Z)V");
        env->CallVoidMethod(javaObject, m, flag);
    }
}
