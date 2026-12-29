using EHVN.ZaloXposedCS.Translations;
using System.Collections.Generic;

namespace EHVN.ZaloXposedCS.SettingsMenu;

internal sealed class SettingSubCategory(string key, List<SettingFeature> features) : ISettingItem
{
    public List<SettingFeature> getFeatures() => features;

    public string getTitle() => S.Tr(key);

    public string getDescription() => "";
}
