package io.github.electroheavenvn.zaloxposed.hooks.bili;

import android.content.res.ColorStateList;
import android.content.res.Resources;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.graphics.Canvas;
import android.graphics.ColorFilter;
import android.graphics.ImageDecoder;
import android.graphics.Matrix;
import android.graphics.Paint;
import android.graphics.PixelFormat;
import android.graphics.PorterDuff;
import android.graphics.Rect;
import android.graphics.drawable.Animatable;
import android.graphics.drawable.BitmapDrawable;
import android.graphics.drawable.Drawable;
import android.os.Build;
import android.view.Gravity;
import android.view.View;
import android.view.ViewGroup;
import android.widget.EditText;
import android.widget.FrameLayout;
import android.widget.ImageView;
import android.widget.TextView;

import java.io.InputStream;
import java.util.HashMap;
import java.util.Locale;
import java.util.Map;

import io.github.electroheavenvn.zaloxposed.ZaloXposedModule;
import io.github.electroheavenvn.zaloxposed.biribiri.BilibiliTheme;
import io.github.electroheavenvn.zaloxposed.utilities.Logger;
import io.github.electroheavenvn.zaloxposed.utilities.ResourceHelper;

public final class BilibiliThemeUtils
{
    private BilibiliThemeUtils() { }
    private static final Map<String, Bitmap> bitmapsCache = new HashMap<>();
    private static final Map<String, Drawable> animatedCache = new HashMap<>();

    public static Drawable LoadThemeImg(String name, boolean centerCrop, Resources resources)
    {
        Drawable animated = loadAnimated(name, centerCrop);
        if (animated != null)
            return animated;
        Bitmap bitmap = bitmapsCache.get(name);
        if (bitmap == null)
        {
            try (InputStream stream = ZaloXposedModule.assetManager.open("themes/" + BilibiliTheme.GetName() + "/skin/" + name))
            {
                bitmap = BitmapFactory.decodeStream(stream);
                if (bitmap != null)
                    bitmapsCache.put(name, bitmap);
            }
            catch (Throwable t) { Logger.e(t); }
        }
        if (bitmap == null)
            return null;
        if (centerCrop)
            return new CenterCropDrawable(bitmap);
        BitmapDrawable drawable = new BitmapDrawable(resources, bitmap);
        drawable.setGravity(Gravity.FILL);
        return drawable;
    }

    public static Drawable LoadThemeImg(String name, Resources resources)
    {
        Drawable animated = loadAnimated(name, false);
        if (animated != null)
            return animated;
        Bitmap bitmap = bitmapsCache.get(name);
        if (bitmap == null)
        {
            try (InputStream stream = ZaloXposedModule.assetManager.open("themes/" + BilibiliTheme.GetName() + "/skin/" + name))
            {
                bitmap = BitmapFactory.decodeStream(stream);
                if (bitmap != null)
                    bitmapsCache.put(name, bitmap);
            }
            catch (Throwable t) { Logger.e(t); }
        }
        if (bitmap == null)
            return null;
        return new BitmapDrawable(resources, bitmap);
    }

    public static void SetForegroundColor(View view, boolean includeHint, int color)
    {
        if (view == null)
            return;
        if (view instanceof TextView tv)
        {
            tv.setTextColor(color);
            if (includeHint && tv instanceof EditText et)
                et.setHintTextColor(color);
        }
        else if (view instanceof ImageView iv)
        {
            iv.setBackground(null);
            iv.clearColorFilter();
            Drawable drawable = iv.getDrawable();
            if (drawable == null)
                return;
            if (drawable instanceof Animatable)
                return;
            int w = drawable.getIntrinsicWidth();
            int h = drawable.getIntrinsicHeight();
            if (w <= 0 || h <= 0)
            {
                w = iv.getWidth();
                h = iv.getHeight();
            }
            if (w <= 0 || h <= 0)
                return;
            Bitmap bitmap = Bitmap.createBitmap(w, h, Bitmap.Config.ARGB_8888);
            Canvas canvas = new Canvas(bitmap);
            drawable.setBounds(0, 0, w, h);
            drawable.draw(canvas);
            int[] pixels = new int[w * h];
            bitmap.getPixels(pixels, 0, w, 0, 0, w, h);
            for (int i = 0; i < pixels.length; i++)
                // keep alpha, change RGB
                pixels[i] &= color;
            bitmap.setPixels(pixels, 0, w, 0, 0, w, h);
            iv.setImageTintList(null);
            iv.setImageDrawable(new BitmapDrawable(iv.getResources(), bitmap));
            iv.setImageTintMode(PorterDuff.Mode.SRC_IN);
            iv.setImageTintList(ColorStateList.valueOf(color));
        }
        else if (view instanceof ViewGroup group)
        {
            for (int i = 0; i < group.getChildCount(); i++)
                SetForegroundColor(group.getChildAt(i), includeHint, color);
        }
    }

