package io.github.electroheavenvn.zaloxposed.biribiri;

import android.text.TextUtils;

import io.github.electroheavenvn.zaloxposed.utilities.Config;

public final class BilibiliTheme
{
    private BilibiliTheme() { }

    public static void Init()
    {
        SetSelectedTheme(Config.getSelectedBilibiliThemeID());
        if (!TextUtils.isEmpty(Config.getSelectedBilibiliThemeID()))
            Config.setEnableBackground(false);
    }

    public static native boolean IsBilibiliThemeEnabled();
    public static native void SetSelectedTheme(String id);
    public static native void DisableCustomTheme();
    public static native String[] GetThemeIDs();
    public static native String GetThemeNameByID(String id);
    public static native String GetID();
    public static native String GetName();
    public static native String GetMessagesTabIcon();
    public static native String GetMessagesSelectedTabIcon();
    public static native String GetContactsTabIcon();
    public static native String GetContactsSelectedTabIcon();
    public static native String GetNewsfeedTabIcon();
    public static native String GetNewsfeedSelectedTabIcon();
    public static native String GetDiscoveryTabIcon();
    public static native String GetDiscoverySelectedTabIcon();
    public static native String GetMeTabIcon();
    public static native String GetMeSelectedTabIcon();
    public static native String GetOthersTabIcon();
    public static native String GetOthersSelectedTabIcon();
    public static native String GetTopRowBg();
    public static native String GetTopRowTabBg();
    public static native String GetBottomRowBg();
    public static native String GetMyHeaderBg();
    public static native int GetTopRowForegroundColor();
    public static native int GetBottomRowForegroundColor();
    public static native int GetMyHeaderForegroundColor();
    public static native int GetSelectedTabBackgroundColor();
    public static native String GetBottomTabIconResName(int index, int state);
}