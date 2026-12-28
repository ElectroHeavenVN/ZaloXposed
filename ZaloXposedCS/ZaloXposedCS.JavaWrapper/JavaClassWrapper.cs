using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using EHVN.ZaloXposedCS.Logger;
using System;

namespace EHVN.ZaloXposedCS.JavaWrapper;

public abstract unsafe class JavaClassWrapper : IDisposable
{
    protected JNIEnv* env;
    protected jclass clazz;
    protected jobject javaObject;

    public JavaClassWrapper(JNIEnv* env, jobject javaObject, string expectedClassName = "")
    {
        ArgumentNullException.ThrowIfNull(env);
        if (javaObject == default)
            throw new ArgumentNullException(nameof(javaObject));
        this.javaObject = env->NewGlobalRef(javaObject);
        clazz = (jclass)env->NewGlobalRef(env->GetObjectClass(javaObject));
        if (!string.IsNullOrEmpty(expectedClassName))
        {
            bool isClassMatch = false;
            string className;
            using JniHelper helper = new JniHelper(env);
            // DO NOT use java.lang.Class wrapper here
            // it will cause infinite recursion
            jclass clazzz = env->GetObjectClass(javaObject);
            jclass classClass = env->FindClass("java/lang/Class");
            jmethodID getName = env->GetMethodID(classClass, "getName", "()Ljava/lang/String;");
            do
            {
                className = helper.ToString(env->CallObjectMethod(clazzz, getName)) ?? "";
                if (className == expectedClassName)
                {
                    isClassMatch = true;
                    break;
                }
                clazzz = env->GetSuperclass(clazzz);
            }
            while (clazzz != default);
            if (!isClassMatch)
                throw new Exception($"Expected class {expectedClassName}, but got {className}");
        }
        this.env = env;
    }

    public override bool Equals(object? obj)
    {
        ThrowIfDisposed();
        if (ReferenceEquals(this, obj))
            return true;
        if (obj is not JavaClassWrapper other)
            return false;
        other.ThrowIfDisposed();
        using JniHelper helper = new JniHelper(env);
        jmethodID equals = env->GetMethodID(clazz, "equals", "(Ljava/lang/Object;)Z");
        return env->CallBooleanMethod(javaObject, equals, other.javaObject);
    }

    public override int GetHashCode()
    {
        ThrowIfDisposed();
        using JniHelper helper = new JniHelper(env);
        jmethodID hashCode = env->GetMethodID(clazz, "hashCode", "()I");
        return env->CallIntMethod(javaObject, hashCode);
    }

    public override string ToString()
    {
        ThrowIfDisposed();
        using JniHelper helper = new JniHelper(env);
        jmethodID toString = env->GetMethodID(clazz, "toString", "()Ljava/lang/String;");
        jobject result = env->CallObjectMethod(javaObject, toString);
        return helper.ToString(result) ?? "";
    }

    public void Dispose()
    {
        if (javaObject == default)
            return;
        env->DeleteGlobalRef(javaObject);
        env->DeleteGlobalRef(clazz);
        javaObject = default;
        clazz = default;
        GC.SuppressFinalize(this);
    }

    protected void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(javaObject == default, this);

    public static implicit operator jobject(JavaClassWrapper wrapper) => wrapper.javaObject;
    public static implicit operator jvalue(JavaClassWrapper wrapper) => wrapper.javaObject;
}
