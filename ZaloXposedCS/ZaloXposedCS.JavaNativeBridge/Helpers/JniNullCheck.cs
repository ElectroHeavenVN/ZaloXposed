using System;
using System.Runtime.CompilerServices;

namespace EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;

internal static unsafe class JniNullCheck
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfNull(JNIEnv* env)
    {
        if (env == null)
            throw new ArgumentNullException(nameof(env));
        if (env->functions == null)
            throw new ArgumentNullException(nameof(JNIEnv.functions), "JNIEnv.functions is null.");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfNull(JavaVM* vm)
    {
        if (vm == null)
            throw new ArgumentNullException(nameof(vm));
        if (vm->functions == null)
            throw new ArgumentNullException(nameof(JavaVM.functions), "JavaVM.functions is null.");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfNullFn(void* fnPtr, string fnName)
    {
        if (fnPtr == null)
            throw new MissingMethodException($"JNI function '{fnName}' is null.");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfNull(jobject value, string paramName)
    {
        if (value.IsNull)
            throw new ArgumentNullException(paramName);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfNull(jclass value, string paramName)
    {
        if (value.IsNull)
            throw new ArgumentNullException(paramName);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfNull(jstring value, string paramName)
    {
        if (value.IsNull)
            throw new ArgumentNullException(paramName);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfNull(jthrowable value, string paramName)
    {
        if (value.IsNull)
            throw new ArgumentNullException(paramName);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfNull(jarray value, string paramName)
    {
        if (value.IsNull)
            throw new ArgumentNullException(paramName);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfNull(jobjectArray value, string paramName)
    {
        if (value.IsNull)
            throw new ArgumentNullException(paramName);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfNull(jbooleanArray value, string paramName)
    {
        if (value.IsNull)
            throw new ArgumentNullException(paramName);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfNull(jbyteArray value, string paramName)
    {
        if (value.IsNull)
            throw new ArgumentNullException(paramName);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfNull(jcharArray value, string paramName)
    {
        if (value.IsNull)
            throw new ArgumentNullException(paramName);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfNull(jshortArray value, string paramName)
    {
        if (value.IsNull)
            throw new ArgumentNullException(paramName);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfNull(jintArray value, string paramName)
    {
        if (value.IsNull)
            throw new ArgumentNullException(paramName);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfNull(jlongArray value, string paramName)
    {
        if (value.IsNull)
            throw new ArgumentNullException(paramName);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfNull(jfloatArray value, string paramName)
    {
        if (value.IsNull)
            throw new ArgumentNullException(paramName);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfNull(jdoubleArray value, string paramName)
    {
        if (value.IsNull)
            throw new ArgumentNullException(paramName);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfNull(jmethodID value, string paramName)
    {
        if (value.IsNull)
            throw new ArgumentNullException(paramName);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfNull(jfieldID value, string paramName)
    {
        if (value.IsNull)
            throw new ArgumentNullException(paramName);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfNull(void* value, string paramName)
    {
        if (value == null)
            throw new ArgumentNullException(paramName);
    }
}
