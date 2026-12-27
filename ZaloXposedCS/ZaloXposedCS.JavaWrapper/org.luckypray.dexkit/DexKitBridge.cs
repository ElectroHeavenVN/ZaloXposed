using EHVN.ZaloXposedCS.JavaNativeBridge;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit;

public unsafe class DexKitBridge : JavaClassWrapper
{
    public DexKitBridge(JNIEnv* env, jobject javaObject) : base(env, javaObject, "org.luckypray.dexkit.DexKitBridge") { }
}
