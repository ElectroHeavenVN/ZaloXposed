using EHVN.ZaloXposedCS.Logger;
using System;
using System.Text.Json.Nodes;
using System.Threading;

namespace EHVN.ZaloXposedCS.Utilities;

// TODO: save/load/import/export
internal static class Config
{
    public const string KEY_ENABLE_BACKGROUND = "enable_bg";
    public static bool GetEnableBackground() { return Get(KEY_ENABLE_BACKGROUND, true); }
    public static void SetEnableBackground(bool value) { Set(KEY_ENABLE_BACKGROUND, value); }

    public const string KEY_ENABLE_CUSTOM_RINGTONE = "enable_custom_ringtone";
    public static bool GetEnableCustomRingtone() { return Get(KEY_ENABLE_CUSTOM_RINGTONE, true); }
    public static void SetEnableCustomRingtone(bool value) { Set(KEY_ENABLE_CUSTOM_RINGTONE, value); }

    public const string KEY_ENABLE_EXTENDED_GRID_MENU = "enable_extended_grid_menu";
    public static bool GetEnableExtendedGridMenu() { return Get(KEY_ENABLE_EXTENDED_GRID_MENU, false); }
    public static void SetEnableExtendedGridMenu(bool value) { Set(KEY_ENABLE_EXTENDED_GRID_MENU, value); }

    public const string KEY_ENABLE_EXTENDED_GROUP_RIGHT_MENU = "enable_extended_group_right_menu";
    public static bool GetEnableExtendedGroupRightMenu() { return Get(KEY_ENABLE_EXTENDED_GROUP_RIGHT_MENU, false); }
    public static void SetEnableExtendedGroupRightMenu(bool value) { Set(KEY_ENABLE_EXTENDED_GROUP_RIGHT_MENU, value); }

    public const string KEY_ENABLE_CHAT_HEAD = "enable_chat_head";
    public static bool GetEnableChatHead() { return Get(KEY_ENABLE_CHAT_HEAD, false); }
    public static void SetEnableChatHead(bool value) { Set(KEY_ENABLE_CHAT_HEAD, value); }

    public const string KEY_UNLOCK_ZCLOUD = "unlock_zcloud";
    public static bool GetUnlockZCloud() { return Get(KEY_UNLOCK_ZCLOUD, false); }
    public static void SetUnlockZCloud(bool value) { Set(KEY_UNLOCK_ZCLOUD, value); }

    public const string KEY_UNLOCK_ZSTYLE = "unlock_zstyle";
    public static bool GetUnlockZStyle() { return Get(KEY_UNLOCK_ZSTYLE, false); }
    public static void SetUnlockZStyle(bool value) { Set(KEY_UNLOCK_ZSTYLE, value); }

    public const string KEY_ENABLE_TTL_OVERRIDE = "enable_msg_ttl_override";
    public static bool GetEnableTTLOverride() { return Get(KEY_ENABLE_TTL_OVERRIDE, false); }
    public static void SetEnableTTLOverride(bool value) { Set(KEY_ENABLE_TTL_OVERRIDE, value); }

    public const string KEY_MSG_TTL = "msg_ttl_value";
    public static long GetTTL() { return Get(KEY_MSG_TTL, 0L); }
    public static void SetTTL(long value) { Set(KEY_MSG_TTL, value); }

    public const string KEY_ENABLE_FAKE_GROUP_ROLE = "enable_fake_group_role";
    public static bool GetEnableFakeGroupRole() { return Get(KEY_ENABLE_FAKE_GROUP_ROLE, false); }
    public static void SetEnableFakeGroupRole(bool value) { Set(KEY_ENABLE_FAKE_GROUP_ROLE, value); }

    public const string KEY_FAKE_GROUP_ROLE_LEVEL = "fake_group_role_level";
    public static int GetFakeGroupRoleLevel() { return Get(KEY_FAKE_GROUP_ROLE_LEVEL, 0); }
    public static void SetFakeGroupRoleLevel(int value) { Set(KEY_FAKE_GROUP_ROLE_LEVEL, value); }

    public const string KEY_ENABLE_SHARE_HIDDEN_STICKER_PACK = "enable_share_hidden_sticker_pack";
    public static bool GetEnableShareHiddenStickerPack() { return Get(KEY_ENABLE_SHARE_HIDDEN_STICKER_PACK, false); }
    public static void SetEnableShareHiddenStickerPack(bool value) { Set(KEY_ENABLE_SHARE_HIDDEN_STICKER_PACK, value); }

