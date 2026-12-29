using EHVN.ZaloXposedCS.Translations;
using EHVN.ZaloXposedCS.Utilities;
using System.Collections.Generic;

namespace EHVN.ZaloXposedCS.SettingsMenu;

internal sealed class ListSelectionSettingFeature<T> : SettingFeature
{
    internal class Selection<T2>(string titleKey, T2 value)
    {
        public string GetTitle() => S.Tr(titleKey);
        public T2 GetValue() => value;
    }

    string configKey;
    List<Selection<T>> selections;
    int index = -1;

    public ListSelectionSettingFeature(string keyTitle, string keyDesc, string configKey, List<Selection<T>> selections) : base(keyTitle, keyDesc, FeatureConfigType.LIST)
    {
        this.configKey = configKey;
        this.selections = selections;
        setOnLoadListener((item, context) =>
        {
            T? savedValue = Config.Get<T>(configKey, default);
            for (int i = 0; i < selections.Count; i++)
            {
                Selection<T> selection = selections[i];
                T value = selection.GetValue();
                if (!Equals(value, savedValue))
                    continue;
                currentState = selection;
                index = i;
                break;
            }
            if (currentState == null && selections.Count != 0)
            {
                currentState = selections[0];
                index = 0;
            }
        });
    }

    public void Select(int newIndex)
    {
        if (newIndex < 0 || newIndex >= selections.Count)
            return;
        index = newIndex;
        currentState = selections[index];
        Config.Set(configKey, ((Selection<T>)currentState).GetValue());
    }

    public List<Selection<T>> GetSelections() => selections;
    public int GetSelectedIndex() => index;
    public Selection<T> GetSelected() => selections[index];
    public string GetSelectedTitle() => GetSelected().GetTitle();
    public object? GetSelectedValue() => GetSelected().GetValue();
}