    public static void ResizeIcon(View icon, int width)
    {
        if (icon == null)
            return;
        ViewGroup.LayoutParams lp = icon.getLayoutParams();
        if (lp != null)
        {
            lp.width = width;
            icon.setLayoutParams(lp);
        }
        icon.setScaleX(1.25f);
        icon.setScaleY(1.25f);
    }

    public static void RaiseIndicator(View bar)
    {
        if (bar == null)
            return;
        try
        {
            ViewGroup.LayoutParams lp = bar.getLayoutParams();
            if (lp instanceof ViewGroup.MarginLayoutParams margins)
            {
                int bottom = Math.round(3 * bar.getResources().getDisplayMetrics().density);
                if (margins.bottomMargin != bottom)
                {
                    margins.bottomMargin = bottom;
                    bar.setLayoutParams(margins);
                }
            }
        }
        catch (Throwable ignored) { }
    }

    public static void StyleLegacyContactTabs(ViewGroup root)
    {
        if (root == null)
            return;
        SetForegroundColor(root, false, BilibiliTheme.GetTopRowForegroundColor());
        int[] tabIds = new int[] { ResourceHelper.GetId("tv_friends"), ResourceHelper.GetId("tv_groups"), ResourceHelper.GetId("tv_pages") };
        for (int id : tabIds)
        {
            View tab = root.findViewById(id);
            if (tab == null || !(tab.getParent() instanceof ViewGroup cell))
                continue;
            tab.setBackground(null);
            View bar = null;
            for (int i = 0; i < cell.getChildCount(); i++)
            {
                View child = cell.getChildAt(i);
                if (!"zaloxposed_legacy_indicator".equals(child.getTag()))
                    continue;
                bar = child;
                break;
            }
            float density = cell.getResources().getDisplayMetrics().density;
            if (bar == null)
            {
                bar = new View(cell.getContext());
                bar.setTag("zaloxposed_legacy_indicator");
                bar.setBackgroundColor(BilibiliTheme.GetTopRowForegroundColor());
                int height = Math.max(1, Math.round(1.5f * density));
                cell.addView(bar, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MATCH_PARENT, height, Gravity.BOTTOM));
            }
            ViewGroup.LayoutParams params = bar.getLayoutParams();
            if (params instanceof ViewGroup.MarginLayoutParams margins)
            {
                int lift = Math.round(1.5f * density);
                if (margins.bottomMargin != lift)
                {
                    margins.bottomMargin = lift;
                    bar.setLayoutParams(margins);
                }
            }
            bar.setVisibility(tab.isSelected() ? View.VISIBLE : View.GONE);
        }
    }

    private static Drawable loadAnimated(String name, boolean centerCrop)
    {
        if (name == null)
            return null;
        String lower = name.toLowerCase(Locale.ROOT);
        if ((!lower.endsWith(".webp") && !lower.endsWith(".gif")) || Build.VERSION.SDK_INT < Build.VERSION_CODES.P)
            return null;
        String cacheKey = centerCrop ? name + "#centerCrop" : name;
        synchronized (animatedCache)
        {
            Drawable cached = animatedCache.get(cacheKey);
            if (cached != null)
                return cached;
            try
            {
                String assetPath = "themes/" + BilibiliTheme.GetName() + "/skin/" + name;
                ImageDecoder.Source source = ImageDecoder.createSource(ZaloXposedModule.assetManager, assetPath);
                Drawable decoded = ImageDecoder.decodeDrawable(source);
                if (!(decoded instanceof Animatable))
                    return null; // static image
                Drawable result = new AnimatedDrawableDelegate(decoded, centerCrop);
                animatedCache.put(cacheKey, result);
                return result;
            }
            catch (Throwable t) { Logger.e(t); }
            return null;
        }
    }

    private static final class AnimatedDrawableDelegate extends Drawable implements Animatable, Drawable.Callback
    {
        private final Drawable inner;
        private final boolean centerCrop;

        private AnimatedDrawableDelegate(Drawable inner, boolean centerCrop)
        {
            this.inner = inner;
            this.centerCrop = centerCrop;
            inner.setCallback(this);
        }

        @Override
        public boolean setVisible(boolean visible, boolean restart)
        {
            boolean changed = super.setVisible(visible, restart);
            inner.setVisible(visible, restart);
            if (inner instanceof Animatable animatable)
            {
                if (visible)
                    animatable.start();
                else
                    animatable.stop();
            }
            return changed;
        }

        @Override
        public void draw(Canvas canvas)
        {
            if (!centerCrop)
            {
                inner.draw(canvas);
                return;
            }
            Rect bounds = getBounds();
            if (bounds.isEmpty())
                return;
            int saveCount = canvas.save();
            canvas.clipRect(bounds);
            inner.draw(canvas);
            canvas.restoreToCount(saveCount);
        }

        @Override
        public void setAlpha(int alpha) { inner.setAlpha(alpha); }

        @Override
        public void setColorFilter(ColorFilter cf) { inner.setColorFilter(cf); }

        @Override
        public int getOpacity() { return inner.getOpacity(); }

        @Override
        public int getIntrinsicWidth() { return inner.getIntrinsicWidth(); }

        @Override
        public int getIntrinsicHeight() { return inner.getIntrinsicHeight(); }

        @Override
        public void setBounds(int left, int top, int right, int bottom)
        {
            super.setBounds(left, top, right, bottom);
            if (!centerCrop)
            {
                inner.setBounds(left, top, right, bottom);
                return;
            }
            int w = right - left;
            int h = bottom - top;
            int iw = inner.getIntrinsicWidth();
            int ih = inner.getIntrinsicHeight();
            if (w <= 0 || h <= 0 || iw <= 0 || ih <= 0)
            {
                inner.setBounds(left, top, right, bottom);
                return;
            }
            float scale = Math.max(w / (float)iw, h / (float)ih);
            int dw = Math.max(w, Math.round(iw * scale));
            int dh = Math.max(h, Math.round(ih * scale));
            int dl = left + (w - dw) / 2;
            int dt = top + (h - dh) / 2;
            inner.setBounds(dl, dt, dl + dw, dt + dh);
        }

        @Override
        public boolean setState(int[] stateSet)
        {
            boolean changed = super.setState(stateSet);
            inner.setState(stateSet);
            return changed;
        }

        @Override
        public void invalidateDrawable(Drawable who) { invalidateSelf(); }

        @Override
        public void scheduleDrawable(Drawable who, Runnable what, long when) { scheduleSelf(what, when); }

        @Override
        public void unscheduleDrawable(Drawable who, Runnable what) { unscheduleSelf(what); }

        @Override
        public void start()
        {
            if (inner instanceof Animatable animatable)
                animatable.start();
        }

        @Override
        public void stop()
        {
            if (inner instanceof Animatable animatable)
                animatable.stop();
        }

        @Override
        public boolean isRunning()
        {
            return inner instanceof Animatable animatable && animatable.isRunning();
        }
    }

    @SuppressWarnings("NullableProblems")
    private static final class CenterCropDrawable extends Drawable
    {
        private final Bitmap bitmap;
        private final Paint paint = new Paint(Paint.ANTI_ALIAS_FLAG | Paint.FILTER_BITMAP_FLAG);
        private final Matrix matrix = new Matrix();

        private CenterCropDrawable(Bitmap bitmap) { this.bitmap = bitmap; }

        @Override
        public void draw(Canvas canvas)
        {
            Rect bounds = getBounds();
            int w = bounds.width();
            int h = bounds.height();
            if (w <= 0 || h <= 0)
                return;
            float scale = Math.max(w / (float)bitmap.getWidth(), h / (float)bitmap.getHeight());
            float dw = bitmap.getWidth() * scale;
            float dh = bitmap.getHeight() * scale;
            canvas.save();
            canvas.clipRect(bounds);
            canvas.translate(bounds.left + (w - dw) / 2f, bounds.bottom - dh);
            matrix.setScale(scale, scale);
            canvas.drawBitmap(bitmap, matrix, paint);
            canvas.restore();
        }

        @Override
        public void setAlpha(int alpha) { paint.setAlpha(alpha); }

        @Override
        public void setColorFilter(ColorFilter cf) { paint.setColorFilter(cf); }

        @Override
        public int getOpacity() { return PixelFormat.TRANSLUCENT; }
    }
}