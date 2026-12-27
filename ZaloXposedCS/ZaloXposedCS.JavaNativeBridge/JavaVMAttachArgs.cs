using System.Runtime.InteropServices;

namespace EHVN.ZaloXposedCS.JavaNativeBridge;

[StructLayout(LayoutKind.Sequential)]
public unsafe struct JavaVMAttachArgs
{
    public int version;
    public byte* name;       // modified UTF-8
    public jobject group;
}