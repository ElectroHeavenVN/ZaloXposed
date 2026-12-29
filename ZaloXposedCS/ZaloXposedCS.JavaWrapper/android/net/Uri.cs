using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;

namespace EHVN.ZaloXposedCS.JavaWrapper.android.net;

/// <summary>
/// android.net.Uri
/// </summary>
public unsafe class Uri(JNIEnv* env, jobject javaObject) : JavaObject(env, javaObject, "android.net.Uri")
{
    public static Uri parse(JNIEnv* env, string uriString)
    {
        using JniHelper jniHelper = new JniHelper(env);
        jclass uriClass = env->FindClass("android/net/Uri");
        jmethodID parseMethod = env->GetStaticMethodID(uriClass, "parse", "(Ljava/lang/String;)Landroid/net/Uri;");
        jobject uriObject = env->CallStaticObjectMethod(uriClass, parseMethod, env->NewStringUTF(uriString));
        return new Uri(env, uriObject);
    }
}
