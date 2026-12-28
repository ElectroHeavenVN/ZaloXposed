using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.query.enums;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.query.matchers;

/// <summary>
/// org.luckypray.dexkit.query.matchers.FieldMatcher
/// </summary>
public class FieldMatcher
{
    readonly JsonObject data = [];

    public static FieldMatcher create() => new();
    public static FieldMatcher create(string descriptor) => new FieldMatcher().descriptor(descriptor);

    public FieldMatcher descriptor(string descriptor)
    {
        data["descriptor"] = descriptor;
        return this;
    }

    public FieldMatcher name(string name, StringMatchType matchType = StringMatchType.Equals, bool ignoreCase = false)
    {
        data["name"] = DexKitJsonHelper.StringSpec(name, matchType, ignoreCase, StringMatchType.Equals);
        return this;
    }

    public FieldMatcher modifiers(Modifier modifiers, MatchType matchType = MatchType.Contains)
    {
        data["modifiers"] = (int)modifiers;
        if (matchType != MatchType.Contains)
            data["modifiersMatchType"] = JsonSerializer.SerializeToNode(matchType, DKJsonSrcGenCtx.Default.MatchType);
        return this;
    }

    public FieldMatcher accessFlags(int flags, MatchType matchType = MatchType.Contains)
    {
        data["accessFlags"] = flags;
        if (matchType != MatchType.Contains)
            data["accessFlagsMatchType"] = JsonSerializer.SerializeToNode(matchType, DKJsonSrcGenCtx.Default.MatchType);
        return this;
    }

    public FieldMatcher declaredClass(ClassMatcher matcher)
    {
        data["declaredClass"] = matcher.BuildJson();
        return this;
    }

    public FieldMatcher declaredClass(string className, StringMatchType matchType = StringMatchType.Equals, bool ignoreCase = false)
    {
        data["declaredClass"] = DexKitJsonHelper.StringSpec(className, matchType, ignoreCase, StringMatchType.Equals);
        return this;
    }

    public FieldMatcher declaredClass(Class clazz) => declaredClass(clazz.getName());

    public FieldMatcher type(ClassMatcher matcher)
    {
        data["type"] = matcher.BuildJson();
        return this;
    }

    public FieldMatcher type(string typeName, StringMatchType matchType = StringMatchType.Equals, bool ignoreCase = false)
    {
        data["type"] = DexKitJsonHelper.StringSpec(typeName, matchType, ignoreCase, StringMatchType.Equals);
        return this;
    }

    public FieldMatcher type(Class clazz) => type(clazz.getName());

    public FieldMatcher addReadMethod(MethodMatcher matcher)
    {
        data["readMethods"] ??= new JsonArray();
        ((JsonArray)data["readMethods"]!).Add(matcher.BuildJson());
        return this;
    }

    public FieldMatcher addReadMethod(string methodDescriptor)
    {
        data["readMethods"] ??= new JsonArray();
        ((JsonArray)data["readMethods"]!).Add(JsonSerializer.SerializeToNode(methodDescriptor, DKJsonSrcGenCtx.Default.String));
        return this;
    }

    public FieldMatcher addWriteMethod(MethodMatcher matcher)
    {
        data["writeMethods"] ??= new JsonArray();
        ((JsonArray)data["writeMethods"]!).Add(matcher.BuildJson());
        return this;
    }

    public FieldMatcher addWriteMethod(string methodDescriptor)
    {
        data["writeMethods"] ??= new JsonArray();
        ((JsonArray)data["writeMethods"]!).Add(JsonSerializer.SerializeToNode(methodDescriptor, DKJsonSrcGenCtx.Default.String));
        return this;
    }

    public FieldMatcher addAllOf(FieldMatcher matcher)
    {
        data["allOf"] ??= new JsonArray();
        ((JsonArray)data["allOf"]!).Add(matcher.BuildJson());
        return this;
    }

    public FieldMatcher addAnyOf(FieldMatcher matcher)
    {
        data["anyOf"] ??= new JsonArray();
        ((JsonArray)data["anyOf"]!).Add(matcher.BuildJson());
        return this;
    }

    public FieldMatcher addNoneOf(FieldMatcher matcher)
    {
        data["noneOf"] ??= new JsonArray();
        ((JsonArray)data["noneOf"]!).Add(matcher.BuildJson());
        return this;
    }

    public FieldMatcher not(FieldMatcher matcher) => addNoneOf(matcher);

    internal JsonNode BuildJson() => data;
}
