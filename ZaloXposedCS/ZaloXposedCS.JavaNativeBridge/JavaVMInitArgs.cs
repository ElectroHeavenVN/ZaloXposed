using System.Runtime.InteropServices;

namespace EHVN.ZaloXposedCS.JavaNativeBridge;

[StructLayout(LayoutKind.Sequential)]
public unsafe struct JavaVMInitArgs
{
    public int version;
    public int nOptions;
    public JavaVMOption* options;
    [MarshalAs(UnmanagedType.U1)]
    public bool ignoreUnrecognized;
}