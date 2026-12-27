using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EHVN.ZaloXposedCS.SourceGenerators;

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
internal partial class SrcGenCtx : JsonSerializerContext
{
    static SrcGenCtx()
    {
        Default = new SrcGenCtx(CreateJsonSerializerOptions(Default));
    }

    static JsonSerializerOptions CreateJsonSerializerOptions(SrcGenCtx defaultContext)
    {
        var options = new JsonSerializerOptions(defaultContext.GeneratedSerializerOptions!)
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PreferredObjectCreationHandling = JsonObjectCreationHandling.Populate,
            WriteIndented = false,
            //RespectNullableAnnotations = true,
        };
        return options;
    }
}
