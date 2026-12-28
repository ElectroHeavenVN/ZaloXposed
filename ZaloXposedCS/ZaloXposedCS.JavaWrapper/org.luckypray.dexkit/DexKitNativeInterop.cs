using System;
using System.Runtime.InteropServices;
using System.Text.Json.Nodes;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit;

/// <summary>
/// P/Invoke bindings to the native DexKit C ABI in libZaloXposedNative.so.
/// </summary>
internal static partial class DexKitNativeInterop
{
    const string LIB = "libZaloXposedNative.so";

    [LibraryImport(LIB, EntryPoint = "zx_dexkit_bridge_create", StringMarshalling = StringMarshalling.Utf8)]
    internal static partial nint BridgeCreate(string apkPath, int unzipThreadNum);

    [LibraryImport(LIB, EntryPoint = "zx_dexkit_bridge_destroy")]
    internal static partial void BridgeDestroy(nint bridge);

    [LibraryImport(LIB, EntryPoint = "zx_dexkit_bridge_get_dex_num")]
    internal static partial int BridgeGetDexNum(nint bridge);

    [LibraryImport(LIB, EntryPoint = "zx_dexkit_bridge_set_thread_num")]
    internal static partial void BridgeSetThreadNum(nint bridge, int num);

    [LibraryImport(LIB, EntryPoint = "zx_dexkit_bridge_init_full_cache")]
    internal static partial void BridgeInitFullCache(nint bridge);

    [LibraryImport(LIB, EntryPoint = "zx_dexkit_query", StringMarshalling = StringMarshalling.Utf8)]
    internal static partial nint QueryRaw(nint bridge, string queryJson);

    [LibraryImport(LIB, EntryPoint = "zx_dexkit_get_data", StringMarshalling = StringMarshalling.Utf8)]
    internal static partial nint GetDataRaw(nint bridge, string kind, string descriptor);

    [LibraryImport(LIB, EntryPoint = "zx_dexkit_free")]
    internal static partial void Free(nint ptr);

    internal static JsonArray Query(nint bridge, JsonObject query)
    {
        if (bridge == 0)
            throw new InvalidOperationException("DexKit native bridge is not initialized");
        return ParseArray(CallNative(() => QueryRaw(bridge, query.ToJsonString())));
    }

    internal static JsonObject? GetData(nint bridge, string kind, string descriptor)
    {
        if (bridge == 0)
            throw new InvalidOperationException("DexKit native bridge is not initialized");
        return ParseObject(CallNative(() => GetDataRaw(bridge, kind, descriptor)));
    }

    static string CallNative(Func<nint> invoke)
    {
        nint ptr = invoke();
        if (ptr == 0)
            throw new InvalidOperationException("DexKit native call returned null");
        try
        {
            return Marshal.PtrToStringUTF8(ptr) ?? "";
        }
        finally
        {
            Free(ptr);
        }
    }

    static JsonNode? Parse(string json)
    {
        JsonNode? node = JsonNode.Parse(json);
        if (node is JsonObject obj && obj["error"] is JsonNode error)
            throw new Exception("DexKit native call failed: " + error.GetValue<string>());
        return node;
    }

    static JsonArray ParseArray(string json) => Parse(json) as JsonArray ?? [];

    static JsonObject? ParseObject(string json) => Parse(json) as JsonObject;
}
