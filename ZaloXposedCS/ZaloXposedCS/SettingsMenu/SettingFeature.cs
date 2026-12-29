using EHVN.ZaloXposedCS.JavaWrapper.android.content;
using EHVN.ZaloXposedCS.JavaWrapper.android.widget;
using EHVN.ZaloXposedCS.Translations;
using System;

namespace EHVN.ZaloXposedCS.SettingsMenu;

/// <summary>
/// Represent a ListItemSetting (has title, description, and an optional switch / state string) in the ZaloXposed settings menu./// </summary>
internal class SettingFeature(string keyTitle, string keyDesc, FeatureConfigType configType) : ISettingItem
{
    protected object? currentState = null;
    bool isEnabled = true;
    Action<SettingFeature, LinearLayout>? onAddAdditionalViews;
    Action<SettingFeature, Context, bool>? onCheckedChanged;
    Action<SettingFeature, Context>? onOptionClicked;
    Action<SettingFeature, Context>? onLoad;
    Action<SettingFeature, Context, object>? onFieldValueChanged;

    public virtual string getTitle() => S.Tr(keyTitle);
    public virtual string getDescription() => S.Tr(keyDesc);
    public FeatureConfigType getConfigType() => configType;
    public object? getCurrentState() => currentState;
    public bool getEnabled() => isEnabled;

    public SettingFeature setOnAddAdditionalViewsListener(Action<SettingFeature, LinearLayout> listener)
    {
        onAddAdditionalViews = listener;
        return this;
    }

    public SettingFeature setEnabled(bool value)
    {
        isEnabled = value;
        return this;
    }

    public SettingFeature setOnCheckedChangedListener(Action<SettingFeature, Context, bool> listener)
    {
        onCheckedChanged = listener;
        return this;
    }

    public SettingFeature setOnFieldValueChangedListener(Action<SettingFeature, Context, object> listener)
    {
        onFieldValueChanged = listener;
        return this;
    }

    public SettingFeature setOnOptionClickedListener(Action<SettingFeature, Context> listener)
    {
        onOptionClicked = listener;
        return this;
    }

    public SettingFeature setOnLoadListener(Action<SettingFeature, Context> listener)
    {
        onLoad = listener;
        return this;
    }

    public void OnAddAdditionalViews(LinearLayout layout) => onAddAdditionalViews?.Invoke(this, layout);

    public void OnCheckedChanged(Context context, bool value) => onCheckedChanged?.Invoke(this, context, value);

    public void OnOptionClicked(Context context) => onOptionClicked?.Invoke(this, context);

    public void OnFieldValueChanged(Context context, object fieldValue) => onFieldValueChanged?.Invoke(this, context, fieldValue);

    public void OnLoad(Context context) => onLoad?.Invoke(this, context);
}
