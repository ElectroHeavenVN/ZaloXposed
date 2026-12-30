using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;

namespace EHVN.ZaloXposedCS.JavaWrapper.android.content;

/// <summary>
/// android.content.Intent
/// </summary>
public unsafe class Intent : JavaObject
{
    public const string ACTION_VIEW = "android.intent.action.VIEW";
    public const int FLAG_ACTIVITY_NEW_TASK = 0x10000000;

    static Intent() => RegisterConverter(source => new Intent(source.env, source.javaObject));

    public Intent(JNIEnv* env, jobject javaObject) : base(env, javaObject, "android.content.Intent") { }

    public Intent(JNIEnv* env, string action, net.Uri uri) 
    {
        using JniHelper helper = new JniHelper(env);
        jclass intent = env->FindClass("android/content/Intent");
        jmethodID ctor = env->GetMethodID(intent, "<init>", "(Ljava/lang/String;Landroid/net/Uri;)V");
        jobject intentInst = env->NewObject(intent, ctor, env->NewStringUTF(action), uri);
        Load(env, intentInst, "android.content.Intent");
    }

    public void addFlags(int flags)
    {
        using JniHelper helper = new JniHelper(env);
        jmethodID m = env->GetMethodID(javaClass, "addFlags", "(I)Landroid/content/Intent;");
        env->CallObjectMethod(javaObject, m, flags);
    }
}
