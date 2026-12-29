using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.Logger;
using System;
using System.IO;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading;

namespace EHVN.ZaloXposedCS.Utilities;

internal static class Config
{
    static JsonObject config = new JsonObject();
    static readonly SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);
    static FileInfo? configFile;

    internal const string KEY_ENABLE_BACKGROUND = "enable_bg";
    internal static bool GetEnableBackground() => Get(KEY_ENABLE_BACKGROUND, true);
    internal static void SetEnableBackground(bool value) => Set(KEY_ENABLE_BACKGROUND, value);

    internal const string KEY_ENABLE_CUSTOM_RINGTONE = "enable_custom_ringtone";
    internal static bool GetEnableCustomRingtone() => Get(KEY_ENABLE_CUSTOM_RINGTONE, true);
    internal static void SetEnableCustomRingtone(bool value) => Set(KEY_ENABLE_CUSTOM_RINGTONE, value);

    internal const string KEY_ENABLE_EXTENDED_GRID_MENU = "enable_extended_grid_menu";
    internal static bool GetEnableExtendedGridMenu() => Get(KEY_ENABLE_EXTENDED_GRID_MENU, false);
    internal static void SetEnableExtendedGridMenu(bool value) => Set(KEY_ENABLE_EXTENDED_GRID_MENU, value);

    internal const string KEY_ENABLE_EXTENDED_GROUP_RIGHT_MENU = "enable_extended_group_right_menu";
    internal static bool GetEnableExtendedGroupRightMenu() => Get(KEY_ENABLE_EXTENDED_GROUP_RIGHT_MENU, false);
    internal static void SetEnableExtendedGroupRightMenu(bool value) => Set(KEY_ENABLE_EXTENDED_GROUP_RIGHT_MENU, value);

    internal const string KEY_ENABLE_CHAT_HEAD = "enable_chat_head";
    internal static bool GetEnableChatHead() => Get(KEY_ENABLE_CHAT_HEAD, false);
    internal static void SetEnableChatHead(bool value) => Set(KEY_ENABLE_CHAT_HEAD, value);

    internal const string KEY_UNLOCK_ZCLOUD = "unlock_zcloud";
    internal static bool GetUnlockZCloud() => Get(KEY_UNLOCK_ZCLOUD, false);
    internal static void SetUnlockZCloud(bool value) => Set(KEY_UNLOCK_ZCLOUD, value);

    internal const string KEY_UNLOCK_ZSTYLE = "unlock_zstyle";
    internal static bool GetUnlockZStyle() => Get(KEY_UNLOCK_ZSTYLE, false);
    internal static void SetUnlockZStyle(bool value) => Set(KEY_UNLOCK_ZSTYLE, value);

    internal const string KEY_ENABLE_TTL_OVERRIDE = "enable_msg_ttl_override";
    internal static bool GetEnableTTLOverride() => Get(KEY_ENABLE_TTL_OVERRIDE, false);
    internal static void SetEnableTTLOverride(bool value) => Set(KEY_ENABLE_TTL_OVERRIDE, value);

    internal const string KEY_MSG_TTL = "msg_ttl_value";
    internal static long GetTTL() => Get(KEY_MSG_TTL, 0L);
    internal static void SetTTL(long value) => Set(KEY_MSG_TTL, value);

    internal const string KEY_ENABLE_FAKE_GROUP_ROLE = "enable_fake_group_role";
    internal static bool GetEnableFakeGroupRole() => Get(KEY_ENABLE_FAKE_GROUP_ROLE, false);
    internal static void SetEnableFakeGroupRole(bool value) => Set(KEY_ENABLE_FAKE_GROUP_ROLE, value);

    internal const string KEY_FAKE_GROUP_ROLE_LEVEL = "fake_group_role_level";
    internal static int GetFakeGroupRoleLevel() => Get(KEY_FAKE_GROUP_ROLE_LEVEL, 0);
    internal static void SetFakeGroupRoleLevel(int value) => Set(KEY_FAKE_GROUP_ROLE_LEVEL, value);

    internal const string KEY_ENABLE_SHARE_HIDDEN_STICKER_PACK = "enable_share_hidden_sticker_pack";
    internal static bool GetEnableShareHiddenStickerPack() => Get(KEY_ENABLE_SHARE_HIDDEN_STICKER_PACK, false);
    internal static void SetEnableShareHiddenStickerPack(bool value) => Set(KEY_ENABLE_SHARE_HIDDEN_STICKER_PACK, value);

    internal const string KEY_ENABLE_EXTENDED_GROUP_SETTING_MENU = "enable_extended_group_setting_menu";
    internal static bool GetEnableExtendedGroupSettingMenu() => Get(KEY_ENABLE_EXTENDED_GROUP_SETTING_MENU, false);
    internal static void SetEnableExtendedGroupSettingMenu(bool value) => Set(KEY_ENABLE_EXTENDED_GROUP_SETTING_MENU, value);

    internal const string KEY_HIDE_MEDIA_BOX = "ads_hide_media_box";
    internal static bool GetHideMediaBox() => Get(KEY_HIDE_MEDIA_BOX, false);
    internal static void SetHideMediaBox(bool value) => Set(KEY_HIDE_MEDIA_BOX, value);

    internal const string KEY_HIDE_BIZ_BOX = "ads_hide_business_box";
    internal static bool GetHideBizBox() => Get(KEY_HIDE_BIZ_BOX, false);
    internal static void SetHideBizBox(bool value) => Set(KEY_HIDE_BIZ_BOX, value);

    internal const string KEY_ENABLE_CUSTOMIZE_BOTTOM_ROW = "enable_customize_bottom_row";
    internal static bool GetEnableCustomizeBottomRow() => Get(KEY_ENABLE_CUSTOMIZE_BOTTOM_ROW, false);
    internal static void SetEnableCustomizeBottomRow(bool value) => Set(KEY_ENABLE_CUSTOMIZE_BOTTOM_ROW, value);

    internal const string KEY_HIDE_DISCOVERY_TAB = "ads_hide_discovery_tab";
    internal static bool GetHideDiscoveryTab() => Get(KEY_HIDE_DISCOVERY_TAB, false);
    internal static void SetHideDiscoveryTab(bool value) => Set(KEY_HIDE_DISCOVERY_TAB, value);

    internal const string KEY_HIDE_NEWS_FEED_TAB = "ads_hide_news_feed_tab";
    internal static bool GetHideNewsFeedTab() => Get(KEY_HIDE_NEWS_FEED_TAB, false);
    internal static void SetHideNewsFeedTab(bool value) => Set(KEY_HIDE_NEWS_FEED_TAB, value);

    internal const string KEY_SHOW_MORE_TAB = "ads_show_more_tab";
    internal static bool GetShowMoreTab() => Get(KEY_SHOW_MORE_TAB, false);
    internal static void SetShowMoreTab(bool value) => Set(KEY_SHOW_MORE_TAB, value);

    internal const string KEY_SHOW_GROUPS_TAB = "ads_show_groups_tab";
    internal static bool GetShowGroupsTab() => Get(KEY_SHOW_GROUPS_TAB, false);
    internal static void SetShowGroupsTab(bool value) => Set(KEY_SHOW_GROUPS_TAB, value);

    internal const string KEY_ENABLE_ANTI_RECALL = "enable_anti_recall";
    internal static bool GetEnableAntiRecall() => Get(KEY_ENABLE_ANTI_RECALL, false);
    internal static void SetEnableAntiRecall(bool value) => Set(KEY_ENABLE_ANTI_RECALL, value);

    internal const string KEY_ENABLE_ANTI_DELETE = "enable_anti_delete";
    internal static bool GetEnableAntiDelete() => Get(KEY_ENABLE_ANTI_DELETE, false);
    internal static void SetEnableAntiDelete(bool value) => Set(KEY_ENABLE_ANTI_DELETE, value);

    internal const string KEY_ANTI_RECALL_INCLUDE_ME = "anti_recall_include_me";
    internal static bool GetAntiRecallIncludeMe() => Get(KEY_ANTI_RECALL_INCLUDE_ME, false);
    internal static void SetAntiRecallIncludeMe(bool value) => Set(KEY_ANTI_RECALL_INCLUDE_ME, value);

    internal const string KEY_ANTI_DELETE_INCLUDE_MY_DELETION = "anti_delete_include_my_deletion";
    internal static bool GetAntiDeleteIncludeMyDeletion() => Get(KEY_ANTI_DELETE_INCLUDE_MY_DELETION, false);
    internal static void SetAntiDeleteIncludeMyDeletion(bool value) => Set(KEY_ANTI_DELETE_INCLUDE_MY_DELETION, value);

    internal const string KEY_HIDE_Z_INSTANT_ADS = "ads_hide_z_instant";
    internal static bool GetHideZInstantAds() => Get(KEY_HIDE_Z_INSTANT_ADS, false);
    internal static void SetHideZInstantAds(bool value) => Set(KEY_HIDE_Z_INSTANT_ADS, value);

    internal const string KEY_HIDE_FEED_ITEM_Z_INSTANT_ADS = "ads_hide_feed_item_z_instant";
    internal static bool GetHideFeedItemZInstantAds() => Get(KEY_HIDE_FEED_ITEM_Z_INSTANT_ADS, false);
    internal static void SetHideFeedItemZInstantAds(bool value) => Set(KEY_HIDE_FEED_ITEM_Z_INSTANT_ADS, value);

    internal const string KEY_BLOCK_ADS_ENDPOINTS = "block_ads_endpoints";
    internal static bool GetBlockAdsEndpoints() => Get(KEY_BLOCK_ADS_ENDPOINTS, false);
    internal static void SetBlockAdsEndpoints(bool value) => Set(KEY_BLOCK_ADS_ENDPOINTS, value);

    internal const string KEY_DISABLE_FIREBASE_LOGGING = "logging_disable_firebase";
    internal static bool GetDisableFirebaseLogging() => Get(KEY_DISABLE_FIREBASE_LOGGING, true);
    internal static void SetDisableFirebaseLogging(bool value) => Set(KEY_DISABLE_FIREBASE_LOGGING, value);

    internal const string KEY_DISABLE_ZALO_TRACKING = "logging_disable_zalo_tracking";
    internal static bool GetDisableZaloTracking() => Get(KEY_DISABLE_ZALO_TRACKING, true);
    internal static void SetDisableZaloTracking(bool value) => Set(KEY_DISABLE_ZALO_TRACKING, value);

    internal const string KEY_BLOCK_ZALO_QOS = "logging_block_zalo_qos";
    internal static bool GetBlockQoSEndpoints() => Get(KEY_BLOCK_ZALO_QOS, true);
    internal static void SetBlockQoSEndpoints(bool value) => Set(KEY_BLOCK_ZALO_QOS, value);

    internal const string KEY_ENABLE_SILENT_TYPING = "enable_silent_typing";
    internal static bool GetEnableSilentTyping() => Get(KEY_ENABLE_SILENT_TYPING, false);
    internal static void SetEnableSilentTyping(bool value) => Set(KEY_ENABLE_SILENT_TYPING, value);

    internal const string KEY_BLOCK_SEND_SEEN = "block_send_seen";
    internal static bool GetBlockSendSeen() => Get(KEY_BLOCK_SEND_SEEN, false);
    internal static void SetBlockSendSeen(bool value) => Set(KEY_BLOCK_SEND_SEEN, value);

    internal const string KEY_RESTORE_PROFILE_MUSIC = "restore_profile_music";
    internal static bool GetRestoreProfileMusic() => Get(KEY_RESTORE_PROFILE_MUSIC, false);
    internal static void SetRestoreProfileMusic(bool value) => Set(KEY_RESTORE_PROFILE_MUSIC, value);

    internal const string KEY_RESTORE_GOOGLE_DRIVE_BACKUP = "restore_google_drive_backup";
    internal static bool GetRestoreGoogleDriveBackup() => Get(KEY_RESTORE_GOOGLE_DRIVE_BACKUP, false);
    internal static void SetRestoreGoogleDriveBackup(bool value) => Set(KEY_RESTORE_GOOGLE_DRIVE_BACKUP, value);

    internal const string KEY_HIDE_FULLSCREEN_EFFECTS = "hide_fullscreen_effects";
    internal static bool GetHideFullscreenEffects() => Get(KEY_HIDE_FULLSCREEN_EFFECTS, false);
    internal static void SetHideFullscreenEffects(bool value) => Set(KEY_HIDE_FULLSCREEN_EFFECTS, value);

    internal const string KEY_DEFAULT_ORIGINAL_QUALITY = "default_original_quality";
    internal static bool GetDefaultOriginalQuality() => Get(KEY_DEFAULT_ORIGINAL_QUALITY, false);
    internal static void SetDefaultOriginalQuality(bool value) => Set(KEY_DEFAULT_ORIGINAL_QUALITY, value);

    internal const string KEY_DEFAULT_ORIGINAL_QUALITY_PASTED = "default_original_quality_pasted";
    internal static bool GetDefaultOriginalQualityPasted() => Get(KEY_DEFAULT_ORIGINAL_QUALITY_PASTED, false);
    internal static void SetDefaultOriginalQualityPasted(bool value) => Set(KEY_DEFAULT_ORIGINAL_QUALITY_PASTED, value);

    internal const string KEY_DEFAULT_ORIGINAL_QUALITY_SHARE = "default_original_quality_share";
    internal static bool GetDefaultOriginalQualityShare() => Get(KEY_DEFAULT_ORIGINAL_QUALITY_SHARE, false);
    internal static void SetDefaultOriginalQualityShare(bool value) => Set(KEY_DEFAULT_ORIGINAL_QUALITY_SHARE, value);

    internal const string KEY_DEFAULT_ORIGINAL_QUALITY_CAMERA = "default_original_quality_camera";
    internal static bool GetDefaultOriginalQualityCamera() => Get(KEY_DEFAULT_ORIGINAL_QUALITY_CAMERA, false);
    internal static void SetDefaultOriginalQualityCamera(bool value) => Set(KEY_DEFAULT_ORIGINAL_QUALITY_CAMERA, value);

    internal const string KEY_ENABLE_MICROG = "enable_microg_root";
    internal static bool GetEnableMicroG() => Get(KEY_ENABLE_MICROG, MorpheConstants.IsPatchedByMorphe());
    internal static void SetEnableMicroG(bool value) => Set(KEY_ENABLE_MICROG, value);

    internal const string KEY_SELECTED_MICROG_VARIANT_ID = "microg_selected_variant_id";
    internal static string GetSelectedMicroGVariantID() => Get(KEY_SELECTED_MICROG_VARIANT_ID, "")!;
    internal static void SetSelectedMicroGVariantID(string value) => Set(KEY_SELECTED_MICROG_VARIANT_ID, value);

    internal const string KEY_ENABLE_BILIBILI_THEME = "bilibili_theme_enable";
    internal static bool GetEnableBilibiliTheme() => Get(KEY_ENABLE_BILIBILI_THEME, false);
    internal static void SetEnableBilibiliTheme(bool value) => Set(KEY_ENABLE_BILIBILI_THEME, value);

    internal const string KEY_SELECTED_BILIBILI_THEME_ID = "bilibili_theme_selected_theme_id";
    internal static string GetSelectedBilibiliThemeID() => Get(KEY_SELECTED_BILIBILI_THEME_ID, "")!;
    internal static void SetSelectedBilibiliThemeID(string value) => Set(KEY_SELECTED_BILIBILI_THEME_ID, value);

    internal static void Load()
    {
        try
        {
            configFile = new FileInfo(Path.Combine(ZaloXposedGlobalContext.GetZaloXposedDir(), "CSConfig.json"));
            if (!configFile.Exists)
            {
                using FileStream fileStream = configFile.Create();
                fileStream.Write(Encoding.UTF8.GetBytes("{}"));
            }
            using FileStream stream = configFile.OpenRead();
            config = JsonNode.Parse(stream)?.AsObject() ?? [];
        }
        catch (Exception e) { Log.E(e); }
    }

    internal static void Reset()
    {
        config.Clear();
        Save();
    }

    internal static void Save()
    {
        if (configFile == null)
            return;
        semaphore.Wait();
        try
        {
            using FileStream stream = configFile.Open(FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
            stream.Write(Encoding.UTF8.GetBytes(config.ToJsonString()));
        }
        catch (Exception e) { Log.E(e); }
        finally
        {
            semaphore.Release();
        }
    }

    internal static bool ExportTo(string filePath)
    {
        try
        {
            File.WriteAllText(filePath, config.ToJsonString());
            return true;
        }
        catch (Exception e) { Log.E(e); }
        return false;
    }

    // json from SAF
    internal static bool ImportFrom(string json)
    {
        try
        {
            JsonNode? node = JsonNode.Parse(json);
            if (node is JsonObject obj)
            {
                config = obj;
                Save();
                return true;
            }
        }
        catch (Exception e) { Log.E(e); }
        return false;
    }

    internal static T? Get<T>(string key, T? defaultValue)
    {
        try
        {
            if (!config.ContainsKey(key))
                config[key] = CreateJsonNode(defaultValue);
            JsonNode? node = config[key];
            if (node is JsonValue value && value.TryGetValue(out T? result))
                return result;
        }
        catch (Exception e) { Log.E(e); }
        return defaultValue;
    }

    internal static void Set(string key, object? value)
    {
        try
        {
            config[key] = CreateJsonNode(value);
            Save();
        }
        catch (Exception e) { Log.E(e); }
    }

    static JsonValue? CreateJsonNode(object? value)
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
