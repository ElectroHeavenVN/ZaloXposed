namespace EHVN.ZaloXposedCS.SettingsMenu;

internal sealed class CheckboxSettingFeature(string keyTitle, string keyDesc, string configKey, bool? defaultValue = null) : BooleanSettingFeature(keyTitle, keyDesc, configKey, FeatureConfigType.CHECKBOX, defaultValue)
{
}
