using EHVN.ZaloXposedCS.JavaWrapper.android.content;
using System;

namespace EHVN.ZaloXposedCS.SettingsMenu;

internal class OptionSettingFeature : SettingFeature
{
    public OptionSettingFeature(string keyTitle, string keyDesc, Action<SettingFeature, Context> listener) : base(keyTitle, keyDesc, FeatureConfigType.OPTION)
    {
        setOnOptionClickedListener(listener);
    }
}