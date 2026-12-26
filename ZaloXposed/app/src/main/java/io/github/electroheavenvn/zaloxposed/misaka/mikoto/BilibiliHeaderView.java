package io.github.electroheavenvn.zaloxposed.misaka.mikoto;

import android.annotation.SuppressLint;
import android.content.ClipData;
import android.content.ClipboardManager;
import android.content.Context;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.graphics.Canvas;
import android.graphics.Color;
import android.graphics.ImageDecoder;
import android.graphics.Matrix;
import android.graphics.Outline;
import android.graphics.Paint;
import android.graphics.Path;
import android.graphics.SurfaceTexture;
import android.graphics.Typeface;
import android.graphics.drawable.Animatable;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.GradientDrawable;
import android.graphics.drawable.InsetDrawable;
import android.media.MediaDataSource;
import android.media.MediaPlayer;
import android.os.Build;
import android.text.TextUtils;
import android.util.TypedValue;
import android.view.Gravity;
import android.view.Surface;
import android.view.TextureView;
import android.view.View;
import android.view.ViewOutlineProvider;
import android.widget.FrameLayout;
import android.widget.ImageView;
import android.widget.LinearLayout;
import android.widget.TextView;

import java.nio.ByteBuffer;
import java.util.Locale;
import io.github.electroheavenvn.zaloxposed.utilities.CoreUtilityHelper;
import io.github.electroheavenvn.zaloxposed.utilities.Logger;
import io.github.electroheavenvn.zaloxposed.utilities.ResourceHelper;
import io.github.electroheavenvn.zaloxposed.utilities.S;

// TODO: avatar frame from current custom theme
public class BilibiliHeaderView extends LinearLayout
{
    public enum BadgeType
    {
        NONE,
        BASIC,
        PRO,
        MAX
    }

    private final ImageView avatarImg;
    private final TextView nameLabel;
    private final TextView badgeLabel;
    private final GradientDrawable badgeBg;
    private String badgeTextOverride;
    private final int badgeStrokeWidth;
    private final TextView profileLabel;
    private final TextView friendsCountLabel;
    private final TextView friendsLabel;
    private final TextView groupsCountLabel;
    private final TextView groupsLabel;
    private final View statusBubble;
    private final ImageView statusIconImg;
    private ImageView bgImageView;
    private final Matrix bgImageMatrix = new Matrix();
    private TextureView bgVideoView;
    private MediaPlayer bgPlayer;
    private Surface bgSurface;
    private final Matrix bgVideoMatrix = new Matrix();
    private int bgVideoWidth;
    private int bgVideoHeight;
    private int bgAlignment = BilibiliThemeManager.Alignment.Default;

