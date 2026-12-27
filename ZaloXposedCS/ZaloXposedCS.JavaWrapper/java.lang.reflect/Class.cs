using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;

namespace EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;

public class Class : JavaClassWrapper
{
    public unsafe Class(JNIEnv* env, jobject javaObject) : base(env, javaObject, "java.lang.Class") { }

    public unsafe string GetName()
    {
        jmethodID getName = env->GetMethodID(clazz, "getName", "()Ljava/lang/String;");
        using JniHelper helper = new JniHelper(env);
        string name = helper.GetString(env->CallObjectMethod(javaObject, getName)) ?? "";
        return name;
    }
}
