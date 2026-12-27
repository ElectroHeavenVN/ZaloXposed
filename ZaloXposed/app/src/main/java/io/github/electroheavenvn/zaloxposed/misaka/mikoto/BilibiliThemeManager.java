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
import java.lang.ref.WeakReference;
import java.net.HttpURLConnection;
import java.net.URI;
import java.net.URL;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Locale;
import java.util.Map;
import java.util.UUID;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.concurrent.atomic.AtomicBoolean;
import java.util.zip.ZipEntry;
import java.util.zip.ZipInputStream;

import io.github.electroheavenvn.zaloxposed.ZaloXposedGlobalContext;
import io.github.electroheavenvn.zaloxposed.utilities.Config;
import io.github.electroheavenvn.zaloxposed.utilities.CoreUtilityHelper;
import io.github.electroheavenvn.zaloxposed.utilities.Logger;
import io.github.electroheavenvn.zaloxposed.utilities.S;

public final class BilibiliThemeManager
{
    public static final int REQUEST_CODE_PICK_THEME_ZIPS = 4848;

    private static final long MAX_ZIP_UNCOMPRESSED_BYTES = 512L * 1024L * 1024L;
    private static final int MAX_ZIP_ENTRIES = 4096;
    private static final int MAX_HTTP_REDIRECTS = 5;
    private static final int HTTP_CONNECT_TIMEOUT_MS = 15_000;
    private static final int HTTP_READ_TIMEOUT_MS = 30_000;
    private static final String[] ZIP_MIME_TYPES = { "application/zip", "application/x-zip-compressed" };

    private static final ExecutorService executor = Executors.newSingleThreadExecutor();

    private record ImportCounts(int added, int skipped, int failed) { }
    private record PendingDuplicate(BilibiliThemeUtils.ThemeInfo info, File candidateDir, File targetDir) { }

    private BilibiliThemeManager() { }

