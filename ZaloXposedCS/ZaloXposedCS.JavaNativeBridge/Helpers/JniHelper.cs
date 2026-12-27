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

    public string? GetString(jobject obj)
    {
        ThrowIfClosed();
        if (obj == default)
            return null;
        jclass stringClass = env->FindClass("java/lang/String");
        ThrowIfException();
        jstring str;
        if (env->IsInstanceOf(obj, stringClass))
            str = (jstring)obj;
        else
        {
            jclass cls = env->GetObjectClass(obj);
            ThrowIfException();
            jmethodID toString = env->GetMethodID(cls, "toString", "()Ljava/lang/String;");
            ThrowIfException();
            str = (jstring)env->CallObjectMethod(obj, toString);
            ThrowIfException();
        }
        return ReadString(str);
    }

    public void ThrowIfException()
    {
        ThrowIfClosed();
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
                        message = ReadString((jstring)text);
                }
            }
        }
        env->ExceptionClear();
        throw new JavaException(message ?? "Java exception");
    }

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

    readonly string? ReadString(jstring str)
    {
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
