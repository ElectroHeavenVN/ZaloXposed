using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit;
using EHVN.ZaloXposedCS.MisakaMikoto;
using EHVN.ZaloXposedCS.Translations;
using EHVN.ZaloXposedCS.Utilities;
using System.Collections.Generic;

namespace EHVN.ZaloXposedCS.SettingsMenu;

/*
Why do we need to move all setting items to a separate class?
Up until now, all setting items are constructed directly in the ZaloXposedSettingsMenuHook class, which makes the code messy and hard to maintain.
Furthermore, the ZaloXposedSettingsMenuHook class is currently depending on the feature flag: `features@tabme@fullzins@enable`, which can be removed anytime. Currently, this flag's value is set to true on most account and devices, but we force it to false for keeping the traditional settings menu.
If that happens, the traditional settings menu will be replaced with the "ZInstant" settings menu, which is not easy to add our custom setting items to.
Therefore, we need to move all setting items to a separate class, so that when that happens, we can easily migrate all setting items to the new settings menu, either by using available views (and defacing them) or by creating one from scratch.
For now, we will still use the traditional settings menu.
*/

/// <summary>
/// Stores all setting items for the settings menu, divided into categories and subcategories.
/// <br/>Each category is represented by a TabMeSettingItem in the main settings menu, open a new page when clicked.
/// <br/>Inside the category page, each subcategory and its setting items are displayed.
/// </summary>
internal static class CustomSettingsMenu
{
    static Class? settingView;
    static Class? buildInfoView;
    static Class? settingCallLogsView;

    static List<ISettingItem> settingItems = [];
    static List<ISettingItem> promotionalSettingItems = [];

    public static unsafe void Init(JNIEnv* env)
    {
        ClassLoader classLoader = ZaloXposedGlobalContext.GetClassLoader();
        LoadSettingItems();
        settingView = Class.forName(env, "com.zing.zalo.ui.settings.SettingView", false, classLoader);
        buildInfoView = Class.forName(env, "com.zing.zalo.ui.settings.devtool.BuildInfoView", false, classLoader);
        settingCallLogsView = Class.forName(env, "com.zing.zalo.ui.call.SettingCallLogsView", false, classLoader);
        //ListItemSettingHelper.Init(classLoader);
        //BottomSheetListSelectionHelper.Init(classLoader);
        //ZButtonHelper.Init(bridge, classLoader);
        //TabMeSettingItemHelper.Init(bridge, classLoader);
    }