    public static void Init()
    {
        try
        {
            if (Config.getEnableBilibiliTheme())
                SetSelectedTheme(Config.getSelectedBilibiliThemeID());
            else
                DisableCustomTheme();
            nativeInit(ZaloXposedGlobalContext.getZaloPackageName());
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
    public static native byte[] DecryptTheme(byte[] themeData, int userID);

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
        WeakReference<Activity> activityRef = new WeakReference<>(BilibiliThemeUtils.FindActivity(context));
        executor.execute(() ->
        {
            File themesDir = BilibiliThemeUtils.GetThemesDir(true);
            if (themesDir == null || !themesDir.canWrite())
            {
                if (themesDir != null)
                    Logger.e("HandlePickedThemeFiles failed: themes directory is not writable: " + themesDir.getAbsolutePath());
                BilibiliThemeUtils.ShowToast(appContext, S.tr("bilibiliThemesFailed"));
                return;
            }
            File tempBatchDir = new File(themesDir, ".tmp_import_" + UUID.randomUUID().toString().replace("-", ""));
            if (!tempBatchDir.mkdirs() && !tempBatchDir.isDirectory())
            {
                Logger.e("HandlePickedThemeFiles failed: cannot create temp directory: " + tempBatchDir.getAbsolutePath());
                BilibiliThemeUtils.ShowToast(appContext, S.tr("bilibiliThemesFailed"));
                return;
            }
            ContentResolver resolver = appContext.getContentResolver();
            int added = 0;
            int failed = 0;
            Map<String, PendingDuplicate> duplicatesById = new LinkedHashMap<>();
            boolean keepTempDirForDialog = false;
            try
            {
                for (int i = 0; i < uris.size(); i++)
                {
                    Uri uri = uris.get(i);
                    File uriExtractDir = new File(tempBatchDir, "uri_" + i);
                    if (!uriExtractDir.mkdirs() && !uriExtractDir.isDirectory())
                    {
                        failed++;
                        continue;
                    }
                    ImportCounts counts = stagePickedThemeZip(resolver, uri, uriExtractDir, themesDir, duplicatesById);
                    added += counts.added;
                    failed += counts.failed;
                }
                if (duplicatesById.isEmpty())
                {
                    showPickedThemesResultToast(appContext, added, 0, failed);
                    return;
                }
                keepTempDirForDialog = true;
                List<PendingDuplicate> duplicates = new ArrayList<>(duplicatesById.values());
                final int baseAdded = added;
                final int baseFailed = failed;
                new Handler(Looper.getMainLooper()).post(() -> confirmOverwritePickedThemes(activityRef, appContext, tempBatchDir, duplicates, baseAdded, baseFailed));
            }
            catch (Throwable t)
            {
                Logger.e(t);
                showPickedThemesResultToast(appContext, added, 0, failed + 1);
            }
            finally
            {
                if (!keepTempDirForDialog && tempBatchDir.exists())
                    BilibiliThemeUtils.DeleteRecursively(tempBatchDir);
            }
        });
    }

    private static void showPickedThemesResultToast(Context appContext, int added, int skipped, int failed)
    {
        String message;
        if (added == 0 && skipped == 0)
            message = S.tr("bilibiliThemesFailed");
        else if (failed > 0)
            message = S.tr("bilibiliThemesAddedWithErrors", added, skipped, failed);
        else
            message = S.tr("bilibiliThemesAdded", added, skipped);
        BilibiliThemeUtils.ShowToast(appContext, message);
    }

    private static void confirmOverwritePickedThemes(
        WeakReference<Activity> activityRef,
        Context appContext,
        File tempBatchDir,
        List<PendingDuplicate> duplicates,
        int baseAdded,
        int baseFailed)
    {
        Activity activity = activityRef.get();
        if (activity == null || activity.isFinishing() || activity.isDestroyed())
        {
            executor.execute(() ->
            {
                if (tempBatchDir.exists())
                    BilibiliThemeUtils.DeleteRecursively(tempBatchDir);
                showPickedThemesResultToast(appContext, baseAdded, duplicates.size(), baseFailed);
            });
            return;
        }
        String message;
        if (duplicates.size() == 1)
            message = S.tr("overwriteThemeSingleMessageFormat", duplicates.get(0).info.name());
        else
        {
            StringBuilder names = new StringBuilder();
            for (int i = 0; i < duplicates.size(); i++)
            {
                if (i > 0)
                    names.append('\n');
                names.append("• ").append(duplicates.get(i).info.name());
            }
            message = S.tr("overwriteThemeMultipleMessageFormat", duplicates.size(), names.toString());
        }
        AtomicBoolean handled = new AtomicBoolean(false);
        Runnable finishWithSkip = () ->
        {
            if (!handled.compareAndSet(false, true))
                return;
            executor.execute(() ->
            {
                if (tempBatchDir.exists())
                    BilibiliThemeUtils.DeleteRecursively(tempBatchDir);
                showPickedThemesResultToast(appContext, baseAdded, duplicates.size(), baseFailed);
            });
        };
        try
        {
            new AlertDialog.Builder(activity)
                .setTitle(S.tr("overwriteThemeTitle"))
                .setMessage(message)
                .setPositiveButton(S.tr("overwrite"), (dialog, which) ->
                {
                    if (!handled.compareAndSet(false, true))
                        return;
                    executor.execute(() ->
                    {
                        int added = baseAdded;
                        int failed = baseFailed;
                        try
                        {
                            for (PendingDuplicate dup : duplicates)
                            {
                                if (overwriteThemeDir(dup.candidateDir, dup.targetDir))
                                    added++;
                                else
                                    failed++;
                            }
                        }
                        finally
                        {
                            if (tempBatchDir.exists())
                                BilibiliThemeUtils.DeleteRecursively(tempBatchDir);
                        }
                        showPickedThemesResultToast(appContext, added, 0, failed);
                    });
                })
                .setNegativeButton(S.tr("skip"), (dialog, which) -> finishWithSkip.run())
                .setOnCancelListener(dialog -> finishWithSkip.run())
                .show();
        }
        catch (Throwable t)
        {
            Logger.e(t);
            finishWithSkip.run();
        }
    }

    public static void DownloadThemeFromUrl(Context context, String themeId)
    {
        Context resolvedContext = context != null ? context : CoreUtilityHelper.GetAppContext();
        Context appContext = resolvedContext != null && resolvedContext.getApplicationContext() != null ? resolvedContext.getApplicationContext() : resolvedContext;
        if (TextUtils.isEmpty(themeId) || TextUtils.isEmpty(themeId.trim()))
        {
            if (appContext != null)
                BilibiliThemeUtils.ShowToast(appContext, S.tr("downloadThemeFailed", 2));
            return;
        }
        //TODO: change to our hosted site
        String url = "https://electroheavenvn.github.io/api/Zalo/ZaloXposed/BilibiliThemes/" + themeId.trim() + ".zip";
        executor.execute(() ->
        {
            File themesDir = BilibiliThemeUtils.GetThemesDir(true);
            if (themesDir == null)
            {
                if (appContext != null)
                    BilibiliThemeUtils.ShowToast(appContext, S.tr("downloadThemeFailed", 3));
                return;
            }
            ImportCounts counts = importThemeZipFromUrl(url, themesDir);
            if (appContext == null)
                return;
            String message;
            if (counts.added == 0 && counts.skipped == 0 && counts.failed > 0)
                message = S.tr("downloadThemeFromUrlFailed", themeId);
            else
                message = S.tr("bilibiliThemesAddedFromUrl", themeId);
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

    private static ImportCounts importThemeZipFromUrl(String url, File themesDir)
    {
        HttpURLConnection connection = null;
        try
        {
            connection = openZipConnection(url);
            long contentLength = connection.getContentLengthLong();
            if (contentLength > MAX_ZIP_UNCOMPRESSED_BYTES)
            {
                Logger.e("importThemeZipFromUrl failed: remote file exceeds maximum allowed size: " + contentLength);
                return new ImportCounts(0, 0, 1);
            }
            try (InputStream rawIn = connection.getInputStream())
            {
                return importThemeZip(rawIn, themesDir);
            }
        }
        catch (Throwable t)
        {
            Logger.e(t);
            return new ImportCounts(0, 0, 1);
        }
        finally
        {
            if (connection != null)
                connection.disconnect();
        }
    }

    private static HttpURLConnection openZipConnection(String url) throws IOException
    {
        String currentUrl = url;
        for (int redirects = 0; redirects <= MAX_HTTP_REDIRECTS; redirects++)
        {
            URI currentUri;
            try
            {
                currentUri = URI.create(currentUrl);
            }
            catch (IllegalArgumentException e)
            {
                throw new IOException("Invalid URL: " + currentUrl, e);
            }
            String scheme = currentUri.getScheme();
            if (!"http".equalsIgnoreCase(scheme) && !"https".equalsIgnoreCase(scheme))
                throw new IOException("Unsupported URL scheme: " + scheme);
            URL targetUrl = currentUri.toURL();
            HttpURLConnection conn = (HttpURLConnection)targetUrl.openConnection();
            conn.setInstanceFollowRedirects(false);
            conn.setConnectTimeout(HTTP_CONNECT_TIMEOUT_MS);
            conn.setReadTimeout(HTTP_READ_TIMEOUT_MS);
            conn.setRequestMethod("GET");
            conn.setRequestProperty("User-Agent", "ZaloXposed");
            conn.setRequestProperty("Accept", "application/zip, application/octet-stream, */*");
            int code = conn.getResponseCode();
            if (code == HttpURLConnection.HTTP_MOVED_PERM
                || code == HttpURLConnection.HTTP_MOVED_TEMP
                || code == HttpURLConnection.HTTP_SEE_OTHER
                || code == 307
                || code == 308)
            {
                String location = conn.getHeaderField("Location");
                conn.disconnect();
                if (TextUtils.isEmpty(location))
                    throw new IOException("Redirect without Location header");
                currentUrl = currentUri.resolve(location).toString();
                continue;
            }
            if (code < 200 || code >= 300)
            {
                conn.disconnect();
                throw new IOException("HTTP error code: " + code);
            }
            return conn;
        }
        throw new IOException("Too many redirects");
    }

    private static ImportCounts stagePickedThemeZip(ContentResolver resolver, Uri uri, File extractDir, File themesDir, Map<String, PendingDuplicate> duplicatesById)
    {
        if (!maybeZipUri(resolver, uri))
            return new ImportCounts(0, 0, 1);
        try (InputStream rawIn = resolver.openInputStream(uri))
        {
            if (rawIn == null)
                return new ImportCounts(0, 0, 1);
            if (!safeExtractZip(rawIn, extractDir))
                return new ImportCounts(0, 0, 1);
            List<File> candidates = new ArrayList<>();
            collectThemeCandidates(extractDir, candidates, 0);
            if (candidates.isEmpty())
                return new ImportCounts(0, 0, 1);
            int added = 0;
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
                    duplicatesById.put(info.id(), new PendingDuplicate(info, candidateDir, targetDir));
                    continue;
                }
                if (BilibiliThemeUtils.MoveOrCopyDir(candidateDir, targetDir))
                    added++;
                else
                    failed++;
            }
            return new ImportCounts(added, 0, failed);
        }
        catch (Throwable t)
        {
            Logger.e(t);
            return new ImportCounts(0, 0, 1);
        }
    }

    private static ImportCounts importThemeZip(InputStream rawIn, File themesDir)
    {
        if (rawIn == null)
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
            if (!safeExtractZip(rawIn, tempExtractDir))
                return new ImportCounts(0, 0, 1);
            List<File> candidates = new ArrayList<>();
            collectThemeCandidates(tempExtractDir, candidates, 0);
            if (candidates.isEmpty())
                return new ImportCounts(0, 0, 1);
            int added = 0;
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
                File zxThemeFile = new File(candidateDir, info.id() + BilibiliThemeUtils.THEME_FILE_EXT);
                int uid = 0;
                try
                {
                    String currentUserId = CoreUtilityHelper.GetCurrentUserID();
                    uid = Integer.parseInt(currentUserId);
                }
                catch (Throwable t) { Logger.e(t); }
                if (uid != 0)
                {
                    byte[] decryptedData = DecryptTheme(Files.readAllBytes(zxThemeFile.toPath()), uid);
                    if (decryptedData.length > 0)
                        Files.write(zxThemeFile.toPath(), decryptedData);
                }
                boolean ok = targetDir.exists()
                    ? overwriteThemeDir(candidateDir, targetDir)
                    : BilibiliThemeUtils.MoveOrCopyDir(candidateDir, targetDir);
                if (ok)
                    added++;
                else
                    failed++;
            }
            return new ImportCounts(added, 0, failed);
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

    @SuppressWarnings("ResultOfMethodCallIgnored")
    private static boolean overwriteThemeDir(File candidateDir, File targetDir)
    {
        if (!targetDir.exists())
            return BilibiliThemeUtils.MoveOrCopyDir(candidateDir, targetDir);
        File backupDir = new File(targetDir.getParentFile(), ".tmp_bak_" + UUID.randomUUID().toString().replace("-", ""));
        if (targetDir.renameTo(backupDir))
        {
            if (BilibiliThemeUtils.MoveOrCopyDir(candidateDir, targetDir))
            {
                BilibiliThemeUtils.DeleteRecursively(backupDir);
                return true;
            }
            backupDir.renameTo(targetDir);
            return false;
        }
        if (!BilibiliThemeUtils.DeleteRecursively(targetDir))
            return false;
        return BilibiliThemeUtils.MoveOrCopyDir(candidateDir, targetDir);
    }

    private static boolean maybeZipUri(ContentResolver resolver, Uri uri)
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
        String name = null;
        try (Cursor cursor = resolver.query(uri, new String[] { OpenableColumns.DISPLAY_NAME }, null, null, null))
        {
            if (cursor != null && cursor.moveToFirst())
                name = cursor.getString(0);
        }
        catch (Exception ignored) { }
        if (name != null)
            return name.toLowerCase(Locale.ROOT).endsWith(".zip");
        return mime == null || "application/octet-stream".equalsIgnoreCase(mime);
    }

    private static boolean safeExtractZip(InputStream rawIn, File destDir) throws IOException
    {
        String canonicalDestDir = destDir.getCanonicalPath() + File.separator;
        int entryCount = 0;
        long totalBytes = 0;
        byte[] buffer = new byte[8192];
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