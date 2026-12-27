using System.Runtime.InteropServices;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;

namespace EHVN.ZaloXposedCS.JavaNativeBridge;

[StructLayout(LayoutKind.Sequential)]
public unsafe struct JavaVM
{
    public JNIInvokeInterface* functions;

    public int DestroyJavaVM()
    {
        fixed (JavaVM* vm = &this)
        {
            JniNullCheck.ThrowIfNull(vm);
            JniNullCheck.ThrowIfNullFn(vm->functions->DestroyJavaVM, nameof(DestroyJavaVM));
            return vm->functions->DestroyJavaVM(vm);
        }
    }

    public int AttachCurrentThread(JNIEnv** p_env, void* thr_args)
    {
        fixed (JavaVM* vm = &this)
        {
            JniNullCheck.ThrowIfNull(vm);
            JniNullCheck.ThrowIfNullFn(vm->functions->AttachCurrentThread, nameof(AttachCurrentThread));
            JniNullCheck.ThrowIfNull(p_env, nameof(p_env));
            return vm->functions->AttachCurrentThread(vm, p_env, thr_args);
        }
    }

    public int DetachCurrentThread()
    {
        fixed (JavaVM* vm = &this)
        {
            JniNullCheck.ThrowIfNull(vm);
            JniNullCheck.ThrowIfNullFn(vm->functions->DetachCurrentThread, nameof(DetachCurrentThread));
            return vm->functions->DetachCurrentThread(vm);
        }
    }

    public int GetEnv(void** env, int version)
    {
        fixed (JavaVM* vm = &this)
        {
            JniNullCheck.ThrowIfNull(vm);
            JniNullCheck.ThrowIfNullFn(vm->functions->GetEnv, nameof(GetEnv));
            JniNullCheck.ThrowIfNull(env, nameof(env));
            return vm->functions->GetEnv(vm, env, version);
        }
    }

    public int AttachCurrentThreadAsDaemon(JNIEnv** p_env, void* thr_args)
    {
        fixed (JavaVM* vm = &this)
        {
            JniNullCheck.ThrowIfNull(vm);
            JniNullCheck.ThrowIfNullFn(vm->functions->AttachCurrentThreadAsDaemon, nameof(AttachCurrentThreadAsDaemon));
            JniNullCheck.ThrowIfNull(p_env, nameof(p_env));
            return vm->functions->AttachCurrentThreadAsDaemon(vm, p_env, thr_args);
        }
    }
}
