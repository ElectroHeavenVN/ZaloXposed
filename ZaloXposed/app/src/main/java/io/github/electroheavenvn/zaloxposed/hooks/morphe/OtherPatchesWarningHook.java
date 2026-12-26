package io.github.electroheavenvn.zaloxposed.hooks.morphe;

import android.app.Activity;
import android.app.ActivityManager;
import android.content.Context;
import android.content.SharedPreferences;
import android.os.PowerManager;
import android.widget.Toast;

import java.util.concurrent.TimeUnit;

import io.github.electroheavenvn.zaloxposed.hooks.BaseJavaHook;
import io.github.electroheavenvn.zaloxposed.utilities.Logger;
import io.github.electroheavenvn.zaloxposed.utilities.MorphePatchesDetector;
import io.github.electroheavenvn.zaloxposed.utilities.S;

public class OtherPatchesWarningHook extends BaseJavaHook
{
    private static volatile boolean toastShown = false;

    @Override
    public void installHooks() throws Throwable
    {
        if (!MorphePatchesDetector.GetDetectionResult())
            return;
        doHook(Activity.class.getDeclaredMethod("onResume"), 5, chain ->
        {
            Object result = chain.proceed();
            if (toastShown || !MorphePatchesDetector.GetDetectionResult())
                return result;
            if (!(chain.getThisObject() instanceof Activity activity))
                return result;
            if (activity.isFinishing() || activity.isDestroyed())
                return result;
            if (!isInForeground(activity))
                return result;
            try
            {
                Context appContext = activity.getApplicationContext();
                Context toastContext = appContext != null ? appContext : activity;
                SharedPreferences prefs = toastContext.getSharedPreferences("zaloxposed_other_patches_warning", Context.MODE_PRIVATE);
                long lastShown = prefs.getLong("last_shown_time", 0L);
                long now = System.currentTimeMillis();
                if (lastShown > 0L && now >= lastShown && now - lastShown < TimeUnit.DAYS.toMillis(1))
                {
                    toastShown = true;
                    return result;
                }
                Toast.makeText(toastContext, S.tr("otherPatchesDetected"), Toast.LENGTH_LONG).show();
                prefs.edit().putLong("last_shown_time", now).apply();
                toastShown = true;
            }
            catch (Throwable t) { Logger.e(t); }
            return result;
        });
    }

    @Override
    public void installHooksOnWorkerThread() throws Throwable { }

    private static boolean isInForeground(Context context)
    {
        try
        {
            PowerManager pm = (PowerManager)context.getSystemService(Context.POWER_SERVICE);
            if (pm != null && !pm.isInteractive())
                return false;
            ActivityManager.RunningAppProcessInfo appProcessInfo = new ActivityManager.RunningAppProcessInfo();
            ActivityManager.getMyMemoryState(appProcessInfo);
            return appProcessInfo.importance == ActivityManager.RunningAppProcessInfo.IMPORTANCE_FOREGROUND
                || appProcessInfo.importance == ActivityManager.RunningAppProcessInfo.IMPORTANCE_VISIBLE;
        }
        catch (Throwable t) { Logger.e(t); }
        return false;
    }
}