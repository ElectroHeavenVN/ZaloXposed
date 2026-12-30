using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;

namespace EHVN.ZaloXposedCS.JavaWrapper.android.net;

/// <summary>
/// android.net.Uri
/// </summary>
public unsafe class Uri(JNIEnv* env, jobject javaObject) : JavaObject(env, javaObject, "android.net.Uri")
{
    static Uri() => RegisterConverter(source => new Uri(source.env, source.javaObject));

    public static Uri parse(JNIEnv* env, string uriString)
    {
        using JniHelper helper = new JniHelper(env);
        jclass uriClass = env->FindClass("android/net/Uri");
        jmethodID m = env->GetStaticMethodID(uriClass, "parse", "(Ljava/lang/String;)Landroid/net/Uri;");
        jobject result = env->CallStaticObjectMethod(uriClass, m, env->NewStringUTF(uriString));
        return new Uri(env, result);
    }
}