    public const string KEY_ENABLE_EXTENDED_GROUP_SETTING_MENU = "enable_extended_group_setting_menu";
    public static bool GetEnableExtendedGroupSettingMenu() { return Get(KEY_ENABLE_EXTENDED_GROUP_SETTING_MENU, false); }
    public static void SetEnableExtendedGroupSettingMenu(bool value) { Set(KEY_ENABLE_EXTENDED_GROUP_SETTING_MENU, value); }

    public const string KEY_HIDE_MEDIA_BOX = "ads_hide_media_box";
    public static bool GetHideMediaBox() { return Get(KEY_HIDE_MEDIA_BOX, false); }
    public static void SetHideMediaBox(bool value) { Set(KEY_HIDE_MEDIA_BOX, value); }

    public const string KEY_HIDE_BIZ_BOX = "ads_hide_business_box";
    public static bool GetHideBizBox() { return Get(KEY_HIDE_BIZ_BOX, false); }
    public static void SetHideBizBox(bool value) { Set(KEY_HIDE_BIZ_BOX, value); }

    public const string KEY_ENABLE_CUSTOMIZE_BOTTOM_ROW = "enable_customize_bottom_row";
    public static bool GetEnableCustomizeBottomRow() { return Get(KEY_ENABLE_CUSTOMIZE_BOTTOM_ROW, false); }
    public static void SetEnableCustomizeBottomRow(bool value) { Set(KEY_ENABLE_CUSTOMIZE_BOTTOM_ROW, value); }

    public const string KEY_HIDE_DISCOVERY_TAB = "ads_hide_discovery_tab";
    public static bool GetHideDiscoveryTab() { return Get(KEY_HIDE_DISCOVERY_TAB, false); }
    public static void SetHideDiscoveryTab(bool value) { Set(KEY_HIDE_DISCOVERY_TAB, value); }

    public const string KEY_HIDE_NEWS_FEED_TAB = "ads_hide_news_feed_tab";
    public static bool GetHideNewsFeedTab() { return Get(KEY_HIDE_NEWS_FEED_TAB, false); }
    public static void SetHideNewsFeedTab(bool value) { Set(KEY_HIDE_NEWS_FEED_TAB, value); }

    public const string KEY_SHOW_MORE_TAB = "ads_show_more_tab";
    public static bool GetShowMoreTab() { return Get(KEY_SHOW_MORE_TAB, false); }
    public static void SetShowMoreTab(bool value) { Set(KEY_SHOW_MORE_TAB, value); }

    public const string KEY_SHOW_GROUPS_TAB = "ads_show_groups_tab";
    public static bool GetShowGroupsTab() { return Get(KEY_SHOW_GROUPS_TAB, false); }
    public static void SetShowGroupsTab(bool value) { Set(KEY_SHOW_GROUPS_TAB, value); }

    public const string KEY_ENABLE_ANTI_RECALL = "enable_anti_recall";
    public static bool GetEnableAntiRecall() { return Get(KEY_ENABLE_ANTI_RECALL, false); }
    public static void SetEnableAntiRecall(bool value) { Set(KEY_ENABLE_ANTI_RECALL, value); }

    public const string KEY_ENABLE_ANTI_DELETE = "enable_anti_delete";
    public static bool GetEnableAntiDelete() { return Get(KEY_ENABLE_ANTI_DELETE, false); }
    public static void SetEnableAntiDelete(bool value) { Set(KEY_ENABLE_ANTI_DELETE, value); }

    public const string KEY_ANTI_RECALL_INCLUDE_ME = "anti_recall_include_me";
    public static bool GetAntiRecallIncludeMe() { return Get(KEY_ANTI_RECALL_INCLUDE_ME, false); }
    public static void SetAntiRecallIncludeMe(bool value) { Set(KEY_ANTI_RECALL_INCLUDE_ME, value); }

    public const string KEY_ANTI_DELETE_INCLUDE_MY_DELETION = "anti_delete_include_my_deletion";
    public static bool GetAntiDeleteIncludeMyDeletion() { return Get(KEY_ANTI_DELETE_INCLUDE_MY_DELETION, false); }
    public static void SetAntiDeleteIncludeMyDeletion(bool value) { Set(KEY_ANTI_DELETE_INCLUDE_MY_DELETION, value); }

