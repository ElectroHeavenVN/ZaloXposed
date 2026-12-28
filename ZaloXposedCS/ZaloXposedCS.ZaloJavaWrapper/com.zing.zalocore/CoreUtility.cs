using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaWrapper.android.content;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;
using EHVN.ZaloXposedCS.Logger;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace EHVN.ZaloXposedCS.ZaloJavaWrapper.com.zing.zalocore;

public partial class CoreUtility
{
    static Class? coreUtility = null;
    static Field? myUserIDField = null;
    static Field? myUserTokenField = null;

    [GeneratedRegex("[\\w\\-_]\\.\\d{9}\\.a[0-1]\\.[\\w\\-_]*")]
    private static partial Regex MyUserTokenRegex();

    public static string GetCurrentUserID()
    {
        try
        {
            string? uid = myUserIDField?.get(default)?.ToString();
            if (string.IsNullOrEmpty(uid))
                return "0";
            return uid;
        }
        catch (Exception e) { Log.E(e); }
        return "0";
    }

    public static string GetCurrentUserToken()
    {
        try
        {
            string? str = myUserTokenField?.get(default)?.ToString();
            return str ?? "";
        }
        catch (Exception e) { Log.E(e); }
        return "";
    }

    public static Context? GetAppContext()
    {
        try
        {
            return coreUtility?.getDeclaredMethod("getAppContext").invoke(default).ConvertTo<Context>();
        }
        catch (Exception e) { Log.E(e); }
        return null;
    }

    internal unsafe static void Load(JNIEnv* env, ClassLoader classLoader)
    {
        if (coreUtility != null && myUserIDField != null && myUserTokenField == null)
            return;
        coreUtility = Class.forName(env, "com.zing.zalocore.CoreUtility", true, classLoader);
        foreach (Field field in coreUtility.getDeclaredFields())
        {
            field.setAccessible(true);
            if (!field.getModifiers().HasFlag(Modifier.STATIC))
                continue;
            if (field.getType().getName() == "java.lang.String")
            {
                string? value = field.get(default)?.ToString();
                if (value == null)
                    continue;
                if (myUserIDField == null && value.All(char.IsDigit))
                    myUserIDField = field;
                // token may not contain dashes, include it anyway
                else if (myUserTokenField == null && MyUserTokenRegex().IsMatch(value))
                    myUserTokenField = field;
            }
        }
    }
}
