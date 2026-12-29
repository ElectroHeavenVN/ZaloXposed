namespace EHVN.ZaloXposedCS.SettingsMenu;

//TODO: Add more types if needed
public enum FeatureConfigType
{
    /// <summary>
    /// Click to fire events
    /// </summary>
    OPTION,

    /// <summary>
    /// Switch to enable/disable feature
    /// </summary>
    SWITCH,

    /// <summary>
    /// Checkbox to enable/disable feature    /// </summary>
    CHECKBOX,

    /// <summary>
    /// Field for entering numbers    /// </summary>
    NUMBER,

    /// <summary>
    /// A list of values    /// </summary>
    LIST,

    /// <summary>
    /// A button    /// </summary>
    BUTTON,

    /// <summary>
    /// Plain text line (no switch, no chevron, no click)    /// </summary>
    TEXT,

    /// <summary>
    /// Open a link in browser    /// </summary>
    OPEN_LINK,

    /// <summary>
    /// Open a new setting view(currently open a defaced SettingNotificationV2View),    /// </summary>
    
    /// <summary>
    /// only used by custom theme selection feature    /// </summary>
    NEW_SETTING_VIEW
}