package io.github.electroheavenvn.zaloxposed.settingsmenu;

import android.app.Activity;
import android.content.Context;
import android.content.ContextWrapper;
import android.content.Intent;
import android.net.Uri;
import android.text.TextUtils;

import io.github.electroheavenvn.zaloxposed.utilities.Logger;

public final class OpenExternalLinkFeature extends SettingFeature
{
    private final String link;

    public OpenExternalLinkFeature(String keyTitle, String keyDesc, String link)
    {
        super(keyTitle, keyDesc, FeatureConfigType.OPEN_LINK);
        this.link = link;
        setOnOptionClickedListener((item, context) -> openLink(context));
    }

    private void openLink(Context context)
    {
        if (context == null || TextUtils.isEmpty(link))
            return;
        try
        {
            Intent intent = new Intent(Intent.ACTION_VIEW, Uri.parse(link));
            Activity activity = unwrapActivity(context);
            if (activity != null)
                activity.startActivity(intent);
            else
            {
                intent.addFlags(Intent.FLAG_ACTIVITY_NEW_TASK);
                context.startActivity(intent);
            }
        }
        catch (Exception e) { Logger.e(e); }
    }

    private static Activity unwrapActivity(Context context)
    {
        if (context instanceof Activity activity)
            return activity;
        if (context instanceof ContextWrapper wrapper)
            return unwrapActivity(wrapper.getBaseContext());
        return null;
    }
}