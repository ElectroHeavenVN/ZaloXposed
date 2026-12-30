using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaWrapper;
using EHVN.ZaloXposedCS.Logger;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace EHVN.ZaloXposedCS;

[SuppressMessage("Style", "IDE0060:Remove unused parameter", Justification = "Exported methods must match the expected signature.")]
public static unsafe class Exports
{
    [UnmanagedCallersOnly(EntryPoint = "Java_io_github_electroheavenvn_zaloxposed_ZaloXposedModule_csOnPackageReady")]
    public static void Java_io_github_electroheavenvn_zaloxposed_ZaloXposedModule_csOnPackageReady(JNIEnv* env, jclass clazz)
    {
        try
        {
            ZaloXposedModule.OnPackageReady(env);
        }
        catch (Exception ex)
        {
            Log.E($"csOnPackageReady failed: {ex}");
        }
    }

    [UnmanagedCallersOnly(EntryPoint = "Java_io_github_electroheavenvn_zaloxposed_utilities_csharp_CSharpFunctionalInterfaceBridge_csInvoke")]
    public static jobject Java_io_github_electroheavenvn_zaloxposed_utilities_csharp_CSharpFunctionalInterfaceBridge_csInvoke(JNIEnv* env, jclass clazz, long callbackPtr, jobject method, jobjectArray args)
    {
        try
        {
            return CSharpFunctionalInterfaceBridge.Invoke(env, callbackPtr, method, args);
        }
        catch (Exception ex)
        {
            Log.E($"csInvoke failed: {ex}");
            ThrowJavaRuntimeException(env, "C# callback failed: " + ex.Message);
            return default;
        }
    }

    static void ThrowJavaRuntimeException(JNIEnv* env, string message)
    {
        if (env == null)
            return;
        try
        {
            if (env->ExceptionCheck())
                env->ExceptionClear();
            jclass exceptionClass = env->FindClass("java/lang/RuntimeException");
            if (!exceptionClass.IsNull)
                env->ThrowNew(exceptionClass, message);
        }
        catch { }
    }

    [UnmanagedCallersOnly(EntryPoint = "JNI_OnLoad", CallConvs = [typeof(CallConvCdecl)])]
    public static int JNI_OnLoad(JavaVM* vm, void* reserved)
    {
        ZaloXposedModule.VM = vm;
        return JNI.JNI_VERSION_1_6;
    }

    [UnmanagedCallersOnly(EntryPoint = "JNI_OnUnload", CallConvs = [typeof(CallConvCdecl)])]
    public static void JNI_OnUnload(JavaVM* vm, void* reserved) => ZaloXposedModule.VM = null;
}