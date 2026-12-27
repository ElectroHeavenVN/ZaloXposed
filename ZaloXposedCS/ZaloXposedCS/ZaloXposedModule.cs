using EHVN.ZaloXposedCS.Hooks;
using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.Logger;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace EHVN.ZaloXposedCS;

internal static class ZaloXposedModule
{
    static List<BaseHook> hooks = 
    [
        //TODO: add hooks here
    ];

    [UnmanagedCallersOnly(EntryPoint = "Java_io_github_electroheavenvn_zaloxposed_ZaloXposedModule_csOnPackageReady")]
    static unsafe void OnPackageReady(JNIEnv* env, jclass clazz)
    {
        Log.I("OnPackageReady");
        try
        {
            ZaloXposedGlobalContext.Load(env);
            Log.I($"ZaloXposedGlobalContext.Load: {ZaloXposedGlobalContext.GetZaloPackageName()}");
        }
        catch (Exception ex)
        {
            Log.E($"OnPackageReady failed: {ex}");
        }
        Log.I("OnPackageReady done");
    }
}
