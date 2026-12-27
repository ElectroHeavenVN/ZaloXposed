using System.Runtime.InteropServices;

namespace EHVN.ZaloXposedCS.JavaNativeBridge;

[StructLayout(LayoutKind.Sequential)]
public unsafe struct JNINativeMethod
{
    public byte* name;
    public byte* signature;
    public void* fnPtr;
}