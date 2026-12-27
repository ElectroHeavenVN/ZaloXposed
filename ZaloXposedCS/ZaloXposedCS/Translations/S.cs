using EHVN.ZaloXposedCS.Logger;
using EHVN.ZaloXposedCS.Utilities;
using System;
using System.Collections.Generic;

namespace EHVN.ZaloXposedCS.Translations;

internal static class S
{
    static readonly Dictionary<string, string[]> trans = new()
    {
        ["language"] = ["English", "Tiếng Việt"],

        // Master menu
        ["bilibiliThemeCategoryTitle"] = ["Custom theme", "Chủ đề tuỳ chỉnh"],
        ["bilibiliThemeCategoryDesc"] = ["Customize the user interface with custom themes", "Tùy chỉnh giao diện người dùng với các chủ đề tuỳ chỉnh"],
        ["msgAndConverCategoryTitle"] = ["Messages & Conversations", "Tin nhắn & Trò chuyện"],
        ["msgAndConverCategoryDesc"] = ["Customize message appearance and behavior", "Tùy chỉnh hiển thị và hành vi tin nhắn"],
        ["callsCategoryTitle"] = ["Calls", "Cuộc gọi"],
        ["callsCategoryDesc"] = ["Customize the incoming and outgoing calls", "Tuỳ chỉnh cuộc gọi đến và đi"],
        ["privacyCategoryTitle"] = ["Privacy", "Quyền riêng tư"],
        ["privacyCategoryDesc"] = ["Control activity status and messages", "Kiểm soát trạng thái hoạt động và tin nhắn"],
        ["adsAndTrackingCategoryTitle"] = ["Ads & tracking", "Quảng cáo & theo dõi"],
        ["adsAndTrackingCategoryDesc"] = ["Hide ads and limit tracking", "Ẩn quảng cáo và hạn chế theo dõi"],
        ["uiCategoryTitle"] = ["User interface", "Giao diện"],
        ["uiCategoryDesc"] = ["Customize user interface", "Tùy giao diện ứng dụng"],
        ["profileCategoryDesc"] = ["Customize profile settings", "Tùy chỉnh cài đặt hồ sơ"],
        ["groupCategoryTitle"] = ["Groups", "Nhóm"],
        ["groupCategoryDesc"] = ["Customize group features", "Tùy chỉnh các tính năng liên quan đến nhóm"],
        ["advancedFeaturesCategoryTitle"] = ["Advanced features", "Tính năng nâng cao"],
        ["advancedFeaturesCategoryDesc"] = ["Advanced features and options", "Các tính năng và tuỳ chọn nâng cao"],
        ["backupAndRestoreCategoryTitle"] = ["Backup & restore", "Sao lưu & khôi phục"],
        ["backupAndRestoreCategoryDesc"] = ["Manage backups and configuration", "Quản lý dữ liệu sao lưu và cấu hình"],
        // Buttons
        ["reloadDexKitCacheBtnTitle"] = ["Force reload DexKit cache", "Buộc tải lại bộ nhớ đệm DexKit"],
        ["restartAppBtnTitle"] = ["Restart app", "Khởi động lại ứng dụng"],

        // Calls
        ["callRingtoneSubCategoryTitle"] = ["Incoming-call sounds", "Âm thanh cuộc gọi đến"],
        ["customRingtoneTitle"] = ["Custom call ringtone", "Nhạc chuông cuộc gọi tuỳ chỉnh"],
        ["customRingtoneDesc"] = ["Play a random saved file on each incoming call", "Phát ngẫu nhiên một tệp đã lưu cho mỗi cuộc gọi đến"],
        ["addRingtoneFilesTitle"] = ["Add ringtone files", "Thêm tệp nhạc chuông"],
        ["addRingtoneFilesDesc"] = ["Pick one or more audio files to randomize", "Chọn một hoặc nhiều tệp âm thanh để dùng ngẫu nhiên"],
        ["clearRingtoneFilesTitle"] = ["Clear custom ringtone files", "Xoá tệp nhạc chuông tuỳ chỉnh"],
        ["clearRingtoneFilesDesc"] = ["Remove all added audio files", "Xoá tất cả tệp âm thanh đã thêm"],

        //Messages & Conversations
        ["chatHeadSubCategoryTitle"] = ["Mini Chat (Chat Head)"],
        ["chatHeadTitle"] = ["Replace Android Bubble conversations with Mini Chat", "Thay thế bong bóng hội thoại Android bằng Mini Chat"],
        ["chatHeadDesc"] = ["Requires Android 11 or higher", "Yêu cầu Android 11 trở lên"],

        ["disappearingMessagesSubCategoryTitle"] = ["Disappearing messages", "Tin nhắn tự xoá"],
        ["ttlOverrideTitle"] = ["Override disappearing messages config", "Ghi đè cấu hình tin nhắn tự xoá"],
        ["ttlOverrideDesc"] = ["Only works for threads that have disappearing messages enabled", "Chỉ hoạt động với các cuộc trò chuyện đã bật tin nhắn tự xoá"],
        ["ttlTimeTitle"] = ["Disappearing message time", "Thời gian tin nhắn tự xoá"],
        ["ttlTimeDesc"] = ["Enter value (milliseconds)", "Nhập giá trị (mili giây)"],

        ["antiRecallDeleteSubCategoryTitle"] = ["Recalled and deleted messages", "Thu hồi và xoá tin nhắn"],
        ["antiRecallTitle"] = ["Anti-Recall", "Chống thu hồi tin nhắn"],
        ["antiDeleteTitle"] = ["Anti-Delete", "Chống xoá tin nhắn"],
        ["antiRecallIncludeMeTitle"] = ["Include my recalled messages", "Bao gồm tin nhắn tôi đã thu hồi"],
        ["antiDeleteIncludeMyDeletionTitle"] = ["Include messages deleted by me", "Bao gồm tin nhắn được tôi xoá"],

        ["effectsAndContentSubCategoryTitle"] = ["Effects & content", "Hiệu ứng & nội dung"],
        ["hideFullscreenEffectsTitle"] = ["Hide fullscreen effects", "Ẩn hiệu ứng toàn màn hình"],
        ["hideFullscreenEffectsDesc"] = ["Hide fullscreen effects when certain messages are received", "Ẩn hiệu ứng toàn màn hình khi nhận được một số tin nhắn nhất định"],
        ["shareHiddenStickerPackTitle"] = ["Allow sharing hidden sticker packs", "Cho phép chia sẻ bộ sticker ẩn"],

        ["mediaQualitySubCategoryTitle"] = ["Media quality", "Chất lượng nội dung đa phương tiện"],
        ["defaultOriginalQualityTitle"] = ["Default to Original quality when selecting images from gallery", "Mặc định chọn chất lượng Original khi chọn ảnh từ thư viện"],
        ["defaultOriginalQualityDesc"] = ["Requires the \"Unlock ZCloud\" feature to work", "Yêu cầu tính năng \"Mở khoá ZCloud\" được bật"],
        ["defaultOriginalQualityForPastedImagesTitle"] = ["Send pasted images in Original quality", "Gửi ảnh được dán ở chất lượng Original"],
        ["defaultOriginalQualityForPastedImagesDesc"] = ["Requires the \"Unlock ZCloud\" feature to work", "Yêu cầu tính năng \"Mở khoá ZCloud\" được bật"],
        ["defaultOriginalQualityShareTitle"] = ["Send shared images in Original quality", "Gửi ảnh được chia sẻ ở chất lượng Original"],
        ["defaultOriginalQualityShareDesc"] = ["Requires the \"Unlock ZCloud\" feature to work, does not work when forwarding photos", "Yêu cầu tính năng \"Mở khoá ZCloud\" được bật, không hoạt động khi chuyển tiếp ảnh"],
        ["defaultOriginalQualityCameraTitle"] = ["Send camera images in Original quality", "Gửi ảnh chụp từ camera ở chất lượng Original"],
        ["defaultOriginalQualityCameraDesc"] = ["Requires the \"Unlock ZCloud\" feature to work", "Yêu cầu tính năng \"Mở khoá ZCloud\" được bật"],

        // Privacy
        ["privacyStatusControlSubCategoryTitle"] = ["Control activity status and messages", "Kiểm soát trạng thái hoạt động và tin nhắn"],
        ["silentTypingTitle"] = ["Hide typing indicators", "Ẩn trạng thái đang nhập"],
        ["blockSendSeenTitle"] = ["Hide \"Seen\" status", "Ẩn trạng thái Đã xem"],

        // Ads and tracking
        ["adsSubCategoryTitle"] = ["Ads", "Quảng cáo"],
        ["hideMediaBoxTitle"] = ["Hide Media Box", "Ẩn Media Box"],
        ["hideBizBoxTitle"] = ["Hide Business Box", "Ẩn Business Box"],
        ["hideZInstantAdsTitle"] = ["Hide ZInstant Ads", "Ẩn quảng cáo ZInstant"],
        ["hideZInstantAdsDesc"] = ["Hide ads in Messages tab", "Ẩn quảng cáo trong tab Tin nhắn"],
        ["hideTimelineAdsTitle"] = ["Hide Ads in Timeline", "Ẩn quảng cáo trong Nhật Ký"],
        ["blockAdsEndpointsTitle"] = ["Block ads network endpoints", "Chặn yêu cầu mạng quảng cáo"],

        ["logTrackSubCategoryTitle"] = ["Logging and tracking", "Ghi nhật ký và theo dõi"],
        ["disableFirebaseLoggingTitle"] = ["Disable Firebase logging", "Tắt ghi nhật ký Firebase"],
        ["disableZaloTrackingTitle"] = ["Disable Zalo tracking", "Tắt tính năng theo dõi của Zalo"],
        ["blockQosEndpointsTitle"] = ["Block QoS network endpoints", "Chặn yêu cầu mạng QoS"],

        // User interface
        ["converMenuSubCategoryTitle"] = ["Conversation menu", "Menu trò chuyện"],
        ["extendedGridMenuTitle"] = ["Enable extended grid menu", "Kích hoạt chat menu mở rộng"],
        ["extendedGroupRightMenuTitle"] = ["Enable extended group right menu", "Kích hoạt menu nhóm mở rộng"],
        ["extendedGroupSettingMenuTitle"] = ["Enable extended group settings menu", "Kích hoạt menu cài đặt nhóm mở rộng"],

        ["bottomRowSubCategoryTitle"] = ["Bottom row", "Thanh dưới"],
        ["customizeBottomRowTitle"] = ["Enable bottom row customization", "Kích hoạt tuỳ chỉnh thanh dưới"],
        ["hideDiscoveryTabTitle"] = ["Hide Discovery tab", "Ẩn tab Khám Phá"],
        ["hideNewsfeedTabTitle"] = ["Hide Newsfeed tab", "Ẩn tab Tường Nhà"],
        ["showGroupsTabTitle"] = ["Show Groups tab", "Hiện tab Nhóm"],
        ["showMoreTabTitle"] = ["Show More tab", "Hiện tab Thêm"],

        ["backgroundImagesSubCategoryTitle"] = ["Background images", "Ảnh nền"],
        ["customBackgroundTitle"] = ["Custom background", "Hình nền tuỳ chỉnh"],
        ["customBackgroundDesc"] = ["Only available when custom theme are disabled", "Không khả dụng khi chủ đề tuỳ chỉnh được bật"],
        ["addBackgroundImagesTitle"] = ["Add background images", "Thêm ảnh nền"],
        ["addBackgroundImagesDesc"] = ["Pick one or more images to randomize", "Chọn một hoặc nhiều ảnh để dùng ngẫu nhiên"],
        ["clearBackgroundImagesTitle"] = ["Clear custom background images", "Xoá ảnh nền tuỳ chỉnh"],
        ["clearBackgroundImagesDesc"] = ["Remove all added images", "Xoá tất cả ảnh đã thêm"],

        ["bilibiliThemeSubCategoryTitle"] = ["Custom theme", "Chủ đề tuỳ chỉnh"],
        ["useBilibiliThemeTitle"] = ["Use custom theme", "Sử dụng chủ đề tuỳ chỉnh"],
        ["useBilibiliThemeDesc"] = ["Takes effect after restarting the app", "Có hiệu lực sau khi khởi động lại ứng dụng"],
        ["manageBilibiliThemesTitle"] = ["Manage installed custom themes", "Quản lý các chủ đề tuỳ chỉnh đã cài đặt"],
        ["manageBilibiliThemesDesc"] = ["Select, export, or delete installed custom themes", "Chọn, xuất, hoặc xoá các chủ đề tuỳ chỉnh đã cài đặt"],
        ["addBilibiliThemeFromFileTitle"] = ["Add theme from file", "Thêm chủ đề từ tệp"],
        ["addBilibiliThemeFromFileDesc"] = ["Pick one or more theme zip files to import", "Chọn một hoặc nhiều tệp zip chủ đề để nhập"],
        ["joinOurDiscordServer"] = ["Join our Discord server", "Tham gia máy chủ Discord của chúng tôi"],
        ["toGetMoreCustomThemes"] = ["to get more custom themes", "để nhận thêm các chủ đề tuỳ chỉnh"],

        // Group
        ["groupRoleSubCategoryTitle"] = ["Group roles", "Vai trò trong nhóm"],
        ["fakeGroupRoleTitle"] = ["Fake my role in groups", "Giả mạo vai trò trong nhóm"],
        ["fakeRoleTitle"] = ["Fake role", "Vai trò giả mạo"],

        // Advanced features
        ["paidFeaturesSubCategoryTitle"] = ["Paid features", "Chức năng trả phí"],
        ["unlockZCloudTitle"] = ["Unlock ZCloud", "Mở khoá ZCloud"],
        ["unlockZCloudDesc"] = ["Does not increase My Documents capacity (Server side checks)", "Không tăng dung lượng bộ nhớ My Documents (được kiểm tra trên máy chủ)"],
        ["unlockZStyleTitle"] = ["Unlock ZStyle", "Mở khoá ZStyle"],
        ["unlockZStyleDesc"] = ["Does not unlock the profile customization feature exclusive to ZStyle (Server side checks)", "Không mở khóa tính năng tùy chỉnh hồ sơ dành riêng cho ZStyle (được kiểm tra trên máy chủ)"],

        ["profileSubCategoryTitle"] = ["Profile", "Hồ sơ"],
        ["restoreProfileMusicTitle"] = ["Restore profile music options", "Phục hồi tuỳ chọn nhạc nền hồ sơ"],
        ["restoreProfileMusicDesc"] = ["Replace the ZStyle profile music options", "Thay thế tuỳ chọn chọn nhạc nền hồ sơ bằng ZStyle"],

        ["microGSubCategoryTitle"] = ["MicroG"],
        ["useMicroGTitle"] = ["Use MicroG instead of Google Mobile Services", "Sử dụng MicroG thay vì Google Mobile Services"],
        ["useMicroGDesc"] = ["Always enabled on builds patched by Morphe", "Luôn bật khi vá bằng Morphe"],
        ["microGVariantTitle"] = ["MicroG variant", "Biến thể MicroG"],

        // Backup and restore
        ["backupMessagesSubCategoryTitle"] = ["Backup messages", "Sao lưu tin nhắn"],
        ["restoreGoogleDriveBackupTitle"] = ["Restore Google Drive backup options", "Phục hồi tuỳ chọn sao lưu ảnh bằng Google Drive"],
        ["restoreGoogleDriveBackupDesc"] = ["Replace the ZCloud backup options", "Thay thế tuỳ chọn sao lưu bằng ZCloud"],

        ["configBackupRestoreSubCategoryTitle"] = ["Configuration backup & restore", "Sao lưu & Khôi phục cấu hình"],
        ["exportConfigFileTitle"] = ["Export configuration file", "Xuất tệp cấu hình"],
        ["exportConfigFileDesc"] = ["Save to Downloads/ZaloXposed", "Lưu vào thư mục Downloads/ZaloXposed"],
        ["importConfigFileTitle"] = ["Import configuration from file", "Nhập cấu hình từ tệp"],
        ["importConfigFileDesc"] = ["Choose a JSON file", "Chọn tệp JSON từ bộ nhớ"],
        ["resetConfigTitle"] = ["Reset ZaloXposed configuration", "Đặt lại cấu hình ZaloXposed"],

        // Extended settings
        ["extendedSettingsCategoryTitle"] = ["Extended Settings", "Cài đặt mở rộng"],
        ["extendedSettingsCategoryDesc"] = ["Advanced/hidden settings inside Zalo", "Các cài đặt nâng cao/ẩn bên trong Zalo"],
        ["openSettingViewTitle"] = ["Open old Settings view", "Mở giao diện cài đặt cũ"],
        ["openBuildInfoViewTitle"] = ["Open Build Info view", "Mở giao diện thông tin phiên bản"],
        ["openBuildInfoViewDesc"] = ["Can be opened by tapping the Zalo version 10 times in Settings > About Zalo", "Có thể mở bằng cách nhấn 10 lần vào phiên bản Zalo trong Cài đặt > Giới thiệu về Zalo"],
        ["openCallLogsViewTitle"] = ["Open Call Logs view", "Mở giao diện \"Danh sách log\" cuộc gọi"],

        // Dynamic / headers
        ["moduleSettingsDesc"] = ["{0} settings", "Cài đặt {0}"],
        ["moduleSettingsHeaderTitle"] = ["{0} Settings", "Cài đặt {0}"],

        ["roleAdmin"] = ["Admin", "Phó nhóm"],
        ["roleOwner"] = ["Owner", "Trưởng nhóm"],
        ["profile"] = ["Profile", "Hồ sơ"],
        ["friend"] = ["Friend", "Bạn bè"],
        ["friends"] = ["Friends", "Bạn bè"],
        ["group"] = ["Group", "Nhóm"],
        ["groups"] = ["Groups", "Nhóm"],
        ["export"] = ["Export", "Xuất"],
        ["delete"] = ["Delete", "Xoá"],

        ["bilibiliThemes"] = ["Installed custom themes", "Các chủ đề tuỳ chỉnh đã cài đặt"],
        ["exportSuccess"] = ["Exported config file to: ", "Đã xuất tệp cấu hình ra: "],
        ["exportSuccessFormat"] = ["Exported config file to: {0}", "Đã xuất tệp cấu hình ra: {0}"],
        ["exportFailed"] = ["Export failed (permission denied)!", "Xuất cấu hình thất bại (không có quyền bộ nhớ)!"],
        ["openFilePickerFailed"] = ["Cannot find activity to open file picker!", "Không tìm thấy Activity để mở trình chọn file!"],
        ["importSuccess"] = ["Configuration imported successfully, restart app to apply.", "Đã nhập cấu hình, khởi động lại app để áp dụng."],
        ["importFailed"] = ["Failed to read or parse configuration file!", "Không thể đọc tệp hoặc định dạng JSON không hợp lệ!"],
        ["importError"] = ["Error importing: ", "Lỗi khi nhập tệp: "],
        ["importErrorFormatted"] = ["Error importing: {0}", "Lỗi khi nhập tệp: {0}"],
        ["microGMissingTitle"] = ["MicroG client is not installed", "Ứng dụng khách MicroG chưa được cài đặt"],
        ["microGMissingDesc"] = ["A MicroG client is required, please download and install it from the link below, or disable the \"Use MicroG\" option in ZaloXposed settings if you are using rooted version.", "Cần có ứng dụng khách MicroG, vui lòng tải xuống và cài đặt từ liên kết bên dưới, hoặc tắt tùy chọn \"Sử dụng MicroG\" trong cài đặt ZaloXposed nếu bạn đang sử dụng phiên bản root."],
        ["cancel"] = ["Cancel", "Hủy"],
        ["gotoDownload"] = ["Go to download page", "Đi tới trang tải xuống"],
        ["amoledTheme"] = ["AMOLED Dark theme", "Chủ đề tối AMOLED"],
        ["bgImagesAdded"] = ["Added {0} image(s), skipped {1} duplicate(s).", "Đã thêm {0} ảnh, bỏ qua {1} ảnh trùng."],
        ["bgImagesCleared"] = ["Cleared {0} image(s)", "Đã xoá {0} ảnh"],
        ["bgImagesFailed"] = ["No valid image selected", "Không có ảnh hợp lệ nào được chọn"],
        ["bgImageCount"] = ["Saved {0} background images", "Đã lưu {0} ảnh nền"],
        ["bgImageCountEmpty"] = ["Saved 0 background images", "Đã lưu 0 ảnh nền"],
        ["ringtoneFilesAdded"] = ["Added {0} ringtone file(s), skipped {1} duplicate(s).", "Đã thêm {0} tệp nhạc chuông, bỏ qua {1} tệp trùng."],
        ["ringtoneFilesCleared"] = ["Cleared {0} ringtone file(s)", "Đã xoá {0} tệp nhạc chuông"],
        ["ringtoneFilesFailed"] = ["No valid audio file selected", "Không có tệp âm thanh hợp lệ nào được chọn"],
        ["ringtoneFileCount"] = ["Saved {0} ringtone files", "Đã lưu {0} tệp nhạc chuông"],
        ["ringtoneFileCountEmpty"] = ["Saved 0 ringtone files", "Đã lưu 0 tệp nhạc chuông"],
        ["exportThemeSuccessFormat"] = ["Exported theme to: {0}", "Đã xuất chủ đề ra: {0}"],
        ["exportThemeFailed"] = ["Export theme failed!", "Xuất chủ đề thất bại!"],
        ["deleteThemeTitle"] = ["Delete theme", "Xoá chủ đề"],
        ["deleteThemeMessageFormat"] = ["Delete theme \"{0}\"?", "Xoá chủ đề \"{0}\"?"],
        ["deleteThemeSuccess"] = ["Theme deleted", "Đã xoá chủ đề"],
        ["deleteThemeFailed"] = ["Delete theme failed!", "Xoá chủ đề thất bại!"],
        ["deleteAllBilibiliThemes"] = ["Delete all custom themes", "Xoá tất cả chủ đề tuỳ chỉnh"],
        ["deleteAllThemesTitle"] = ["Delete all themes", "Xoá tất cả chủ đề"],
        ["deleteAllThemesMessage"] = ["Are you sure you want to delete all custom themes? This action cannot be undone.", "Bạn có chắc chắn muốn xoá tất cả chủ đề tuỳ chỉnh không? Hành động này không thể hoàn tác."],
        ["deleteAllThemesSuccess"] = ["Deleted {0} theme(s)", "Đã xoá {0} chủ đề"],
        ["deleteAllThemesFailed"] = ["Failed to delete all themes!", "Xoá tất cả chủ đề thất bại!"],
        ["bilibiliThemesAdded"] = ["Added {0} theme(s), skipped {1} duplicate(s).", "Đã thêm {0} chủ đề, bỏ qua {1} chủ đề trùng."],
        ["bilibiliThemesAddedWithErrors"] = ["Added {0} theme(s), skipped {1} duplicate(s), failed {2}.", "Đã thêm {0} chủ đề, bỏ qua {1} chủ đề trùng, thất bại {2}."],
        ["bilibiliThemesFailed"] = ["No valid theme zip selected", "Không có tệp zip chủ đề hợp lệ nào được chọn"],
        ["downloadThemeFailed"] = ["Failed to download theme: {0}", "Tải chủ đề thất bại: {0}"],
        ["overwrite"] = ["Overwrite", "Ghi đè"],
        ["skip"] = ["Skip", "Bỏ qua"],
        ["overwriteThemeTitle"] = ["Theme already exists", "Chủ đề đã tồn tại"],
        ["overwriteThemeSingleMessageFormat"] = ["Theme \"{0}\" already exists. Do you want to overwrite it?", "Chủ đề \"{0}\" đã tồn tại. Bạn có muốn ghi đè không?"],
        ["overwriteThemeMultipleMessageFormat"] = ["{0} themes already exist:\n{1}\n\nDo you want to overwrite them?", "{0} chủ đề đã tồn tại:\n{1}\n\nBạn có muốn ghi đè tất cả không?"],
        ["downloadThemeFromUrlFailed"] = ["Failed to download {0} theme", "Tải chủ đề {0} thất bại"],
        ["bilibiliThemesAddedFromUrl"] = ["Theme {0} downloaded.", "Đã tải chủ đề {0}."],
        ["otherPatchesDetected"] = ["Other patch(es) detected, some exclusive features will be disabled.", "Phát hiện bản vá khác, một số tính năng độc quyền sẽ bị vô hiệu hoá."],
    };

    public static string Tr(string key)
    {
        if (string.IsNullOrEmpty(key))
            return "";
        if (key.Contains(' '))
            return key;
        string[] values = trans.GetValueOrDefault(key) ?? [];
        if (values == null || values.Length == 0)
        {
            Log.W("Missing string values for key " + key);
            return key;
        }
        if (values.Length == 1)
        {
            Log.I("Using default value for key " + key);
            return values[0];
        }
        return values[Utils.IsEnglish() ? 0 : 1];
    }

    public static string Tr(string key, params object[] args)
    {
        string format = Tr(key);
        try
        {
            format = string.Format(format, args);
        }
        catch (FormatException ex)
        {
            Log.E($"Format error for key '{key}': {ex.Message}");
        }
        return format;
    }
}