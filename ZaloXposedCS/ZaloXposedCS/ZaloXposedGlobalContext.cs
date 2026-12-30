using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using EHVN.ZaloXposedCS.JavaWrapper.android.content.res;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit;
using System;
using System.IO;

namespace EHVN.ZaloXposedCS;

internal class ZaloXposedGlobalContext
{
    static string zaloPackageName = "";
    public static string GetZaloPackageName() => zaloPackageName;
    static string zaloAppDataDir = "";
    public static string GetZaloAppDataDir() => zaloAppDataDir;
    static string zaloBaseApkDir = "";
    public static string GetZaloBaseApkDir() => zaloBaseApkDir;
    static string zaloExternalFilesDir = "";
    public static string GetZaloExternalFilesDir() => zaloExternalFilesDir;
    static string modulePackageName = "";
    public static string GetModulePackageName() => modulePackageName;
    static string moduleAppDataDir = "";
    public static string GetModuleAppDataDir() => moduleAppDataDir;
    static string moduleBaseApkDir = "";
    public static string GetModuleBaseApkDir() => moduleBaseApkDir;
    static int currentZaloVersionCode;
    public static int GetCurrentZaloVersionCode() => currentZaloVersionCode;
    static int currentZaloXposedVersionCode;
    public static int GetCurrentZaloXposedVersionCode() => currentZaloXposedVersionCode;
    static ClassLoader? classLoader;
    public static ClassLoader GetClassLoader() => classLoader ?? throw new Exception("ZaloXposedGlobalContext is not initialized / initialization failed");
    static AssetManager? assetManager;
    public static AssetManager GetAssetManager() => assetManager ?? throw new Exception("ZaloXposedGlobalContext is not initialized / initialization failed");
    static DexKitBridge? bridge;
    public static DexKitBridge GetBridge() => bridge ?? throw new Exception("ZaloXposedGlobalContext is not initialized / initialization failed");

    public static string GetZaloXposedDir() => Path.Combine(zaloAppDataDir, "files", "ZaloXposed");

    public static unsafe void Load(JNIEnv* env)
    {
        using JniHelper helper = new JniHelper(env);
        jclass clazz = env->FindClass("io/github/electroheavenvn/zaloxposed/ZaloXposedGlobalContext");
        if (clazz.IsNull)
            throw new Exception("Failed to find ZaloXposedGlobalContext");
        zaloPackageName = helper.ToString(env->GetStaticObjectField(clazz, env->GetStaticFieldID(clazz, "zaloPackageName", "Ljava/lang/String;"))) ?? "";
        zaloAppDataDir = helper.ToString(env->GetStaticObjectField(clazz, env->GetStaticFieldID(clazz, "zaloAppDataDir", "Ljava/lang/String;"))) ?? "";
        zaloBaseApkDir = helper.ToString(env->GetStaticObjectField(clazz, env->GetStaticFieldID(clazz, "zaloBaseApkDir", "Ljava/lang/String;"))) ?? "";
        zaloExternalFilesDir = helper.ToString(env->GetStaticObjectField(clazz, env->GetStaticFieldID(clazz, "zaloExternalFilesDir", "Ljava/lang/String;"))) ?? "";
        modulePackageName = helper.ToString(env->GetStaticObjectField(clazz, env->GetStaticFieldID(clazz, "modulePackageName", "Ljava/lang/String;"))) ?? "";
        moduleAppDataDir = helper.ToString(env->GetStaticObjectField(clazz, env->GetStaticFieldID(clazz, "moduleAppDataDir", "Ljava/lang/String;"))) ?? "";
        moduleBaseApkDir = helper.ToString(env->GetStaticObjectField(clazz, env->GetStaticFieldID(clazz, "moduleBaseApkDir", "Ljava/lang/String;"))) ?? "";
        currentZaloVersionCode = env->GetStaticIntField(clazz, env->GetStaticFieldID(clazz, "currentZaloVersionCode", "I"));
        currentZaloXposedVersionCode = env->CallStaticIntMethod(clazz, env->GetStaticMethodID(clazz, "getCurrentZaloXposedVersionCode", "()I"));
        classLoader = new ClassLoader(env, env->GetStaticObjectField(clazz, env->GetStaticFieldID(clazz, "classLoader", "Ljava/lang/ClassLoader;")));
        assetManager = new AssetManager(env, env->GetStaticObjectField(clazz, env->GetStaticFieldID(clazz, "assetManager", "Landroid/content/res/AssetManager;")));
        // We need the shared DexKitBridge instance from Java side
        // because the C++ side also use it 
        // and DexKit is not thread-safe
        jobject bridgeObj = env->GetStaticObjectField(clazz, env->GetStaticFieldID(clazz, "bridge", "Lorg/luckypray/dexkit/DexKitBridge;"));
        jclass dexkitBridge = env->GetObjectClass(bridgeObj);
        jfieldID token = env->GetFieldID(dexkitBridge, "token", "J");
        nint nativePtr = (nint)env->GetLongField(bridgeObj, token);
        bridge = new DexKitBridge(env, nativePtr);
    }
}