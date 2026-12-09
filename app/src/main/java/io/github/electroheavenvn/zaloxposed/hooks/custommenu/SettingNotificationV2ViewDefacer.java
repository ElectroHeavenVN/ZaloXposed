package io.github.electroheavenvn.zaloxposed.hooks.custommenu;

import android.annotation.SuppressLint;
import android.app.AlertDialog;
import android.content.ContentResolver;
import android.content.ContentValues;
import android.content.Context;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.graphics.Color;
import android.graphics.ImageDecoder;
import android.graphics.drawable.Animatable;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.GradientDrawable;
import android.net.Uri;
import android.os.Build;
import android.os.Environment;
import android.os.Handler;
import android.os.Looper;
import android.provider.MediaStore;
import android.text.TextUtils;
import android.text.format.Formatter;
import android.util.TypedValue;
import android.view.Gravity;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ImageView;
import android.widget.LinearLayout;
import android.widget.RelativeLayout;
import android.widget.TextView;
import android.widget.Toast;

import org.luckypray.dexkit.query.FindField;
import org.luckypray.dexkit.query.FindMethod;
import org.luckypray.dexkit.query.enums.StringMatchType;
import org.luckypray.dexkit.query.matchers.FieldMatcher;
import org.luckypray.dexkit.query.matchers.MethodMatcher;

import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.OutputStream;
import java.lang.reflect.Field;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.nio.charset.StandardCharsets;
import java.util.List;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.zip.ZipEntry;
import java.util.zip.ZipOutputStream;

import io.github.electroheavenvn.zaloxposed.misaka.mikoto.BilibiliThemeManager;
import io.github.electroheavenvn.zaloxposed.misaka.mikoto.BilibiliThemeUtils;
import io.github.electroheavenvn.zaloxposed.misaka.mikoto.BilibiliThemeUtils.ThemeInfo;
import io.github.electroheavenvn.zaloxposed.utilities.Config;
import io.github.electroheavenvn.zaloxposed.utilities.CoreUtilityHelper;
import io.github.electroheavenvn.zaloxposed.utilities.DexKitCache;
import io.github.electroheavenvn.zaloxposed.utilities.Logger;
import io.github.electroheavenvn.zaloxposed.utilities.ResourceHelper;
import io.github.electroheavenvn.zaloxposed.utilities.S;
import io.github.electroheavenvn.zaloxposed.utilities.Utils;

// will be used for custom theme selection
public final class SettingNotificationV2ViewDefacer extends SettingViewsDefacerBase
{
    private static final ExecutorService executor = Executors.newFixedThreadPool(4);
    @SuppressLint("StaticFieldLeak")
    private static LinearLayout rootLayout = null;
    private static Class<?> headerTextViewClass = null;
    @SuppressLint("StaticFieldLeak")
    private static TextView templateHeader = null;
    private static boolean deface = false;

    private static void createCustomMenu()
    {
        Context context = rootLayout.getContext();
        List<ThemeInfo> themes = BilibiliThemeUtils.LoadThemes();
        String selectedThemeId = Config.getSelectedBilibiliThemeID();
        final RelativeLayout[] selectedItemHolder = new RelativeLayout[1];
        for (int i = 0; i < themes.size(); i++)
        {
            try
            {
                ThemeInfo theme = themes.get(i);
                boolean isSelected = theme.id().equals(selectedThemeId);
                boolean showDivider = i + 1 < themes.size();
                RelativeLayout itemView = createCustomItemTheme(context, theme, isSelected, showDivider);
                if (isSelected)
                    selectedItemHolder[0] = itemView;
                ListItemSettingHelper.SetOnClickListener(itemView, v ->
                {
                    try
                    {
                        if (selectedItemHolder[0] == itemView && theme.id().equals(Config.getSelectedBilibiliThemeID()))
                            return;
                        if (selectedItemHolder[0] != null && selectedItemHolder[0] != itemView)
                            ListItemSettingHelper.SetTick(selectedItemHolder[0], false);
                        ListItemSettingHelper.SetTick(itemView, true);
                        selectedItemHolder[0] = itemView;
                        Config.setSelectedBilibiliThemeID(theme.id());
                    }
                    catch (Exception e) { Logger.e(e); }
                });
                rootLayout.addView(itemView);
            }
            catch (Exception e) { Logger.e(e); }
        }
        for (int i = 0; i < 5; i++)
            rootLayout.addView(createSeparator(context));
    }

