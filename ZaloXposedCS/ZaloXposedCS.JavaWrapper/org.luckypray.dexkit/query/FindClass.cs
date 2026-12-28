using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.query.matchers;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.result;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.query;

/// <summary>
/// org.luckypray.dexkit.query.FindClass
/// </summary>
public class FindClass
{
    readonly JsonObject data = new() { ["type"] = "class" };
    internal HashSet<long> InClasses { get; } = [];

    public FindClass() { }

    public static FindClass create() => new();

    public FindClass searchPackages(params string[] packages)
    {
        data["searchPackages"] = JsonSerializer.SerializeToNode(packages, DKJsonSrcGenCtx.Default.StringArray);
        return this;
    }

    public FindClass excludePackages(params string[] packages)
    {
        data["excludePackages"] = JsonSerializer.SerializeToNode(packages, DKJsonSrcGenCtx.Default.StringArray);
        return this;
    }

    public FindClass ignorePackagesCase(bool ignoreCase)
    {
        data["ignorePackagesCase"] = ignoreCase;
        return this;
    }

    public FindClass searchIn(IEnumerable<ClassData> classes)
    {
        InClasses.Clear();
        foreach (ClassData item in classes)
            InClasses.Add(item.EncodeId);
        return this;
    }

    public FindClass findFirst(bool findFirst = true)
    {
        data["findFirst"] = findFirst;
        return this;
    }

    public FindClass matcher(ClassMatcher matcher)
    {
        data["matcher"] = matcher.BuildJson();
        return this;
    }

    internal JsonObject BuildQuery() => data;
}
