package io.github.electroheavenvn.zaloxposed;

import android.content.pm.ApplicationInfo;
import android.content.res.AssetManager;

import org.luckypray.dexkit.DexKitBridge;

import java.io.File;
import java.lang.reflect.Method;
import java.nio.file.Paths;

import io.github.libxposed.api.XposedModule;
import io.github.libxposed.api.XposedModuleInterface;

public final class ZaloXposedGlobalContext
{
    private ZaloXposedGlobalContext() { }

    private static String zaloPackageName = "";
    public static String getZaloPackageName() { return zaloPackageName; }
    private static String zaloAppDataDir;
    public static String getZaloAppDataDir() { return zaloAppDataDir; }
    private static String zaloBaseApkDir;
    public static String getZaloBaseApkDir() { return zaloBaseApkDir; }
    private static String zaloExternalFilesDir;
    public static String getZaloExternalFilesDir() { return zaloExternalFilesDir; }
    private static String modulePackageName;
    public static String getModulePackageName() { return modulePackageName; }
    private static String moduleAppDataDir;
    public static String getModuleAppDataDir() { return moduleAppDataDir; }
    private static String moduleBaseApkDir;
    public static String getModuleBaseApkDir() { return moduleBaseApkDir; }
    private static int currentZaloVersionCode;
    public static int getCurrentZaloVersionCode() { return currentZaloVersionCode; }
    private static ClassLoader classLoader;
    public static ClassLoader getClassLoader() { return classLoader; }
    private static AssetManager assetManager;
    public static AssetManager getAssetManager() { return assetManager; }
    private static DexKitBridge bridge;
    public static DexKitBridge getBridge() { return bridge; }

    @SuppressWarnings({"ResultOfMethodCallIgnored", "JavaReflectionMemberAccess"})
    public static void Load(XposedModule module, XposedModuleInterface.PackageReadyParam param) throws Exception
    {
        classLoader = param.getClassLoader();
        ApplicationInfo zaloAppInfo = param.getApplicationInfo();
        ApplicationInfo moduleAppInfo = module.getModuleApplicationInfo();
        zaloPackageName = zaloAppInfo.packageName;
        zaloAppDataDir = zaloAppInfo.dataDir;
        zaloBaseApkDir = zaloAppInfo.sourceDir;
        modulePackageName = moduleAppInfo.packageName;
        moduleAppDataDir = moduleAppInfo.dataDir;
        moduleBaseApkDir = moduleAppInfo.sourceDir;
        String path = "/storage/emulated/" + android.os.Process.myUserHandle().hashCode() + "/Android/data/" + zaloPackageName + "/files";
        File dir = new File(path);
        if (dir.exists() || dir.mkdirs())
            zaloExternalFilesDir = dir.getAbsolutePath();
        dir = new File(zaloAppDataDir, "files/ZaloXposed");
        if (!dir.exists())
            dir.mkdirs();
        assetManager = AssetManager.class.getDeclaredConstructor().newInstance();
        Method addAssetPath = AssetManager.class.getMethod("addAssetPath", String.class);
        addAssetPath.invoke(assetManager, moduleAppInfo.sourceDir);
        bridge = DexKitBridge.create(zaloBaseApkDir);
        currentZaloVersionCode = Class.forName("com.zing.zalo.BuildConfig", false, param.getClassLoader()).getDeclaredField("VERSION_CODE").getInt(null);
    }

    public static int getCurrentZaloXposedVersionCode() { return BuildConfig.MODULE_VERSION_CODE; }
    public static String getZaloXposedDir() { return Paths.get(zaloAppDataDir, "files/ZaloXposed").toString(); }
}