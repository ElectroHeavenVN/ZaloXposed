package io.github.electroheavenvn.zaloxposed.misaka.mikoto;

import android.graphics.Canvas;
import android.graphics.ColorFilter;
import android.graphics.Rect;
import android.graphics.drawable.Animatable;
import android.graphics.drawable.Drawable;

public final class AnimatedDrawable extends Drawable implements Animatable, Drawable.Callback
{
    private final Drawable inner;
    private final boolean centerCrop;

    private AnimatedDrawable(Drawable inner, boolean centerCrop)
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