    private static RelativeLayout createCustomItemTheme(Context context, ThemeInfo theme, boolean isSelected, boolean showDivider) throws Exception
    {
        RelativeLayout listItemSetting = ListItemSettingHelper.CreateNew(context);
        ListItemSettingHelper.SetTitle(listItemSetting, theme.name());
        String desc = Utils.IsEnglish() ? theme.descEn() : theme.descVi();
        if (TextUtils.isEmpty(desc))
            desc = Utils.IsEnglish() ? theme.descVi() : theme.descEn();
        String sizeText = Formatter.formatShortFileSize(context, theme.size());
        ListItemSettingHelper.SetSubtitle(listItemSetting, TextUtils.isEmpty(desc) ? sizeText : desc + "\n" + sizeText);
        // desc may wrap, then size still gets its own line
        ListItemSettingHelper.SetSubtitleMaxLine(listItemSetting, 3);
        ListItemSettingHelper.SetTick(listItemSetting, isSelected);
        if (showDivider)
            ListItemSettingHelper.ShowDivider(listItemSetting);
        else
            ListItemSettingHelper.HideDivider(listItemSetting);
        ImageView iconSetting = ListItemSettingHelper.GetIconSetting(listItemSetting);
        boolean isNewIcon = iconSetting == null;
        if (isNewIcon)
            iconSetting = ListItemSettingHelper.CreateIconSetting(context);
        int size = dp(context, 40);
        ViewGroup.LayoutParams lp = iconSetting.getLayoutParams();
        if (lp == null)
            lp = new ViewGroup.LayoutParams(size, size);
        else if (lp.width <= 0 && lp.height <= 0)
        {
            lp.width = size;
            lp.height = size;
        }
        iconSetting.setLayoutParams(lp);
        iconSetting.setScaleType(ImageView.ScaleType.CENTER_CROP);
        iconSetting.setVisibility(View.VISIBLE);
        if (isNewIcon)
            ListItemSettingHelper.SetIconSetting(listItemSetting, iconSetting);
        ListItemSettingHelper.SetLeadingItemVisibility(listItemSetting, View.VISIBLE);
        loadIconFromFile(iconSetting, theme.avatarFile());
        LinearLayout rightLayout = ListItemSettingHelper.GetLlRight(listItemSetting);
        LinearLayout actions = new LinearLayout(context);
        actions.setOrientation(LinearLayout.HORIZONTAL);
        actions.setGravity(Gravity.CENTER_VERTICAL);
        actions.setPadding(dp(context, 9), 0, 0, 0);
        LinearLayout.LayoutParams actionsLp = new LinearLayout.LayoutParams(LinearLayout.LayoutParams.WRAP_CONTENT, LinearLayout.LayoutParams.WRAP_CONTENT);
        actionsLp.gravity = Gravity.CENTER_VERTICAL;
        actions.setLayoutParams(actionsLp);
        // The ic_share... drawable already contains its own circle.
        // The trash icon needs one.
        actions.addView(createThemeActionIcon(context, "ic_share_external_line_24_sharesheet_placeholer", S.tr("export"), false, v -> exportThemeZip(context, theme)));
        actions.addView(createThemeActionIcon(context, "zds_ic_delete_line_24", S.tr("delete"), true, v -> confirmDeleteTheme(context, theme, listItemSetting)));
        rightLayout.addView(actions);
        return listItemSetting;
    }

