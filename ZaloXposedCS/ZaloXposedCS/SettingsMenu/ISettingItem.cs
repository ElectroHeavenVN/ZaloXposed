using System;
using System.Collections.Generic;
using System.Text;

namespace EHVN.ZaloXposedCS.SettingsMenu;

internal interface ISettingItem
{
    string getTitle();
    string getDescription();
}
