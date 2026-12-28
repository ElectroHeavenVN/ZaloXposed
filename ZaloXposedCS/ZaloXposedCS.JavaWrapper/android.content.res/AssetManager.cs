using EHVN.ZaloXposedCS.JavaNativeBridge;

namespace EHVN.ZaloXposedCS.JavaWrapper.android.content.res;

/// <summary>
/// android.content.res.AssetManager
/// </summary>
public unsafe class AssetManager : JavaClassWrapper
{
    public AssetManager(JNIEnv* env, jobject javaObject) : base(env, javaObject, "android.content.res.AssetManager") { }
}
