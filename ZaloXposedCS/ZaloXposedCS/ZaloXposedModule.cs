using EHVN.ZaloXposedCS.Hooks;
using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaWrapper;
using EHVN.ZaloXposedCS.Logger;
using EHVN.ZaloXposedCS.Utilities;
using EHVN.ZaloXposedCS.ZaloJavaWrapper;
using System.Collections.Generic;

namespace EHVN.ZaloXposedCS;

internal static unsafe class ZaloXposedModule
{
    internal static JavaVM* VM;

    static List<BaseHook> hooks =
    [
        //TODO: add hooks here
    ];

    internal static void OnPackageReady(JNIEnv* env)
    {
        Log.I("OnPackageReady");
        ZaloXposedGlobalContext.Load(env);
        ZaloJavaWrapperEntry.Load(env, ZaloXposedGlobalContext.GetClassLoader());
        DexKitCache.Load();
        MorphePatchesDetector.RunDetect(env);
        CSharpFunctionalInterfaceBridge.Initialize(env);
        Utils.Init(env);
        ExtensionMethods.Init(env);

        // last
        DexKitCache.Save();
        DexKitCache.AutoSave();
        Log.I("OnPackageReady done");
    }
}