    static void LoadSettingItems()
    {
        List<ListSelectionSettingFeature<string>.Selection<string>> selections = [];
        //for (var variant : MicroGVariant.availableVariants)
        //    selections.Add(new ListSelectionSettingFeature.Selection(variant.displayName, variant.id));

        SettingSubCategory customThemeSubCategory = new SettingSubCategory("bilibiliThemeSubCategoryTitle", 
        [
            new SwitchSettingFeature("useBilibiliThemeTitle", "useBilibiliThemeDesc", Config.KEY_ENABLE_BILIBILI_THEME).setEnabled(!MorphePatchesDetector.GetDetectionResult()),
            new NewSettingViewFeature("manageBilibiliThemesTitle", "manageBilibiliThemesDesc", Config.KEY_SELECTED_BILIBILI_THEME_ID),
            new OptionSettingFeature("addBilibiliThemeFromFileTitle", "addBilibiliThemeFromFileDesc", (item, context) => BilibiliThemeManager.PickThemeFilesToAdd(context)),
            new OptionSettingFeature("deleteAllBilibiliThemes", "deleteAllBilibiliThemes", (item, context) => BilibiliThemeManager.DeleteAllThemes(context)),
            new OpenExternalLinkFeature("joinOurDiscordServer", "toGetMoreCustomThemes", "https://discord.gg/33cqtZU7Ux")
        ]);

        promotionalSettingItems.Add(new SettingCategory("bilibiliThemeCategoryTitle", "bilibiliThemeCategoryDesc", [customThemeSubCategory]));

        settingItems.Add(new SettingCategory("msgAndConverCategoryTitle", "msgAndConverCategoryDesc", 
        [
            new SettingSubCategory("chatHeadSubCategoryTitle", 
            [
                new SwitchSettingFeature("chatHeadTitle", "chatHeadDesc", Config.KEY_ENABLE_CHAT_HEAD).setEnabled(JavaBridge.GetCanEnableChatHead())
            ]),
            new SettingSubCategory("disappearingMessagesSubCategoryTitle",
            [
                new SwitchSettingFeature("ttlOverrideTitle", "ttlOverrideDesc", Config.KEY_ENABLE_TTL_OVERRIDE),
                new NumberSettingFeature<ulong>("ttlTimeTitle", "ttlTimeDesc", Config.KEY_MSG_TTL, 0)
            ]),
            new SettingSubCategory("antiRecallDeleteSubCategoryTitle", 
            [
                new SwitchSettingFeature("antiRecallTitle", "", Config.KEY_ENABLE_ANTI_RECALL),
                new SwitchSettingFeature("antiDeleteTitle", "", Config.KEY_ENABLE_ANTI_DELETE),
                new SwitchSettingFeature("antiRecallIncludeMeTitle", "", Config.KEY_ANTI_RECALL_INCLUDE_ME),
                new SwitchSettingFeature("antiDeleteIncludeMyDeletionTitle", "", Config.KEY_ANTI_DELETE_INCLUDE_MY_DELETION)
            ]),
            new SettingSubCategory("effectsAndContentSubCategoryTitle", 
            [
                new SwitchSettingFeature("hideFullscreenEffectsTitle", "hideFullscreenEffectsDesc", Config.KEY_HIDE_FULLSCREEN_EFFECTS),
                new SwitchSettingFeature("shareHiddenStickerPackTitle", "", Config.KEY_ENABLE_SHARE_HIDDEN_STICKER_PACK)
            ]),
            new SettingSubCategory("mediaQualitySubCategoryTitle", 
            [
                new SwitchSettingFeature("defaultOriginalQualityTitle", "defaultOriginalQualityDesc", Config.KEY_DEFAULT_ORIGINAL_QUALITY),
                new SwitchSettingFeature("defaultOriginalQualityForPastedImagesTitle", "defaultOriginalQualityForPastedImagesDesc", Config.KEY_DEFAULT_ORIGINAL_QUALITY_PASTED),
                new SwitchSettingFeature("defaultOriginalQualityShareTitle", "defaultOriginalQualityShareDesc", Config.KEY_DEFAULT_ORIGINAL_QUALITY_SHARE),
                new SwitchSettingFeature("defaultOriginalQualityCameraTitle", "defaultOriginalQualityCameraDesc", Config.KEY_DEFAULT_ORIGINAL_QUALITY_CAMERA)
            ])
        ]));
        settingItems.Add(new SettingCategory("callsCategoryTitle", "callsCategoryDesc", 
            [
            new SettingSubCategory("callRingtoneSubCategoryTitle", 
            [
                new SwitchSettingFeature("customRingtoneTitle", "customRingtoneDesc", Config.KEY_ENABLE_CUSTOM_RINGTONE),
                //new OptionSettingFeature("addRingtoneFilesTitle", "addRingtoneFilesDesc", (item, context) => CustomCallRingtoneHook.PickFiles(context)),
                //new OptionSettingFeature("clearRingtoneFilesTitle", "clearRingtoneFilesDesc", (item, context) => CustomCallRingtoneHook.ClearFiles(context)),
                //new TextLabel(() => 
                //{
                //    int count = CustomCallRingtoneHook.getCustomFileCount();
                //    return count == 0 ? S.Tr("ringtoneFileCountEmpty") : S.Tr("ringtoneFileCount", count);
                //}, true)
            ])
        ]));
        settingItems.Add(new SettingCategory("privacyCategoryTitle", "privacyCategoryDesc", 
        [
            new SettingSubCategory("privacyStatusControlSubCategoryTitle", 
            [
                new SwitchSettingFeature("silentTypingTitle", "", Config.KEY_ENABLE_SILENT_TYPING),
                new SwitchSettingFeature("blockSendSeenTitle", "", Config.KEY_BLOCK_SEND_SEEN)
            ])
        ]));
        settingItems.Add(new SettingCategory("adsAndTrackingCategoryTitle", "adsAndTrackingCategoryDesc", 
        [
            new SettingSubCategory("adsSubCategoryTitle",
            [
                new SwitchSettingFeature("hideMediaBoxTitle", "", Config.KEY_HIDE_MEDIA_BOX),
                new SwitchSettingFeature("hideBizBoxTitle", "", Config.KEY_HIDE_BIZ_BOX),
                new SwitchSettingFeature("hideZInstantAdsTitle", "hideZInstantAdsDesc", Config.KEY_HIDE_Z_INSTANT_ADS),
                new SwitchSettingFeature("hideTimelineAdsTitle", "", Config.KEY_HIDE_FEED_ITEM_Z_INSTANT_ADS),
                new SwitchSettingFeature("blockAdsEndpointsTitle", "", Config.KEY_BLOCK_ADS_ENDPOINTS)
            ]),
            new SettingSubCategory("logTrackSubCategoryTitle", 
            [
                new SwitchSettingFeature("disableFirebaseLoggingTitle", "", Config.KEY_DISABLE_FIREBASE_LOGGING),
                new SwitchSettingFeature("disableZaloTrackingTitle", "", Config.KEY_DISABLE_ZALO_TRACKING),
                new SwitchSettingFeature("blockQosEndpointsTitle", "", Config.KEY_BLOCK_ZALO_QOS)
            ])
        ]));
        settingItems.Add(new SettingCategory("uiCategoryTitle", "uiCategoryDesc", 
            [
            new SettingSubCategory("converMenuSubCategoryTitle", 
            [
                new SwitchSettingFeature("extendedGridMenuTitle", "", Config.KEY_ENABLE_EXTENDED_GRID_MENU),
                new SwitchSettingFeature("extendedGroupRightMenuTitle", "", Config.KEY_ENABLE_EXTENDED_GROUP_RIGHT_MENU),
                new SwitchSettingFeature("extendedGroupSettingMenuTitle", "", Config.KEY_ENABLE_EXTENDED_GROUP_SETTING_MENU)
            ]),
            new SettingSubCategory("bottomRowSubCategoryTitle", 
            [
                new SwitchSettingFeature("customizeBottomRowTitle", "", Config.KEY_ENABLE_CUSTOMIZE_BOTTOM_ROW),
                new SwitchSettingFeature("hideDiscoveryTabTitle", "", Config.KEY_HIDE_DISCOVERY_TAB),
                new SwitchSettingFeature("hideNewsfeedTabTitle", "", Config.KEY_HIDE_NEWS_FEED_TAB),
                new SwitchSettingFeature("showGroupsTabTitle", "", Config.KEY_SHOW_GROUPS_TAB),
                new SwitchSettingFeature("showMoreTabTitle", "", Config.KEY_SHOW_MORE_TAB)
            ]),
            customThemeSubCategory,
            new SettingSubCategory("backgroundImagesSubCategoryTitle", 
            [
                new SwitchSettingFeature("customBackgroundTitle", "customBackgroundDesc", Config.KEY_ENABLE_BACKGROUND).setEnabled(Config.GetEnableBilibiliTheme()),
                //new OptionSettingFeature("addBackgroundImagesTitle", "addBackgroundImagesDesc", (item, context) => CustomBackgroundHook.PickImages(context)),
                //new OptionSettingFeature("clearBackgroundImagesTitle", "clearBackgroundImagesDesc", (item, context) => CustomBackgroundHook.ClearImages(context)),
                //new TextLabel(() =>
                //{
                //    int count = CustomBackgroundHook.GetCustomImageCount();
                //    return count == 0 ? S.Tr("bgImageCountEmpty") : S.Tr("bgImageCount", count);
                //}, true)
            ])
        ]));
        settingItems.Add(new SettingCategory("groupCategoryTitle", "groupCategoryDesc", 
        [
            new SettingSubCategory("groupRoleSubCategoryTitle", 
            [
                new SwitchSettingFeature("fakeGroupRoleTitle", "", Config.KEY_ENABLE_FAKE_GROUP_ROLE),
                new ListSelectionSettingFeature<int>("fakeRoleTitle", "", Config.KEY_FAKE_GROUP_ROLE_LEVEL, 
                [
                    new ListSelectionSettingFeature<int>.Selection<int>("roleAdmin", 0),
                    new ListSelectionSettingFeature<int>.Selection<int>("roleOwner", 1)
                ])
            ])
        ]));
        settingItems.Add(new SettingCategory("advancedFeaturesCategoryTitle", "advancedFeaturesCategoryDesc", 
        [
            new SettingSubCategory("paidFeaturesSubCategoryTitle", 
            [
                new SwitchSettingFeature("unlockZCloudTitle", "unlockZCloudDesc", Config.KEY_UNLOCK_ZCLOUD),
                new SwitchSettingFeature("unlockZStyleTitle", "unlockZStyleDesc", Config.KEY_UNLOCK_ZSTYLE)
            ]),
            new SettingSubCategory("profileSubCategoryTitle", 
            [
                new SwitchSettingFeature("restoreProfileMusicTitle", "restoreProfileMusicDesc", Config.KEY_RESTORE_PROFILE_MUSIC)
            ]),
            new SettingSubCategory("microGSubCategoryTitle", 
            [
                new SwitchSettingFeature("useMicroGTitle", "useMicroGDesc", Config.KEY_ENABLE_MICROG).setEnabled(!MorpheConstants.IsPatchedByMorphe()),
                new ListSelectionSettingFeature<string>("microGVariantTitle", "", Config.KEY_SELECTED_MICROG_VARIANT_ID, selections)
            ])
        ]));
        settingItems.Add(new SettingCategory("backupAndRestoreCategoryTitle", "backupAndRestoreCategoryDesc", 
        [
            new SettingSubCategory("backupMessagesSubCategoryTitle", 
            [
                new SwitchSettingFeature("restoreGoogleDriveBackupTitle", "restoreGoogleDriveBackupDesc", Config.KEY_RESTORE_GOOGLE_DRIVE_BACKUP)
            ]),
            new SettingSubCategory("configBackupRestoreSubCategoryTitle", 
            [
                //new OptionSettingFeature("exportConfigFileTitle", "exportConfigFileDesc", (item, context) => ConfigImportExportHook.ExportToDownloadFolder(context)),
                //new OptionSettingFeature("importConfigFileTitle", "importConfigFileDesc", (item, context) => ConfigImportExportHook.ImportUsingFilePicker(context)),
                new Button("resetConfigTitle", (item, context) => 
                {
                    Config.Reset();
                    Utils.RestartApp(context);
                })
            ])
        ]));
        settingItems.Add(new Separator());
        settingItems.Add(new SettingCategory("extendedSettingsCategoryTitle", "extendedSettingsCategoryDesc", 
        [
            new SettingSubCategory("", 
            [
                new OptionSettingFeature("openSettingViewTitle", "", (item, context) => ZaloViewLauncher.Open(settingView, null)),
                new OptionSettingFeature("openBuildInfoViewTitle", "openBuildInfoViewDesc", (item, context) => ZaloViewLauncher.Open(buildInfoView, null)),
                new OptionSettingFeature("openCallLogsViewTitle", "", (item, context) => ZaloViewLauncher.Open(settingCallLogsView, null))
            ])
        ]));

        settingItems.Add(new Button("reloadDexKitCacheBtnTitle", (item, context) => 
        {
            DexKitCache.ClearCache();
            Utils.RestartApp(context);
        }));
        settingItems.Add(new Button("restartAppBtnTitle", (item, context) => Utils.RestartApp(context)));
    }
}
