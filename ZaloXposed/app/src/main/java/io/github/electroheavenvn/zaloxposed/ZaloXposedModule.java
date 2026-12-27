package io.github.electroheavenvn.zaloxposed;

import android.annotation.SuppressLint;
import android.app.Activity;
import android.content.Context;
import android.content.res.AssetManager;
import android.content.res.Resources;
import android.os.Build;
import android.os.Bundle;
import android.os.Handler;
import android.os.Looper;
import android.util.Log;
import android.view.ContextThemeWrapper;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.FrameLayout;

import org.lsposed.hiddenapibypass.HiddenApiBypass;
import org.luckypray.dexkit.DexKitBridge;

import java.lang.reflect.Method;
import java.util.ArrayList;

import io.github.electroheavenvn.zaloxposed.hooks.*;
import io.github.electroheavenvn.zaloxposed.hooks.ads.HideAdsHook;
import io.github.electroheavenvn.zaloxposed.hooks.biribiri.BilibiliThemeHook;
import io.github.electroheavenvn.zaloxposed.hooks.custommenu.*;
import io.github.electroheavenvn.zaloxposed.hooks.functional.*;
import io.github.electroheavenvn.zaloxposed.hooks.functional.minichat.*;
import io.github.electroheavenvn.zaloxposed.hooks.microg.MicroGHook;
import io.github.electroheavenvn.zaloxposed.hooks.morphe.*;
import io.github.electroheavenvn.zaloxposed.hooks.nativehook.BaseNativeHook;
import io.github.electroheavenvn.zaloxposed.hooks.nativehook.NativeHook;
import io.github.electroheavenvn.zaloxposed.hooks.permanent.*;
import io.github.electroheavenvn.zaloxposed.hooks.privacy.*;
import io.github.electroheavenvn.zaloxposed.hooks.tracking.*;
import io.github.electroheavenvn.zaloxposed.hooks.ui.*;
import io.github.electroheavenvn.zaloxposed.misaka.mikoto.BilibiliThemeManager;
import io.github.electroheavenvn.zaloxposed.settingsmenu.SettingsMenu;
import io.github.electroheavenvn.zaloxposed.utilities.*;
import io.github.libxposed.api.XposedModule;

public class ZaloXposedModule extends XposedModule
{
    private static DexKitBridge bridge;
    private static final ArrayList<BaseHook> hooks = new ArrayList<>();
    @SuppressLint("StaticFieldLeak")
    private static View customSplash = null;
    private static boolean customSplashShown = false;
    public static AssetManager assetManager;

    static
    {
        hooks.add(new NativeHook());
        try
        {
            System.loadLibrary("ZaloXposedNative");
            MorpheConstants.isPatchedByMorphe();    // dummy call to invoke JNI_OnLoad
            System.loadLibrary("ZaloXposedCS");
        }
        catch (Throwable t)
        {
            Log.e(Logger.TAG, t.toString());
            throw t;
        }
        loadHooks();
    }

