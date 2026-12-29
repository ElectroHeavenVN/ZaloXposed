using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;

namespace EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;

public unsafe class AccessibleObject(JNIEnv* env, jobject javaObject, string expectedClassName = "java.lang.reflect.AccessibleObject") : JavaObject(env, javaObject, expectedClassName)
{
    public void setAccessible(bool flag)
    {
        jmethodID m = env->GetMethodID(javaClass, "setAccessible", "(Z)V");
        env->CallVoidMethod(javaObject, m, flag);
        JniHelper.ThrowIfException(env);
    }

    public bool isAccessible()
    {
        jmethodID m = env->GetMethodID(javaClass, "isAccessible", "()Z");
        return env->CallBooleanMethod(javaObject, m);
    }
}
