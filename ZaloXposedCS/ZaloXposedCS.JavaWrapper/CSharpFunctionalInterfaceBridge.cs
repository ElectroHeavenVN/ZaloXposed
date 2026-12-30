using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace EHVN.ZaloXposedCS.JavaWrapper;

//TODO: add method verification (by name, by descriptor...)

/// <summary>
/// Managed side of io.github.electroheavenvn/zaloxposed.utilities.csharp.CSharpFunctionalInterfaceBridge (Java).
/// <br/>Wraps C# Action/Func delegates into a Java dynamic proxy implementing a functional interface.
/// </summary>
/// <remarks>
/// JavaObject callback arguments are wrapped and disposed automatically after the callback returns;
/// <br/>create a new wrapper inside the callback if it needs to be kept longer.
/// </remarks>
public static unsafe class CSharpFunctionalInterfaceBridge
{
    static readonly object initLock = new();
    static bool initialized;
    static jclass bridgeClass;
    static jmethodID createProxyMethod;

    delegate jobject ProxyInvoker(JNIEnv* env, jobject method, jobjectArray args);

    /// <summary>
    /// Java proxy object owning the managed callback handle.
    /// Dispose it when the Java side no longer keeps or invokes the proxy.
    /// </summary>
    public sealed class JavaProxy : JavaObject
    {
        GCHandle callbackHandle;

        internal JavaProxy(JNIEnv* env, jobject javaObject, GCHandle callbackHandle) : base(env, javaObject)
        {
            this.callbackHandle = callbackHandle;
        }

        public override void Dispose()
        {
            if (callbackHandle.IsAllocated)
                callbackHandle.Free();
            base.Dispose();
        }
    }

    public static void Initialize(JNIEnv* env)
    {
        if (env == null)
            throw new ArgumentNullException(nameof(env));
        if (Volatile.Read(ref initialized))
            return;
        lock (initLock)
        {
            if (initialized)
                return;
            using JniHelper helper = new JniHelper(env);
            jclass cls = env->FindClass("io/github/electroheavenvn/zaloxposed/utilities/csharp/CSharpFunctionalInterfaceBridge");
            JniHelper.ThrowIfException(env);
            if (cls.IsNull)
                throw new InvalidOperationException($"Failed to find CSharpFunctionalInterfaceBridge");
            jmethodID method = env->GetStaticMethodID(cls, "CreateProxy", "(Ljava/lang/Class;J)Ljava/lang/Object;");
            JniHelper.ThrowIfException(env);
            if (method.IsNull)
                throw new MissingMethodException("io.github.electroheavenvn.zaloxposed.utilities.csharp.CSharpFunctionalInterfaceBridge", "CreateProxy");
            bridgeClass = (jclass)env->NewGlobalRef(cls);
            createProxyMethod = method;
            Volatile.Write(ref initialized, true);
        }
    }

    public static jobject Invoke(JNIEnv* env, long callbackPtr, jobject method, jobjectArray args)
    {
        if (env == null)
            throw new ArgumentNullException(nameof(env));
        if (callbackPtr == 0)
            throw new ArgumentException("Callback pointer is null.", nameof(callbackPtr));
        GCHandle handle = GCHandle.FromIntPtr(unchecked((nint)callbackPtr));
        if (!handle.IsAllocated || handle.Target is not ProxyInvoker invoker)
            throw new InvalidOperationException("Invalid or released C# functional interface callback.");
        using JniHelper helper = new JniHelper(env);
        jobject result = invoker(env, method, args);
        return helper.Pop(result);
    }

