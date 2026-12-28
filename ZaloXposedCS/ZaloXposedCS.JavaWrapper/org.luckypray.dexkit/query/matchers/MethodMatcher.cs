using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.query.enums;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.query.matchers;

/// <summary>
/// org.luckypray.dexkit.query.matchers.MethodMatcher
/// </summary>
public class MethodMatcher
{
    readonly JsonObject data = [];

    public static MethodMatcher create() => new();
    public static MethodMatcher create(string descriptor) => new MethodMatcher().descriptor(descriptor);

    public MethodMatcher descriptor(string descriptor)
    {
        data["descriptor"] = descriptor;
        return this;
    }

    public MethodMatcher name(string name, StringMatchType matchType = StringMatchType.Equals, bool ignoreCase = false)
    {
        data["name"] = DexKitJsonHelper.StringSpec(name, matchType, ignoreCase, StringMatchType.Equals);
        return this;
    }

    public MethodMatcher modifiers(Modifier modifiers, MatchType matchType = MatchType.Contains)
    {
        data["modifiers"] = (int)modifiers;
        if (matchType != MatchType.Contains)
            data["modifiersMatchType"] = JsonSerializer.Serialize(matchType, DKJsonSrcGenCtx.Default.MatchType);
        return this;
    }

    public MethodMatcher accessFlags(int flags, MatchType matchType = MatchType.Contains)
    {
        data["accessFlags"] = flags;
        if (matchType != MatchType.Contains)
            data["accessFlagsMatchType"] = JsonSerializer.Serialize(matchType, DKJsonSrcGenCtx.Default.MatchType);
        return this;
    }

    public MethodMatcher declaredClass(ClassMatcher matcher)
    {
        data["declaredClass"] = matcher.BuildJson();
        return this;
    }

    public MethodMatcher declaredClass(string className, StringMatchType matchType = StringMatchType.Equals, bool ignoreCase = false)
    {
        data["declaredClass"] = DexKitJsonHelper.StringSpec(className, matchType, ignoreCase, StringMatchType.Equals);
        return this;
    }

    public MethodMatcher declaredClass(Class clazz) => declaredClass(clazz.getName());

    public MethodMatcher protoShorty(string shorty)
    {
        data["protoShorty"] = shorty;
        return this;
    }

    public MethodMatcher returnType(ClassMatcher matcher)
    {
        data["returnType"] = matcher.BuildJson();
        return this;
    }

    public MethodMatcher returnType(string typeName, StringMatchType matchType = StringMatchType.Equals, bool ignoreCase = false)
    {
        data["returnType"] = DexKitJsonHelper.StringSpec(typeName, matchType, ignoreCase, StringMatchType.Equals);
        return this;
    }

    public MethodMatcher returnType(Class clazz) => returnType(clazz.getName());

    /// <summary>
    /// A null or empty element matches any parameter type.
    /// </summary>
    public MethodMatcher paramTypes(params string?[] parameterTypes) => paramTypes((IEnumerable<string?>)parameterTypes);

    /// <summary>
    /// A null or empty element matches any parameter type.
    /// </summary>
    public MethodMatcher paramTypes(IEnumerable<string?> paramTypes)
    {
        data["paramTypes"] = JsonSerializer.SerializeToNode(paramTypes, DKJsonSrcGenCtx.Default.IEnumerableString);
        return this;
    }

    public MethodMatcher addParamType(string? paramType, StringMatchType matchType = StringMatchType.Equals, bool ignoreCase = false)
    {
        data["addParamTypes"] ??= new JsonArray();
        ((JsonArray)data["addParamTypes"]!).Add(DexKitJsonHelper.StringSpec(paramType ?? "", matchType, ignoreCase, StringMatchType.Equals));
        return this;
    }

    public MethodMatcher addParamType(ClassMatcher matcher)
    {
        data["addParamTypes"] ??= new JsonArray();
        ((JsonArray)data["addParamTypes"]!).Add(matcher.BuildJson());
        return this;
    }

    public MethodMatcher addParamType(Class clazz) => addParamType(clazz.getName());

    public MethodMatcher paramCount(int count)
    {
        data["paramCount"] = count;
        return this;
    }

    public MethodMatcher paramCount(int min, int max)
    {
        data["paramCount"] = DexKitJsonHelper.IntPair(min, max);
        return this;
    }

    public MethodMatcher usingStrings(params string[] strings) => usingStrings(strings, StringMatchType.Contains, false);

