using EHVN.ZaloXposedCS.Translations;
using System;

namespace EHVN.ZaloXposedCS.SettingsMenu;

internal sealed class TextLabel : SettingFeature
{
    Func<string> textProvider;
    bool centered;
    string text = "";

    public TextLabel(Func<string> textProvider) : this(textProvider, false) { }

    public TextLabel(Func<string> textProvider, bool centered) : base("", "", FeatureConfigType.TEXT)
    {
        this.textProvider = textProvider;
        this.centered = centered;
        setOnLoadListener((item, context) => refresh());
        refresh();
    }

    public TextLabel(string translationKey, bool centered) : this(() => S.Tr(translationKey), centered) { }

    public override string getTitle() => text;

    public bool isCentered() => centered;

    void refresh()
    {
        try
        {
            text = textProvider == null ? "" : textProvider();
        }
        catch
        {
            text = "";
        }
    }
}