    static JavaProxy CreateProxyCore(JNIEnv* env, Class listenerInterface, ProxyInvoker invoker)
    {
        if (env == null)
            throw new ArgumentNullException(nameof(env));
        ArgumentNullException.ThrowIfNull(listenerInterface);
        ArgumentNullException.ThrowIfNull(invoker);
        if (!Volatile.Read(ref initialized))
            Initialize(env);
        using JniHelper helper = new JniHelper(env);
        jobject listener = listenerInterface;
        GCHandle handle = GCHandle.Alloc(invoker);
        try
        {
            long callbackPtr = (long)GCHandle.ToIntPtr(handle);
            jobject proxyObject = env->CallStaticObjectMethod(bridgeClass, createProxyMethod, listener, callbackPtr);
            JniHelper.ThrowIfException(env);
            if (proxyObject.IsNull)
                throw new InvalidOperationException("CSharpFunctionalInterfaceBridge.CreateProxy returned null.");
            return new JavaProxy(env, proxyObject, handle);
        }
        catch
        {
            if (handle.IsAllocated)
                handle.Free();
            throw;
        }
    }

    static jobject GetArgument(JNIEnv* env, jobjectArray args, int index)
    {
        if (args.IsNull)
            throw new ArgumentException($"Java callback passed no arguments, expected at least {index + 1}.");
        int length = env->GetArrayLength(args);
        JniHelper.ThrowIfException(env);
        if (index >= length)
            throw new ArgumentException($"Java callback passed {length} argument(s), expected at least {index + 1}.");
        jobject value = env->GetObjectArrayElement(args, index);
        JniHelper.ThrowIfException(env);
        return value;
    }

    static jvalue Unbox(JNIEnv* env, jobject value)
    {
        using JavaObject wrapper = new JavaObject(env, value);
        return wrapper.Unbox();
    }

    static T ConvertArgument<T>(JNIEnv* env, jobject value)
    {
        Type target = typeof(T);
        if (target == typeof(jobject))
            return (T)(object)value;
        if (value.IsNull)
            return default!;
        if (target == typeof(string))
            return (T)(object)(JniHelper.ToString(env, value) ?? "");
        if (typeof(JavaObject).IsAssignableFrom(target))
            return (T)(object)JavaObject.FromJava(env, value, target);
        if (target == typeof(object))
            return (T)(object)new JavaObject(env, value);
        jvalue raw = Unbox(env, value);
        if (target == typeof(bool))
            return (T)(object)raw.z;
        if (target == typeof(byte))
            return (T)(object)unchecked((byte)raw.b);
        if (target == typeof(sbyte))
            return (T)(object)raw.b;
        if (target == typeof(char))
            return (T)(object)(char)raw.c;
        if (target == typeof(short))
            return (T)(object)raw.s;
        if (target == typeof(ushort))
            return (T)(object)unchecked((ushort)raw.s);
        if (target == typeof(int))
            return (T)(object)raw.i;
        if (target == typeof(uint))
            return (T)(object)unchecked((uint)raw.i);
        if (target == typeof(long))
            return (T)(object)raw.j;
        if (target == typeof(ulong))
            return (T)(object)unchecked((ulong)raw.j);
        if (target == typeof(float))
            return (T)(object)raw.f;
        if (target == typeof(double))
            return (T)(object)raw.d;
        throw new NotSupportedException($"Unsupported callback argument type {target.Name}.");
    }

    static jobject BoxPrimitive(JNIEnv* env, string className, string signature, jvalue value)
    {
        jclass cls = env->FindClass(className);
        JniHelper.ThrowIfException(env);
        jmethodID method = env->GetStaticMethodID(cls, "valueOf", signature);
        JniHelper.ThrowIfException(env);
        jobject boxed = env->CallStaticObjectMethod(cls, method, value);
        JniHelper.ThrowIfException(env);
        return boxed;
    }

