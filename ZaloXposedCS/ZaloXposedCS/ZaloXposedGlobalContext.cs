using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using System;
using System.IO;

namespace EHVN.ZaloXposedCS;

internal class ZaloXposedGlobalContext
{
    static string zaloPackageName = "";
    public static string GetZaloPackageName() => zaloPackageName;
    static int currentZaloVersionCode;
    public static int GetCurrentZaloVersionCode() => currentZaloVersionCode;
    static string zaloAppDataDir = "";
    public static string GetZaloAppDataDir() => zaloAppDataDir;
    static string zaloBaseApkDir = "";
    public static string GetZaloBaseApkDir() => zaloBaseApkDir;
    static string zaloExternalFilesDir = "";
    public static string GetZaloExternalFilesDir() => zaloExternalFilesDir;
    static int currentZaloXposedVersionCode;
    public static int GetCurrentZaloXposedVersionCode() => currentZaloXposedVersionCode;
    static ClassLoader classLoader;
    public static ClassLoader GetClassLoader() => classLoader;

    public static string GetZaloXposedDir() => Path.Combine(zaloAppDataDir, "files", "ZaloXposed");

    public static unsafe void Load(JNIEnv* env)
    {
        using JniHelper helper = new JniHelper(env);
        jclass clazz = env->FindClass("io/github/electroheavenvn/zaloxposed/ZaloXposedGlobalContext");
        if (clazz.IsNull)
            throw new Exception("Failed to find class: io/github/electroheavenvn/zaloxposed/ZaloXposedGlobalContext");
        zaloPackageName = helper.GetString(env->GetStaticObjectField(clazz, env->GetStaticFieldID(clazz, "zaloPackageName", "Ljava/lang/String;"))) ?? "";
        currentZaloVersionCode = env->GetStaticIntField(clazz, env->GetStaticFieldID(clazz, "currentZaloVersionCode", "I"));
        zaloAppDataDir = helper.GetString(env->GetStaticObjectField(clazz, env->GetStaticFieldID(clazz, "zaloAppDataDir", "Ljava/lang/String;"))) ?? "";
        zaloBaseApkDir = helper.GetString(env->GetStaticObjectField(clazz, env->GetStaticFieldID(clazz, "zaloBaseApkDir", "Ljava/lang/String;"))) ?? "";
        zaloExternalFilesDir = helper.GetString(env->GetStaticObjectField(clazz, env->GetStaticFieldID(clazz, "zaloExternalFilesDir", "Ljava/lang/String;"))) ?? "";
        currentZaloXposedVersionCode = env->CallStaticIntMethod(clazz, env->GetStaticMethodID(clazz, "getCurrentZaloXposedVersionCode", "()I"));
        classLoader = new ClassLoader(env, env->CallStaticObjectMethod(clazz, env->GetStaticMethodID(clazz, "getClassLoader", "()Ljava/lang/ClassLoader;")));
    }
}