    public MethodMatcher usingStrings(IEnumerable<string> strings, StringMatchType matchType = StringMatchType.Contains, bool ignoreCase = false)
    {
        JsonArray arr = [];
        foreach (string s in strings)
            arr.Add(DexKitJsonHelper.StringSpec(s, matchType, ignoreCase, StringMatchType.Contains));
        data["usingStrings"] = arr;
        return this;
    }

    public MethodMatcher usingEqStrings(params string[] strings) => usingEqStrings((IEnumerable<string>)strings);

    public MethodMatcher usingEqStrings(IEnumerable<string> strings)
    {
        JsonArray arr = [];
        foreach (string s in strings)
            arr.Add(JsonSerializer.SerializeToNode(s, DKJsonSrcGenCtx.Default.String));
        data["usingEqStrings"] = arr;
        return this;
    }

    public MethodMatcher addUsingString(string value, StringMatchType matchType = StringMatchType.Contains, bool ignoreCase = false)
    {
        data["addUsingStrings"] ??= new JsonArray();
        ((JsonArray)data["addUsingStrings"]!).Add(DexKitJsonHelper.StringSpec(value, matchType, ignoreCase, StringMatchType.Contains));
        return this;
    }

    public MethodMatcher addEqString(string value)
    {
        data["addEqStrings"] ??= new JsonArray();
        ((JsonArray)data["addEqStrings"]!).Add(JsonSerializer.SerializeToNode(value, DKJsonSrcGenCtx.Default.String));
        return this;
    }

    public MethodMatcher addUsingField(FieldMatcher matcher, UsingType usingType = UsingType.Any)
    {
        data["usingFields"] ??= new JsonArray();
        ((JsonArray)data["usingFields"]!).Add(DexKitJsonHelper.FieldSpec(matcher.BuildJson(), usingType));
        return this;
    }

    public MethodMatcher addUsingField(string fieldDescriptor, UsingType usingType = UsingType.Any)
    {
        data["usingFields"] ??= new JsonArray();
        ((JsonArray)data["usingFields"]!).Add(DexKitJsonHelper.FieldSpec(fieldDescriptor, usingType));
        return this;
    }

    public MethodMatcher addUsingNumber(object number)
    {
        JsonNode value = number switch
        {
            int i => i,
            long l => l,
            short s => s,
            byte b => b,
            float f => f,
            double d => d,
            _ => throw new ArgumentException("Unsupported number type: " + number.GetType().Name, nameof(number))
        };
        data["usingNumbers"] ??= new JsonArray();
        ((JsonArray)data["usingNumbers"]!).Add(value);
        return this;
    }

    public MethodMatcher addInvoke(MethodMatcher matcher)
    {
        data["invokeMethods"] ??= new JsonArray();
        ((JsonArray)data["invokeMethods"]!).Add(matcher.BuildJson());
        return this;
    }

    public MethodMatcher addInvoke(string methodDescriptor)
    {
        data["invokeMethods"] ??= new JsonArray();
        ((JsonArray)data["invokeMethods"]!).Add(JsonSerializer.SerializeToNode(methodDescriptor, DKJsonSrcGenCtx.Default.String));
        return this;
    }

    public MethodMatcher addCaller(MethodMatcher matcher)
    {
        data["callerMethods"] ??= new JsonArray();
        ((JsonArray)data["callerMethods"]!).Add(matcher.BuildJson());
        return this;
    }

    public MethodMatcher addCaller(string methodDescriptor)
    {
        data["callerMethods"] ??= new JsonArray();
        ((JsonArray)data["callerMethods"]!).Add(JsonSerializer.SerializeToNode(methodDescriptor, DKJsonSrcGenCtx.Default.String));
        return this;
    }

    public MethodMatcher addAllOf(MethodMatcher matcher)
    {
        data["allOf"] ??= new JsonArray();
        ((JsonArray)data["allOf"]!).Add(matcher.BuildJson());
        return this;
    }

    public MethodMatcher addAnyOf(MethodMatcher matcher)
    {
        data["anyOf"] ??= new JsonArray();
        ((JsonArray)data["anyOf"]!).Add(matcher.BuildJson());
        return this;
    }

    public MethodMatcher addNoneOf(MethodMatcher matcher)
    {
        data["noneOf"] ??= new JsonArray();
        ((JsonArray)data["noneOf"]!).Add(matcher.BuildJson());
        return this;
    }

    public MethodMatcher not(MethodMatcher matcher) => addNoneOf(matcher);

    internal JsonNode BuildJson() => data;
}
