using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit;

public unsafe class FieldData : JavaClassWrapper
{
    public FieldData(JNIEnv* env, jobject javaObject) : base(env, javaObject, "org.luckypray.dexkit.result.FieldData") { }

    public string getDescriptor()
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(clazz, "getDescriptor", "()Ljava/lang/String;");
        return helper.ToString(env->CallObjectMethod(javaObject, m)) ?? "";
    }

    public Field getFieldInstance(ClassLoader classLoader)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(clazz, "getFieldInstance", "(Ljava/lang/ClassLoader;)Ljava/lang/reflect/Field;");
        return new Field(env, env->CallObjectMethod(javaObject, m, classLoader));
    }
}
