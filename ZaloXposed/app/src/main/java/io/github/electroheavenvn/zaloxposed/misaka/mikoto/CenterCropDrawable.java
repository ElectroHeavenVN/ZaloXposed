package io.github.electroheavenvn.zaloxposed.misaka.mikoto;

import android.graphics.Bitmap;
import android.graphics.Canvas;
import android.graphics.ColorFilter;
import android.graphics.Matrix;
import android.graphics.Paint;
import android.graphics.PixelFormat;
import android.graphics.Rect;
import android.graphics.drawable.Drawable;

@SuppressWarnings("NullableProblems")
public final class CenterCropDrawable extends Drawable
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