    public const string KEY_HIDE_Z_INSTANT_ADS = "ads_hide_z_instant";
    public static bool GetHideZInstantAds() { return Get(KEY_HIDE_Z_INSTANT_ADS, false); }
    public static void SetHideZInstantAds(bool value) { Set(KEY_HIDE_Z_INSTANT_ADS, value); }

    public const string KEY_HIDE_FEED_ITEM_Z_INSTANT_ADS = "ads_hide_feed_item_z_instant";
    public static bool GetHideFeedItemZInstantAds() { return Get(KEY_HIDE_FEED_ITEM_Z_INSTANT_ADS, false); }
    public static void SetHideFeedItemZInstantAds(bool value) { Set(KEY_HIDE_FEED_ITEM_Z_INSTANT_ADS, value); }

    public const string KEY_BLOCK_ADS_ENDPOINTS = "block_ads_endpoints";
    public static bool GetBlockAdsEndpoints() { return Get(KEY_BLOCK_ADS_ENDPOINTS, false); }
    public static void SetBlockAdsEndpoints(bool value) { Set(KEY_BLOCK_ADS_ENDPOINTS, value); }

    public const string KEY_DISABLE_FIREBASE_LOGGING = "logging_disable_firebase";
    public static bool GetDisableFirebaseLogging() { return Get(KEY_DISABLE_FIREBASE_LOGGING, true); }
    public static void SetDisableFirebaseLogging(bool value) { Set(KEY_DISABLE_FIREBASE_LOGGING, value); }

    public const string KEY_DISABLE_ZALO_TRACKING = "logging_disable_zalo_tracking";
    public static bool GetDisableZaloTracking() { return Get(KEY_DISABLE_ZALO_TRACKING, true); }
    public static void SetDisableZaloTracking(bool value) { Set(KEY_DISABLE_ZALO_TRACKING, value); }

    public const string KEY_BLOCK_ZALO_QOS = "logging_block_zalo_qos";
    public static bool GetBlockQoSEndpoints() { return Get(KEY_BLOCK_ZALO_QOS, true); }
    public static void SetBlockQoSEndpoints(bool value) { Set(KEY_BLOCK_ZALO_QOS, value); }

    public const string KEY_ENABLE_SILENT_TYPING = "enable_silent_typing";
    public static bool GetEnableSilentTyping() { return Get(KEY_ENABLE_SILENT_TYPING, false); }
    public static void SetEnableSilentTyping(bool value) { Set(KEY_ENABLE_SILENT_TYPING, value); }

    public const string KEY_BLOCK_SEND_SEEN = "block_send_seen";
    public static bool GetBlockSendSeen() { return Get(KEY_BLOCK_SEND_SEEN, false); }
    public static void SetBlockSendSeen(bool value) { Set(KEY_BLOCK_SEND_SEEN, value); }

    public const string KEY_RESTORE_PROFILE_MUSIC = "restore_profile_music";
    public static bool GetRestoreProfileMusic() { return Get(KEY_RESTORE_PROFILE_MUSIC, false); }
    public static void SetRestoreProfileMusic(bool value) { Set(KEY_RESTORE_PROFILE_MUSIC, value); }

    public const string KEY_RESTORE_GOOGLE_DRIVE_BACKUP = "restore_google_drive_backup";
    public static bool GetRestoreGoogleDriveBackup() { return Get(KEY_RESTORE_GOOGLE_DRIVE_BACKUP, false); }
    public static void SetRestoreGoogleDriveBackup(bool value) { Set(KEY_RESTORE_GOOGLE_DRIVE_BACKUP, value); }

    public const string KEY_HIDE_FULLSCREEN_EFFECTS = "hide_fullscreen_effects";
    public static bool GetHideFullscreenEffects() { return Get(KEY_HIDE_FULLSCREEN_EFFECTS, false); }
    public static void SetHideFullscreenEffects(bool value) { Set(KEY_HIDE_FULLSCREEN_EFFECTS, value); }

