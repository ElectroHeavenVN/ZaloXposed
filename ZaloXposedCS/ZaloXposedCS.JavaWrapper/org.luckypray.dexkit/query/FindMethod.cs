using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.query.matchers;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.result;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.query;

/// <summary>
/// org.luckypray.dexkit.query.FindMethod
/// </summary>
public class FindMethod
{
    readonly JsonObject data = new() { ["type"] = "method" };
    internal HashSet<long> InClasses { get; } = [];
    internal HashSet<long> InMethods { get; } = [];

    public FindMethod() { }

    public static FindMethod create() => new();

    public FindMethod searchPackages(params string[] packages)
    {
        data["searchPackages"] = JsonSerializer.SerializeToNode(packages, DKJsonSrcGenCtx.Default.StringArray);
        return this;
    }

    public FindMethod excludePackages(params string[] packages)
    {
        data["excludePackages"] = JsonSerializer.SerializeToNode(packages, DKJsonSrcGenCtx.Default.StringArray);
        return this;
    }

    public FindMethod ignorePackagesCase(bool ignoreCase)
    {
        data["ignorePackagesCase"] = ignoreCase;
        return this;
    }

    public FindMethod searchInClass(IEnumerable<ClassData> classes)
    {
        InClasses.Clear();
        foreach (ClassData item in classes)
            InClasses.Add(item.EncodeId);
        return this;
    }

    public FindMethod searchInMethod(IEnumerable<MethodData> methods)
    {
        InMethods.Clear();
        foreach (MethodData item in methods)
            InMethods.Add(item.EncodeId);
        return this;
    }

    public FindMethod findFirst(bool findFirst = true)
    {
        data["findFirst"] = findFirst;
        return this;
    }

    public FindMethod matcher(MethodMatcher matcher)
    {
        data["matcher"] = matcher.BuildJson();
        return this;
    }

    internal JsonObject BuildQuery() => data;
}
