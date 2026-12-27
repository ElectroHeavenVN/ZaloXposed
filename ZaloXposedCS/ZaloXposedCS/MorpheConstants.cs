using EHVN.ZaloXposedCS.Utilities;
using System.Runtime.InteropServices;

namespace EHVN.ZaloXposedCS;

internal static partial class MorpheConstants
{
    private const string MODULE_NAME = "ZaloXposed";
    private const string MORPHE_MODULE_NAME = "ZaloMorphe";

    [LibraryImport("libZaloXposedNative.so")]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool IsPatchedByMorphe();

    public static string getModuleName()
    {
        return IsPatchedByMorphe() ? MORPHE_MODULE_NAME : MODULE_NAME;
    }

    /// <summary>
    /// Enable MicroG on root mode (non-root mode always use MicroG)
    /// </summary>
    public static bool IsEnableMicroG()
    {
        if (IsPatchedByMorphe())
            return true;
        return Config.GetEnableMicroG();
    }
}
