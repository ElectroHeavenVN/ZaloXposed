package io.github.electroheavenvn.zaloxposed.misaka.mikoto;

import android.app.Activity;
import android.app.AlertDialog;
import android.content.ClipData;
import android.content.ContentResolver;
import android.content.Context;
import android.content.Intent;
import android.database.Cursor;
import android.net.Uri;
import android.os.Handler;
import android.os.Looper;
import android.provider.OpenableColumns;
import android.text.TextUtils;

import java.io.BufferedInputStream;
import java.io.File;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;
import java.nio.charset.StandardCharsets;
import java.util.ArrayList;
import java.util.List;
import java.util.Locale;
import java.util.UUID;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.zip.ZipEntry;
import java.util.zip.ZipInputStream;

import io.github.electroheavenvn.zaloxposed.Common;
import io.github.electroheavenvn.zaloxposed.utilities.Config;
import io.github.electroheavenvn.zaloxposed.utilities.Logger;
import io.github.electroheavenvn.zaloxposed.utilities.S;

public final class BilibiliThemeManager
{
    public static final int REQUEST_CODE_PICK_THEME_ZIPS = 4848;

    private static final long MAX_ZIP_UNCOMPRESSED_BYTES = 512L * 1024L * 1024L;
    private static final int MAX_ZIP_ENTRIES = 4096;
    private static final String[] ZIP_MIME_TYPES = { "application/zip", "application/x-zip-compressed" };

    private static final ExecutorService executor = Executors.newSingleThreadExecutor();

    private record ImportCounts(int added, int skipped, int failed) { }

    private BilibiliThemeManager() { }

    public static void Init()
    {
        if (Config.getEnableBilibiliTheme())
            SetSelectedTheme(Config.getSelectedBilibiliThemeID());
        else
            DisableCustomTheme();
        try
        {
            nativeInit(Common.getPackageName());
        }
        catch (Exception e) { Logger.e(e); }
    }

    public static native void SetSelectedTheme(String id);

    public static native void DisableCustomTheme();

    public static native boolean IsBilibiliThemeEnabled();

    private static native void nativeInit(String packageName);

    public static native int GetMyHeaderDisplayNameColor();
    public static native int GetMyHeaderUserIDColor();
    public static native int GetMyHeaderProfileLabelColor();
    public static native int GetMyHeaderFriendsColor();
    public static native int GetMyHeaderFriendCountColor();
    public static native int GetMyHeaderGroupsColor();
    public static native int GetMyHeaderGroupCountColor();
    public static native int GetMyHeaderDividerColor();
    public static native int GetMyHeaderBgAlignment();
    public static native int GetMyHeaderDefaultColor();
    public static native String GetMyHeaderBgExt();
    public static native byte[] GetMyHeaderBgData();
    public static native byte[] GetThemeData(String themeID, int userID);

    public static void PickThemeFilesToAdd(Context context)
    {
        if (context == null)
            return;
        try
        {
            Activity activity = BilibiliThemeUtils.FindActivity(context);
            if (activity == null)
            {
                BilibiliThemeUtils.ShowToast(context, S.tr("openFilePickerFailed"));
                return;
            }
            Intent intent = new Intent(Intent.ACTION_OPEN_DOCUMENT);
            intent.addCategory(Intent.CATEGORY_OPENABLE);
            intent.setType("application/zip");
            intent.putExtra(Intent.EXTRA_MIME_TYPES, ZIP_MIME_TYPES);
            intent.putExtra(Intent.EXTRA_ALLOW_MULTIPLE, true);
            intent.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
            activity.startActivityForResult(intent, REQUEST_CODE_PICK_THEME_ZIPS);
        }
        catch (Exception e)
        {
            Logger.e(e);
            try
            {
                Activity activity = BilibiliThemeUtils.FindActivity(context);
                if (activity != null)
                {
                    Intent intent = new Intent(Intent.ACTION_GET_CONTENT);
                    intent.addCategory(Intent.CATEGORY_OPENABLE);
                    intent.setType("application/zip");
                    intent.putExtra(Intent.EXTRA_MIME_TYPES, ZIP_MIME_TYPES);
                    intent.putExtra(Intent.EXTRA_ALLOW_MULTIPLE, true);
                    activity.startActivityForResult(intent, REQUEST_CODE_PICK_THEME_ZIPS);
                }
            }
            catch (Exception ex) { Logger.e(ex); }
        }
    }

