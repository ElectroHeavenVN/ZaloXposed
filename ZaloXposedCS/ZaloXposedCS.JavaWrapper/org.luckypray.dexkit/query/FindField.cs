using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.query.matchers;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.result;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.query;

/// <summary>
/// org.luckypray.dexkit.query.FindField
/// </summary>
public class FindField
{
    readonly JsonObject data = new() { ["type"] = "field" };
    internal HashSet<long> InClasses { get; } = [];
    internal HashSet<long> InFields { get; } = [];

    public FindField() { }

    public static FindField create() => new();

    public FindField searchPackages(params string[] packages)
    {
        data["searchPackages"] = JsonSerializer.SerializeToNode(packages, DKJsonSrcGenCtx.Default.StringArray);
        return this;
    }

    public FindField excludePackages(params string[] packages)
    {
        data["excludePackages"] = JsonSerializer.SerializeToNode(packages, DKJsonSrcGenCtx.Default.StringArray);
        return this;
    }

    public FindField ignorePackagesCase(bool ignoreCase)
    {
        data["ignorePackagesCase"] = ignoreCase;
        return this;
    }

    public FindField searchInClass(IEnumerable<ClassData> classes)
    {
        InClasses.Clear();
        foreach (ClassData item in classes)
            InClasses.Add(item.EncodeId);
        return this;
    }

    public FindField searchInField(IEnumerable<FieldData> fields)
    {
        InFields.Clear();
        foreach (FieldData item in fields)
            InFields.Add(item.EncodeId);
        return this;
    }

    public FindField findFirst(bool findFirst = true)
    {
        data["findFirst"] = findFirst;
        return this;
    }

    public FindField matcher(FieldMatcher matcher)
    {
        data["matcher"] = matcher.BuildJson();
        return this;
    }

    internal JsonObject BuildQuery() => data;
}
