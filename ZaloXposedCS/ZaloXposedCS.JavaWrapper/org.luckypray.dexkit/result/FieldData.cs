using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;
using System.Text.Json.Nodes;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.result;

/// <summary>
/// org.luckypray.dexkit.result.FieldData
/// </summary>
public unsafe class FieldData
{
    readonly JNIEnv* env;

    public long EncodeId { get; }
    public string Descriptor { get; }
    public string Name { get; }
    public string FieldName { get; }
    public string ClassName { get; }
    public string DeclaredClassName { get; }
    public string TypeName { get; }
    public string TypeSign { get; }
    public int Modifiers { get; }
    public int AccessFlags { get; }
    public string? DeclaredClassDescriptor { get; }
    public long DeclaredClassEncodeId { get; }
    public string? TypeDescriptor { get; }

    public FieldData(JNIEnv* env, JsonObject json)
    {
        this.env = env;
        EncodeId = json["encodeId"]?.GetValue<long>() ?? 0;
        Descriptor = json["descriptor"]?.GetValue<string>() ?? "";
        Name = json["name"]?.GetValue<string>() ?? "";
        FieldName = json["fieldName"]?.GetValue<string>() ?? Name;
        ClassName = json["className"]?.GetValue<string>() ?? "";
        DeclaredClassName = json["declaredClassName"]?.GetValue<string>() ?? ClassName;
        TypeName = json["typeName"]?.GetValue<string>() ?? "";
        TypeSign = json["typeSign"]?.GetValue<string>() ?? "";
        Modifiers = json["modifiers"]?.GetValue<int>() ?? 0;
        AccessFlags = json["accessFlags"]?.GetValue<int>() ?? 0;
        DeclaredClassDescriptor = (json["declaredClass"] as JsonValue)?.GetValue<string>();
        DeclaredClassEncodeId = json["declaredClassEncodeId"]?.GetValue<long>() ?? 0;
        TypeDescriptor = (json["type"] as JsonValue)?.GetValue<string>();
    }

    public string getDescriptor() => Descriptor;
    public string getName() => Name;
    public string getFieldName() => FieldName;
    public string getClassName() => ClassName;
    public string getDeclaredClassName() => DeclaredClassName;
    public string getTypeName() => TypeName;
    public string getTypeSign() => TypeSign;
    public int getModifiers() => Modifiers;
    public int getAccessFlags() => AccessFlags;
    public long getEncodeId() => EncodeId;

    public ClassData getDeclaredClass() => new ClassData(env, new JsonObject { ["descriptor"] = DeclaredClassDescriptor ?? "" });
    public ClassData getType() => new ClassData(env, new JsonObject { ["descriptor"] = TypeDescriptor ?? "" });

    public Class getClassInstance(ClassLoader classLoader) => DexKitReflectionHelper.LoadClass(env, DeclaredClassDescriptor ?? "", classLoader);
    public Class getTypeInstance(ClassLoader classLoader) => DexKitReflectionHelper.LoadClass(env, TypeDescriptor ?? "", classLoader);
    public Field getFieldInstance(ClassLoader classLoader) => DexKitReflectionHelper.GetField(env, Descriptor, classLoader);
}
