package io.github.electroheavenvn.zaloxposed;

import android.content.pm.ApplicationInfo;

import java.io.File;
import java.nio.file.Paths;

import io.github.libxposed.api.XposedModuleInterface;

public final class ZaloXposedGlobalContext
{
    private ZaloXposedGlobalContext() { }

    private static String zaloPackageName = "";
    public static String getZaloPackageName() { return zaloPackageName; }
    private static int currentZaloVersionCode;
    public static int getCurrentZaloVersionCode() { return currentZaloVersionCode; }
    private static String zaloAppDataDir;
    public static String getZaloAppDataDir() { return zaloAppDataDir; }
    private static String zaloBaseApkDir;
    public static String getZaloBaseApkDir() { return zaloBaseApkDir; }
    private static String zaloExternalFilesDir;
    public static String getZaloExternalFilesDir() { return zaloExternalFilesDir; }
    private static ClassLoader classLoader;
    public static ClassLoader getClassLoader() { return classLoader; }

    @SuppressWarnings("ResultOfMethodCallIgnored")
    public static void Load(XposedModuleInterface.PackageReadyParam param) throws Exception
    {
        classLoader = param.getClassLoader();
        zaloPackageName = param.getPackageName();
        ApplicationInfo appInfo = param.getApplicationInfo();
        zaloAppDataDir = appInfo.dataDir;
        zaloBaseApkDir = appInfo.sourceDir;
        String path = "/storage/emulated/" + android.os.Process.myUserHandle().hashCode() + "/Android/data/" + zaloPackageName + "/files";
        File dir = new File(path);
        if (dir.exists() || dir.mkdirs())
            zaloExternalFilesDir = dir.getAbsolutePath();
        dir = new File(zaloAppDataDir, "files/ZaloXposed");
        if (!dir.exists())
            dir.mkdirs();
        currentZaloVersionCode = Class.forName("com.zing.zalo.BuildConfig", false, param.getClassLoader()).getDeclaredField("VERSION_CODE").getInt(null);
    }

    public static int getCurrentZaloXposedVersionCode() { return BuildConfig.MODULE_VERSION_CODE; }
    public static String getZaloXposedDir() { return Paths.get(zaloAppDataDir, "files/ZaloXposed").toString(); }
}