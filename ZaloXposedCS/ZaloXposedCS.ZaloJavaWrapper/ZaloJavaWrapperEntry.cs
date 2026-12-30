using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;

namespace EHVN.ZaloXposedCS.ZaloJavaWrapper;

public static class ZaloJavaWrapperEntry
{
    public static unsafe void Load(JNIEnv* env, ClassLoader classLoader)
    {
        com.zing.zalocore.CoreUtility.Load(env, classLoader);
        com.zing.zalo.ui.settings.widget.ListItemSetting.Load(env, classLoader);
        com.zing.zalo.zdesign.component.Button.Load(env, classLoader);
    }
}