    @SuppressLint("SetTextI18n")
    public BilibiliHeaderView(Context context)
    {
        super(context);
        setOrientation(LinearLayout.VERTICAL);
        setGravity(Gravity.CENTER_VERTICAL);
        setClipChildren(false);
        setClipToPadding(false);
        float density = context.getResources().getDisplayMetrics().density;
        int padding = (int)(24 * density + 0.5f);
        int avtSize = (int)(80 * density + 0.5f);
        int borderThickness = (int)(2 * density + 0.5f);
        int half = borderThickness / 2;

        setPadding(0, padding, 0, padding / 2);

        // Background (image or video)
        String ext = BilibiliThemeManager.GetMyHeaderBgExt();
        if (!TextUtils.isEmpty(ext))
        {
            bgAlignment = BilibiliThemeManager.GetMyHeaderBgAlignment();
            if (isVideoFile(ext))
            {
                bgVideoView = new TextureView(context);
                addView(bgVideoView, new LinearLayout.LayoutParams(
                    LinearLayout.LayoutParams.MATCH_PARENT,
                    0
                ));
                bgVideoView.setSurfaceTextureListener(new TextureView.SurfaceTextureListener()
                {
                    @Override
                    public void onSurfaceTextureAvailable(SurfaceTexture surface, int width, int height)
                    {
                        startBgVideo(surface);
                    }

                    @Override
                    public void onSurfaceTextureSizeChanged(SurfaceTexture surface, int width, int height)
                    {
                        updateBgVideoTransform();
                    }

                    @Override
                    public boolean onSurfaceTextureDestroyed(SurfaceTexture surface)
                    {
                        stopBgVideo();
                        return true;
                    }

                    @Override
                    public void onSurfaceTextureUpdated(SurfaceTexture surface) { }
                });
            }
            else
            {
                bgImageView = new ImageView(context);
                bgImageView.setScaleType(ImageView.ScaleType.MATRIX);
                addView(bgImageView, new LinearLayout.LayoutParams(
                    LinearLayout.LayoutParams.MATCH_PARENT,
                    0
                ));
                loadBgImage(ext);
            }
        }

        // Top row: Avatar + Display name + Profile
        FrameLayout topRow = new FrameLayout(context);
        topRow.setClipChildren(false);
        topRow.setClipToPadding(false);
        topRow.setMinimumHeight((int)(128 * density + 0.5f));
        addView(topRow, new LinearLayout.LayoutParams(
            LinearLayout.LayoutParams.MATCH_PARENT,
            LinearLayout.LayoutParams.WRAP_CONTENT
        ));
        // Avatar
        FrameLayout avtFrame = new FrameLayout(context);
        avtFrame.setClipChildren(false);
        avtFrame.setClipToPadding(false);
        {
            GradientDrawable shape = new GradientDrawable();
            shape.setShape(GradientDrawable.OVAL);
            shape.setStroke(borderThickness, 0x58888888);
            Drawable ring = new InsetDrawable(shape, half, half, half, half);
            avtFrame.setBackground(ring);
            FrameLayout.LayoutParams frameParams = new FrameLayout.LayoutParams(avtSize, avtSize, Gravity.CENTER_VERTICAL | Gravity.START);
            frameParams.leftMargin = padding;
            topRow.addView(avtFrame, frameParams);
            avatarImg = new ImageView(context);
            avatarImg.setScaleType(ImageView.ScaleType.CENTER_CROP);
            avatarImg.setClickable(true);
            avatarImg.setFocusable(true);
            avatarImg.setOutlineProvider(new ViewOutlineProvider()
            {
                @Override
                public void getOutline(View view, Outline outline)
                {
                    outline.setOval(0, 0, view.getWidth(), view.getHeight());
                }
            });
            avatarImg.setClipToOutline(true);
            FrameLayout.LayoutParams imageParams = new FrameLayout.LayoutParams(FrameLayout.LayoutParams.MATCH_PARENT, FrameLayout.LayoutParams.MATCH_PARENT);
            imageParams.leftMargin = borderThickness;
            imageParams.topMargin = borderThickness;
            imageParams.rightMargin = borderThickness;
            imageParams.bottomMargin = borderThickness;
            avtFrame.addView(avatarImg, imageParams);

            // Status bubble
            int bodyW = (int)(32 * density + 0.5f);
            int bodyH = (int)(24 * density + 0.5f);
            int tailLeft = (int)(4 * density + 0.5f);
            int tailW = (int)(10 * density + 0.5f);
            LinearLayout bubble = new LinearLayout(context);
            bubble.setOrientation(LinearLayout.VERTICAL);
            bubble.setClipChildren(false);
            bubble.setClipToPadding(false);
            {
                FrameLayout body = new FrameLayout(context);
                int bgId = ResourceHelper.GetDrawable("bubble_emoji_story_body");
                if (bgId == 0)
                    bgId = ResourceHelper.GetDrawable(IsDark() ? "bubble_emoji_dark" : "bubble_emoji");
                Drawable bg = bgId != 0 ? context.getDrawable(bgId) : null;
                if (bg != null)
                    bg = bg.mutate();
                if (bg == null)
                {
                    GradientDrawable fallbackBg = new GradientDrawable();
                    fallbackBg.setShape(GradientDrawable.RECTANGLE);
                    fallbackBg.setCornerRadius(bodyH / 2f);
                    fallbackBg.setColor(IsDark() ? 0xFF2B2B2B : 0xFFFFFFFF);
                    body.setBackground(fallbackBg);
                }
                else
                    body.setBackground(bg);
                int tailColor = IsDark() ? 0xFF2B2B2B : 0xFFFFFFFF;
                int bottomInset = 0;
                if (bg != null)
                {
                    Bitmap probe = Bitmap.createBitmap(bodyW, bodyH, Bitmap.Config.ARGB_8888);
                    Canvas probeCanvas = new Canvas(probe);
                    Drawable.ConstantState cs = bg.getConstantState();
                    Drawable probeDrawable = cs != null ? cs.newDrawable(context.getResources()).mutate() : bg;
                    probeDrawable.setBounds(0, 0, bodyW, bodyH);
                    probeDrawable.draw(probeCanvas);
                    int probeX = Math.min(bodyW - 1, tailLeft + (int)(tailW * 0.35f));
                    int lowestOpaqueY = -1;
                    for (int y = bodyH - 1; y >= bodyH / 2; y--)
                    {
                        if ((probe.getPixel(probeX, y) >>> 24) < 200)
                            continue;
                        lowestOpaqueY = y;
                        bottomInset = (bodyH - 1) - y;
                        break;
                    }
                    int cx = bodyW / 2;
                    int sampleY = bodyH / 2;
                    if (lowestOpaqueY >= 0)
                        sampleY = Math.max(bodyH / 2, lowestOpaqueY - Math.max(2, (int)(3 * density + 0.5f)));
                    int sampled = probe.getPixel(cx, sampleY);
                    if ((sampled >>> 24) > 128)
                        tailColor = sampled;
                    else
                    {
                        int centerSample = probe.getPixel(cx, bodyH / 2);
                        if ((centerSample >>> 24) > 128)
                            tailColor = centerSample;
                    }
                    probe.recycle();
                }
                statusIconImg = new ImageView(context);
                statusIconImg.setScaleType(ImageView.ScaleType.CENTER_CROP);
                int iconSize = (int)(16 * density + 0.5f);
                body.addView(statusIconImg, new FrameLayout.LayoutParams(iconSize, iconSize, Gravity.CENTER));
                bubble.addView(body, new LinearLayout.LayoutParams(bodyW, bodyH));
                final int triangleColor = tailColor;
                View tail = new View(context)
                {
                    private final Paint paint = new Paint(Paint.ANTI_ALIAS_FLAG);
                    private final Path path = new Path();

                    {
                        paint.setColor(triangleColor);
                        paint.setStyle(Paint.Style.FILL);
                    }

                    @Override
                    protected void onSizeChanged(int w, int h, int oldw, int oldh)
                    {
                        super.onSizeChanged(w, h, oldw, oldh);
                        float tipX = w * 0.15f;
                        float tipRadius = Math.min(w, h) * 0.16f;
                        path.rewind();
                        path.moveTo(w * 0.18f, 0);
                        path.lineTo(w, 0);
                        path.quadTo(w * 0.68f, h * 0.55f, tipX + tipRadius, h - tipRadius);
                        path.quadTo(tipX, h, tipX - tipRadius * 0.4f, h - tipRadius);
                        path.close();
                    }

                    @Override
                    protected void onDraw(Canvas canvas)
                    {
                        canvas.drawPath(path, paint);
                    }
                };
                int tailOverlap = bottomInset + Math.max(2, (int)(2 * density + 0.5f));
                int tailH = tailOverlap + (int)(4.5f * density + 0.5f);
                LinearLayout.LayoutParams tailParams = new LinearLayout.LayoutParams(tailW, tailH);
                tailParams.gravity = Gravity.START;
                tailParams.leftMargin = tailLeft;
                tailParams.topMargin = -tailOverlap;
                bubble.addView(tail, tailParams);
            }
            statusBubble = bubble;
            statusBubble.setVisibility(View.GONE);
            FrameLayout.LayoutParams bubbleParams = new FrameLayout.LayoutParams(
                FrameLayout.LayoutParams.WRAP_CONTENT,
                FrameLayout.LayoutParams.WRAP_CONTENT,
                Gravity.TOP | Gravity.END
            );
            int bubbleOffset = -(int)(2 * density + 0.5f);
            bubbleParams.topMargin = bubbleOffset;
            bubbleParams.rightMargin = bubbleOffset;
            avtFrame.addView(statusBubble, bubbleParams);
        }
        // Display name + Badge
        LinearLayout nameGroup = new LinearLayout(context);
        {
            nameGroup.setOrientation(LinearLayout.VERTICAL);
            FrameLayout.LayoutParams nameGroupParams = new FrameLayout.LayoutParams(
                FrameLayout.LayoutParams.WRAP_CONTENT,
                FrameLayout.LayoutParams.WRAP_CONTENT,
                Gravity.CENTER_VERTICAL | Gravity.START
            );
            nameGroupParams.leftMargin = padding + avtSize + padding;
            topRow.addView(nameGroup, nameGroupParams);

            nameLabel = new TextView(context);
            nameLabel.setText("DisplayName");
            nameLabel.setTextSize(TypedValue.COMPLEX_UNIT_SP, 15);
            nameLabel.setTextColor(BilibiliThemeManager.GetMyHeaderDisplayNameColor());
            nameLabel.setTypeface(Typeface.DEFAULT_BOLD);
            nameLabel.setGravity(Gravity.CENTER_VERTICAL);
            nameGroup.addView(nameLabel, new LinearLayout.LayoutParams(
                LinearLayout.LayoutParams.WRAP_CONTENT,
                LinearLayout.LayoutParams.WRAP_CONTENT
            ));

            TextView userIdLabel = new TextView(context);
            userIdLabel.setTextSize(TypedValue.COMPLEX_UNIT_SP, 12);
            userIdLabel.setTextColor(BilibiliThemeManager.GetMyHeaderUserIDColor());
            userIdLabel.setGravity(Gravity.CENTER_VERTICAL);
            userIdLabel.setIncludeFontPadding(false);
            LinearLayout.LayoutParams userIdParams = new LinearLayout.LayoutParams(
                LinearLayout.LayoutParams.WRAP_CONTENT,
                LinearLayout.LayoutParams.WRAP_CONTENT
            );
            userIdParams.topMargin = (int)(4 * density + 0.5f);
            userIdLabel.setClickable(true);
            userIdLabel.setFocusable(true);
            userIdLabel.setOnClickListener(v ->
            {
                try
                {
                    ClipboardManager clipboard = (ClipboardManager)getContext().getSystemService(Context.CLIPBOARD_SERVICE);
                    if (clipboard != null)
                        clipboard.setPrimaryClip(ClipData.newPlainText("User ID", CoreUtilityHelper.GetCurrentUserID()));
                }
                catch (Throwable ignored) { }
            });
            userIdLabel.setText("ID: " + CoreUtilityHelper.GetCurrentUserID());
            Drawable copyIcon = null;
            int copyIconId = ResourceHelper.GetDrawable("zds_ic_copy_line_16");
            if (copyIconId != 0)
            {
                Drawable d = context.getDrawable(copyIconId);
                if (d != null)
                    copyIcon = d.mutate();
            }
            if (copyIcon != null)
            {
                copyIcon.setTint(userIdLabel.getCurrentTextColor());
                userIdLabel.setCompoundDrawablesWithIntrinsicBounds(null, null, copyIcon, null);
                userIdLabel.setCompoundDrawablePadding((int)(4 * density + 0.5f));
            }
            nameGroup.addView(userIdLabel, userIdParams);

            badgeLabel = new TextView(context);
            badgeLabel.setTextSize(TypedValue.COMPLEX_UNIT_SP, 12);
            badgeLabel.setTypeface(Typeface.DEFAULT_BOLD);
            badgeLabel.setIncludeFontPadding(false);
            int badgePadH = (int)(5 * density + 0.5f);
            int badgePadV = (int)(2 * density + 0.5f);
            badgeLabel.setPadding(badgePadH, badgePadV, badgePadH, badgePadV);
            badgeStrokeWidth = Math.max(1, (int)(1 * density + 0.5f));
            badgeBg = new GradientDrawable();
            badgeBg.setShape(GradientDrawable.RECTANGLE);
            badgeBg.setColor(Color.TRANSPARENT);
            badgeBg.setCornerRadius(5 * density);
            badgeLabel.setBackground(badgeBg);
            LinearLayout.LayoutParams badgeParams = new LinearLayout.LayoutParams(
                LinearLayout.LayoutParams.WRAP_CONTENT,
                LinearLayout.LayoutParams.WRAP_CONTENT
            );
            badgeParams.topMargin = (int)(6 * density + 0.5f);
            badgeLabel.setVisibility(View.GONE);
            nameGroup.addView(badgeLabel, badgeParams);
        }
        // Profile >
        profileLabel = new TextView(context);
        {
            profileLabel.setText(S.tr("profile"));
            profileLabel.setTextSize(TypedValue.COMPLEX_UNIT_SP, 16);
            profileLabel.setGravity(Gravity.CENTER_VERTICAL);
            int profileColor = BilibiliThemeManager.GetMyHeaderProfileLabelColor();
            profileLabel.setTextColor(profileColor);
            Drawable chevron = null;
            int id = ResourceHelper.GetDrawable("zds_ic_chevron_right_line_16");
            if (id != 0)
            {
                Drawable d = context.getDrawable(id);
                if (d != null)
                    chevron = d.mutate();
            }
            if (chevron != null)
            {
                chevron.setTint(profileColor);
                profileLabel.setCompoundDrawablesWithIntrinsicBounds(null, null, chevron, null);
                profileLabel.setCompoundDrawablePadding((int)(4 * density + 0.5f));
            }
            profileLabel.setPadding(padding, padding, padding, padding);
            profileLabel.setClickable(true);
            profileLabel.setFocusable(true);
            FrameLayout.LayoutParams profileParams = new FrameLayout.LayoutParams(FrameLayout.LayoutParams.WRAP_CONTENT, FrameLayout.LayoutParams.WRAP_CONTENT, Gravity.CENTER_VERTICAL | Gravity.END);
            topRow.addView(profileLabel, profileParams);
        }

        // Separator
        View separator = new View(context);
        LinearLayout.LayoutParams params = new LinearLayout.LayoutParams(
            LinearLayout.LayoutParams.MATCH_PARENT,
            (int)(10 * context.getResources().getDisplayMetrics().density)
        );
        separator.setLayoutParams(params);
        separator.setBackgroundColor(Color.TRANSPARENT);
        addView(separator);

        // Bottom row: 2 columns separated by a thin vertical line
        LinearLayout bottomRow = new LinearLayout(context);
        bottomRow.setOrientation(LinearLayout.HORIZONTAL);
        bottomRow.setGravity(Gravity.CENTER_VERTICAL);
        bottomRow.setPadding(padding, 0, padding, 0);
        addView(bottomRow, new LinearLayout.LayoutParams(
            LinearLayout.LayoutParams.MATCH_PARENT,
            LinearLayout.LayoutParams.WRAP_CONTENT
        ));

        // Friends
        LinearLayout fr = createColumn(context);
        friendsCountLabel = createColumnLabel(context, "0", 16, true, BilibiliThemeManager.GetMyHeaderFriendCountColor());
        friendsLabel = createColumnLabel(context, S.tr("friend"), 12, false, BilibiliThemeManager.GetMyHeaderFriendsColor());
        addColumnLabels(fr, friendsCountLabel, friendsLabel, density);
        bottomRow.addView(fr, new LinearLayout.LayoutParams(
            0,
            LinearLayout.LayoutParams.WRAP_CONTENT,
            1f
        ));

        // Thin vertical divider
        View divider = new View(context)
        {
            @Override
            protected void onMeasure(int widthMeasureSpec, int heightMeasureSpec)
            {
                int height = MeasureSpec.getMode(heightMeasureSpec) == MeasureSpec.EXACTLY
                    ? MeasureSpec.getSize(heightMeasureSpec)
                    : 0;
                setMeasuredDimension(getDefaultSize(getSuggestedMinimumWidth(), widthMeasureSpec), height);
            }
        };
        divider.setBackgroundColor(BilibiliThemeManager.GetMyHeaderDividerColor());
        int dividerWidth = Math.max(1, (int)(1 * density + 0.5f));
        LinearLayout.LayoutParams dividerParams = new LinearLayout.LayoutParams(
            dividerWidth,
            LinearLayout.LayoutParams.MATCH_PARENT
        );
        int dividerMarginV = (int)(4 * density + 0.5f);
        dividerParams.topMargin = dividerMarginV;
        dividerParams.bottomMargin = dividerMarginV;
        bottomRow.addView(divider, dividerParams);

        // Groups
        LinearLayout gr = createColumn(context);
        groupsCountLabel = createColumnLabel(context, "0", 16, true, BilibiliThemeManager.GetMyHeaderGroupCountColor());
        groupsLabel = createColumnLabel(context, S.tr("group"), 12, false, BilibiliThemeManager.GetMyHeaderGroupsColor());
        addColumnLabels(gr, groupsCountLabel, groupsLabel, density);
        bottomRow.addView(gr, new LinearLayout.LayoutParams(
            0,
            LinearLayout.LayoutParams.WRAP_CONTENT,
            1f
        ));
    }

