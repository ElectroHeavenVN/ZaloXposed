using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.result;

/// <summary>
/// org.luckypray.dexkit.result.MethodData
/// </summary>
public unsafe class MethodData
{
    readonly JNIEnv* env;

    public long EncodeId { get; }
    public string Descriptor { get; }
    public string Name { get; }
    public string MethodName { get; }
    public string ClassName { get; }
    public string DeclaredClassName { get; }
    public string MethodSign { get; }
    public string ReturnTypeName { get; }
    public int Modifiers { get; }
    public int AccessFlags { get; }
    public int ParamCount { get; }
    public List<string> ParamTypeNames { get; }
    public bool IsConstructor { get; }
    public bool IsStaticInitializer { get; }
    public bool IsMethod { get; }
    public List<string> UsingStrings { get; }
    public List<int> OpCodes { get; }
    public string? DeclaredClassDescriptor { get; }
    public long DeclaredClassEncodeId { get; }
    public string? ReturnTypeDescriptor { get; }

    public MethodData(JNIEnv* env, JsonObject json)
    {
        this.env = env;
        EncodeId = json["encodeId"]?.GetValue<long>() ?? 0;
        Descriptor = json["descriptor"]?.GetValue<string>() ?? "";
        Name = json["name"]?.GetValue<string>() ?? "";
        MethodName = json["methodName"]?.GetValue<string>() ?? Name;
        ClassName = json["className"]?.GetValue<string>() ?? "";
        DeclaredClassName = json["declaredClassName"]?.GetValue<string>() ?? ClassName;
        MethodSign = json["methodSign"]?.GetValue<string>() ?? "";
        ReturnTypeName = json["returnTypeName"]?.GetValue<string>() ?? "";
        Modifiers = json["modifiers"]?.GetValue<int>() ?? 0;
        AccessFlags = json["accessFlags"]?.GetValue<int>() ?? 0;
        ParamCount = json["paramCount"]?.GetValue<int>() ?? 0;
        ParamTypeNames = json["paramTypeNames"]?.Deserialize(DKJsonSrcGenCtx.Default.ListString) ?? [];
        IsConstructor = json["isConstructor"]?.GetValue<bool>() ?? false;
        IsStaticInitializer = json["isStaticInitializer"]?.GetValue<bool>() ?? false;
        IsMethod = json["isMethod"]?.GetValue<bool>() ?? false;
        UsingStrings = json["usingStrings"].Deserialize(DKJsonSrcGenCtx.Default.ListString) ?? [];
        OpCodes = json["opCodes"].Deserialize(DKJsonSrcGenCtx.Default.ListInt32) ?? [];
        DeclaredClassDescriptor = (json["declaredClass"] as JsonValue)?.GetValue<string>();
        DeclaredClassEncodeId = json["declaredClassEncodeId"]?.GetValue<long>() ?? 0;
        ReturnTypeDescriptor = (json["returnType"] as JsonValue)?.GetValue<string>();
    }

    public string getDescriptor() => Descriptor;
    public string getName() => Name;
    public string getMethodName() => MethodName;
    public string getClassName() => ClassName;
    public string getDeclaredClassName() => DeclaredClassName;
    public string getMethodSign() => MethodSign;
    public string getReturnTypeName() => ReturnTypeName;
    public int getModifiers() => Modifiers;
    public int getAccessFlags() => AccessFlags;
    public int getParamCount() => ParamCount;
    public List<string> getParamTypeNames() => ParamTypeNames;
    public List<string> getUsingStrings() => UsingStrings;
    public List<int> getOpCodes() => OpCodes;
    public bool isConstructor() => IsConstructor;
    public bool isStaticInitializer() => IsStaticInitializer;
    public bool isMethod() => IsMethod;
    public long getEncodeId() => EncodeId;

    public ClassData getDeclaredClass() => new ClassData(env, new JsonObject { ["descriptor"] = DeclaredClassDescriptor ?? "" });
    public ClassData getReturnType() => new ClassData(env, new JsonObject { ["descriptor"] = ReturnTypeDescriptor ?? "" });
    public Class getClassInstance(ClassLoader classLoader) => DexKitReflectionHelper.LoadClass(env, DeclaredClassDescriptor ?? "", classLoader);
    public Class getReturnTypeInstance(ClassLoader classLoader) => DexKitReflectionHelper.LoadClass(env, ReturnTypeDescriptor ?? "", classLoader);
    public Constructor getConstructorInstance(ClassLoader classLoader) => DexKitReflectionHelper.GetConstructor(env, Descriptor, classLoader);
    public Method getMethodInstance(ClassLoader classLoader) => DexKitReflectionHelper.GetMethod(env, Descriptor, classLoader);
}
