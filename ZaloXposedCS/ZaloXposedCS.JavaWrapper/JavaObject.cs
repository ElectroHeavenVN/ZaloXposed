using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace EHVN.ZaloXposedCS.JavaWrapper;

/// <summary>
/// java.lang.Object
/// </summary>
public unsafe class JavaObject : IDisposable
{
    protected internal JNIEnv* env;
    /// <summary>
    /// The Java class reference for this object.
    /// </summary>
    protected internal jclass javaClass;
    /// <summary>
    /// The Java object reference.
    /// </summary>
    protected internal jobject javaObject;
    static readonly Dictionary<Type, Func<JavaObject, JavaObject>> converters = [];

    protected JavaObject() { }

    public JavaObject(JNIEnv* env, jobject javaObject, string expectedClassName = "") => Load(env, javaObject, expectedClassName);

    public Class getClass()
    {
        ThrowIfDisposed();
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "getClass", "()Ljava/lang/Class;");
        jobject classObject = env->CallObjectMethod(javaObject, m);
        return new Class(env, classObject);
    }

    public jvalue Unbox()
    {
        if (TryUnbox("java/lang/Boolean", "booleanValue", "()Z", mid => env->CallBooleanMethod(javaObject, mid), out jvalue result))
            return result;
        if (TryUnbox("java/lang/Byte", "byteValue", "()B", mid => env->CallByteMethod(javaObject, mid), out result))
            return result;
        if (TryUnbox("java/lang/Character", "charValue", "()C", mid => env->CallCharMethod(javaObject, mid), out result))
            return result;
        if (TryUnbox("java/lang/Short", "shortValue", "()S", mid => env->CallShortMethod(javaObject, mid), out result))
            return result;
        if (TryUnbox("java/lang/Integer", "intValue", "()I", mid => env->CallIntMethod(javaObject, mid), out result))
            return result;
        if (TryUnbox("java/lang/Long", "longValue", "()J", mid => env->CallLongMethod(javaObject, mid), out result))
            return result;
        if (TryUnbox("java/lang/Float", "floatValue", "()F", mid => env->CallFloatMethod(javaObject, mid), out result))
            return result;
        if (TryUnbox("java/lang/Double", "doubleValue", "()D", mid => env->CallDoubleMethod(javaObject, mid), out result))
            return result;
        return default;
    }

    public T ConvertTo<T>() where T : JavaObject
    {
        ThrowIfDisposed();
        if (this is T direct)
            return direct;
        if (converters.TryGetValue(typeof(T), out var converter))
            return (T)converter(this);
        throw new InvalidOperationException($"No converter registered for {typeof(T).Name}.");
    }

    public static T FromJava<T>(JNIEnv* env, jobject javaObject) where T : JavaObject
        => (T)FromJava(env, javaObject, typeof(T));

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Trimming", "IL2059:The type passed to the RunClassConstructor is not statically known, Trimmer can't make sure that its static constructor is available.", Justification = "All projects are configured with <TrimmerRootAssembly Include=\"$(TargetName)\" />.")]
    public static JavaObject FromJava(JNIEnv* env, jobject javaObject, Type targetType)
    {
        ArgumentNullException.ThrowIfNull(env);
        ArgumentNullException.ThrowIfNull(targetType);
        if (javaObject == default)
            throw new ArgumentNullException(nameof(javaObject));
        if (!typeof(JavaObject).IsAssignableFrom(targetType))
            throw new ArgumentException($"Type {targetType.Name} is not a {nameof(JavaObject)}.", nameof(targetType));
        if (targetType == typeof(JavaObject))
            return new JavaObject(env, javaObject);
        JavaObject source = new JavaObject(env, javaObject);
        try
        {
            if (!converters.TryGetValue(targetType, out var converter))
            {
                try
                {
                    RuntimeHelpers.RunClassConstructor(targetType.TypeHandle);
                }
                catch (TypeInitializationException) { }
                converters.TryGetValue(targetType, out converter);
            }
            if (converter == null)
                throw new InvalidOperationException($"No converter registered for {targetType.Name}.");
            return converter(source);
        }
        finally
        {
            source.Dispose();
        }
    }

    public void ChangeEnv(JNIEnv* newEnv)
    {
        ThrowIfDisposed();
        if (newEnv == default)
            throw new ArgumentNullException(nameof(newEnv));
        if (newEnv == env)
            return;
        jobject newGlobalRef = newEnv->NewGlobalRef(javaObject);
        jclass newClazz = (jclass)newEnv->NewGlobalRef(env->GetObjectClass(javaObject));
        env->DeleteGlobalRef(javaObject);
        env->DeleteGlobalRef(javaClass);
        javaObject = newGlobalRef;
        javaClass = newClazz;
        env = newEnv;
    }

    public JNIEnv* GetEnv() => env;

    public jmethodID GetMethodID(string name, string sig) => env->GetMethodID(javaClass, name, sig);

    public override bool Equals(object? obj)
    {
        ThrowIfDisposed();
        if (ReferenceEquals(this, obj))
            return true;
        if (obj is not JavaObject other)
            return false;
        other.ThrowIfDisposed();
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "equals", "(Ljava/lang/Object;)Z");
        return env->CallBooleanMethod(javaObject, m, other.javaObject);
    }

    public override int GetHashCode()
    {
        ThrowIfDisposed();
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "hashCode", "()I");
        return env->CallIntMethod(javaObject, m);
    }

    public override string ToString()
    {
        ThrowIfDisposed();
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "toString", "()Ljava/lang/String;");
        jstring jstr = (jstring)env->CallObjectMethod(javaObject, m);
        return ReadString(env, jstr) ?? "";
    }

    bool TryUnbox(string clsName, string methodName, string sig, Func<jmethodID, jvalue> callFn, out jvalue result)
    {
        result = default;
        using JniHelper helper = new JniHelper(env);
        jclass cls = env->FindClass(clsName);
        if (cls == default || env->ExceptionCheck())
        {
            env->ExceptionClear();
            return false;
        }
        bool isInstance = env->IsInstanceOf(javaObject, cls);
        if (env->ExceptionCheck())
        {
            env->ExceptionClear();
            return false;
        }
        if (!isInstance)
            return false;
        jmethodID mid = env->GetMethodID(cls, methodName, sig);
        if (mid == default || env->ExceptionCheck())
        {
            env->ExceptionClear();
            return false;
        }
        result = callFn(mid);
        if (env->ExceptionCheck())
        {
            env->ExceptionClear();
            return false;
        }
        return true;
    }

    public virtual void Dispose()
    {
        if (javaObject == default)
            return;
        env->DeleteGlobalRef(javaObject);
        env->DeleteGlobalRef(javaClass);
        javaObject = default;
        javaClass = default;
        GC.SuppressFinalize(this);
    }

    protected void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(javaObject == default, this);

    protected void Load(JNIEnv* env, jobject javaObject, string expectedClassName)
    {
        ArgumentNullException.ThrowIfNull(env);
        if (javaObject == default)
            throw new ArgumentNullException(nameof(javaObject));
        this.javaObject = env->NewGlobalRef(javaObject);
        javaClass = (jclass)env->NewGlobalRef(env->GetObjectClass(javaObject));
        if (!string.IsNullOrEmpty(expectedClassName))
        {
            bool isClassMatch = false;
            string className;
            using JniHelper helper = new JniHelper(env);
            // DO NOT use java.lang.Class wrapper here
            // it will cause infinite recursion
            jclass clazzz = env->GetObjectClass(javaObject);
            jclass classClass = env->FindClass("java/lang/Class");
            jmethodID getName = env->GetMethodID(classClass, "getName", "()Ljava/lang/String;");
            do
            {
                className = helper.ToString(env->CallObjectMethod(clazzz, getName)) ?? "";
                if (className == expectedClassName)
                {
                    isClassMatch = true;
                    break;
                }
                clazzz = env->GetSuperclass(clazzz);
            }
            while (clazzz != default);
            if (!isClassMatch)
                throw new Exception($"Expected class {expectedClassName}, but got {className}");
        }
        this.env = env;
    }

    public static implicit operator jobject(JavaObject? wrapper) => wrapper == null ? default : wrapper.javaObject;
    public static implicit operator jvalue(JavaObject? wrapper) => wrapper == null ? default : new jvalue { l = wrapper.javaObject };

    public static void RegisterConverter<T>(Func<JavaObject, T> converter) where T : JavaObject => converters[typeof(T)] = source => converter(source);

    static string? ReadString(JNIEnv* env, jstring str)
    {
        ArgumentNullException.ThrowIfNull(env);
        if (str == default)
            return null;
        int length = env->GetStringLength(str);
        ushort* chars = env->GetStringChars(str, null);
        if (chars == null)
        {
            env->ExceptionClear();
            throw new OutOfMemoryException("GetStringChars failed");
        }
        try
        {
            return new string((char*)chars, 0, length);
        }
        finally
        {
            env->ReleaseStringChars(str, chars);
        }
    }
}
