package io.github.electroheavenvn.zaloxposed.settingsmenu;

public class NewSettingViewFeature extends SettingFeature
{
    private final String configKey;

    public NewSettingViewFeature(String keyTitle, String keyDesc, String configKey)
    {
        super(keyTitle, keyDesc, FeatureConfigType.NEW_SETTING_VIEW);
        this.configKey = configKey;
    }
}