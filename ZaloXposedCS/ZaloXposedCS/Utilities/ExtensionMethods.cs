using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.query;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.query.matchers;
using System;
using ZButton = EHVN.ZaloXposedCS.ZaloJavaWrapper.com.zing.zalo.zdesign.component.Button;

namespace EHVN.ZaloXposedCS.Utilities;

internal static unsafe class ExtensionMethods
{
    static jmethodID applyStyleMethod;

    internal static void Init(JNIEnv* env)
    {
        DexKitBridge bridge = ZaloXposedGlobalContext.GetBridge();
        Method? applyStyle = DexKitCache.GetMethod(env, "ZButtonHelper_ApplyStyle", () => bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .declaredClass("com.zing.zalo.zdesign.component.Button")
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
            )));
        applyStyleMethod = applyStyle ?? default;
    }

    public static void ApplyStyle(this ZButton button, int styleID)
    {
        ArgumentNullException.ThrowIfNull(button);
        if (applyStyleMethod.IsNull)
            return;
        JNIEnv* env = button.GetEnv();
        using JniHelper helper = new JniHelper(env);
        env->CallVoidMethod(button, applyStyleMethod, styleID);
        JniHelper.ThrowIfException(env);
    }
}
