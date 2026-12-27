using EHVN.ZaloXposedCS.JavaNativeBridge;

namespace EHVN.ZaloXposedCS.JavaWrapper.android.content.res;

public unsafe class AssetManager : JavaClassWrapper
{
    public AssetManager(JNIEnv* env, jobject javaObject) : base(env, javaObject, "android.content.res.AssetManager") { }
}