    static jobject BoxObject(JNIEnv* env, object? value)
    {
        return value switch
        {
            null => default,
            string s => env->NewStringUTF(s),
            bool b => BoxPrimitive(env, "java/lang/Boolean", "(Z)Ljava/lang/Boolean;", b),
            byte b => BoxPrimitive(env, "java/lang/Byte", "(B)Ljava/lang/Byte;", b),
            sbyte b => BoxPrimitive(env, "java/lang/Byte", "(B)Ljava/lang/Byte;", b),
            char c => BoxPrimitive(env, "java/lang/Character", "(C)Ljava/lang/Character;", c),
            short s => BoxPrimitive(env, "java/lang/Short", "(S)Ljava/lang/Short;", s),
            ushort s => BoxPrimitive(env, "java/lang/Short", "(S)Ljava/lang/Short;", unchecked((short)s)),
            int i => BoxPrimitive(env, "java/lang/Integer", "(I)Ljava/lang/Integer;", i),
            uint i => BoxPrimitive(env, "java/lang/Integer", "(I)Ljava/lang/Integer;", unchecked((int)i)),
            long l => BoxPrimitive(env, "java/lang/Long", "(J)Ljava/lang/Long;", l),
            ulong l => BoxPrimitive(env, "java/lang/Long", "(J)Ljava/lang/Long;", unchecked((long)l)),
            float f => BoxPrimitive(env, "java/lang/Float", "(F)Ljava/lang/Float;", f),
            double d => BoxPrimitive(env, "java/lang/Double", "(D)Ljava/lang/Double;", d),
            JavaObject wrapper => env->NewLocalRef(wrapper),
            jobject obj => obj.IsNull ? default : env->NewLocalRef(obj),
            _ => throw new NotSupportedException($"Unsupported callback return type {value?.GetType().Name ?? "null"}.")
        };
    }

    static jobject BoxResult<T>(JNIEnv* env, T value)
    {
        if (value is null)
            return default;
        Type target = typeof(T);
        if (target == typeof(string))
            return env->NewStringUTF((string)(object)value);
        if (target == typeof(jobject))
        {
            jobject obj = (jobject)(object)value;
            return obj.IsNull ? default : env->NewLocalRef(obj);
        }
        if (typeof(JavaObject).IsAssignableFrom(target))
        {
            if ((object?)value is JavaObject wrapper)
                return env->NewLocalRef(wrapper);
            return default;
        }
        if (target == typeof(bool))
            return BoxPrimitive(env, "java/lang/Boolean", "(Z)Ljava/lang/Boolean;", (bool)(object)value);
        if (target == typeof(byte))
            return BoxPrimitive(env, "java/lang/Byte", "(B)Ljava/lang/Byte;", (byte)(object)value);
        if (target == typeof(sbyte))
            return BoxPrimitive(env, "java/lang/Byte", "(B)Ljava/lang/Byte;", (sbyte)(object)value);
        if (target == typeof(char))
            return BoxPrimitive(env, "java/lang/Character", "(C)Ljava/lang/Character;", (char)(object)value);
        if (target == typeof(short))
            return BoxPrimitive(env, "java/lang/Short", "(S)Ljava/lang/Short;", (short)(object)value);
        if (target == typeof(ushort))
            return BoxPrimitive(env, "java/lang/Short", "(S)Ljava/lang/Short;", unchecked((short)(ushort)(object)value));
        if (target == typeof(int))
            return BoxPrimitive(env, "java/lang/Integer", "(I)Ljava/lang/Integer;", (int)(object)value);
        if (target == typeof(uint))
            return BoxPrimitive(env, "java/lang/Integer", "(I)Ljava/lang/Integer;", unchecked((int)(uint)(object)value));
        if (target == typeof(long))
            return BoxPrimitive(env, "java/lang/Long", "(J)Ljava/lang/Long;", (long)(object)value);
        if (target == typeof(ulong))
            return BoxPrimitive(env, "java/lang/Long", "(J)Ljava/lang/Long;", unchecked((long)(ulong)(object)value));
        if (target == typeof(float))
            return BoxPrimitive(env, "java/lang/Float", "(F)Ljava/lang/Float;", (float)(object)value);
        if (target == typeof(double))
            return BoxPrimitive(env, "java/lang/Double", "(D)Ljava/lang/Double;", (double)(object)value);
        if (target == typeof(object))
            return BoxObject(env, (object?)value);
        throw new NotSupportedException($"Unsupported callback return type {target.Name}.");
    }

    static void DisposeArg<T>(T value)
    {
        if (value is IDisposable disposable)
            disposable.Dispose();
    }

    public static JavaProxy CreateProxy(JNIEnv* env, Class listenerInterface, Action callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        return CreateProxyCore(env, listenerInterface, (JNIEnv* e, jobject method, jobjectArray args) =>
        {
            callback();
            return default;
        });
    }