    public static void HandlePickedThemeFiles(Context context, Intent data)
    {
        if (context == null || data == null)
            return;
        List<Uri> uris = new ArrayList<>();
        try
        {
            ClipData clip = data.getClipData();
            if (clip != null)
            {
                for (int i = 0; i < clip.getItemCount(); i++)
                {
                    Uri uri = clip.getItemAt(i).getUri();
                    if (uri != null)
                        uris.add(uri);
                }
            }
            else if (data.getData() != null)
                uris.add(data.getData());
        }
        catch (Exception e) { Logger.e(e); }
        if (uris.isEmpty())
        {
            BilibiliThemeUtils.ShowToast(context, S.tr("bilibiliThemesFailed"));
            return;
        }
        Context appContext = context.getApplicationContext() != null ? context.getApplicationContext() : context;
        executor.execute(() ->
        {
            File themesDir = BilibiliThemeUtils.GetThemesDir(true);
            if (themesDir == null)
            {
                BilibiliThemeUtils.ShowToast(appContext, S.tr("bilibiliThemesFailed"));
                return;
            }
            ContentResolver resolver = appContext.getContentResolver();
            int added = 0;
            int skipped = 0;
            int failed = 0;
            for (Uri uri : uris)
            {
                ImportCounts counts = importThemeZip(resolver, uri, themesDir);
                added += counts.added;
                skipped += counts.skipped;
                failed += counts.failed;
            }
            String message;
            if (added == 0 && skipped == 0)
                message = S.tr("bilibiliThemesFailed");
            else if (failed > 0)
                message = S.tr("bilibiliThemesAddedWithErrors", added, skipped, failed);
            else
                message = S.tr("bilibiliThemesAdded", added, skipped);
            BilibiliThemeUtils.ShowToast(appContext, message);
        });
    }

    public static void DeleteAllThemes(Context context)
    {
        if (context == null)
            return;
        Runnable showDialog = () ->
        {
            try
            {
                Activity activity = BilibiliThemeUtils.FindActivity(context);
                if (activity != null && (activity.isFinishing() || activity.isDestroyed()))
                    return;
                Context dialogContext = activity != null ? activity : context;
                new AlertDialog.Builder(dialogContext)
                    .setTitle(S.tr("deleteAllThemesTitle"))
                    .setMessage(S.tr("deleteAllThemesMessage"))
                    .setPositiveButton(S.tr("delete"), (dialog, which) -> performDeleteAllThemes(context))
                    .setNegativeButton(S.tr("cancel"), null)
                    .show();
            }
            catch (Throwable t) { Logger.e(t); }
        };
        if (Looper.myLooper() == Looper.getMainLooper())
            showDialog.run();
        else
            new Handler(Looper.getMainLooper()).post(showDialog);
    }

    private static void performDeleteAllThemes(Context context)
    {
        Context appContext = context.getApplicationContext() != null ? context.getApplicationContext() : context;
        executor.execute(() ->
        {
            int deleted = 0;
            boolean allDeleted = true;
            try
            {
                File themesDir = BilibiliThemeUtils.GetThemesDir(false);
                if (themesDir != null && themesDir.exists() && themesDir.isDirectory())
                {
                    File[] entries = themesDir.listFiles();
                    if (entries == null)
                    {
                        Logger.e("DeleteAllThemes failed: cannot list themes directory " + themesDir.getAbsolutePath());
                        allDeleted = false;
                    }
                    else
                    {
                        for (File entry : entries)
                        {
                            boolean isThemeDir = entry.isDirectory() && !entry.getName().startsWith(".");
                            if (BilibiliThemeUtils.DeleteRecursively(entry))
                            {
                                if (isThemeDir)
                                    deleted++;
                            }
                            else
                            {
                                Logger.e("DeleteAllThemes failed for entry: " + entry.getAbsolutePath());
                                allDeleted = false;
                            }
                        }
                    }
                }
                if (!TextUtils.isEmpty(Config.getSelectedBilibiliThemeID()))
                {
                    Config.setSelectedBilibiliThemeID("");
                    Config.setEnableBilibiliTheme(false);
                }
            }
            catch (Throwable t)
            {
                Logger.e(t);
                allDeleted = false;
            }
            BilibiliThemeUtils.ShowToast(appContext, allDeleted ? S.tr("deleteAllThemesSuccess", deleted) : S.tr("deleteAllThemesFailed"));
        });
    }

    private static ImportCounts importThemeZip(ContentResolver resolver, Uri uri, File themesDir)
    {
        if (!isLikelyZipUri(resolver, uri))
            return new ImportCounts(0, 0, 1);
        if (!themesDir.canWrite())
        {
            Logger.e("importThemeZip failed: themes directory is not writable: " + themesDir.getAbsolutePath());
            return new ImportCounts(0, 0, 1);
        }
        File tempExtractDir = new File(themesDir, ".tmp_import_" + UUID.randomUUID().toString().replace("-", ""));
        if (!tempExtractDir.mkdirs() && !tempExtractDir.isDirectory())
        {
            Logger.e("importThemeZip failed: cannot create temp directory: " + tempExtractDir.getAbsolutePath());
            return new ImportCounts(0, 0, 1);
        }
        try
        {
            if (!extractZipSafely(resolver, uri, tempExtractDir))
                return new ImportCounts(0, 0, 1);
            List<File> candidates = new ArrayList<>();
            collectThemeCandidates(tempExtractDir, candidates, 0);
            if (candidates.isEmpty())
                return new ImportCounts(0, 0, 1);
            int added = 0;
            int skipped = 0;
            int failed = 0;
            for (File candidateDir : candidates)
            {
                BilibiliThemeUtils.ThemeInfo info = BilibiliThemeUtils.ParseThemeDir(candidateDir, false);
                if (info == null)
                {
                    failed++;
                    continue;
                }
                File targetDir = new File(themesDir, info.id());
                if (targetDir.exists())
                {
                    skipped++;
                    continue;
                }
                if (BilibiliThemeUtils.MoveOrCopyDir(candidateDir, targetDir))
                    added++;
                else
                    failed++;
            }
            return new ImportCounts(added, skipped, failed);
        }
        catch (Throwable t)
        {
            Logger.e(t);
            return new ImportCounts(0, 0, 1);
        }
        finally
        {
            if (tempExtractDir.exists())
                BilibiliThemeUtils.DeleteRecursively(tempExtractDir);
        }
    }