    private static ImageView createThemeActionIcon(Context context, String drawableName, String contentDescription, boolean withCircleBg, View.OnClickListener listener)
    {
        ImageView imageView = new ImageView(context);
        int resId = ResourceHelper.GetDrawable(drawableName);
        if (resId != 0)
            imageView.setImageResource(resId);
        int padding = 0;
        if (withCircleBg)
        {
            GradientDrawable background = new GradientDrawable();
            background.setShape(GradientDrawable.OVAL);
            background.setColor(ResourceHelper.GetAttrColor(context, "btn_type_3_n", 0xFFF2F4F7));
            imageView.setBackground(background);
            imageView.setColorFilter(ResourceHelper.GetAttrColor(context, "TextColor1", 0xFF222222));
            padding = dp(context, 6);
        }
        imageView.setPadding(padding, padding, padding, padding);
        imageView.setScaleType(ImageView.ScaleType.CENTER_INSIDE);
        LinearLayout.LayoutParams lp = new LinearLayout.LayoutParams(dp(context, 36), dp(context, 36));
        lp.gravity = Gravity.CENTER_VERTICAL;
        lp.setMarginStart(dp(context, 4));
        imageView.setLayoutParams(lp);
        imageView.setContentDescription(contentDescription);
        TypedValue selectable = new TypedValue();
        if (context.getTheme().resolveAttribute(android.R.attr.selectableItemBackgroundBorderless, selectable, true) && selectable.resourceId != 0)
        {
            if (withCircleBg)
                imageView.setForeground(context.getDrawable(selectable.resourceId));
            else
                imageView.setBackgroundResource(selectable.resourceId);
        }
        imageView.setOnClickListener(listener);
        return imageView;
    }

