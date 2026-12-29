using EHVN.ZaloXposedCS.Utilities;

namespace EHVN.ZaloXposedCS.SettingsMenu;

internal class BooleanSettingFeature : SettingFeature
{
    string configKey;

    public BooleanSettingFeature(string keyTitle, string keyDesc, string configKey, FeatureConfigType configType, bool? defaultValue = null) : base(keyTitle, keyDesc, configType)
    {
        this.configKey = configKey;
        setOnLoadListener((item, context) =>
        {
            object value = Config.Get(configKey, false);
            if (value != null && value is bool)
                currentState = value;
            else
                currentState = defaultValue ?? false;
        });
        setOnCheckedChangedListener((item, context, value) =>
        {
            Config.Set(configKey, value);
            currentState = value;
        });
    }
}