    @SuppressLint("SetTextI18n")
    public void setBadge(BadgeType type)
    {
        if (type == null || type == BadgeType.NONE)
        {
            badgeLabel.setVisibility(View.GONE);
            return;
        }
        int color;
        switch (type)
        {
            case BASIC:
                if (badgeTextOverride != null && !badgeTextOverride.isEmpty())
                    badgeLabel.setText(badgeTextOverride);
                else
                    badgeLabel.setText("Business Basic");
                color = BilibiliThemeManager.GetMyHeaderDefaultColor();
                break;
            case PRO:
                badgeLabel.setText("Business Pro");
                color = 0xFF1DA1F2;
                break;
            case MAX:
                badgeLabel.setText("Business Max");
                color = 0xFFFFB300;
                break;
            default:
                badgeLabel.setVisibility(View.GONE);
                return;
        }
        badgeLabel.setTextColor(color);
        badgeBg.setStroke(badgeStrokeWidth, color);
        badgeLabel.setVisibility(View.VISIBLE);
    }

    public void setBadge(int packageId) { setBadge(packageId, null); }

    public void setBadge(int packageId, String serverLabel)
    {
        BadgeType type;
        boolean useServerLabel = false;
        switch (packageId)
        {
            case 0:
                type = BadgeType.NONE;
                break;
            case 1:
                type = BadgeType.BASIC;
                break;
            case 3:
                type = BadgeType.PRO;
                break;
            case 5:
                type = BadgeType.MAX;
                break;
            default:
                type = BadgeType.BASIC;
                useServerLabel = true;
                break;
        }
        badgeTextOverride = useServerLabel ? serverLabel : null;
        setBadge(type);
    }

