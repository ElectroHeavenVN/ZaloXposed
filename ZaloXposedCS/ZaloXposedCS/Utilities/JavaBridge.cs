using EHVN.ZaloXposedCS.JavaWrapper.android.content;

namespace EHVN.ZaloXposedCS.Utilities;

internal static class JavaBridge
{
    //TODO: call Java
    internal static bool GetCanEnableChatHead()
    {
        //Build.VERSION.SDK_INT > Build.VERSION_CODES.Q
        return true;
    }

    //TODO: call Java Utils::RestartApp(Context context) method
    internal static void RestartApp(Context context)
    {
    }
}