    public static JavaProxy CreateProxy<TResult>(JNIEnv* env, Class listenerInterface, Func<TResult> callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        return CreateProxyCore(env, listenerInterface, (JNIEnv* e, jobject method, jobjectArray args) =>
        {
            TResult result = callback();
            return BoxResult(e, result);
        });
    }

    public static JavaProxy CreateProxy<T1>(JNIEnv* env, Class listenerInterface, Action<T1> callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        return CreateProxyCore(env, listenerInterface, (JNIEnv* e, jobject method, jobjectArray args) =>
        {
            T1 arg0 = ConvertArgument<T1>(e, GetArgument(e, args, 0));
            try
            {
                callback(arg0);
                return default;
            }
            finally
            {
                DisposeArg(arg0);
            }
        });
    }

    public static JavaProxy CreateProxy<T1, TResult>(JNIEnv* env, Class listenerInterface, Func<T1, TResult> callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        return CreateProxyCore(env, listenerInterface, (JNIEnv* e, jobject method, jobjectArray args) =>
        {
            T1 arg0 = ConvertArgument<T1>(e, GetArgument(e, args, 0));
            try
            {
                TResult result = callback(arg0);
                return BoxResult(e, result);
            }
            finally
            {
                DisposeArg(arg0);
            }
        });
    }

    public static JavaProxy CreateProxy<T1, T2>(JNIEnv* env, Class listenerInterface, Action<T1, T2> callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        return CreateProxyCore(env, listenerInterface, (JNIEnv* e, jobject method, jobjectArray args) =>
        {
            T1 arg0 = ConvertArgument<T1>(e, GetArgument(e, args, 0));
            T2 arg1 = ConvertArgument<T2>(e, GetArgument(e, args, 1));
            try
            {
                callback(arg0, arg1);
                return default;
            }
            finally
            {
                DisposeArg(arg0);
                DisposeArg(arg1);
            }
        });
    }

    public static JavaProxy CreateProxy<T1, T2, TResult>(JNIEnv* env, Class listenerInterface, Func<T1, T2, TResult> callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        return CreateProxyCore(env, listenerInterface, (JNIEnv* e, jobject method, jobjectArray args) =>
        {
            T1 arg0 = ConvertArgument<T1>(e, GetArgument(e, args, 0));
            T2 arg1 = ConvertArgument<T2>(e, GetArgument(e, args, 1));
            try
            {
                TResult result = callback(arg0, arg1);
                return BoxResult(e, result);
            }
            finally
            {
                DisposeArg(arg0);
                DisposeArg(arg1);
            }
        });
    }

    public static JavaProxy CreateProxy<T1, T2, T3>(JNIEnv* env, Class listenerInterface, Action<T1, T2, T3> callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        return CreateProxyCore(env, listenerInterface, (JNIEnv* e, jobject method, jobjectArray args) =>
        {
            T1 arg0 = ConvertArgument<T1>(e, GetArgument(e, args, 0));
            T2 arg1 = ConvertArgument<T2>(e, GetArgument(e, args, 1));
            T3 arg2 = ConvertArgument<T3>(e, GetArgument(e, args, 2));
            try
            {
                callback(arg0, arg1, arg2);
                return default;
            }
            finally
            {
                DisposeArg(arg0);
                DisposeArg(arg1);
                DisposeArg(arg2);
            }
        });
    }

    public static JavaProxy CreateProxy<T1, T2, T3, TResult>(JNIEnv* env, Class listenerInterface, Func<T1, T2, T3, TResult> callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        return CreateProxyCore(env, listenerInterface, (JNIEnv* e, jobject method, jobjectArray args) =>
        {
            T1 arg0 = ConvertArgument<T1>(e, GetArgument(e, args, 0));
            T2 arg1 = ConvertArgument<T2>(e, GetArgument(e, args, 1));
            T3 arg2 = ConvertArgument<T3>(e, GetArgument(e, args, 2));
            try
            {
                TResult result = callback(arg0, arg1, arg2);
                return BoxResult(e, result);
            }
            finally
            {
                DisposeArg(arg0);
                DisposeArg(arg1);
                DisposeArg(arg2);
            }
        });
    }

