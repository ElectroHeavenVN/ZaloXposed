using System.Runtime.InteropServices;

namespace EHVN.ZaloXposedCS.JavaNativeBridge;

[StructLayout(LayoutKind.Sequential)]
public unsafe struct JNIInvokeInterface
{
    public void* reserved0;
    public void* reserved1;
    public void* reserved2;

    public delegate* unmanaged<JavaVM*, int> DestroyJavaVM;
    public delegate* unmanaged<JavaVM*, JNIEnv**, void*, int> AttachCurrentThread;
    public delegate* unmanaged<JavaVM*, int> DetachCurrentThread;
    public delegate* unmanaged<JavaVM*, void**, int, int> GetEnv;
    public delegate* unmanaged<JavaVM*, JNIEnv**, void*, int> AttachCurrentThreadAsDaemon;
}