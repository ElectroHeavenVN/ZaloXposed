package io.github.electroheavenvn.zaloxposed.settingsmenu;

//TODO: Add more types if needed
public enum FeatureConfigType
{

    /**
     *  Click to fire events
     */
    OPTION,
    
    /**
     *  Switch to enable/disable feature
     */
    SWITCH,

    /**
     *  Checkbox to enable/disable feature
     */
    CHECKBOX,

    /**
     * Field for entering numbers
     */
    NUMBER,

    /**
     * A list of values
     */
    LIST,

    /**
     * A button
     */
    BUTTON,

    /**
     * Plain text line (no switch, no chevron, no click)
     */
    TEXT,

    /**
     * Open a link in browser
     */
    OPEN_LINK,

    /**
     * Open a new setting view (currently open a defaced SettingNotificationV2View),
     * only used by custom theme selection feature
     */
    NEW_SETTING_VIEW
}