    private static void exportThemeZip(Context context, ThemeInfo theme)
    {
        File themeDir = theme.avatarFile().getParentFile();
        if (themeDir == null)
            return;
        executor.execute(() ->
        {
            String exportedPath = null;
            Uri insertedUri = null;
            try
            {
                byte[] themeData = BilibiliThemeManager.GetThemeData(theme.id(), Integer.parseInt(CoreUtilityHelper.GetCurrentUserID()));
                String zipName = theme.id() + ".zip";
                if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.Q)
                {
                    ContentResolver resolver = context.getContentResolver();
                    Uri collection = MediaStore.Downloads.EXTERNAL_CONTENT_URI;
                    try
                    {
                        resolver.delete(collection, MediaStore.MediaColumns.DISPLAY_NAME + " = ?", new String[] { zipName });
                    }
                    catch (Exception ignored) { }
                    ContentValues values = new ContentValues();
                    values.put(MediaStore.MediaColumns.DISPLAY_NAME, zipName);
                    values.put(MediaStore.MediaColumns.MIME_TYPE, "application/zip");
                    values.put(MediaStore.MediaColumns.RELATIVE_PATH, Environment.DIRECTORY_DOWNLOADS + "/ZaloXposed/Themes/");
                    Uri uri = resolver.insert(collection, values);
                    insertedUri = uri;
                    if (uri != null)
                    {
                        try (OutputStream os = resolver.openOutputStream(uri, "w"))
                        {
                            if (os != null)
                            {
                                zipDirectory(themeDir, os, theme.id() + BilibiliThemeUtils.THEME_FILE_EXT, themeData);
                                exportedPath = "Download/ZaloXposed/Themes/" + zipName;
                            }
                        }
                    }
                }
                if (exportedPath == null)
                {
                    File exportDir = new File(Environment.getExternalStoragePublicDirectory(Environment.DIRECTORY_DOWNLOADS), "ZaloXposed/Themes");
                    if (!exportDir.exists())
                        exportDir.mkdirs();
                    File zipFile = new File(exportDir, zipName);
                    try (OutputStream os = new FileOutputStream(zipFile))
                    {
                        zipDirectory(themeDir, os, theme.id() + BilibiliThemeUtils.THEME_FILE_EXT, themeData);
                    }
                    exportedPath = zipFile.getAbsolutePath();
                }
            }
            catch (Throwable t)
            {
                if (insertedUri != null)
                {
                    try
                    {
                        context.getContentResolver().delete(insertedUri, null, null);
                    }
                    catch (Exception ignored) { }
                }
                Logger.e(t);
            }
            final String finalPath = exportedPath;
            new Handler(Looper.getMainLooper()).post(() ->
            {
                if (finalPath != null)
                    Toast.makeText(context, S.tr("exportThemeSuccessFormat", finalPath), Toast.LENGTH_LONG).show();
                else
                    Toast.makeText(context, S.tr("exportThemeFailed"), Toast.LENGTH_SHORT).show();
            });
        });
    }

    private static void zipDirectory(File dir, OutputStream outputStream, String themeDataFileName, byte[] themeData) throws IOException
    {
        ZipOutputStream zipOutputStream = new ZipOutputStream(outputStream, StandardCharsets.UTF_8);
        File parent = dir.getParentFile();
        String basePath = parent != null ? parent.getAbsolutePath() : dir.getAbsolutePath();
        addToZip(zipOutputStream, dir, basePath, themeDataFileName, themeData);
        zipOutputStream.finish();
        zipOutputStream.flush();
    }

    private static void addToZip(ZipOutputStream zipOutputStream, File file, String basePath, String themeDataFileName, byte[] themeData) throws IOException
    {
        String entryName = file.getAbsolutePath().substring(basePath.length()).replace(File.separatorChar, '/');
        while (entryName.startsWith("/"))
            entryName = entryName.substring(1);
        if (file.isDirectory())
        {
            File[] children = file.listFiles();
            if (children == null || children.length == 0)
            {
                zipOutputStream.putNextEntry(new ZipEntry(entryName + "/"));
                zipOutputStream.closeEntry();
                return;
            }
            for (File child : children)
                addToZip(zipOutputStream, child, basePath, themeDataFileName, themeData);
            return;
        }
        zipOutputStream.putNextEntry(new ZipEntry(entryName));
        if (file.getName().equals(themeDataFileName))
            zipOutputStream.write(themeData);
        else
        {
            try (FileInputStream inputStream = new FileInputStream(file))
            {
                byte[] buffer = new byte[8192];
                int read;
                while ((read = inputStream.read(buffer)) != -1)
                    zipOutputStream.write(buffer, 0, read);
            }
        }
        zipOutputStream.closeEntry();
    }

    private static void confirmDeleteTheme(Context context, ThemeInfo theme, RelativeLayout itemView)
    {
        try
        {
            new AlertDialog.Builder(context)
                .setTitle(S.tr("deleteThemeTitle"))
                .setMessage(S.tr("deleteThemeMessageFormat", theme.name()))
                .setPositiveButton(S.tr("delete"), (dialog, which) -> deleteTheme(context, theme, itemView))
                .setNegativeButton(S.tr("cancel"), null)
                .show();
        }
        catch (Throwable t)
        {
            Logger.e(t);
            deleteTheme(context, theme, itemView);
        }
    }

    private static void deleteTheme(Context context, ThemeInfo theme, RelativeLayout itemView)
    {
        File themeDir = theme.avatarFile().getParentFile();
        if (!BilibiliThemeUtils.DeleteRecursively(themeDir))
        {
            Logger.e("Failed to delete theme '" + theme.id() + "' at " + themeDir);
            Toast.makeText(context, S.tr("deleteThemeFailed"), Toast.LENGTH_SHORT).show();
            return;
        }
        if (theme.id().equals(Config.getSelectedBilibiliThemeID()))
        {
            Config.setSelectedBilibiliThemeID("");
            Config.setEnableBilibiliTheme(false);
        }
        if (rootLayout != null)
            rootLayout.removeView(itemView);
        Toast.makeText(context, S.tr("deleteThemeSuccess"), Toast.LENGTH_SHORT).show();
    }

    private static void loadIconFromFile(ImageView imageView, File file)
    {
        int maxSize = dp(imageView.getContext(), 48);
        executor.execute(() ->
        {
            if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.P)
            {
                try
                {
                    ImageDecoder.Source source = ImageDecoder.createSource(file);
                    Drawable drawable = ImageDecoder.decodeDrawable(source, (decoder, info, src) ->
                    {
                        int width = info.getSize().getWidth();
                        int height = info.getSize().getHeight();
                        if (width > maxSize || height > maxSize)
                        {
                            float scale = Math.min((float)maxSize / width, (float)maxSize / height);
                            decoder.setTargetSize(Math.max(1, Math.round(width * scale)), Math.max(1, Math.round(height * scale)));
                        }
                    });
                    imageView.post(() ->
                    {
                        imageView.setImageDrawable(drawable);
                        if (drawable instanceof Animatable animatable)
                        {
                            imageView.addOnAttachStateChangeListener(new View.OnAttachStateChangeListener()
                            {
                                @Override
                                public void onViewAttachedToWindow(View v) { animatable.start(); }
                                @Override
                                public void onViewDetachedFromWindow(View v) { animatable.stop(); }
                            });
                            if (imageView.isAttachedToWindow())
                                animatable.start();
                        }
                    });
                    return;
                }
                catch (Throwable t) { Logger.e(t); }
            }
            Bitmap bitmap = decodeScaledBitmap(file, maxSize);
            if (bitmap != null)
                imageView.post(() -> imageView.setImageBitmap(bitmap));
        });
    }

    private static Bitmap decodeScaledBitmap(File file, int maxSize)
    {
        try
        {
            BitmapFactory.Options bounds = new BitmapFactory.Options();
            bounds.inJustDecodeBounds = true;
            BitmapFactory.decodeFile(file.getAbsolutePath(), bounds);
            if (bounds.outWidth <= 0 || bounds.outHeight <= 0)
                return null;
            int sampleSize = 1;
            while (Math.max(bounds.outWidth, bounds.outHeight) / sampleSize > maxSize)
                sampleSize *= 2;
            BitmapFactory.Options options = new BitmapFactory.Options();
            options.inSampleSize = sampleSize;
            return BitmapFactory.decodeFile(file.getAbsolutePath(), options);
        }
        catch (Throwable t) { Logger.e(t); }
        return null;
    }

    @Override
    public void installDefacerHooks() throws Throwable
    {
        headerTextViewClass = Class.forName("com.zing.zalo.ui.widget.RobotoTextView", false, classLoader);
        Method inflate = DexKitCache.GetMethod("ZaloXposedSettings_SettingNotificationV2View_Inflate", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .declaredClass("com.zing.zalo.ui.settings.SettingNotificationV2View")
                .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                .returnType("android.view.View")
                .paramCount(3)
                .paramTypes("android.view.LayoutInflater", "android.widget.LinearLayout", "android.os.Bundle")
            )), classLoader);
        if (inflate == null)
            return;
        doHook(inflate, 10, chain ->
        {
            Object result = chain.proceed();
            if (ZaloXposedSettingsMenu.isOpenSettingMenu)
            {
                rootLayout = (LinearLayout)chain.getArg(1);
                deface = true;
            }
            else
            {
                rootLayout = null;
                deface = false;
            }
            textColor = null;
            return result;
        });
        Method initUI = DexKitCache.GetMethod("ZaloXposedSettings_SettingNotificationV2View_InitUI", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .declaredClass("com.zing.zalo.ui.settings.SettingNotificationV2View")
                .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                .returnType("void")
                .paramCount(0)
                .addUsingField(FieldMatcher.create().name("zds_ic_open_out_app_line_16"))
                .addUsingField(FieldMatcher.create().name("icon_02"))
                .addUsingField(FieldMatcher.create().name("setting_value_off"))
                .addUsingField("Landroid/os/Build$VERSION;->SDK_INT:I")
                .addInvoke("Lcom/zing/zalo/ui/settings/widget/ListItemSetting;->setOnClickListener(Landroid/view/View$OnClickListener;)V")
                .addInvoke("Lcom/zing/zalo/ui/settings/widget/ListItemSetting;->setCheckedChangeListener(Landroid/widget/CompoundButton$OnCheckedChangeListener;)V")
            )), classLoader);
        if (initUI == null)
            return;
        doHook(initUI, 10, chain ->
        {
            Object result = chain.proceed();
            if (!deface)
                return result;
            if (rootLayout == null)
                return result;
            templateHeader = null;
            try
            {
                loadTemplates();
                int count = rootLayout.getChildCount();
                for (int i = 0; i < count; i++)
                {
                    View child = rootLayout.getChildAt(i);
                    child.setVisibility(View.GONE);
                }
                createCustomMenu();
            }
            catch (Exception e) { Logger.e(e); }
            return result;
        });
        Method setActionBarTitle = DexKitCache.GetMethod("ZaloXposedSettings_SettingNotificationV2View_SetActionBarTitle", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .declaredClass("com.zing.zalo.ui.settings.SettingNotificationV2View")
                .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                .returnType("void")
                .paramCount(0)
                .addUsingField(FieldMatcher.create().name("str_setting_notification_title"))
                .addInvoke("Lcom/zing/zalo/zdesign/component/header/ZdsActionBar;->setMiddleTitle(Ljava/lang/String;)V")
            )), classLoader);
        if (setActionBarTitle == null)
            return;
        Field actionBarField = DexKitCache.GetField("ZaloXposedSettings_SettingNotificationV2View_ActionBar", () -> bridge.findField(FindField.create()
            .matcher(FieldMatcher.create()
                .declaredClass("com.zing.zalo.ui.zviews.ZaloViewNewActionBar")
                .modifiers(Modifier.PUBLIC)
                .type("com.zing.zalo.zdesign.component.header.ZdsActionBar")
            )), classLoader);
        doHook(setActionBarTitle, 10, chain ->
        {
            Object result = chain.proceed();
            if (!deface)
                return result;
            if (actionBarField == null)
                return result;
            try
            {
                Object actionBar = actionBarField.get(chain.getThisObject());
                if (actionBar == null)
                    return result;
                Method setMiddleTitle = actionBar.getClass().getMethod("setMiddleTitle", String.class);
                setMiddleTitle.invoke(actionBar, S.tr("bilibiliThemes"));
            }
            catch (Exception e) { Logger.e(e); }
            return result;
        });
        Method lateLoad = DexKitCache.GetMethod("ZaloXposedSettings_SettingNotificationV2View_LateLoad", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .declaredClass("com.zing.zalo.ui.settings.SettingNotificationV2View")
                .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                .returnType("void")
                .paramCount(0)
                .addUsingString("ENABLE_NOTIFY_BIRTHDAY_%s", StringMatchType.Equals)
                .addUsingString("%s", StringMatchType.Equals)
                .addUsingField(FieldMatcher.create().name("setting_value_on"))
                .addUsingField(FieldMatcher.create().name("setting_value_off"))
                .addUsingField(FieldMatcher.create().name("str_num_person"))
                .addUsingField(FieldMatcher.create().name("str_num_people"))
                .addInvoke("Lcom/zing/zalo/ui/settings/widget/ListItemSetting;->setSwitch(Z)V")
            )), classLoader);
        if (lateLoad == null)
            return;
        doHook(lateLoad, 10, chain ->
        {
            if (!deface)
                return chain.proceed();
            return null;
        });
    }

    private static void loadTemplates()
    {
        int count = rootLayout.getChildCount();
        for (int i = 0; i < count; i++)
        {
            View child = rootLayout.getChildAt(i);
            if (child.getVisibility() != View.VISIBLE)
                continue;
            if (templateHeader == null && child.getClass() == headerTextViewClass)
                templateHeader = (TextView)child;
        }
    }

    private static TextView createSubTitle(Context context) throws Exception
    {
        TextView textView = (TextView)headerTextViewClass.getConstructor(Context.class).newInstance(context);
        textView.setVisibility(View.VISIBLE);
        if (templateHeader != null)
        {
            textView.setTextColor(templateHeader.getTextColors());
            textView.setTextSize(TypedValue.COMPLEX_UNIT_PX, templateHeader.getTextSize());
            textView.setTypeface(templateHeader.getTypeface());
            textView.setPadding(templateHeader.getPaddingLeft(), templateHeader.getPaddingTop(), templateHeader.getPaddingRight(), templateHeader.getPaddingBottom());
            try
            {
                var state = templateHeader.getBackground().getConstantState();
                if (state != null)
                    textView.setBackground(state.newDrawable().mutate());
            }
            catch (Exception ignored)
            {
                textView.setBackgroundColor(Color.TRANSPARENT);
            }
            if (templateHeader.getLayoutParams() instanceof LinearLayout.LayoutParams)
            {
                LinearLayout.LayoutParams lp = new LinearLayout.LayoutParams((LinearLayout.LayoutParams)templateHeader.getLayoutParams());
                textView.setLayoutParams(lp);
            }
        }
        else
        {
            textView.setTextColor(0xFF808080);
            textView.setTextSize(TypedValue.COMPLEX_UNIT_SP, 14);
            textView.setBackgroundColor(Color.TRANSPARENT);
            int pad16 = dp(context, 16);
            int pad8 = dp(context, 8);
            textView.setPadding(pad16, pad16, pad16, pad8);
        }
        return textView;
    }
}