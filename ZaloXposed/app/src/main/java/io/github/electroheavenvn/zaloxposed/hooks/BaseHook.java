package io.github.electroheavenvn.zaloxposed.hooks;

import android.content.res.AssetManager;

import org.luckypray.dexkit.DexKitBridge;

import io.github.libxposed.api.XposedModuleInterface;

public abstract class BaseHook
{
    protected DexKitBridge bridge;
    protected ClassLoader classLoader;

    public void Init(DexKitBridge bridge, XposedModuleInterface.PackageReadyParam param)
    {
        this.bridge = bridge;
        this.classLoader = param.getClassLoader();
    }

    /**
     * Runs on main thread
     * @throws Throwable
     */
    public abstract void installHooks() throws Throwable;

    /**
     * Runs on worker thread
     * @throws Throwable
     */
    public abstract void installHooksOnWorkerThread() throws Throwable;
}