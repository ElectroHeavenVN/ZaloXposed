package io.github.electroheavenvn.zaloxposed.utilities;

import io.github.electroheavenvn.zaloxposed.ZaloXposedGlobalContext;

/**
 * Partially ported from MorphePatchesDetector.cpp, for cosmetic purpose only.
 * MorphePatchesDetector.cpp remains responsible for managing which features are disabled.
 */
public final class MorphePatchesDetector
{
    private MorphePatchesDetector() { }

    private static boolean detectionResult;
    private static boolean isDetectRan;

    public static boolean GetDetectionResult() { return detectionResult; }

    public static void Detect()
    {
        if (isDetectRan)
            return;
        ClassLoader classLoader = ZaloXposedGlobalContext.getClassLoader();
        if (DetectZeldrisho(classLoader))
        {
            Logger.d("Detected Zeldrisho patch");
            detectionResult = true;
        }
        else if (DetectNezumi(classLoader))
        {
            Logger.d("Detected Nezumi patch");
            detectionResult = true;
        }
        else if (DetectAnhpan(classLoader))
        {
            Logger.d("Detected Anhpan patch");
            detectionResult = true;
        }
        else if (DetectZensetting(classLoader))
        {
            Logger.d("Detected Zensetting patch");
            detectionResult = true;
        }
        else if (DetectKazeXor(classLoader))
        {
            Logger.d("Detected KazeXor patch");
            detectionResult = true;
        }
        else if (DetectAqua(classLoader))
        {
            Logger.d("Detected Aqua patch");
            detectionResult = true;
        }
        else if (DetectSegfawlt(classLoader))
        {
            Logger.d("Detected Segfawlt patch");
            detectionResult = true;
        }
        else if (DetectTp75(classLoader))
        {
            Logger.d("Detected Tp75 patch");
            detectionResult = true;
        }
        if (!detectionResult)
            Logger.d("All detection checks passed, no patches detected");
        isDetectRan = true;
    }

    private static boolean DetectZeldrisho(ClassLoader classLoader)
    {
        if (DO_DETECT("app.zeldrisho.zalo.extension.ZeldrisSettingsView", classLoader))
            return true;
        if (DO_DETECT("app.zeldrisho.zalo.extension.ZeldrisAccentSettingsView", classLoader))
            return true;
        if (DO_DETECT("app.zeldrisho.zalo.extension.ZeldrisSettingsContent", classLoader))
            return true;
        return false;
    }

    private static boolean DetectNezumi(ClassLoader classLoader)
    {
        if (DO_DETECT("app.template.extension.zalo.buglog.NezumiLog", classLoader))
            return true;
        if (DO_DETECT("app.template.extension.zalo.settings.NezumiSettings", classLoader))
            return true;
        if (DO_DETECT("app.template.extension.zalo.settings.NezumiBuildInfo", classLoader))
            return true;
        return false;
    }

    private static boolean DetectAnhpan(ClassLoader classLoader)
    {
        if (DO_DETECT("app.template.extension.zalo.settings.AnhpanChatLock", classLoader))
            return true;
        if (DO_DETECT("app.template.extension.zalo.settings.AnhpanSettings", classLoader))
            return true;
        if (DO_DETECT("app.template.extension.zalo.settings.AnhpanPrefs", classLoader))
            return true;
        return false;
    }

    private static boolean DetectZensetting(ClassLoader classLoader)
    {
        if (DO_DETECT("app.template.extension.zalo.buglog.ZenLog", classLoader))
            return true;
        if (DO_DETECT("app.template.extension.zalo.navigation.ZenLiquidGlass", classLoader))
            return true;
        if (DO_DETECT("app.template.extension.zalo.settings.ZenSupport", classLoader))
            return true;
        if (DO_DETECT("app.template.extension.zalo.update.ZenApkUpdate", classLoader))
            return true;
        return false;
    }

    private static boolean DetectKazeXor(ClassLoader classLoader)
    {
        if (DO_DETECT("app.zaxor.extension.zalo.chat.ZaloVietQrStudio", classLoader))
            return true;
        if (DO_DETECT("app.zaxor.extension.zalo.settings.ZaxorSettings", classLoader))
            return true;
        if (DO_DETECT("app.zaxor.extension.zalo.call.JavaAudioCaptureSession", classLoader))
            return true;
        if (DO_DETECT("app.zaxor.extension.zalo.navigation.liquidglass.PrismOpticsRenderer", classLoader))
            return true;
        return false;
    }

    private static boolean DetectAqua(ClassLoader classLoader)
    {
        if (DO_DETECT("app.aqua.extension.zalo.update.PatchUpdateChecker", classLoader))
            return true;
        if (DO_DETECT("app.aqua.extension.zalo.settings.AquaSettings", classLoader))
            return true;
        if (DO_DETECT("app.aqua.extension.zalo.settings.AquaPrefs", classLoader))
            return true;
        return false;
    }

    private static boolean DetectSegfawlt(ClassLoader classLoader)
    {
        if (DO_DETECT("com.zing.zalo.patch.ZaloTweaks", classLoader))
            return true;
        if (DO_DETECT("com.zing.zalo.patch.ZaloBugLog", classLoader))
            return true;
        if (DO_DETECT("com.zing.zalo.patch.ZaloUpdateDialog", classLoader))
            return true;
        return false;
    }

    private static boolean DetectTp75(ClassLoader classLoader)
    {
        if (DO_DETECT("tp75.extension.zalo.Tp75Settings", classLoader))
            return true;
        if (DO_DETECT("tp75.extension.zalo.call.CallRecorder", classLoader))
            return true;
        if (DO_DETECT("tp75.extension.zalo.NezumiOptions", classLoader))
            return true;
        return false;
    }

    private static boolean DO_DETECT(String name, ClassLoader classLoader)
    {
        try
        {
            Class.forName(name, false, classLoader);
            return true;
        }
        catch (Exception ignored) { }
        return false;
    }
}