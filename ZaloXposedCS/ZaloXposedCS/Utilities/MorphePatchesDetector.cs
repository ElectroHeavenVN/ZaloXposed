using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using EHVN.ZaloXposedCS.Logger;
using System;

namespace EHVN.ZaloXposedCS.Utilities;

/// <summary>
/// Partially ported from MorphePatchesDetector.cpp, for cosmetic purpose only.
/// MorphePatchesDetector.cpp remains responsible for managing which features are disabled.
/// </summary>
internal static unsafe class MorphePatchesDetector
{
    static bool detectionResult;
    static bool isDetectRan;

    public static bool GetDetectionResult() { return detectionResult; }

    public static void RunDetect(JNIEnv* env)
    {
        if (isDetectRan)
            return;
        ClassLoader classLoader = ZaloXposedGlobalContext.GetClassLoader();
        if (DetectZeldrisho(env, classLoader))
        {
            Log.D("Detected Zeldrisho patch");
            detectionResult = true;
        }
        else if (DetectNezumi(env, classLoader))
        {
            Log.D("Detected Nezumi patch");
            detectionResult = true;
        }
        else if (DetectAnhpan(env, classLoader))
        {
            Log.D("Detected Anhpan patch");
            detectionResult = true;
        }
        else if (DetectZensetting(env, classLoader))
        {
            Log.D("Detected Zensetting patch");
            detectionResult = true;
        }
        else if (DetectKazeXor(env, classLoader))
        {
            Log.D("Detected KazeXor patch");
            detectionResult = true;
        }
        else if (DetectAqua(env, classLoader))
        {
            Log.D("Detected Aqua patch");
            detectionResult = true;
        }
        else if (DetectSegfawlt(env, classLoader))
        {
            Log.D("Detected Segfawlt patch");
            detectionResult = true;
        }
        else if (DetectTp75(env, classLoader))
        {
            Log.D("Detected Tp75 patch");
            detectionResult = true;
        }
        else if (DetectHT(env, classLoader))
        {
            Log.D("Detected HuuTien patch");
            detectionResult = true;
        }
        if (!detectionResult)
            Log.D("All detection checks passed, no patches detected");
        isDetectRan = true;
    }

    static bool DetectZeldrisho(JNIEnv* env, ClassLoader classLoader)
    {
        if (DoDetect(env, "app.zeldrisho.zalo.extension.ZeldrisSettingsView", classLoader))
            return true;
        if (DoDetect(env, "app.zeldrisho.zalo.extension.ZeldrisAccentSettingsView", classLoader))
            return true;
        if (DoDetect(env, "app.zeldrisho.zalo.extension.ZeldrisSettingsContent", classLoader))
            return true;
        return false;
    }

    static bool DetectNezumi(JNIEnv* env, ClassLoader classLoader)
    {
        if (DoDetect(env, "app.template.extension.zalo.buglog.NezumiLog", classLoader))
            return true;
        if (DoDetect(env, "app.template.extension.zalo.settings.NezumiSettings", classLoader))
            return true;
        if (DoDetect(env, "app.template.extension.zalo.settings.NezumiBuildInfo", classLoader))
            return true;
        return false;
    }

    static bool DetectAnhpan(JNIEnv* env, ClassLoader classLoader)
    {
        if (DoDetect(env, "app.template.extension.zalo.settings.AnhpanChatLock", classLoader))
            return true;
        if (DoDetect(env, "app.template.extension.zalo.settings.AnhpanSettings", classLoader))
            return true;
        if (DoDetect(env, "app.template.extension.zalo.settings.AnhpanPrefs", classLoader))
            return true;
        return false;
    }

    static bool DetectZensetting(JNIEnv* env, ClassLoader classLoader)
    {
        if (DoDetect(env, "app.template.extension.zalo.buglog.ZenLog", classLoader))
            return true;
        if (DoDetect(env, "app.template.extension.zalo.navigation.ZenLiquidGlass", classLoader))
            return true;
        if (DoDetect(env, "app.template.extension.zalo.settings.ZenSupport", classLoader))
            return true;
        if (DoDetect(env, "app.template.extension.zalo.update.ZenApkUpdate", classLoader))
            return true;
        return false;
    }

    static bool DetectKazeXor(JNIEnv* env, ClassLoader classLoader)
    {
        if (DoDetect(env, "app.zaxor.extension.zalo.chat.ZaloVietQrStudio", classLoader))
            return true;
        if (DoDetect(env, "app.zaxor.extension.zalo.settings.ZaxorSettings", classLoader))
            return true;
        if (DoDetect(env, "app.zaxor.extension.zalo.call.JavaAudioCaptureSession", classLoader))
            return true;
        if (DoDetect(env, "app.zaxor.extension.zalo.navigation.liquidglass.PrismOpticsRenderer", classLoader))
            return true;
        return false;
    }

    static bool DetectAqua(JNIEnv* env, ClassLoader classLoader)
    {
        if (DoDetect(env, "app.aqua.extension.zalo.update.PatchUpdateChecker", classLoader))
            return true;
        if (DoDetect(env, "app.aqua.extension.zalo.settings.AquaSettings", classLoader))
            return true;
        if (DoDetect(env, "app.aqua.extension.zalo.settings.AquaPrefs", classLoader))
            return true;
        return false;
    }

    static bool DetectSegfawlt(JNIEnv* env, ClassLoader classLoader)
    {
        if (DoDetect(env, "com.zing.zalo.patch.ZaloTweaks", classLoader))
            return true;
        if (DoDetect(env, "com.zing.zalo.patch.ZaloBugLog", classLoader))
            return true;
        if (DoDetect(env, "com.zing.zalo.patch.ZaloUpdateDialog", classLoader))
            return true;
        return false;
    }

    static bool DetectTp75(JNIEnv* env, ClassLoader classLoader)
    {
        if (DoDetect(env, "tp75.extension.zalo.Tp75Settings", classLoader))
            return true;
        if (DoDetect(env, "tp75.extension.zalo.call.CallRecorder", classLoader))
            return true;
        if (DoDetect(env, "tp75.extension.zalo.NezumiOptions", classLoader))
            return true;
        return false;
    }

    static bool DetectHT(JNIEnv* env, ClassLoader classLoader)
    {
        if (DoDetect(env, "io.github.huutien113.extension.zalo.chat.AntiRecallHelper", classLoader))
            return true;
        if (DoDetect(env, "io.github.huutien113.extension.zalo.settings.DonateQrData", classLoader))
            return true;
        if (DoDetect(env, "io.github.huutien113.extension.zalo.ui.LiquidGlassTabBarHelper", classLoader))
            return true;
        return false;
    }

    static bool DoDetect(JNIEnv* env, string name, ClassLoader classLoader)
    {
        try
        {
            Class.forName(env, name, false, classLoader);
            return true;
        }
        catch (Exception) { }
        return false;
    }
}