    public const string KEY_DEFAULT_ORIGINAL_QUALITY = "default_original_quality";
    public static bool GetDefaultOriginalQuality() { return Get(KEY_DEFAULT_ORIGINAL_QUALITY, false); }
    public static void SetDefaultOriginalQuality(bool value) { Set(KEY_DEFAULT_ORIGINAL_QUALITY, value); }

    public const string KEY_DEFAULT_ORIGINAL_QUALITY_PASTED = "default_original_quality_pasted";
    public static bool GetDefaultOriginalQualityPasted() { return Get(KEY_DEFAULT_ORIGINAL_QUALITY_PASTED, false); }
    public static void SetDefaultOriginalQualityPasted(bool value) { Set(KEY_DEFAULT_ORIGINAL_QUALITY_PASTED, value); }

    public const string KEY_DEFAULT_ORIGINAL_QUALITY_SHARE = "default_original_quality_share";
    public static bool GetDefaultOriginalQualityShare() { return Get(KEY_DEFAULT_ORIGINAL_QUALITY_SHARE, false); }
    public static void SetDefaultOriginalQualityShare(bool value) { Set(KEY_DEFAULT_ORIGINAL_QUALITY_SHARE, value); }

    public const string KEY_DEFAULT_ORIGINAL_QUALITY_CAMERA = "default_original_quality_camera";
    public static bool GetDefaultOriginalQualityCamera() { return Get(KEY_DEFAULT_ORIGINAL_QUALITY_CAMERA, false); }
    public static void SetDefaultOriginalQualityCamera(bool value) { Set(KEY_DEFAULT_ORIGINAL_QUALITY_CAMERA, value); }

    public const string KEY_ENABLE_MICROG = "enable_microg_root";
    public static bool GetEnableMicroG() { return Get(KEY_ENABLE_MICROG, MorpheConstants.IsPatchedByMorphe()); }
    public static void SetEnableMicroG(bool value) { Set(KEY_ENABLE_MICROG, value); }

    public const string KEY_SELECTED_MICROG_VARIANT_ID = "microg_selected_variant_id";
    public static string GetSelectedMicroGVariantID() { return Get(KEY_SELECTED_MICROG_VARIANT_ID, ""); }
    public static void SetSelectedMicroGVariantID(string value) { Set(KEY_SELECTED_MICROG_VARIANT_ID, value); }

    public const string KEY_ENABLE_BILIBILI_THEME = "bilibili_theme_enable";
    public static bool GetEnableBilibiliTheme() { return Get(KEY_ENABLE_BILIBILI_THEME, false); }
    public static void SetEnableBilibiliTheme(bool value) { Set(KEY_ENABLE_BILIBILI_THEME, value); }

    public const string KEY_SELECTED_BILIBILI_THEME_ID = "bilibili_theme_selected_theme_id";
    public static string GetSelectedBilibiliThemeID() { return Get(KEY_SELECTED_BILIBILI_THEME_ID, ""); }
    public static void SetSelectedBilibiliThemeID(string value) { Set(KEY_SELECTED_BILIBILI_THEME_ID, value); }

    static JsonObject config = new JsonObject();
    static readonly SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);

    public static T Get<T>(string key, T defaultValue)
    {
        semaphore.Wait();
        try
        {
            if (!config.ContainsKey(key))
                config[key] = CreateJsonNode(defaultValue);
            JsonNode? node = config[key];
            if (node is JsonValue value && value.TryGetValue(out T? result))
                return result;
            return defaultValue;
        }
        catch (Exception e) 
        {
            Log.E(e);
            return defaultValue; 
        }
        finally 
        {
            semaphore.Release(); 
        }
    }

    public static void Set(string key, object value)
    {
        semaphore.Wait();
        try
        {
            config[key] = CreateJsonNode(value);
            //SaveLocked();
        }
        catch (Exception e) { Log.E(e); }
        finally 
        {
            semaphore.Release(); 
        }
    }

    private static JsonNode? CreateJsonNode(object? value)
    {
        return value switch
        {
            null => null,
            bool boolValue => JsonValue.Create(boolValue),
            int intValue => JsonValue.Create(intValue),
            long longValue => JsonValue.Create(longValue),
            float floatValue => JsonValue.Create(floatValue),
            double doubleValue => JsonValue.Create(doubleValue),
            string stringValue => JsonValue.Create(stringValue),
            _ => throw new ArgumentException($"Unsupported value type: {value.GetType().FullName}", nameof(value)),
        };
    }
}
