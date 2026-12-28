using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.result;

/// <summary>
/// org.luckypray.dexkit.result.ClassData
/// </summary>
public unsafe class ClassData
{
    readonly JNIEnv* env;

    public long EncodeId { get; }
    public string Descriptor { get; }
    public string Name { get; }
    public string SimpleName { get; }
    public string SourceFile { get; }
    public int Modifiers { get; }
    public int AccessFlags { get; }
    public bool IsArray { get; }
    public int InterfaceCount { get; }
    public int MethodCount { get; }
    public int FieldCount { get; }
    public string? SuperClassDescriptor { get; }
    public List<string> InterfaceDescriptors { get; }

    public ClassData(JNIEnv* env, JsonObject json)
    {
        this.env = env;
        EncodeId = json["encodeId"]?.GetValue<long>() ?? 0;
        Descriptor = json["descriptor"]?.GetValue<string>() ?? "";
        Name = json["name"]?.GetValue<string>() ?? Descriptor;
        SimpleName = json["simpleName"]?.GetValue<string>() ?? Name;
        SourceFile = json["sourceFile"]?.GetValue<string>() ?? "";
        Modifiers = json["modifiers"]?.GetValue<int>() ?? 0;
        AccessFlags = json["accessFlags"]?.GetValue<int>() ?? 0;
        IsArray = json["isArray"]?.GetValue<bool>() ?? false;
        InterfaceCount = json["interfaceCount"]?.GetValue<int>() ?? 0;
        MethodCount = json["methodCount"]?.GetValue<int>() ?? 0;
        FieldCount = json["fieldCount"]?.GetValue<int>() ?? 0;
        SuperClassDescriptor = (json["superClass"] as JsonValue)?.GetValue<string>();
        InterfaceDescriptors = json["interfaces"].Deserialize(DKJsonSrcGenCtx.Default.ListString) ?? [];
    }

    public string getDescriptor() => Descriptor;
    public string getName() => Name;
    public string getSimpleName() => SimpleName;
    public string getSourceFile() => SourceFile;
    public int getModifiers() => Modifiers;
    public int getAccessFlags() => AccessFlags;
    public bool isArray() => IsArray;
    public int getInterfaceCount() => InterfaceCount;
    public int getMethodCount() => MethodCount;
    public int getFieldCount() => FieldCount;
    public long getEncodeId() => EncodeId;

    public ClassData? getSuperClass()
    {
        if (SuperClassDescriptor is null)
            return null;
        return new ClassData(env, new JsonObject { ["descriptor"] = SuperClassDescriptor });
    }

    public List<ClassData> getInterfaces()
    {
        List<ClassData> result = [];
        foreach (string descriptor in InterfaceDescriptors)
            result.Add(new ClassData(env, new JsonObject { ["descriptor"] = descriptor }));
        return result;
    }

    public Class? getSuperClassInstance(ClassLoader classLoader)
    {
        if (SuperClassDescriptor is null)
            return null;
        return DexKitReflectionHelper.LoadClass(env, SuperClassDescriptor, classLoader);
    }

    public Class getInstance(ClassLoader classLoader) => DexKitReflectionHelper.LoadClass(env, Descriptor, classLoader);
}
