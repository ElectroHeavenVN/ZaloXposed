using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.query.enums;
using System;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit;

internal static class DexKitJsonHelper
{
    public static JsonNode StringSpec(string value, StringMatchType matchType, bool ignoreCase, StringMatchType defaultType)
    {
        if (matchType == defaultType && !ignoreCase)
            return value;
        JsonObject obj = [];
        obj["value"] = value;
        obj["matchType"] = JsonSerializer.Serialize(matchType, DKJsonSrcGenCtx.Default.StringMatchType);
        obj["ignoreCase"] = ignoreCase;
        return obj;
    }

    public static JsonNode FieldSpec(JsonNode fieldNode, UsingType usingType)
    {
        JsonObject obj = [];
        obj["field"] = fieldNode;
        obj["usingType"] = JsonSerializer.Serialize(usingType, DKJsonSrcGenCtx.Default.UsingType);
        return obj;
    }

    public static JsonArray IntPair(int min, int max)
    {
        return JsonSerializer.SerializeToNode([min, max], DKJsonSrcGenCtx.Default.Int32Array) as JsonArray ?? throw new InvalidOperationException("Failed to serialize IntPair");
    }
}