    private static boolean isLikelyZipUri(ContentResolver resolver, Uri uri)
    {
        String mime = null;
        try
        {
            mime = resolver.getType(uri);
        }
        catch (Exception ignored) { }
        if (mime != null)
        {
            String lowerMime = mime.toLowerCase(Locale.ROOT);
            for (String allowed : ZIP_MIME_TYPES)
            {
                if (allowed.equals(lowerMime))
                    return true;
            }
        }
        String name = getDisplayName(resolver, uri);
        if (name != null)
            return name.toLowerCase(Locale.ROOT).endsWith(".zip");
        return mime == null || "application/octet-stream".equalsIgnoreCase(mime);
    }

    private static String getDisplayName(ContentResolver resolver, Uri uri)
    {
        try (Cursor cursor = resolver.query(uri, new String[] { OpenableColumns.DISPLAY_NAME }, null, null, null))
        {
            if (cursor != null && cursor.moveToFirst())
                return cursor.getString(0);
        }
        catch (Exception ignored) { }
        return null;
    }

    private static boolean extractZipSafely(ContentResolver resolver, Uri uri, File destDir) throws IOException
    {
        String canonicalDestDir = destDir.getCanonicalPath() + File.separator;
        int entryCount = 0;
        long totalBytes = 0;
        byte[] buffer = new byte[8192];
        try (InputStream rawIn = resolver.openInputStream(uri))
        {
            if (rawIn == null)
                return false;
            try (ZipInputStream zis = new ZipInputStream(new BufferedInputStream(rawIn), StandardCharsets.UTF_8))
            {
                ZipEntry entry;
                while ((entry = zis.getNextEntry()) != null)
                {
                    entryCount++;
                    if (entryCount > MAX_ZIP_ENTRIES)
                        throw new IOException("Too many zip entries");
                    String name = entry.getName();
                    if (name == null)
                    {
                        zis.closeEntry();
                        continue;
                    }
                    name = name.replace('\\', '/');
                    while (name.startsWith("/"))
                        name = name.substring(1);
                    if (name.isEmpty() || name.equals("__MACOSX") || name.startsWith("__MACOSX/"))
                    {
                        zis.closeEntry();
                        continue;
                    }
                    File outFile = new File(destDir, name);
                    String canonicalOutFile = outFile.getCanonicalPath();
                    if (!canonicalOutFile.startsWith(canonicalDestDir))
                        throw new SecurityException("Zip slip detected: " + name);
                    if (entry.isDirectory())
                    {
                        if (!outFile.exists() && !outFile.mkdirs())
                            throw new IOException("Failed to create directory: " + outFile);
                    }
                    else
                    {
                        File parent = outFile.getParentFile();
                        if (parent != null && !parent.exists() && !parent.mkdirs())
                            throw new IOException("Failed to create directory: " + parent);
                        try (OutputStream out = new FileOutputStream(outFile))
                        {
                            int read;
                            while ((read = zis.read(buffer)) != -1)
                            {
                                totalBytes += read;
                                if (totalBytes > MAX_ZIP_UNCOMPRESSED_BYTES)
                                    throw new IOException("Zip file exceeds maximum allowed size");
                                out.write(buffer, 0, read);
                            }
                        }
                    }
                    zis.closeEntry();
                }
            }
        }
        return entryCount > 0;
    }

    private static void collectThemeCandidates(File dir, List<File> out, int depth)
    {
        if (dir == null || !dir.isDirectory() || depth > 3)
            return;
        File metadataFile = new File(dir, BilibiliThemeUtils.METADATA_FILE_NAME);
        if (metadataFile.isFile())
        {
            out.add(dir);
            return;
        }
        File[] children = dir.listFiles();
        if (children == null)
            return;
        for (File child : children)
        {
            if (!child.isDirectory())
                continue;
            String name = child.getName();
            if ("__MACOSX".equals(name) || name.startsWith("."))
                continue;
            collectThemeCandidates(child, out, depth + 1);
        }
    }

    public interface Alignment
    {
        int Default = 0;
        int Left = 1;
        int HorizontalCenter = 2;
        int Right = 4;
        int Top = 8;
        int Bottom = 16;
        int VerticalCenter = 32;
    }
}