package io.github.electroheavenvn.zaloxposed.misaka.mikoto;

import android.app.Activity;
import android.content.Context;
import android.content.ContextWrapper;
import android.graphics.BitmapFactory;
import android.os.Handler;
import android.os.Looper;
import android.text.TextUtils;
import android.widget.Toast;

import org.json.JSONObject;

import java.io.BufferedReader;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.OutputStream;
import java.nio.charset.StandardCharsets;
import java.nio.file.AccessDeniedException;
import java.nio.file.Files;
import java.nio.file.LinkOption;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.List;

import io.github.electroheavenvn.zaloxposed.utilities.Logger;
import io.github.electroheavenvn.zaloxposed.utilities.Utils;

public final class BilibiliThemeUtils
{
    public static final String THEMES_DIR_NAME = "BilibiliThemes";
    public static final String AVATAR_FILE_NAME = "avatar.webp";
    public static final String METADATA_FILE_NAME = "metadata.json";
    public static final String THEME_FILE_EXT = ".zxtheme";
    public static final long MAX_METADATA_FILE_BYTES = 1024L * 1024L;

    public record ThemeInfo(String id, String name, String descEn, String descVi, File avatarFile, long size) { }

    private BilibiliThemeUtils() { }

    @SuppressWarnings("ResultOfMethodCallIgnored")
    public static File GetThemesDir(boolean createIfMissing)
    {
        String base = Utils.GetZaloXposedDir();
        if (TextUtils.isEmpty(base))
            return null;
        File dir = new File(base, THEMES_DIR_NAME);
        if (createIfMissing && !dir.exists())
            dir.mkdirs();
        return dir.isDirectory() ? dir : null;
    }

    public static List<ThemeInfo> LoadThemes()
    {
        List<ThemeInfo> themes = new ArrayList<>();
        File themesDir = GetThemesDir(false);
        if (themesDir == null)
            return themes;
        File[] entries = themesDir.listFiles();
        if (entries == null)
            return themes;
        for (File entry : entries)
        {
            ThemeInfo info = ParseThemeDir(entry, true);
            if (info != null)
                themes.add(info);
        }
        themes.sort((a, b) -> a.name().compareToIgnoreCase(b.name()));
        return themes;
    }

    public static ThemeInfo ParseThemeDir(File themeDir, boolean requireMatchingDirName)
    {
        if (themeDir == null || !themeDir.isDirectory())
            return null;
        String dirId = themeDir.getName();
        if (TextUtils.isEmpty(dirId) || dirId.trim().isEmpty())
            return null;
        File avatarFile = new File(themeDir, AVATAR_FILE_NAME);
        if (!avatarFile.isFile() || !avatarFile.canRead() || avatarFile.length() <= 0 || !IsValidImageFile(avatarFile))
        {
            if (requireMatchingDirName)
                Logger.w("Skipping theme '" + dirId + "': missing or invalid " + AVATAR_FILE_NAME);
            return null;
        }
        File metadataFile = new File(themeDir, METADATA_FILE_NAME);
        if (!metadataFile.isFile() || !metadataFile.canRead() || metadataFile.length() <= 0 || metadataFile.length() > MAX_METADATA_FILE_BYTES)
        {
            if (requireMatchingDirName)
                Logger.w("Skipping theme '" + dirId + "': missing or invalid " + METADATA_FILE_NAME);
            return null;
        }
        String jsonText = ReadUtf8File(metadataFile);
        if (TextUtils.isEmpty(jsonText))
        {
            if (requireMatchingDirName)
                Logger.w("Skipping theme '" + dirId + "': failed to read " + METADATA_FILE_NAME);
            return null;
        }
        if (jsonText.startsWith("\uFEFF"))
            jsonText = jsonText.substring(1);
        try
        {
            JSONObject json = new JSONObject(jsonText);
            Object rawId = json.opt("id");
            Object rawName = json.opt("name");
            Object rawDescEn = json.opt("desc_en");
            Object rawDescVi = json.opt("desc_vi");
            if (!(rawId instanceof String id) || !(rawName instanceof String name) || !(rawDescEn instanceof String descEn) || !(rawDescVi instanceof String descVi))
            {
                if (requireMatchingDirName)
                    Logger.w("Skipping theme '" + dirId + "': metadata.json field types mismatch");
                return null;
            }
            if (!IsValidThemeId(id))
            {
                if (requireMatchingDirName)
                    Logger.w("Skipping theme '" + dirId + "': invalid metadata id '" + id + "'");
                return null;
            }
            if (requireMatchingDirName && !dirId.equals(id))
            {
                Logger.w("Skipping theme '" + dirId + "': metadata id '" + id + "' does not match directory name");
                return null;
            }
            if (TextUtils.isEmpty(name.trim()))
            {
                if (requireMatchingDirName)
                    Logger.w("Skipping theme '" + dirId + "': metadata name is empty");
                return null;
            }
            File zxThemeFile = new File(themeDir, id + THEME_FILE_EXT);
            if (!zxThemeFile.isFile() || !zxThemeFile.canRead())
            {
                if (requireMatchingDirName)
                    Logger.w("Skipping theme '" + dirId + "': missing or unreadable " + id + THEME_FILE_EXT);
                return null;
            }
            return new ThemeInfo(id, name, descEn, descVi, avatarFile, zxThemeFile.length());
        }
        catch (Exception e)
        {
            Logger.w("Skipping theme '" + dirId + "': invalid metadata.json (" + e.getMessage() + ")");
            return null;
        }
    }