    public void setOnProfileClickListener(OnClickListener listener) { profileLabel.setOnClickListener(listener); }

    public void setOnAvatarClickListener(OnClickListener listener) { avatarImg.setOnClickListener(listener); }

    public void setStatusIcon(Bitmap bitmap) { statusIconImg.setImageBitmap(bitmap); }

    public void setStatusBubbleVisible(boolean visible) { statusBubble.setVisibility(visible ? View.VISIBLE : View.GONE); }

    public void setAvatarImg(Bitmap bitmap) { avatarImg.setImageBitmap(bitmap); }

    public void setAvatarImg(Drawable drawable) { avatarImg.setImageDrawable(drawable); }

    public void setDisplayName(String displayName) { nameLabel.setText(displayName); }

    public void setFriendsCount(int count)
    {
        friendsCountLabel.setText(String.valueOf(count));
        friendsLabel.setText(S.tr(count > 1 ? "friends" : "friend"));
    }

    public void setGroupsCount(int count)
    {
        groupsCountLabel.setText(String.valueOf(count));
        groupsLabel.setText(S.tr(count > 1 ? "groups" : "group"));
    }

    private static boolean isVideoFile(String ext)
    {
        if (ext == null)
            return false;
        String lower = ext.toLowerCase(Locale.ROOT);
        if (lower.startsWith("."))
            lower = lower.substring(1);
        return switch (lower)
        {
            case "mp4", "m4v", "mov", "webm", "mkv", "3gp", "avi" -> true;
            default -> false;
        };
    }

