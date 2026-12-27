using System;

namespace EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;

public unsafe ref struct JniHelper
{
    JNIEnv* env;

    public JniHelper(JNIEnv* env, int capacity = 16)
    {
        JniNullCheck.ThrowIfNull(env);
        if (env->PushLocalFrame(capacity) != 0)
        {
            env->ExceptionClear();
            throw new InvalidOperationException("PushLocalFrame failed");
        }
        this.env = env;
    }

    public jobject Pop(jobject result)
    {
        ThrowIfClosed();
        jobject kept = env->PopLocalFrame(result);
        env = null;
        return kept;
    }

    public readonly string? ToString(jobject obj) => ToString(env, obj);

    public void Dispose()
    {
        if (env == null)
            return;
        env->PopLocalFrame(default);
        env = null;
    }

    readonly void ThrowIfClosed()
    {
        if (env == null)
            throw new InvalidOperationException("Frame closed");
    }


    public static string? ToString(JNIEnv* env, jobject obj)
    {
        ArgumentNullException.ThrowIfNull(env);
        if (obj == default)
            return null;
        jclass stringClass = env->FindClass("java/lang/String");
        ThrowIfException(env);
        jstring str;
        if (env->IsInstanceOf(obj, stringClass))
            str = (jstring)obj;
        else
        {
            jclass cls = env->GetObjectClass(obj);
            ThrowIfException(env);
            jmethodID toString = env->GetMethodID(cls, "toString", "()Ljava/lang/String;");
            ThrowIfException(env);
            str = (jstring)env->CallObjectMethod(obj, toString);
            ThrowIfException(env);
        }
        return ReadString(env, str);
    }

    public static void ThrowIfException(JNIEnv* env)
    {
        ArgumentNullException.ThrowIfNull(env);
        if (!env->ExceptionCheck())
            return;
        jthrowable error = env->ExceptionOccurred();
        env->ExceptionClear();
        string? message = null;
        if (!error.IsNull)
        {
            jclass cls = env->GetObjectClass(error);
            if (!cls.IsNull)
            {
                jmethodID toString = env->GetMethodID(cls, "toString", "()Ljava/lang/String;");
                if (!toString.IsNull)
                {
                    jobject text = env->CallObjectMethod(error, toString);
                    if (!env->ExceptionCheck())
                        message = ReadString(env, (jstring)text);
                }
            }
        }
        env->ExceptionClear();
        throw new JavaException(message ?? "Java exception");
    }

    static string? ReadString(JNIEnv* env, jstring str)
    {
        ArgumentNullException.ThrowIfNull(env);
        if (str == default)
            return null;
        int length = env->GetStringLength(str);
        ushort* chars = env->GetStringChars(str, null);
        if (chars == null)
        {
            env->ExceptionClear();
            throw new OutOfMemoryException("GetStringChars failed");
        }
        try
        {
            return new string((char*)chars, 0, length);
        }
        finally
        {
            env->ReleaseStringChars(str, chars);
        }
    }
}