    public static boolean IsValidThemeId(String id)
    {
        if (TextUtils.isEmpty(id) || id.trim().isEmpty())
            return false;
        for (int i = 0; i < id.length(); i++)
        {
            char c = id.charAt(i);
            if (!Character.isLetterOrDigit(c) && c != '_' && c != '-')
                return false;
        }
        return true;
    }

    public static boolean IsValidImageFile(File file)
    {
        try
        {
            BitmapFactory.Options bounds = new BitmapFactory.Options();
            bounds.inJustDecodeBounds = true;
            BitmapFactory.decodeFile(file.getAbsolutePath(), bounds);
            return bounds.outWidth > 0 && bounds.outHeight > 0;
        }
        catch (Throwable ignored) { }
        return false;
    }

    public static String ReadUtf8File(File file)
    {
        StringBuilder sb = new StringBuilder();
        try (BufferedReader reader = new BufferedReader(new InputStreamReader(new FileInputStream(file), StandardCharsets.UTF_8)))
        {
            String line;
            while ((line = reader.readLine()) != null)
                sb.append(line).append('\n');
            return sb.toString();
        }
        catch (Exception e) { Logger.e(e); }
        return null;
    }

    public static boolean MoveOrCopyDir(File src, File dst)
    {
        if (src.renameTo(dst))
            return true;
        if (!CopyRecursively(src, dst))
        {
            DeleteRecursively(dst);
            return false;
        }
        return true;
    }

    public static boolean CopyRecursively(File src, File dst)
    {
        if (src.isDirectory())
        {
            if (!dst.exists() && !dst.mkdirs())
                return false;
            File[] children = src.listFiles();
            if (children != null)
            {
                for (File child : children)
                {
                    if (!CopyRecursively(child, new File(dst, child.getName())))
                        return false;
                }
            }
            return true;
        }
        try (InputStream in = new FileInputStream(src); OutputStream out = new FileOutputStream(dst))
        {
            byte[] buffer = new byte[8192];
            int read;
            while ((read = in.read(buffer)) != -1)
                out.write(buffer, 0, read);
            out.flush();
            return true;
        }
        catch (IOException e)
        {
            Logger.e(e);
            return false;
        }
    }

    public static boolean DeleteRecursively(File file)
    {
        if (file == null)
        {
            Logger.e("DeleteRecursively failed: target file is null");
            return false;
        }
        Path path = file.toPath();
        if (!Files.exists(path, LinkOption.NOFOLLOW_LINKS))
        {
            Logger.e("DeleteRecursively failed: target does not exist: " + file.getAbsolutePath());
            return false;
        }
        if (Files.isDirectory(path, LinkOption.NOFOLLOW_LINKS))
        {
            File[] children = file.listFiles();
            if (children == null)
            {
                Logger.e("DeleteRecursively failed: cannot list directory " + file.getAbsolutePath() + " (canRead=" + file.canRead() + ", canWrite=" + file.canWrite() + ", canExecute=" + file.canExecute() + ")");
                return false;
            }
            for (File child : children)
            {
                if (!DeleteRecursively(child))
                    return false;
            }
        }
        try
        {
            Files.delete(path);
            return true;
        }
        catch (AccessDeniedException e)
        {
            if (tryMakeWritableAndDelete(file, path))
                return true;
            logDeleteFailure(file, e);
            return false;
        }
        catch (IOException | SecurityException e)
        {
            logDeleteFailure(file, e);
            return false;
        }
    }

    @SuppressWarnings("ResultOfMethodCallIgnored")
    private static boolean tryMakeWritableAndDelete(File file, Path path)
    {
        try
        {
            File parent = file.getParentFile();
            if (parent != null)
                parent.setWritable(true, false);
            file.setWritable(true, false);
            Files.delete(path);
            return true;
        }
        catch (IOException | SecurityException ignored) { }
        return false;
    }

    private static void logDeleteFailure(File file, Throwable error)
    {
        File parent = file.getParentFile();
        String ownerInfo = "";
        try
        {
            ownerInfo = ", owner=" + Files.getOwner(file.toPath()).getName();
        }
        catch (Throwable ignored) { }
        Logger.e("DeleteRecursively failed to delete: " + file.getAbsolutePath() + " (canWrite=" + file.canWrite() + ", parentCanWrite=" + (parent != null && parent.canWrite()) + ownerInfo + ")", error);
    }

    public static Activity FindActivity(Context context)
    {
        Context ctx = context;
        while (ctx instanceof ContextWrapper contextWrapper)
        {
            if (ctx instanceof Activity activity)
                return activity;
            ctx = contextWrapper.getBaseContext();
        }
        return null;
    }

    public static void ShowToast(Context context, String message)
    {
        ShowToast(context, message, Toast.LENGTH_LONG);
    }

    public static void ShowToast(Context context, String message, int duration)
    {
        try
        {
            new Handler(Looper.getMainLooper()).post(() -> Toast.makeText(context, message, duration).show());
        }
        catch (Exception e) { Logger.e(e); }
    }
}