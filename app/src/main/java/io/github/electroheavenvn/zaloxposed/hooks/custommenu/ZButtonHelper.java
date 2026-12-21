package io.github.electroheavenvn.zaloxposed.hooks.custommenu;

import android.content.Context;
import android.content.res.ColorStateList;
import android.graphics.drawable.Drawable;
import android.view.View;
import android.widget.Button;

import org.luckypray.dexkit.DexKitBridge;
import org.luckypray.dexkit.query.FindMethod;
import org.luckypray.dexkit.query.matchers.MethodMatcher;

import java.lang.reflect.Method;
import java.lang.reflect.Modifier;

import io.github.electroheavenvn.zaloxposed.utilities.DexKitCache;

public final class ZButtonHelper
{
    private static Class<?> buttonClass;
    private static Method applyStyle;

    public static void Init(DexKitBridge bridge, ClassLoader loader) throws ClassNotFoundException
    {
        buttonClass = Class.forName("com.zing.zalo.zdesign.component.Button", false, loader);
        applyStyle = DexKitCache.GetMethod("ZButtonHelper_ApplyStyle", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .declaredClass(buttonClass)
                .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                .returnType("void")
                .paramCount(1)
                .paramTypes("int")
                .addInvoke("Landroid/view/View;->getContext()Landroid/content/Context;")
                .addInvoke("Landroid/widget/TextView;->setWidth(I)V")
                .addInvoke("Landroid/widget/TextView;->setHeight(I)V")
                .addInvoke("Landroid/widget/TextView;->setMinHeight(I)V")
                .addInvoke("Landroid/widget/TextView;->setMinWidth(I)V")
                .addInvoke("Landroid/view/View;->setPadding(IIII)V")
                .addInvoke("Landroid/view/View;->setBackground(Landroid/graphics/drawable/Drawable;)V")
            )), loader);
    }

    public static Button CreateNew(Context context) throws Exception
    {
        return (Button)buttonClass.getConstructor(Context.class).newInstance(context);
    }

    public static void SetText(Button button, CharSequence text) throws Exception
    {
        CheckType(button);
        buttonClass.getMethod("setText", CharSequence.class).invoke(button, text);
    }

    public static void SetSupportiveIcon(Button button, Drawable drawable) throws Exception
    {
        CheckType(button);
        buttonClass.getMethod("setSupportiveIcon", Drawable.class).invoke(button, drawable);
    }

    public static void SetSupportiveIcon(Button button, int resId) throws Exception
    {
        CheckType(button);
        buttonClass.getMethod("setSupportiveIcon", int.class).invoke(button, resId);
    }

    public static void SetSupportiveIconSize(Button button, int px) throws Exception
    {
        CheckType(button);
        buttonClass.getMethod("setSupportiveIconSize", int.class).invoke(button, px);
    }

    public static void SetSupportiveIconPadding(Button button, int px) throws Exception
    {
        CheckType(button);
        buttonClass.getMethod("setSupportiveIconPadding", int.class).invoke(button, px);
    }

    public static void SetSupportiveIconTintColor(Button button, ColorStateList colorStateList) throws Exception
    {
        CheckType(button);
        buttonClass.getMethod("setSupportiveIconTintColor", ColorStateList.class).invoke(button, colorStateList);
    }

    public static void SetForceTintSupportiveIcon(Button button, boolean force) throws Exception
    {
        CheckType(button);
        buttonClass.getMethod("setForceTintSupportiveIcon", boolean.class).invoke(button, force);
    }

    public static void SetBtnType(Button button, int type) throws Exception
    {
        CheckType(button);
        buttonClass.getMethod("setBtnType", int.class).invoke(button, type);
    }

    public static void SetBtnTypeSize(Button button, int size) throws Exception
    {
        CheckType(button);
        buttonClass.getMethod("setBtnTypeSize", int.class).invoke(button, size);
    }

    public static int GetBtnType(Button button) throws Exception
    {
        CheckType(button);
        Integer integer = (Integer)buttonClass.getMethod("getBtnType").invoke(button);
        if (integer == null)
            return 0;
        return integer;
    }

    public static int GetBtnTypeSize(Button button) throws Exception
    {
        CheckType(button);
        Integer integer = (Integer)buttonClass.getMethod("getBtnTypeSize").invoke(button);
        if (integer == null)
            return 0;
        return integer;
    }

    public static void SetIdTracking(Button button, String id) throws Exception
    {
        CheckType(button);
        buttonClass.getMethod("setIdTracking", String.class).invoke(button, id);
    }

    public static void SetTrackingExtraData(Button button, Object data) throws Exception
    {
        CheckType(button);
        for (Method m : buttonClass.getMethods())
        {
            if (!m.getName().equals("setTrackingExtraData") || m.getParameterTypes().length != 1)
                continue;
            m.invoke(button, data);
            break;
        }
    }

    public static void SetOnClickListener(Button button, View.OnClickListener onClickListener) throws Exception
    {
        CheckType(button);
        buttonClass.getMethod("setOnClickListener", View.OnClickListener.class).invoke(button, onClickListener);
    }

    public static void SetEnabled(Button button, boolean enabled) throws Exception
    {
        CheckType(button);
        buttonClass.getMethod("setEnabled", boolean.class).invoke(button, enabled);
    }

    public static boolean IsEnabled(Button button) throws Exception
    {
        CheckType(button);
        Boolean bool = (Boolean)buttonClass.getMethod("isEnabled").invoke(button);
        if (bool == null)
            return false;
        return bool;
    }

    public static void ApplyStyle(Button button, int styleID) throws Exception
    {
        if (applyStyle == null)
            return;
        CheckType(button);
        applyStyle.invoke(button, styleID);
    }

    private static void CheckType(Button button) throws Exception
    {
        if (!buttonClass.isInstance(button))
            throw new IllegalArgumentException("Object is not an instance of Button");
    }
}