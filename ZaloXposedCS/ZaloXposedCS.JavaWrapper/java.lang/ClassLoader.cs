using EHVN.ZaloXposedCS.JavaNativeBridge;

namespace EHVN.ZaloXposedCS.JavaWrapper.java.lang;

public class ClassLoader : JavaClassWrapper
{
    public unsafe ClassLoader(JNIEnv* env, jobject javaObject) : base(env, javaObject, "java.lang.ClassLoader") { }
}
