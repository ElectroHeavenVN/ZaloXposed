using EHVN.ZaloXposedCS.Utilities;
using System.Numerics;

namespace EHVN.ZaloXposedCS.SettingsMenu;

internal sealed class NumberSettingFeature<T> : SettingFeature where T : INumber<T>
{
    string configKey;

    public NumberSettingFeature(string keyTitle, string keyDesc, string configKey, T? defaultValue = default) : base(keyTitle, keyDesc, FeatureConfigType.NUMBER)
    {
        currentState = defaultValue ?? T.Zero;
        this.configKey = configKey;
        setOnLoadListener((item, context) =>
        {
            object value = Config.Get(configKey, false);
            if (value is T)
                currentState = value;
        });
        setOnFieldValueChangedListener((item, context, fieldValue) =>
        {
            Config.Set(configKey, fieldValue);
            currentState = fieldValue;
        });
    }
}