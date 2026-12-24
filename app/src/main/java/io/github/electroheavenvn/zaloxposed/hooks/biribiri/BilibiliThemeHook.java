package io.github.electroheavenvn.zaloxposed.hooks.biribiri;

import android.annotation.SuppressLint;
import android.app.Activity;
import android.content.Intent;
import android.graphics.Insets;
import android.graphics.Rect;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.view.Gravity;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewTreeObserver;
import android.view.Window;
import android.view.WindowInsets;
import android.view.WindowManager;
import android.widget.FrameLayout;

import org.luckypray.dexkit.query.FindMethod;
import org.luckypray.dexkit.query.enums.StringMatchType;
import org.luckypray.dexkit.query.matchers.MethodMatcher;

import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.util.List;

import io.github.electroheavenvn.zaloxposed.MorpheConstants;
import io.github.electroheavenvn.zaloxposed.hooks.BaseJavaHook;
import io.github.electroheavenvn.zaloxposed.misaka.mikoto.BilibiliThemeManager;
import io.github.electroheavenvn.zaloxposed.misaka.mikoto.BilibiliThemeUtils;
import io.github.electroheavenvn.zaloxposed.utilities.DexKitCache;
import io.github.electroheavenvn.zaloxposed.utilities.Logger;
import io.github.electroheavenvn.zaloxposed.utilities.S;
import io.github.electroheavenvn.zaloxposed.utilities.Utils;

public final class BilibiliThemeHook extends BaseJavaHook
{
    private static final String NAV_BACKDROP_TAG = "zaloxposed_nav_bar_backdrop";

    private static List<String> ALLOWED_PACKAGE_NAMES = List.of(
        "com.discord",
        "dev.mantikafasi.manticord",  // MicroCord
        "dev.vendicated.vencord",   // Vendroid
        "com.nin0dev.vendroid",   // VendroidEnhanced
        "cocobo1.pupu.app",  // Kettu
        "io.apexteam.vencore",   // Voxi
        "app.revenge",
        "app.valenced",
        "dev.shiggy.cord",  // ShiggyCord
        "com.aliucord",
        "com.discord.reseam",
        "com.discord.morphe",
        "me.lampu.lampcord",
        "dev.raincord",
        "io.github.pyoncord.app",   // Bunny
        "dev.beefers.vendetta"
    );

