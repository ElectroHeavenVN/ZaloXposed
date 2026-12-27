using EHVN.ZaloXposedCS.JavaNativeBridge;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace EHVN.ZaloXposedCS;

internal static unsafe class ZaloXposedCSMain
{
    public static JavaVM* VM;

    [UnmanagedCallersOnly(EntryPoint = "JNI_OnLoad", CallConvs = [typeof(CallConvCdecl)])]
    public static int OnLoad(JavaVM* vm, void* reserved)
    {
        VM = vm;
        return JNI.JNI_VERSION_1_6;
    }

    [UnmanagedCallersOnly(EntryPoint = "JNI_OnUnload", CallConvs = [typeof(CallConvCdecl)])]
    public static void OnUnload(JavaVM* vm, void* reserved) => VM = null;
}
