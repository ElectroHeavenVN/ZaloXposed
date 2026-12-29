using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaWrapper;
using EHVN.ZaloXposedCS.JavaWrapper.android.content;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.query;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.query.enums;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.query.matchers;
using EHVN.ZaloXposedCS.Logger;
using System;
using System.Collections.Generic;

namespace EHVN.ZaloXposedCS.Utilities;

internal static class Utils
{
    static Class? cfgClass;
    static Method? getCurrentUserInfoMethod;
    static Method? getIsVietnameseMethod;
    static Method? getCurrentThemeMethod;

    internal static unsafe void Init(JNIEnv* env)
    {
        DexKitBridge bridge = ZaloXposedGlobalContext.GetBridge();
        getIsVietnameseMethod = DexKitCache.GetMethod(env, "Utils_Config_GetIsVietnamese", () => bridge.findMethod(FindMethod.create()
           .matcher(MethodMatcher.create()
               .modifiers(Modifier.PUBLIC | Modifier.STATIC)
               .paramCount(0)
               .returnType("boolean")
               .addUsingString("vi", StringMatchType.Equals)
               .declaredClass(ClassMatcher.create()
                   .modifiers(Modifier.PUBLIC | Modifier.ABSTRACT)
                   .usingEqStrings("com.zing.zalo.ACTION_EXIT", "vi", "@vi", "en", "@en")
               )
           )));
        getCurrentThemeMethod = DexKitCache.GetMethod(env, "Utils_Theme_GetCurrentTheme", () => bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .declaredClass(ClassMatcher.create()
                    .modifiers(Modifier.PUBLIC | Modifier.ABSTRACT)
                    .addUsingString("SAVE_SETTING_THEME_SELECTED_POSITION", StringMatchType.Equals)
                    .addMethod(MethodMatcher.create()
                        .modifiers(Modifier.PUBLIC | Modifier.STATIC | Modifier.FINAL)
                        .returnType("void")
                        .paramCount(4)
                        .paramTypes("int", "int", "java.util.ArrayList", "boolean")
                        .addUsingField("Landroid/os/Build$VERSION;->SDK_INT:I")
                        .addUsingField("Landroid/content/res/Configuration;->uiMode:I")
                        .addInvoke("Lcom/zing/zalocore/CoreUtility;->getAppContext()Landroid/content/Context;")
                        .addInvoke("Landroid/content/Context;->getResources()Landroid/content/res/Resources;")
                    ))
                .modifiers(Modifier.PUBLIC | Modifier.STATIC | Modifier.FINAL)
                .returnType("int")
                .paramCount(0)
            )));
        cfgClass = DexKitCache.GetClass(env, "Utils_Config", () => bridge.findClass(FindClass.create()
            .matcher(ClassMatcher.create()
                .addUsingString("VERIFY_ACCOUNT_WITH_IDENTIFY_CARD_%s", StringMatchType.Equals)
                .addUsingString("HUAWEI_TOKEN_%s", StringMatchType.Equals)
                .addMethod(MethodMatcher.create()
                    .paramCount(0)
                    .returnType("int")
                    .addUsingString("PRIVACY_SETTINGS_SETTING_VIEW_DOB_%s", StringMatchType.Equals)
                    .addUsingString("%s", StringMatchType.Equals))
            )));
        if (cfgClass == null)
            return;
        getCurrentUserInfoMethod = DexKitCache.GetMethod(env, "Utils_Config_GetCurrentUserInfo", () => bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .declaredClass(cfgClass)
                .paramCount(0)
                .returnType("java.lang.String")
                .addUsingString("UserInfo", StringMatchType.Equals)
            )));
    }


    internal static string GetCurrentUserInfo()
    {
        if (getCurrentUserInfoMethod == null)
            return "";
        try
        {
            JavaObject? userInfo = getCurrentUserInfoMethod.invoke(null);
            if (userInfo != null)
                return userInfo.ToString();
        }
        catch (Exception e) { Log.E(e); }
        return "";
    }

    internal static List<Field> GetAllFields(Class clazz)
    {
        List<Field> fields = [];
        Class c = clazz;
        while (c != null && c.getName() != "java.lang.Object")
        {
            fields.AddRange(c.getDeclaredFields());
            c = c.getSuperclass();
        }
        return fields;
    }

    internal static bool IsEnglish()
    {
        if (getIsVietnameseMethod == null)
            return true;
        try
        {
            JavaObject? result = getIsVietnameseMethod.invoke(null);
            if (result == null)
                return false;
            return !result.Unbox().z;
        }
        catch (Exception e) { Log.E(e); }
        return true;
    }

    internal static int GetCurrentTheme()
    {
        if (getCurrentThemeMethod == null)
            return -1;
        try
        {
            JavaObject? value = getCurrentThemeMethod.invoke(null);
            if (value != null)
                return value.Unbox().i;
        }
        catch (Exception e) { Log.E(e); }
        return -1;
    }

    internal static void RestartApp(Context context) => JavaBridge.RestartApp(context);
}