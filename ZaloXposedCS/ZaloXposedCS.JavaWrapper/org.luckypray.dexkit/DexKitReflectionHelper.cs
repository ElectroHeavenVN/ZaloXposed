using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;
using System;
using System.Collections.Generic;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit;

internal static unsafe class DexKitReflectionHelper
{
    public static Class LoadClass(JNIEnv* env, string descriptor, ClassLoader? classLoader)
    {
        using JniHelper helper = new JniHelper(env);
        if (IsPrimitive(descriptor, out string className, out string fieldName))
        {
            jclass boxClass = env->FindClass(className);
            jfieldID typeField = env->GetStaticFieldID(boxClass, fieldName, "Ljava/lang/Class;");
            jobject primitive = env->GetStaticObjectField(boxClass, typeField);
            return new Class(env, primitive);
        }
        if (classLoader is null)
            return Class.forName(env, DescriptorToClassName(descriptor));
        return Class.forName(env, DescriptorToClassName(descriptor), false, classLoader);
    }

    public static Method GetMethod(JNIEnv* env, string descriptor, ClassLoader? classLoader)
    {
        if (!TryParseMethod(descriptor, out string classDesc, out string name, out List<string> @params, out _))
            throw new ArgumentException("Invalid method descriptor: " + descriptor, nameof(descriptor));
        using JniHelper helper = new JniHelper(env);
        Class clazz = LoadClass(env, classDesc, classLoader);
        Method method = clazz.getDeclaredMethod(name, @params.ConvertAll(desc => LoadClass(env, desc, classLoader)).ToArray());
        method.setAccessible(true);
        return method;
    }

    public static Constructor GetConstructor(JNIEnv* env, string descriptor, ClassLoader? classLoader)
    {
        if (!TryParseMethod(descriptor, out string classDesc, out _, out List<string> @params, out _))
            throw new ArgumentException("Invalid method descriptor: " + descriptor, nameof(descriptor));
        using JniHelper helper = new JniHelper(env);
        Class clazz = LoadClass(env, classDesc, classLoader);
        Constructor ctor = clazz.getDeclaredConstructor(@params.ConvertAll(desc => LoadClass(env, desc, classLoader)).ToArray());
        ctor.setAccessible(true);
        return ctor;
    }

    public static Field GetField(JNIEnv* env, string descriptor, ClassLoader? classLoader)
    {
        int arrow = descriptor.IndexOf("->", StringComparison.Ordinal);
        if (arrow < 0)
            throw new ArgumentException("Invalid field descriptor: " + descriptor, nameof(descriptor));
        string classDesc = descriptor[..arrow];
        int colon = descriptor.IndexOf(':', arrow + 2);
        if (colon < 0)
            throw new ArgumentException("Invalid field descriptor: " + descriptor, nameof(descriptor));
        string name = descriptor[(arrow + 2)..colon];
        using JniHelper helper = new JniHelper(env);
        Class clazz = LoadClass(env, classDesc, classLoader);
        Field field = clazz.getDeclaredField(name);
        field.setAccessible(true);
        return field;
    }

    static bool IsPrimitive(string descriptor, out string className, out string fieldName)
    {
        if (descriptor.Length != 1)
        {
            className = "";
            fieldName = "";
            return false;
        }
        switch (descriptor)
        {
            case "Z":
                className = "java/lang/Boolean";
                fieldName = "TYPE";
                return true;
            case "B":
                className = "java/lang/Byte";
                fieldName = "TYPE";
                return true;
            case "C":
                className = "java/lang/Character";
                fieldName = "TYPE";
                return true;
            case "S":
                className = "java/lang/Short";
                fieldName = "TYPE";
                return true;
            case "I":
                className = "java/lang/Integer";
                fieldName = "TYPE";
                return true;
            case "J":
                className = "java/lang/Long";
                fieldName = "TYPE";
                return true;
            case "F":
                className = "java/lang/Float";
                fieldName = "TYPE";
                return true;
            case "D":
                className = "java/lang/Double";
                fieldName = "TYPE";
                return true;
            case "V":
                className = "java/lang/Void";
                fieldName = "TYPE";
                return true;
        }
        className = "";
        fieldName = "";
        return false;
    }

    static string DescriptorToClassName(string descriptor)
    {
        if (descriptor.Length >= 2 && descriptor[0] == 'L' && descriptor[^1] == ';')
            return descriptor[1..^1].Replace('/', '.');
        return descriptor.Replace('/', '.');
    }

    static bool TryParseMethod(string descriptor, out string classDesc, out string name, out List<string> @params, out bool isConstructor)
    {
        classDesc = "";
        name = "";
        @params = [];
        isConstructor = false;
        int arrow = descriptor.IndexOf("->", StringComparison.Ordinal);
        if (arrow < 0)
            return false;
        int parenOpen = descriptor.IndexOf('(', arrow + 2);
        int parenClose = descriptor.IndexOf(')', parenOpen + 1);
        if (parenOpen < 0 || parenClose < 0)
            return false;
        classDesc = descriptor[..arrow];
        name = descriptor[(arrow + 2)..parenOpen];
        isConstructor = name == "<init>";
        string paramString = descriptor[(parenOpen + 1)..parenClose];
        int i = 0;
        while (i < paramString.Length)
        {
            int start = i;
            if (paramString[i] == '[')
            {
                while (i < paramString.Length && paramString[i] == '[')
                    ++i;
            }
            if (i < paramString.Length && paramString[i] == 'L')
            {
                int semicolon = paramString.IndexOf(';', i);
                if (semicolon < 0)
                    return false;
                i = semicolon + 1;
            }
            else
                ++i;
            @params.Add(paramString[start..i]);
        }
        return true;
    }
}
