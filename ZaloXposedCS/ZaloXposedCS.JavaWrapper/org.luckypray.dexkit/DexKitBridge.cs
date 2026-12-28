using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.query;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.result;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit;

/// <summary>
/// org.luckypray.dexkit.DexKitBridge
/// </summary>
public unsafe class DexKitBridge(JNIEnv* env, nint nativeHandle) : IDisposable
{
    public static DexKitBridge create(JNIEnv* env, string apkPath) => new(env, DexKitNativeInterop.BridgeCreate(apkPath, 0));

    public static DexKitBridge create(string apkPath) => create(null, apkPath);

    public bool isValid() => nativeHandle != 0;

    public void close()
    {
        if (nativeHandle == 0)
            return;
        DexKitNativeInterop.BridgeDestroy(nativeHandle);
        nativeHandle = 0;
    }

    public void Dispose() => close();

    public int getDexNum() => nativeHandle == 0 ? 0 : DexKitNativeInterop.BridgeGetDexNum(nativeHandle);

    public void setThreadNum(int num)
    {
        if (nativeHandle != 0)
            DexKitNativeInterop.BridgeSetThreadNum(nativeHandle, num);
    }

    public void initFullCache()
    {
        if (nativeHandle != 0)
            DexKitNativeInterop.BridgeInitFullCache(nativeHandle);
    }

    public List<ClassData> findClass(FindClass findClass)
    {
        List<ClassData> result = [];
        JsonArray rows = DexKitNativeInterop.Query(nativeHandle, findClass.BuildQuery());
        foreach (JsonNode? row in rows)
        {
            if (row is not JsonObject obj)
                continue;
            ClassData data = new(env, obj);
            if (findClass.InClasses.Count > 0 && !findClass.InClasses.Contains(data.EncodeId))
                continue;
            result.Add(data);
        }
        return result;
    }

    public List<MethodData> findMethod(FindMethod findMethod)
    {
        List<MethodData> result = [];
        JsonArray rows = DexKitNativeInterop.Query(nativeHandle, findMethod.BuildQuery());
        foreach (JsonNode? row in rows)
        {
            if (row is not JsonObject obj)
                continue;
            MethodData data = new(env, obj);
            if (findMethod.InClasses.Count > 0 && !findMethod.InClasses.Contains(data.DeclaredClassEncodeId))
                continue;
            if (findMethod.InMethods.Count > 0 && !findMethod.InMethods.Contains(data.EncodeId))
                continue;
            result.Add(data);
        }
        return result;
    }

    public List<FieldData> findField(FindField findField)
    {
        List<FieldData> result = [];
        JsonArray rows = DexKitNativeInterop.Query(nativeHandle, findField.BuildQuery());
        foreach (JsonNode? row in rows)
        {
            if (row is not JsonObject obj)
                continue;
            FieldData data = new(env, obj);
            if (findField.InClasses.Count > 0 && !findField.InClasses.Contains(data.DeclaredClassEncodeId))
                continue;
            if (findField.InFields.Count > 0 && !findField.InFields.Contains(data.EncodeId))
                continue;
            result.Add(data);
        }
        return result;
    }

    public ClassData? getClassData(string identifier)
    {
        JsonObject? obj = DexKitNativeInterop.GetData(nativeHandle, "class", identifier);
        return obj is null ? null : new ClassData(env, obj);
    }

    public ClassData? getClassData(Class clazz) => getClassData(clazz.getName());

    public MethodData? getMethodData(string descriptor)
    {
        JsonObject? obj = DexKitNativeInterop.GetData(nativeHandle, "method", descriptor);
        return obj is null ? null : new MethodData(env, obj);
    }

    public FieldData? getFieldData(string descriptor)
    {
        JsonObject? obj = DexKitNativeInterop.GetData(nativeHandle, "field", descriptor);
        return obj is null ? null : new FieldData(env, obj);
    }
}
