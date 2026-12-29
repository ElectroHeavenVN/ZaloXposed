using EHVN.ZaloXposedCS.JavaWrapper.android.content;
using System;

namespace EHVN.ZaloXposedCS.SettingsMenu;

internal sealed class Button : SettingFeature
{
    public Button(string key, Action<SettingFeature, Context> listener) : base(key, "", FeatureConfigType.BUTTON)
    {
        setOnOptionClickedListener(listener);
    }
}
