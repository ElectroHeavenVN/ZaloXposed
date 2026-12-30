using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;

namespace EHVN.ZaloXposedCS.JavaWrapper.android.content.res;

/// <summary>
/// android.content.res.AssetManager
/// </summary>
public unsafe class AssetManager(JNIEnv* env, jobject javaObject) : JavaObject(env, javaObject, "android.content.res.AssetManager")
{
    static AssetManager() => RegisterConverter(source => new AssetManager(source.env, source.javaObject));
}