    public static JavaProxy CreateProxy<T1, T2, T3, T4>(JNIEnv* env, Class listenerInterface, Action<T1, T2, T3, T4> callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        return CreateProxyCore(env, listenerInterface, (JNIEnv* e, jobject method, jobjectArray args) =>
        {
            T1 arg0 = ConvertArgument<T1>(e, GetArgument(e, args, 0));
            T2 arg1 = ConvertArgument<T2>(e, GetArgument(e, args, 1));
            T3 arg2 = ConvertArgument<T3>(e, GetArgument(e, args, 2));
            T4 arg3 = ConvertArgument<T4>(e, GetArgument(e, args, 3));
            try
            {
                callback(arg0, arg1, arg2, arg3);
                return default;
            }
            finally
            {
                DisposeArg(arg0);
                DisposeArg(arg1);
                DisposeArg(arg2);
                DisposeArg(arg3);
            }
        });
    }

    public static JavaProxy CreateProxy<T1, T2, T3, T4, TResult>(JNIEnv* env, Class listenerInterface, Func<T1, T2, T3, T4, TResult> callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        return CreateProxyCore(env, listenerInterface, (JNIEnv* e, jobject method, jobjectArray args) =>
        {
            T1 arg0 = ConvertArgument<T1>(e, GetArgument(e, args, 0));
            T2 arg1 = ConvertArgument<T2>(e, GetArgument(e, args, 1));
            T3 arg2 = ConvertArgument<T3>(e, GetArgument(e, args, 2));
            T4 arg3 = ConvertArgument<T4>(e, GetArgument(e, args, 3));
            try
            {
                TResult result = callback(arg0, arg1, arg2, arg3);
                return BoxResult(e, result);
            }
            finally
            {
                DisposeArg(arg0);
                DisposeArg(arg1);
                DisposeArg(arg2);
                DisposeArg(arg3);
            }
        });
    }

    public static JavaProxy CreateProxy<T1, T2, T3, T4, T5>(JNIEnv* env, Class listenerInterface, Action<T1, T2, T3, T4, T5> callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        return CreateProxyCore(env, listenerInterface, (JNIEnv* e, jobject method, jobjectArray args) =>
        {
            T1 arg0 = ConvertArgument<T1>(e, GetArgument(e, args, 0));
            T2 arg1 = ConvertArgument<T2>(e, GetArgument(e, args, 1));
            T3 arg2 = ConvertArgument<T3>(e, GetArgument(e, args, 2));
            T4 arg3 = ConvertArgument<T4>(e, GetArgument(e, args, 3));
            T5 arg4 = ConvertArgument<T5>(e, GetArgument(e, args, 4));
            try
            {
                callback(arg0, arg1, arg2, arg3, arg4);
                return default;
            }
            finally
            {
                DisposeArg(arg0);
                DisposeArg(arg1);
                DisposeArg(arg2);
                DisposeArg(arg3);
                DisposeArg(arg4);
            }
        });
    }

    public static JavaProxy CreateProxy<T1, T2, T3, T4, T5, TResult>(JNIEnv* env, Class listenerInterface, Func<T1, T2, T3, T4, T5, TResult> callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        return CreateProxyCore(env, listenerInterface, (JNIEnv* e, jobject method, jobjectArray args) =>
        {
            T1 arg0 = ConvertArgument<T1>(e, GetArgument(e, args, 0));
            T2 arg1 = ConvertArgument<T2>(e, GetArgument(e, args, 1));
            T3 arg2 = ConvertArgument<T3>(e, GetArgument(e, args, 2));
            T4 arg3 = ConvertArgument<T4>(e, GetArgument(e, args, 3));
            T5 arg4 = ConvertArgument<T5>(e, GetArgument(e, args, 4));
            try
            {
                TResult result = callback(arg0, arg1, arg2, arg3, arg4);
                return BoxResult(e, result);
            }
            finally
            {
                DisposeArg(arg0);
                DisposeArg(arg1);
                DisposeArg(arg2);
                DisposeArg(arg3);
                DisposeArg(arg4);
            }
        });
    }