    private static boolean isAnimatedImageCandidate(String ext)
    {
        if (ext == null)
            return false;
        String lower = ext.toLowerCase(Locale.ROOT);
        if (lower.startsWith("."))
            lower = lower.substring(1);
        return lower.equals("gif") || lower.equals("webp");
    }

    private void loadBgImage(String ext)
    {
        if (bgImageView == null)
            return;
        byte[] data = BilibiliThemeManager.GetMyHeaderBgData();
        if (data == null || data.length == 0)
            return;
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.P && isAnimatedImageCandidate(ext))
        {
            new Thread(() ->
            {
                try
                {
                    ImageDecoder.Source source = ImageDecoder.createSource(ByteBuffer.wrap(data));
                    Drawable drawable = ImageDecoder.decodeDrawable(source);
                    bgImageView.post(() ->
                    {
                        bgImageView.setImageDrawable(drawable);
                        updateBgImageTransform();
                        if (drawable instanceof Animatable animatable && bgImageView.isAttachedToWindow())
                            animatable.start();
                    });
                    return;
                }
                catch (Throwable t) { Logger.e(t); }
                Bitmap fallback = decodeBgBitmap(data);
                if (fallback != null)
                {
                    bgImageView.post(() ->
                    {
                        bgImageView.setImageBitmap(fallback);
                        updateBgImageTransform();
                    });
                }
            }).start();
            return;
        }
        Bitmap bitmap = decodeBgBitmap(data);
        if (bitmap != null)
        {
            bgImageView.setImageBitmap(bitmap);
            updateBgImageTransform();
        }
    }

    private static Bitmap decodeBgBitmap(byte[] data)
    {
        try
        {
            return BitmapFactory.decodeByteArray(data, 0, data.length);
        }
        catch (Throwable t) { Logger.e(t); }
        return null;
    }

    private void startBgVideo(SurfaceTexture surface)
    {
        stopBgVideo();
        if (surface == null)
            return;
        byte[] data = BilibiliThemeManager.GetMyHeaderBgData();
        if (data == null || data.length == 0)
            return;
        MediaPlayer player = null;
        Surface videoSurface = null;
        try
        {
            player = new MediaPlayer();
            player.setDataSource(new MediaDataSource()
            {
                @Override
                public int readAt(long position, byte[] buffer, int offset, int size)
                {
                    if (position < 0 || position >= data.length)
                        return -1;
                    int remaining = (int)(data.length - position);
                    int count = Math.min(size, remaining);
                    System.arraycopy(data, (int)position, buffer, offset, count);
                    return count;
                }

                @Override
                public long getSize()
                {
                    return data.length;
                }

                @Override
                public void close() { }
            });
            videoSurface = new Surface(surface);
            player.setSurface(videoSurface);
            player.setLooping(true);
            player.setVolume(0f, 0f);
            player.setOnVideoSizeChangedListener((mp, width, height) ->
            {
                bgVideoWidth = width;
                bgVideoHeight = height;
                updateBgVideoTransform();
            });
            player.prepare();
            bgVideoWidth = player.getVideoWidth();
            bgVideoHeight = player.getVideoHeight();
            updateBgVideoTransform();
            player.start();
            bgPlayer = player;
            bgSurface = videoSurface;
        }
        catch (Throwable t)
        {
            try
            {
                if (player != null)
                    player.release();
            }
            catch (Throwable ignored) { }
            try
            {
                if (videoSurface != null)
                    videoSurface.release();
            }
            catch (Throwable ignored) { }
            Logger.e(t);
        }
    }

    private static float getBgAlignX(int alignment)
    {
        if ((alignment & BilibiliThemeManager.Alignment.HorizontalCenter) != 0)
            return 0.5f;
        if ((alignment & BilibiliThemeManager.Alignment.Left) != 0)
            return 0f;
        if ((alignment & BilibiliThemeManager.Alignment.Right) != 0)
            return 1f;
        return 0.5f;
    }

    private static float getBgAlignY(int alignment)
    {
        if ((alignment & BilibiliThemeManager.Alignment.VerticalCenter) != 0)
            return 0.5f;
        if ((alignment & BilibiliThemeManager.Alignment.Top) != 0)
            return 0f;
        if ((alignment & BilibiliThemeManager.Alignment.Bottom) != 0)
            return 1f;
        return 0.5f;
    }

    private void updateBgImageTransform()
    {
        if (bgImageView == null)
            return;
        Drawable drawable = bgImageView.getDrawable();
        if (drawable == null)
            return;
        int viewWidth = bgImageView.getWidth();
        int viewHeight = bgImageView.getHeight();
        int drawableWidth = drawable.getIntrinsicWidth();
        int drawableHeight = drawable.getIntrinsicHeight();
        if (viewWidth <= 0 || viewHeight <= 0 || drawableWidth <= 0 || drawableHeight <= 0)
            return;

        float scale = Math.max((float)viewWidth / drawableWidth, (float)viewHeight / drawableHeight);
        float dx = (viewWidth - drawableWidth * scale) * getBgAlignX(bgAlignment);
        float dy = (viewHeight - drawableHeight * scale) * getBgAlignY(bgAlignment);

        bgImageMatrix.setScale(scale, scale);
        bgImageMatrix.postTranslate(dx, dy);
        bgImageView.setImageMatrix(bgImageMatrix);
    }

    private void updateBgVideoTransform()
    {
        if (bgVideoView == null || bgVideoWidth <= 0 || bgVideoHeight <= 0)
            return;
        int viewWidth = bgVideoView.getWidth();
        int viewHeight = bgVideoView.getHeight();
        if (viewWidth <= 0 || viewHeight <= 0)
            return;

        float videoRatio = (float)bgVideoWidth / bgVideoHeight;
        float viewRatio = (float)viewWidth / viewHeight;
        float scaleX = 1f;
        float scaleY = 1f;
        if (videoRatio > viewRatio)
            scaleX = videoRatio / viewRatio;
        else
            scaleY = viewRatio / videoRatio;

        float pivotX = viewWidth * getBgAlignX(bgAlignment);
        float pivotY = viewHeight * getBgAlignY(bgAlignment);
        bgVideoMatrix.setScale(scaleX, scaleY, pivotX, pivotY);
        bgVideoView.setTransform(bgVideoMatrix);
        bgVideoView.invalidate();
    }

    private void stopBgVideo()
    {
        try
        {
            if (bgPlayer != null)
            {
                bgPlayer.stop();
                bgPlayer.release();
            }
        }
        catch (Throwable ignored) { }
        bgPlayer = null;
        try
        {
            if (bgSurface != null)
                bgSurface.release();
        }
        catch (Throwable ignored) { }
        bgSurface = null;
        bgVideoWidth = 0;
        bgVideoHeight = 0;
    }

    @Override
    protected void onLayout(boolean changed, int l, int t, int r, int b)
    {
        super.onLayout(changed, l, t, r, b);
        int width = r - l;
        int height = b - t;
        View bgView = bgVideoView != null ? bgVideoView : bgImageView;
        if (bgView != null && width > 0 && height > 0)
        {
            bgView.measure(
                MeasureSpec.makeMeasureSpec(width, MeasureSpec.EXACTLY),
                MeasureSpec.makeMeasureSpec(height, MeasureSpec.EXACTLY)
            );
            bgView.layout(0, 0, width, height);
            if (bgVideoView != null)
                updateBgVideoTransform();
            else
                updateBgImageTransform();
        }
    }

    @Override
    protected void onAttachedToWindow()
    {
        super.onAttachedToWindow();
        if (bgImageView != null && bgImageView.getDrawable() instanceof Animatable animatable)
            animatable.start();
    }

    @Override
    protected void onDetachedFromWindow()
    {
        if (bgImageView != null && bgImageView.getDrawable() instanceof Animatable animatable)
            animatable.stop();
        stopBgVideo();
        super.onDetachedFromWindow();
    }

    private LinearLayout createColumn(Context context)
    {
        LinearLayout col = new LinearLayout(context);
        col.setOrientation(LinearLayout.VERTICAL);
        col.setGravity(Gravity.CENTER);
        return col;
    }

    private TextView createColumnLabel(Context context, String text, int textSizeSp, boolean bold, int color)
    {
        TextView label = new TextView(context);
        label.setText(text);
        label.setTextSize(TypedValue.COMPLEX_UNIT_SP, textSizeSp);
        label.setGravity(Gravity.CENTER);
        if (bold)
            label.setTypeface(Typeface.DEFAULT_BOLD);
        label.setTextColor(color);
        return label;
    }

    private void addColumnLabels(LinearLayout col, TextView topLabel, TextView bottomLabel, float density)
    {
        col.addView(topLabel, new LinearLayout.LayoutParams(
            LinearLayout.LayoutParams.WRAP_CONTENT,
            LinearLayout.LayoutParams.WRAP_CONTENT
        ));
        LinearLayout.LayoutParams bottomParams = new LinearLayout.LayoutParams(
            LinearLayout.LayoutParams.WRAP_CONTENT,
            LinearLayout.LayoutParams.WRAP_CONTENT
        );
        bottomParams.topMargin = (int)(2 * density + 0.5f);
        col.addView(bottomLabel, bottomParams);
    }

    private static boolean IsDark()
    {
        int color = BilibiliThemeManager.GetMyHeaderDefaultColor();
        int r = Color.red(color);
        int g = Color.green(color);
        int b = Color.blue(color);
        return (r * 299 + g * 587 + b * 114) / 1000 >= 128;
    }
}