    @Override
    public void installHooks() throws Throwable
    {
        doHook(Activity.class.getDeclaredMethod("onPostCreate", Bundle.class), chain ->
        {
            Object result = chain.proceed();
            try
            {
                syncNavBarBackdrop((Activity)chain.getThisObject());
            }
            catch (Throwable t) { Logger.e(t); }
            return result;
        });
        Method method = DexKitCache.GetMethod("IntentHandlerActivity", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .declaredClass("com.zing.zalo.ui.IntentHandlerActivity")
                .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                .returnType("void")
                .paramCount(1)
                .paramTypes(Intent.class)
                .addUsingString("android.intent.action.VIEW", StringMatchType.Equals)
                .addUsingString("ZALO_INTENT_SOURCE", StringMatchType.Equals)
                .addUsingString("zalo://", StringMatchType.Equals)
                .addUsingString("http://", StringMatchType.Equals)
                .addUsingString("tel:", StringMatchType.Equals)
            )), classLoader);
        doHook(method, chain ->
        {
            Intent intent = (Intent)chain.getArg(0);
            if (intent == null || !"android.intent.action.VIEW".equals(intent.getAction()))
            {
                Logger.i("Invalid 1");
                return chain.proceed();
            }
            Uri data = intent.getData();
            if (data == null || !data.toString().startsWith("https://zalo.me/ElectroHeavenVN/ZaloXposed/install-theme?id="))
            {
                Logger.i("Invalid 2");
                return chain.proceed();
            }
            Activity activity = ((Activity)chain.getThisObject());
            if (MorpheConstants.isPatchedByMorphe())
            {
                Uri referer = activity.getReferrer();
                if (referer == null || !"android-app".equals(referer.getScheme()) || referer.getHost() == null || !ALLOWED_PACKAGE_NAMES.contains(referer.getHost()))
                {
                    Logger.i("Invalid 3");
                    return chain.proceed();
                }
            }
            String themeId = data.getQueryParameter("id");
            if (BilibiliThemeUtils.IsValidThemeId(themeId))
            {
                //TODO: change to our hosted site
                String themeUrl = "https://electroheavenvn.github.io/api/Zalo/ZaloXposed/BilibiliThemes/" + themeId + ".zip";
                BilibiliThemeManager.DownloadThemeFromUrl(activity.getApplicationContext(), themeUrl);
            }
            else
            {
                Logger.e("Invalid theme id in deep link: " + data);
                BilibiliThemeUtils.ShowToast(activity.getApplicationContext(), S.tr("downloadThemeFailed", 1));
            }
            try
            {
                Intent launcherIntent = new Intent().setClassName(activity, "com.zing.zalo.ui.ZaloLauncherActivity");
                activity.startActivity(launcherIntent);
            }
            catch (Throwable t) { Logger.e(t); }
            activity.setResult(1);
            activity.finish();
            return null;
        });
    }

    @Override
    public void installHooksOnWorkerThread() throws Throwable
    {
        doHook(Activity.class.getDeclaredMethod("onActivityResult", int.class, int.class, Intent.class), 10, chain ->
        {
            int requestCode = (int)chain.getArg(0);
            if (requestCode != BilibiliThemeManager.REQUEST_CODE_PICK_THEME_ZIPS)
                return chain.proceed();
            int resultCode = (int)chain.getArg(1);
            Intent data = (Intent)chain.getArg(2);
            Activity activity = (Activity)chain.getThisObject();
            if (resultCode == Activity.RESULT_OK && data != null)
                BilibiliThemeManager.HandlePickedThemeFiles(activity, data);
            return null;
        });
        if (Build.VERSION.SDK_INT >= 35)
        {
            doHook(Activity.class.getDeclaredMethod("onConfigurationChanged", Class.forName("android.content.res.Configuration")), chain ->
            {
                Object result = chain.proceed();
                try
                {
                    syncNavBarBackdrop((Activity)chain.getThisObject());
                }
                catch (Throwable t) { Logger.e(t); }
                return result;
            });
        }
    }

    private static void syncNavBarBackdrop(Activity activity)
    {
        if (Build.VERSION.SDK_INT < 35)
        {
            forceOpaqueNavBar(activity.getWindow());
            return;
        }
        if (isLimitedWindow(activity) || activity.isInPictureInPictureMode())
            removeNavBarBackdrop(activity);
        else
            addNavBarBackdrop(activity);
    }

    private static boolean isLimitedWindow(Activity activity)
    {
        try
        {
            WindowManager wm = activity.getWindowManager();
            Object current = wm.getClass().getMethod("getCurrentWindowMetrics").invoke(wm);
            Object maximum = wm.getClass().getMethod("getMaximumWindowMetrics").invoke(wm);
            if (current == null || maximum == null)
                return activity.isInMultiWindowMode();
            Rect cur = (Rect)current.getClass().getMethod("getBounds").invoke(current);
            Rect max = (Rect)maximum.getClass().getMethod("getBounds").invoke(maximum);
            try
            {
                Object wc = current.getClass().getMethod("getWindowConfiguration").invoke(current);
                if (wc != null)
                {
                    Integer mode = (Integer)wc.getClass().getMethod("getWindowingMode").invoke(wc);
                    if (mode != null && mode == 5) // WINDOWING_MODE_FREEFORM
                        return true;
                }
            }
            catch (Throwable ignored) { }
            if (cur == null || max == null)
                return activity.isInMultiWindowMode();
            int tolerance = (int)(16 * activity.getResources().getDisplayMetrics().density + 0.5f);
            boolean fullWidth = cur.width() * 20 >= max.width() * 19;
            boolean shorter = cur.height() * 20 < max.height() * 19;
            boolean touchesBottom = Math.abs(cur.bottom - max.bottom) <= tolerance;
            if (fullWidth && shorter && touchesBottom)
                return false;
            if (!fullWidth || shorter || Math.abs(cur.top - max.top) > tolerance)
                return true;
        }
        catch (Throwable ignored) { }
        return activity.isInMultiWindowMode();
    }

    private static void removeNavBarBackdrop(Activity activity)
    {
        View decor = activity.getWindow().getDecorView();
        if (!(decor instanceof ViewGroup group))
            return;
        View old = group.findViewWithTag(NAV_BACKDROP_TAG);
        if (old != null)
            group.removeView(old);
    }

    @SuppressLint("InternalInsetResource")
    private static void addNavBarBackdrop(Activity activity)
    {
        if (Build.VERSION.SDK_INT < Build.VERSION_CODES.R)
            return;
        View decor = activity.getWindow().getDecorView();
        if (!(decor instanceof ViewGroup group))
            return;
        if (group.findViewWithTag(NAV_BACKDROP_TAG) != null)
            return;
        View backdrop = new View(activity);
        backdrop.setTag(NAV_BACKDROP_TAG);
        backdrop.setBackgroundColor(Utils.GetCurrentTheme() != 0 ? 0xFF000000 : 0xFFFFFFFF);
        group.addView(backdrop, new FrameLayout.LayoutParams(FrameLayout.LayoutParams.MATCH_PARENT, 1, Gravity.BOTTOM));
        backdrop.setOnApplyWindowInsetsListener((v, insets) ->
        {
            int bottom = 0;
            try
            {
                Insets nav = insets.getInsets(WindowInsets.Type.navigationBars());
                bottom = nav.bottom;
            }
            catch (Throwable ignored) { }
            int resId = activity.getResources().getIdentifier("navigation_bar_height", "dimen", "android");
            int navHeight = resId > 0 ? activity.getResources().getDimensionPixelSize(resId) : 0;
            int minHeight = (int)(32 * activity.getResources().getDisplayMetrics().density + 0.5f);
            boolean threeButton = bottom >= minHeight && navHeight > 0 && bottom >= (navHeight * 3) / 4;
            int wanted = threeButton ? View.VISIBLE : View.GONE;
            if (v.getVisibility() != wanted)
                v.setVisibility(wanted);
            FrameLayout.LayoutParams lp = (FrameLayout.LayoutParams)v.getLayoutParams();
            int height = threeButton ? Math.max(1, bottom) : 1;
            if (lp.height != height)
            {
                lp.height = height;
                v.setLayoutParams(lp);
            }
            return insets;
        });
    }

    @SuppressWarnings("deprecation")
    private static void forceOpaqueNavBar(Window window)
    {
        window.clearFlags(WindowManager.LayoutParams.FLAG_TRANSLUCENT_NAVIGATION);
        window.setNavigationBarColor(0xFF000000);
        View decor = window.getDecorView();
        decor.setSystemUiVisibility(decor.getSystemUiVisibility() & ~0x100);
        try
        {
            if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.R)
                window.setDecorFitsSystemWindows(true);
        }
        catch (Throwable ignored) { }
    }

    public static final class HeaderViewOnPreDraw implements ViewTreeObserver.OnPreDrawListener
    {
        final View root;
        final int[] tries = new int[1];

        public HeaderViewOnPreDraw(View root) { this.root = root; }

        @Override
        public boolean onPreDraw()
        {
            try
            {
                return nativeOnPreDraw(this);
            }
            catch (Throwable t) { Logger.e(t); }
            return true;
        }

        private static native boolean nativeOnPreDraw(Object thisObj);
    }

    public static final class HeaderClickListeners
    {
        private HeaderClickListeners() { }

        public static final class Profile implements View.OnClickListener
        {
            @Override
            public void onClick(View v)
            {
                try
                {
                    nativeOnClick();
                }
                catch (Throwable t) { Logger.e(t); }
            }

            private static native void nativeOnClick();
        }

        public static final class Avatar implements View.OnClickListener
        {
            @Override
            public void onClick(View v)
            {
                try
                {
                    nativeOnClick();
                }
                catch (Throwable t) { Logger.e(t); }
            }

            private static native void nativeOnClick();
        }
    }
}