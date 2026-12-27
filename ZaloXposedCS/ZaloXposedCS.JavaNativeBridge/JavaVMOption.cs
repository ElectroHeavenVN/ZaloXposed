using System.Runtime.InteropServices;

namespace EHVN.ZaloXposedCS.JavaNativeBridge;

[StructLayout(LayoutKind.Sequential)]
public unsafe struct JavaVMOption
{
    public byte* optionString;
    public void* extraInfo;
}