    private static void loadHooks()
    {
        hooks.add(new ResourceHook());
        hooks.add(new EnableE2EEHook());
        hooks.add(new EnableLabelHook());
        hooks.add(new RestoreDevToolsMenuHook());
        hooks.add(new EnableSetNicknameInGroupHook());
        hooks.add(new DisableDohHook());
        hooks.add(new AntiRecallDeleteChatRowHook());
        hooks.add(new ConfigImportExportHook());
        hooks.add(new ZaloViewLauncherHook());
        hooks.add(new AmoledThemeHook());
        hooks.add(new MicroGHook());
        hooks.add(new TestHook());
        hooks.add(new OtherPatchesWarningHook());
        if (MorpheConstants.isPatchedByMorphe())
            hooks.add(new FixProviderHook());

        hooks.add(new TabMeViewHook());
        hooks.add(new SettingV2ViewDefacer());
        hooks.add(new SettingPrivateV2ViewDefacer());
        hooks.add(new SettingNotificationV2ViewDefacer());

        hooks.add(new CustomBackgroundHook());
        hooks.add(new EnableChatHeadHook());
        hooks.add(new ChatHeadIMESyncHook());
        hooks.add(new RestoreGoogleDriveBackupHook());
        hooks.add(new RestoreProfileMusicHook());
        hooks.add(new CustomCallRingtoneHook());
        hooks.add(new DisableFirebaseLoggingHook());
        hooks.add(new DisableZaloTrackingHook());
        hooks.add(new HideAdsHook());
        hooks.add(new CustomizeBottomRowHook());
        hooks.add(new ExtendedGridMenuHook());
        hooks.add(new ExtendedGroupSettingMenuHook());
        hooks.add(new FakeAdminHook());
        hooks.add(new FakeOwnerHook());
        hooks.add(new TTLHook());
        hooks.add(new UnlockZCloudHook());
        hooks.add(new EnableShareHiddenStickerPackHook());
        hooks.add(new AntiRecallDeleteHook());
        hooks.add(new SilentTypingHook());
        hooks.add(new BlockSendSeenHook());
        hooks.add(new ExtendedGroupRightMenuHook());
        hooks.add(new UnlockZStyleHook());
        hooks.add(new HideFullscreenEffectsHook());
        hooks.add(new DefaultOriginalQualityHook());
        hooks.add(new BilibiliThemeHook());
    }

