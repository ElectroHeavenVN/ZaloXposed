namespace EHVN.ZaloXposedCS.SettingsMenu;

internal class SwitchSettingFeature(string keyTitle, string keyDesc, string configKey, bool? defaultValue = null) : BooleanSettingFeature(keyTitle, keyDesc, configKey, FeatureConfigType.SWITCH, defaultValue)
{
}