    public static JavaProxy CreateProxy<T1, T2, T3, T4, T5, T6>(JNIEnv* env, Class listenerInterface, Action<T1, T2, T3, T4, T5, T6> callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        return CreateProxyCore(env, listenerInterface, (JNIEnv* e, jobject method, jobjectArray args) =>
        {
            T1 arg0 = ConvertArgument<T1>(e, GetArgument(e, args, 0));
            T2 arg1 = ConvertArgument<T2>(e, GetArgument(e, args, 1));
            T3 arg2 = ConvertArgument<T3>(e, GetArgument(e, args, 2));
            T4 arg3 = ConvertArgument<T4>(e, GetArgument(e, args, 3));
            T5 arg4 = ConvertArgument<T5>(e, GetArgument(e, args, 4));
            T6 arg5 = ConvertArgument<T6>(e, GetArgument(e, args, 5));
            try
            {
                callback(arg0, arg1, arg2, arg3, arg4, arg5);
                return default;
            }
            finally
            {
                DisposeArg(arg0);
                DisposeArg(arg1);
                DisposeArg(arg2);
                DisposeArg(arg3);
                DisposeArg(arg4);
                DisposeArg(arg5);
            }
        });
    }

    public static JavaProxy CreateProxy<T1, T2, T3, T4, T5, T6, TResult>(JNIEnv* env, Class listenerInterface, Func<T1, T2, T3, T4, T5, T6, TResult> callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        return CreateProxyCore(env, listenerInterface, (JNIEnv* e, jobject method, jobjectArray args) =>
        {
            T1 arg0 = ConvertArgument<T1>(e, GetArgument(e, args, 0));
            T2 arg1 = ConvertArgument<T2>(e, GetArgument(e, args, 1));
            T3 arg2 = ConvertArgument<T3>(e, GetArgument(e, args, 2));
            T4 arg3 = ConvertArgument<T4>(e, GetArgument(e, args, 3));
            T5 arg4 = ConvertArgument<T5>(e, GetArgument(e, args, 4));
            T6 arg5 = ConvertArgument<T6>(e, GetArgument(e, args, 5));
            try
            {
                TResult result = callback(arg0, arg1, arg2, arg3, arg4, arg5);
                return BoxResult(e, result);
            }
            finally
            {
                DisposeArg(arg0);
                DisposeArg(arg1);
                DisposeArg(arg2);
                DisposeArg(arg3);
                DisposeArg(arg4);
                DisposeArg(arg5);
            }
        });
    }

    public static JavaProxy CreateProxy<T1, T2, T3, T4, T5, T6, T7>(JNIEnv* env, Class listenerInterface, Action<T1, T2, T3, T4, T5, T6, T7> callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        return CreateProxyCore(env, listenerInterface, (JNIEnv* e, jobject method, jobjectArray args) =>
        {
            T1 arg0 = ConvertArgument<T1>(e, GetArgument(e, args, 0));
            T2 arg1 = ConvertArgument<T2>(e, GetArgument(e, args, 1));
            T3 arg2 = ConvertArgument<T3>(e, GetArgument(e, args, 2));
            T4 arg3 = ConvertArgument<T4>(e, GetArgument(e, args, 3));
            T5 arg4 = ConvertArgument<T5>(e, GetArgument(e, args, 4));
            T6 arg5 = ConvertArgument<T6>(e, GetArgument(e, args, 5));
            T7 arg6 = ConvertArgument<T7>(e, GetArgument(e, args, 6));
            try
            {
                callback(arg0, arg1, arg2, arg3, arg4, arg5, arg6);
                return default;
            }
            finally
            {
                DisposeArg(arg0);
                DisposeArg(arg1);
                DisposeArg(arg2);
                DisposeArg(arg3);
                DisposeArg(arg4);
                DisposeArg(arg5);
                DisposeArg(arg6);
            }
        });
    }