    @SuppressWarnings("deprecation")
    @SuppressLint({"DiscouragedApi", "SetTextI18n"})
    private void hookDisplayCustomSplash(ClassLoader classLoader) throws ClassNotFoundException, NoSuchMethodException
    {
        Class<?> clazz = Class.forName("com.zing.zalo.ui.ZaloLauncherActivity", false, classLoader);
        Method onCreate = clazz.getDeclaredMethod("onCreate", Bundle.class);
        hook(onCreate).setPriority(5).intercept(chain ->
        {
            Object result = chain.proceed();
            if (!customSplashShown)
            {
                Activity activity = (Activity)chain.getThisObject();
                try
                {
                    if (assetManager == null)
                        return result;
                    var zaloRes = activity.getResources();
                    Resources modRes = new Resources(assetManager, zaloRes.getDisplayMetrics(), zaloRes.getConfiguration());
                    String modulePkg = "io.github.electroheavenvn.zaloxposed";
                    String name = "custom_splash_xposed";
                    if (MorpheConstants.isPatchedByMorphe())
                        name = "custom_splash_morphe";
                    int layoutId = modRes.getIdentifier(name, "layout", modulePkg);
                    if (layoutId == 0)
                    {
                        System.exit(1);
                        return result;
                    }
                    Context modContext = new ContextThemeWrapper(activity, 0)
                    {
                        @Override
                        public Resources getResources()
                        {
                            return modRes;
                        }

                        @Override
                        public AssetManager getAssets()
                        {
                            return modRes.getAssets();
                        }
                    };
                    LayoutInflater inflater = activity.getLayoutInflater().cloneInContext(modContext);
                    customSplash = inflater.inflate(layoutId, null, false);
                    if (customSplash == null)
                        return result;
                    View decor = activity.getWindow() != null ? activity.getWindow()
                        .getDecorView() : null;
                    if (!(decor instanceof ViewGroup))
                        return result;
                    var lp = new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MATCH_PARENT, ViewGroup.LayoutParams.MATCH_PARENT);
                    ((ViewGroup)decor).addView(customSplash, lp);
                }
                catch (Throwable t) { Logger.e(t); }
                new Handler(Looper.getMainLooper()).postDelayed(()->
                {
                    try
                    {
                        if (customSplash != null && customSplash.getParent() != null)
                        {
                            ((ViewGroup)customSplash.getParent()).removeView(customSplash);
                            customSplash = null;
                        }
                    }
                    catch (Throwable ignored) { }
                }, 2000);
            }
            customSplashShown = true;
            return result;
        });
    }

    @Override
    public void onModuleLoaded(ModuleLoadedParam param)
    {
        if (!param.getProcessName().startsWith("com.zing.zalo"))
            return;
        log(Log.INFO, MorpheConstants.getModuleName(), "Loaded");
        Logger.Init(this);
    }

    @SuppressWarnings("JavaReflectionMemberAccess")
    @Override
    public void onPackageReady(PackageReadyParam param)
    {
        if (!param.getPackageName().startsWith("com.zing.zalo"))
            return;
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.P)
            HiddenApiBypass.addHiddenApiExemptions("L");
        long startTime = System.currentTimeMillis();
        Logger.i("Loading ZaloXposed");
        ClassLoader classLoader = param.getClassLoader();
        try
        {
            ZaloXposedGlobalContext.Load(param);
            DexKitCache.Load();
        }
        catch (Exception e) { Logger.e(e); }
        try
        {
            long startInitTime = System.currentTimeMillis();
            if (bridge == null)
                bridge = DexKitBridge.create(param.getApplicationInfo().sourceDir);
            MorphePatchesDetector.Detect(classLoader);
            Utils.Init(classLoader, bridge);
            ResourceHelper.Init(bridge, classLoader);
            SettingsMenu.Init(bridge, classLoader);
            long time = System.currentTimeMillis() - startInitTime;
            if (time > 10)
                Logger.d("Initialization finished in " + time + "ms");
        }
        catch (Exception e)
        {
            Logger.e(e);
            return;
        }
        Config.Load();
        BilibiliThemeManager.Init();
        try
        {
            assetManager = AssetManager.class.getDeclaredConstructor().newInstance();
            Method addAssetPath = AssetManager.class.getMethod("addAssetPath", String.class);
            addAssetPath.invoke(assetManager, getModuleApplicationInfo().sourceDir);
            hookDisplayCustomSplash(classLoader);
            BaseJavaHook.setModule(this);
            BaseNativeHook.setModule(this);
            for (BaseHook hook : hooks)
            {
                try
                {
                    long startHookTime = System.currentTimeMillis();
                    hook.Init(bridge, param, assetManager);
                    hook.installHooks();
                    long time = System.currentTimeMillis() - startHookTime;
                    if (time > 10)
                        Logger.d(hook.getClass().getSimpleName() + " finished in " + time + "ms");
                }
                catch (Throwable t) { Logger.e(t); }
            }
        }
        catch (Exception e) { Logger.e(e); }
        try
        {
            DexKitCache.Save();
        }
        catch (Exception e) { Logger.e(e); }
        Logger.d("ZaloXposed loaded in " + (System.currentTimeMillis() - startTime) + "ms");
        new Thread(() -> installHooksWorker(param), "ZaloXposed-InstallHooksWorker").start();
        csOnPackageReady();
    }

    private void installHooksWorker(PackageReadyParam param)
    {
        long startTime = System.currentTimeMillis();
        for (BaseHook hook : hooks)
        {
            try
            {
                long startHookTime = System.currentTimeMillis();
                hook.Init(bridge, param, assetManager);
                hook.installHooksOnWorkerThread();
                long time = System.currentTimeMillis() - startHookTime;
                if (time > 10)
                    Logger.d(hook.getClass().getSimpleName() + " finished in " + time + "ms [on worker]");
            }
            catch (Throwable t) { Logger.e(t); }
        }
        Logger.d("InstallHooksOnWorkerThread finished in " + (System.currentTimeMillis() - startTime) + "ms");
        try
        {
            DexKitCache.Save();
        }
        catch (Exception e) { Logger.e(e); }
        DexKitCache.AutoSave();
        new Handler(Looper.getMainLooper()).postDelayed(()->
        {
            try
            {
                if (customSplash != null && customSplash.getParent() != null)
                {
                    ((ViewGroup)customSplash.getParent()).removeView(customSplash);
                    customSplash = null;
                }
            }
            catch (Throwable ignored) { }
        }, 300);
    }

    private static native void csOnPackageReady();
}