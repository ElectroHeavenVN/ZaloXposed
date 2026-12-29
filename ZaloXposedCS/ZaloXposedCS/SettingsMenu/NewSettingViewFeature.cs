namespace EHVN.ZaloXposedCS.SettingsMenu;

internal class NewSettingViewFeature(string keyTitle, string keyDesc, string configKey) : SettingFeature(keyTitle, keyDesc, FeatureConfigType.NEW_SETTING_VIEW)
{
    string configKey = configKey;
}