    public static JavaProxy CreateProxy<T1, T2, T3, T4, T5, T6, T7, TResult>(JNIEnv* env, Class listenerInterface, Func<T1, T2, T3, T4, T5, T6, T7, TResult> callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        return CreateProxyCore(env, listenerInterface, (JNIEnv* e, jobject method, jobjectArray args) =>
        {
            T1 arg0 = ConvertArgument<T1>(e, GetArgument(e, args, 0));
            T2 arg1 = ConvertArgument<T2>(e, GetArgument(e, args, 1));
            T3 arg2 = ConvertArgument<T3>(e, GetArgument(e, args, 2));
            T4 arg3 = ConvertArgument<T4>(e, GetArgument(e, args, 3));
            T5 arg4 = ConvertArgument<T5>(e, GetArgument(e, args, 4));
            T6 arg5 = ConvertArgument<T6>(e, GetArgument(e, args, 5));
            T7 arg6 = ConvertArgument<T7>(e, GetArgument(e, args, 6));
            try
            {
                TResult result = callback(arg0, arg1, arg2, arg3, arg4, arg5, arg6);
                return BoxResult(e, result);
            }
            finally
            {
                DisposeArg(arg0);
                DisposeArg(arg1);
                DisposeArg(arg2);
                DisposeArg(arg3);
                DisposeArg(arg4);
                DisposeArg(arg5);
                DisposeArg(arg6);
            }
        });
    }

    public static JavaProxy CreateProxy<T1, T2, T3, T4, T5, T6, T7, T8>(JNIEnv* env, Class listenerInterface, Action<T1, T2, T3, T4, T5, T6, T7, T8> callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        return CreateProxyCore(env, listenerInterface, (JNIEnv* e, jobject method, jobjectArray args) =>
        {
            T1 arg0 = ConvertArgument<T1>(e, GetArgument(e, args, 0));
            T2 arg1 = ConvertArgument<T2>(e, GetArgument(e, args, 1));
            T3 arg2 = ConvertArgument<T3>(e, GetArgument(e, args, 2));
            T4 arg3 = ConvertArgument<T4>(e, GetArgument(e, args, 3));
            T5 arg4 = ConvertArgument<T5>(e, GetArgument(e, args, 4));
            T6 arg5 = ConvertArgument<T6>(e, GetArgument(e, args, 5));
            T7 arg6 = ConvertArgument<T7>(e, GetArgument(e, args, 6));
            T8 arg7 = ConvertArgument<T8>(e, GetArgument(e, args, 7));
            try
            {
                callback(arg0, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
                return default;
            }
            finally
            {
                DisposeArg(arg0);
                DisposeArg(arg1);
                DisposeArg(arg2);
                DisposeArg(arg3);
                DisposeArg(arg4);
                DisposeArg(arg5);
                DisposeArg(arg6);
                DisposeArg(arg7);
            }
        });
    }

    public static JavaProxy CreateProxy<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(JNIEnv* env, Class listenerInterface, Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult> callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        return CreateProxyCore(env, listenerInterface, (JNIEnv* e, jobject method, jobjectArray args) =>
        {
            T1 arg0 = ConvertArgument<T1>(e, GetArgument(e, args, 0));
            T2 arg1 = ConvertArgument<T2>(e, GetArgument(e, args, 1));
            T3 arg2 = ConvertArgument<T3>(e, GetArgument(e, args, 2));
            T4 arg3 = ConvertArgument<T4>(e, GetArgument(e, args, 3));
            T5 arg4 = ConvertArgument<T5>(e, GetArgument(e, args, 4));
            T6 arg5 = ConvertArgument<T6>(e, GetArgument(e, args, 5));
            T7 arg6 = ConvertArgument<T7>(e, GetArgument(e, args, 6));
            T8 arg7 = ConvertArgument<T8>(e, GetArgument(e, args, 7));
            try
            {
                TResult result = callback(arg0, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
                return BoxResult(e, result);
            }
            finally
            {
                DisposeArg(arg0);
                DisposeArg(arg1);
                DisposeArg(arg2);
                DisposeArg(arg3);
                DisposeArg(arg4);
                DisposeArg(arg5);
                DisposeArg(arg6);
                DisposeArg(arg7);
            }
        });
    }
}
