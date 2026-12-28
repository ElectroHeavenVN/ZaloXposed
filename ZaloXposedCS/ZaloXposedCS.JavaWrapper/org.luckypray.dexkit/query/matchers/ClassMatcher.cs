using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.query.enums;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.query.matchers;

/// <summary>
/// org.luckypray.dexkit.query.matchers.ClassMatcher
/// </summary>
public class ClassMatcher
{
    readonly JsonObject data = [];

    public static ClassMatcher create() => new();
    public static ClassMatcher create(string descriptor) => new ClassMatcher().descriptor(descriptor);

    public ClassMatcher descriptor(string descriptor)
    {
        data["descriptor"] = descriptor;
        return this;
    }

    public ClassMatcher source(string source, StringMatchType matchType = StringMatchType.Equals, bool ignoreCase = false)
    {
        data["source"] = DexKitJsonHelper.StringSpec(source, matchType, ignoreCase, StringMatchType.Equals);
        return this;
    }

    public ClassMatcher className(string name, StringMatchType matchType = StringMatchType.Equals, bool ignoreCase = false)
    {
        data["className"] = DexKitJsonHelper.StringSpec(name, matchType, ignoreCase, StringMatchType.Equals);
        return this;
    }

    public ClassMatcher modifiers(Modifier modifiers, MatchType matchType = MatchType.Contains)
    {
        data["modifiers"] = (int)modifiers;
        if (matchType != MatchType.Contains)
            data["modifiersMatchType"] = JsonSerializer.SerializeToNode(matchType, DKJsonSrcGenCtx.Default.MatchType);
        return this;
    }

    public ClassMatcher accessFlags(int flags, MatchType matchType = MatchType.Contains)
    {
        data["accessFlags"] = flags;
        if (matchType != MatchType.Contains)
            data["accessFlagsMatchType"] = JsonSerializer.SerializeToNode(matchType, DKJsonSrcGenCtx.Default.MatchType);
        return this;
    }

    public ClassMatcher superClass(ClassMatcher matcher)
    {
        data["superClass"] = matcher.BuildJson();
        return this;
    }

    public ClassMatcher superClass(string className, StringMatchType matchType = StringMatchType.Equals, bool ignoreCase = false)
    {
        data["superClass"] = DexKitJsonHelper.StringSpec(className, matchType, ignoreCase, StringMatchType.Equals);
        return this;
    }

    public ClassMatcher addInterface(ClassMatcher matcher)
    {
        data["interfaces"] ??= new JsonArray();
        ((JsonArray)data["interfaces"]!).Add(matcher.BuildJson());
        return this;
    }

    public ClassMatcher addInterface(string className, StringMatchType matchType = StringMatchType.Equals, bool ignoreCase = false)
    {
        data["interfaces"] ??= new JsonArray();
        ((JsonArray)data["interfaces"]!).Add(DexKitJsonHelper.StringSpec(className, matchType, ignoreCase, StringMatchType.Equals));
        return this;
    }

    public ClassMatcher interfaceCount(int count)
    {
        data["interfaceCount"] = count;
        return this;
    }

    public ClassMatcher interfaceCount(int min, int max)
    {
        data["interfaceCount"] = DexKitJsonHelper.IntPair(min, max);
        return this;
    }

    public ClassMatcher addField(FieldMatcher matcher)
    {
        data["fields"] ??= new JsonArray();
        ((JsonArray)data["fields"]!).Add(matcher.BuildJson());
        return this;
    }

    public ClassMatcher addFieldForName(string fieldName, StringMatchType matchType = StringMatchType.Equals, bool ignoreCase = false)
    {
        return addField(FieldMatcher.create().name(fieldName, matchType, ignoreCase));
    }

    public ClassMatcher addFieldForType(string typeName, StringMatchType matchType = StringMatchType.Equals, bool ignoreCase = false)
    {
        return addField(FieldMatcher.create().type(typeName, matchType, ignoreCase));
    }

    public ClassMatcher addFieldForType(Class clazz)
    {
        return addFieldForType(clazz.getName());
    }

    public ClassMatcher fieldCount(int count)
    {
        data["fieldCount"] = count;
        return this;
    }

    public ClassMatcher fieldCount(int min, int max)
    {
        data["fieldCount"] = DexKitJsonHelper.IntPair(min, max);
        return this;
    }

    public ClassMatcher addMethod(MethodMatcher matcher)
    {
        data["methods"] ??= new JsonArray();
        ((JsonArray)data["methods"]!).Add(matcher.BuildJson());
        return this;
    }

    public ClassMatcher methodCount(int count)
    {
        data["methodCount"] = count;
        return this;
    }

    public ClassMatcher methodCount(int min, int max)
    {
        data["methodCount"] = DexKitJsonHelper.IntPair(min, max);
        return this;
    }

    public ClassMatcher usingStrings(params string[] strings) => usingStrings(strings, StringMatchType.Contains, false);

    public ClassMatcher usingStrings(IEnumerable<string> strings, StringMatchType matchType = StringMatchType.Contains, bool ignoreCase = false)
    {
        JsonArray arr = [];
        foreach (string s in strings)
            arr.Add(DexKitJsonHelper.StringSpec(s, matchType, ignoreCase, StringMatchType.Contains));
        data["usingStrings"] = arr;
        return this;
    }

    public ClassMatcher usingEqStrings(params string[] strings) => usingEqStrings((IEnumerable<string>)strings);

    public ClassMatcher usingEqStrings(IEnumerable<string> strings)
    {
        JsonArray arr = [];
        foreach (string s in strings)
            arr.Add(JsonSerializer.SerializeToNode(s, DKJsonSrcGenCtx.Default.String));
        data["usingEqStrings"] = arr;
        return this;
    }

    public ClassMatcher addUsingString(string value, StringMatchType matchType = StringMatchType.Contains, bool ignoreCase = false)
    {
        data["addUsingStrings"] ??= new JsonArray();
        ((JsonArray)data["addUsingStrings"]!).Add(DexKitJsonHelper.StringSpec(value, matchType, ignoreCase, StringMatchType.Contains));
        return this;
    }

    public ClassMatcher addEqString(string value)
    {
        data["addEqStrings"] ??= new JsonArray();
        ((JsonArray)data["addEqStrings"]!).Add(JsonSerializer.SerializeToNode(value, DKJsonSrcGenCtx.Default.String));
        return this;
    }

    public ClassMatcher addAllOf(ClassMatcher matcher)
    {
        data["allOf"] ??= new JsonArray();
        ((JsonArray)data["allOf"]!).Add(matcher.BuildJson());
        return this;
    }

    public ClassMatcher addAnyOf(ClassMatcher matcher)
    {
        data["anyOf"] ??= new JsonArray();
        ((JsonArray)data["anyOf"]!).Add(matcher.BuildJson());
        return this;
    }

    public ClassMatcher addNoneOf(ClassMatcher matcher)
    {
        data["noneOf"] ??= new JsonArray();
        ((JsonArray)data["noneOf"]!).Add(matcher.BuildJson());
        return this;
    }

    public ClassMatcher not(ClassMatcher matcher) => addNoneOf(matcher);

    internal JsonNode BuildJson() => data;
}
