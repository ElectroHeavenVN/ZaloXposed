using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.query.enums;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit;

[JsonSerializable(typeof(bool))]
[JsonSerializable(typeof(int))]
[JsonSerializable(typeof(int[]))]
[JsonSerializable(typeof(IEnumerable<int>))]
[JsonSerializable(typeof(List<int>))]
[JsonSerializable(typeof(long))]
[JsonSerializable(typeof(long[]))]
[JsonSerializable(typeof(IEnumerable<long>))]
[JsonSerializable(typeof(List<long>))]
[JsonSerializable(typeof(string))]
[JsonSerializable(typeof(string[]))]
[JsonSerializable(typeof(IEnumerable<string>))]
[JsonSerializable(typeof(List<string>))]
[JsonSerializable(typeof(Dictionary<string, object>))]
[JsonSerializable(typeof(List<Dictionary<string, object>>))]
[JsonSerializable(typeof(Dictionary<string, object>[]))]
[JsonSerializable(typeof(Dictionary<string, string>))]

[JsonSourceGenerationOptions(UseStringEnumConverter = true)]
[JsonSerializable(typeof(StringMatchType))]
[JsonSerializable(typeof(MatchType))]
[JsonSerializable(typeof(UsingType))]
internal partial class DKJsonSrcGenCtx : JsonSerializerContext
{
    static DKJsonSrcGenCtx()
    {
        Default = new DKJsonSrcGenCtx(CreateJsonSerializerOptions(Default));
    }

    static JsonSerializerOptions CreateJsonSerializerOptions(DKJsonSrcGenCtx defaultContext)
    {
        var options = new JsonSerializerOptions(defaultContext.GeneratedSerializerOptions!)
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PreferredObjectCreationHandling = JsonObjectCreationHandling.Populate,
            WriteIndented = false,
            //RespectNullableAnnotations = true,
        };
        return options;
    }
}
