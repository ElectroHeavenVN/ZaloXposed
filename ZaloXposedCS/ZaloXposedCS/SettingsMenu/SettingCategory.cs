using EHVN.ZaloXposedCS.Translations;
using System.Collections.Generic;

namespace EHVN.ZaloXposedCS.SettingsMenu;

internal sealed class SettingCategory(string titleKey, string descKey, List<SettingSubCategory> subCategories) : ISettingItem
{
    public List<SettingSubCategory> getSubCategories() => subCategories;

    public string getTitle() => S.Tr(titleKey);

    public string getDescription() => S.Tr(descKey);
}
