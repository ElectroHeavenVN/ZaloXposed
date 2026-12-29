using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaWrapper.android.app;
using EHVN.ZaloXposedCS.JavaWrapper.android.content;
using EHVN.ZaloXposedCS.Logger;
using System;
using Uri = EHVN.ZaloXposedCS.JavaWrapper.android.net.Uri;

namespace EHVN.ZaloXposedCS.SettingsMenu;

internal sealed class OpenExternalLinkFeature : SettingFeature
{
    string link;

    public OpenExternalLinkFeature(string keyTitle, string keyDesc, string link) : base(keyTitle, keyDesc, FeatureConfigType.OPEN_LINK)
    {
        this.link = link;
        setOnOptionClickedListener((item, context) => OpenLink(context));
    }

    unsafe void OpenLink(Context context)
    {
        if (context == null || string.IsNullOrEmpty(link))
            return;
        try
        {
            JNIEnv* env = context.GetEnv();
            Intent intent = new Intent(env, Intent.ACTION_VIEW, Uri.parse(env, link));
            Activity? activity = UnwrapActivity(context);
            if (activity != null)
                activity.startActivity(intent);
            else
            {
                intent.addFlags(Intent.FLAG_ACTIVITY_NEW_TASK);
                context.startActivity(intent);
            }
        }
        catch (Exception e) { Log.E(e); }
    }

    static Activity? UnwrapActivity(Context? context)
    {
        if (context is Activity activity)
            return activity;
        if (context is ContextWrapper wrapper)
            return UnwrapActivity(wrapper.getBaseContext());
        return null;
    }
}