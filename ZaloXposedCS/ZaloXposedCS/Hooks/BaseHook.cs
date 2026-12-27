using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit;
using System;

namespace EHVN.ZaloXposedCS.Hooks;

internal abstract class BaseHook
{
    protected DexKitBridge bridge;
    protected ClassLoader classLoader;
    protected IntPtr assetManager;

    public void Init(DexKitBridge bridge, ClassLoader classLoader, IntPtr assetManager)
    {
        this.bridge = bridge;
        this.classLoader = classLoader;
        this.assetManager = assetManager;
    }

    /// <summary>
    /// Runs on main thread
    /// </summary>
    public abstract void InstallHooks();

    /// <summary>
    /// Runs on worker thread
    /// </summary>
    public abstract void InstallHooksOnWorkerThread();
}
