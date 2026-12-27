using System;
using System.Runtime.InteropServices;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;

namespace EHVN.ZaloXposedCS.JavaNativeBridge;

[StructLayout(LayoutKind.Sequential)]
public unsafe struct JNIEnv
{
    public JNINativeInterface* functions;

    public int GetVersion()
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetVersion, nameof(GetVersion));
            return env->functions->GetVersion(env);
        }
    }

    public jclass DefineClass(byte* name, jobject loader, sbyte* buf, int bufLen)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->DefineClass, nameof(DefineClass));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            return env->functions->DefineClass(env, name, loader, buf, bufLen);
        }
    }

    public jclass FindClass(byte* name)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->FindClass, nameof(FindClass));
            JniNullCheck.ThrowIfNull(name, nameof(name));
            return env->functions->FindClass(env, name);
        }
    }

    public jmethodID FromReflectedMethod(jobject method)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->FromReflectedMethod, nameof(FromReflectedMethod));
            JniNullCheck.ThrowIfNull(method, nameof(method));
            return env->functions->FromReflectedMethod(env, method);
        }
    }

    public jfieldID FromReflectedField(jobject field)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->FromReflectedField, nameof(FromReflectedField));
            JniNullCheck.ThrowIfNull(field, nameof(field));
            return env->functions->FromReflectedField(env, field);
        }
    }

    public jobject ToReflectedMethod(jclass cls, jmethodID methodID, bool isStatic)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->ToReflectedMethod, nameof(ToReflectedMethod));
            JniNullCheck.ThrowIfNull(cls, nameof(cls));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->ToReflectedMethod(env, cls, methodID, isStatic);
        }
    }

    public jclass GetSuperclass(jclass clazz)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetSuperclass, nameof(GetSuperclass));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            return env->functions->GetSuperclass(env, clazz);
        }
    }

    public bool IsAssignableFrom(jclass clazz1, jclass clazz2)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->IsAssignableFrom, nameof(IsAssignableFrom));
            JniNullCheck.ThrowIfNull(clazz1, nameof(clazz1));
            JniNullCheck.ThrowIfNull(clazz2, nameof(clazz2));
            return env->functions->IsAssignableFrom(env, clazz1, clazz2);
        }
    }

    public jobject ToReflectedField(jclass cls, jfieldID fieldID, bool isStatic)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->ToReflectedField, nameof(ToReflectedField));
            JniNullCheck.ThrowIfNull(cls, nameof(cls));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            return env->functions->ToReflectedField(env, cls, fieldID, isStatic);
        }
    }

    public int Throw(jthrowable obj)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->Throw, nameof(Throw));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            return env->functions->Throw(env, obj);
        }
    }

    public int ThrowNew(jclass clazz, byte* message)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->ThrowNew, nameof(ThrowNew));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            return env->functions->ThrowNew(env, clazz, message);
        }
    }

    public jthrowable ExceptionOccurred()
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->ExceptionOccurred, nameof(ExceptionOccurred));
            return env->functions->ExceptionOccurred(env);
        }
    }

    public void ExceptionDescribe()
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->ExceptionDescribe, nameof(ExceptionDescribe));
            env->functions->ExceptionDescribe(env);
        }
    }

    public void ExceptionClear()
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->ExceptionClear, nameof(ExceptionClear));
            env->functions->ExceptionClear(env);
        }
    }

    public void FatalError(byte* msg)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->FatalError, nameof(FatalError));
            JniNullCheck.ThrowIfNull(msg, nameof(msg));
            env->functions->FatalError(env, msg);
        }
    }

    public int PushLocalFrame(int capacity)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->PushLocalFrame, nameof(PushLocalFrame));
            return env->functions->PushLocalFrame(env, capacity);
        }
    }

    public jobject PopLocalFrame(jobject result)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->PopLocalFrame, nameof(PopLocalFrame));
            return env->functions->PopLocalFrame(env, result);
        }
    }

    public jobject NewGlobalRef(jobject obj)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->NewGlobalRef, nameof(NewGlobalRef));
            return env->functions->NewGlobalRef(env, obj);
        }
    }

    public void DeleteGlobalRef(jobject globalRef)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->DeleteGlobalRef, nameof(DeleteGlobalRef));
            env->functions->DeleteGlobalRef(env, globalRef);
        }
    }

    public void DeleteLocalRef(jobject localRef)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->DeleteLocalRef, nameof(DeleteLocalRef));
            env->functions->DeleteLocalRef(env, localRef);
        }
    }

    public bool IsSameObject(jobject ref1, jobject ref2)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->IsSameObject, nameof(IsSameObject));
            return env->functions->IsSameObject(env, ref1, ref2);
        }
    }

    public jobject NewLocalRef(jobject obj)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->NewLocalRef, nameof(NewLocalRef));
            return env->functions->NewLocalRef(env, obj);
        }
    }

    public int EnsureLocalCapacity(int capacity)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->EnsureLocalCapacity, nameof(EnsureLocalCapacity));
            return env->functions->EnsureLocalCapacity(env, capacity);
        }
    }

    public jobject AllocObject(jclass clazz)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->AllocObject, nameof(AllocObject));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            return env->functions->AllocObject(env, clazz);
        }
    }

    public jobject NewObjectA(jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->NewObjectA, nameof(NewObjectA));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->NewObjectA(env, clazz, methodID, args);
        }
    }

    public jclass GetObjectClass(jobject obj)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetObjectClass, nameof(GetObjectClass));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            return env->functions->GetObjectClass(env, obj);
        }
    }

    public bool IsInstanceOf(jobject obj, jclass clazz)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->IsInstanceOf, nameof(IsInstanceOf));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            return env->functions->IsInstanceOf(env, obj, clazz);
        }
    }

    public jmethodID GetMethodID(jclass clazz, byte* name, byte* sig)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetMethodID, nameof(GetMethodID));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(name, nameof(name));
            JniNullCheck.ThrowIfNull(sig, nameof(sig));
            return env->functions->GetMethodID(env, clazz, name, sig);
        }
    }

    public jobject CallObjectMethodA(jobject obj, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallObjectMethodA, nameof(CallObjectMethodA));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallObjectMethodA(env, obj, methodID, args);
        }
    }

    public bool CallBooleanMethodA(jobject obj, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallBooleanMethodA, nameof(CallBooleanMethodA));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallBooleanMethodA(env, obj, methodID, args);
        }
    }

    public sbyte CallByteMethodA(jobject obj, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallByteMethodA, nameof(CallByteMethodA));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallByteMethodA(env, obj, methodID, args);
        }
    }

    public ushort CallCharMethodA(jobject obj, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallCharMethodA, nameof(CallCharMethodA));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallCharMethodA(env, obj, methodID, args);
        }
    }

    public short CallShortMethodA(jobject obj, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallShortMethodA, nameof(CallShortMethodA));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallShortMethodA(env, obj, methodID, args);
        }
    }

    public int CallIntMethodA(jobject obj, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallIntMethodA, nameof(CallIntMethodA));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallIntMethodA(env, obj, methodID, args);
        }
    }

    public long CallLongMethodA(jobject obj, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallLongMethodA, nameof(CallLongMethodA));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallLongMethodA(env, obj, methodID, args);
        }
    }

    public float CallFloatMethodA(jobject obj, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallFloatMethodA, nameof(CallFloatMethodA));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallFloatMethodA(env, obj, methodID, args);
        }
    }

    public double CallDoubleMethodA(jobject obj, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallDoubleMethodA, nameof(CallDoubleMethodA));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallDoubleMethodA(env, obj, methodID, args);
        }
    }

    public void CallVoidMethodA(jobject obj, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallVoidMethodA, nameof(CallVoidMethodA));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            env->functions->CallVoidMethodA(env, obj, methodID, args);
        }
    }

    public jobject CallNonvirtualObjectMethodA(jobject obj, jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallNonvirtualObjectMethodA, nameof(CallNonvirtualObjectMethodA));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallNonvirtualObjectMethodA(env, obj, clazz, methodID, args);
        }
    }

    public bool CallNonvirtualBooleanMethodA(jobject obj, jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallNonvirtualBooleanMethodA, nameof(CallNonvirtualBooleanMethodA));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallNonvirtualBooleanMethodA(env, obj, clazz, methodID, args);
        }
    }

    public sbyte CallNonvirtualByteMethodA(jobject obj, jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallNonvirtualByteMethodA, nameof(CallNonvirtualByteMethodA));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallNonvirtualByteMethodA(env, obj, clazz, methodID, args);
        }
    }

    public ushort CallNonvirtualCharMethodA(jobject obj, jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallNonvirtualCharMethodA, nameof(CallNonvirtualCharMethodA));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallNonvirtualCharMethodA(env, obj, clazz, methodID, args);
        }
    }

    public short CallNonvirtualShortMethodA(jobject obj, jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallNonvirtualShortMethodA, nameof(CallNonvirtualShortMethodA));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallNonvirtualShortMethodA(env, obj, clazz, methodID, args);
        }
    }

    public int CallNonvirtualIntMethodA(jobject obj, jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallNonvirtualIntMethodA, nameof(CallNonvirtualIntMethodA));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallNonvirtualIntMethodA(env, obj, clazz, methodID, args);
        }
    }

    public long CallNonvirtualLongMethodA(jobject obj, jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallNonvirtualLongMethodA, nameof(CallNonvirtualLongMethodA));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallNonvirtualLongMethodA(env, obj, clazz, methodID, args);
        }
    }

    public float CallNonvirtualFloatMethodA(jobject obj, jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallNonvirtualFloatMethodA, nameof(CallNonvirtualFloatMethodA));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallNonvirtualFloatMethodA(env, obj, clazz, methodID, args);
        }
    }

    public double CallNonvirtualDoubleMethodA(jobject obj, jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallNonvirtualDoubleMethodA, nameof(CallNonvirtualDoubleMethodA));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallNonvirtualDoubleMethodA(env, obj, clazz, methodID, args);
        }
    }

    public void CallNonvirtualVoidMethodA(jobject obj, jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallNonvirtualVoidMethodA, nameof(CallNonvirtualVoidMethodA));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            env->functions->CallNonvirtualVoidMethodA(env, obj, clazz, methodID, args);
        }
    }

    public jfieldID GetFieldID(jclass clazz, byte* name, byte* sig)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetFieldID, nameof(GetFieldID));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(name, nameof(name));
            JniNullCheck.ThrowIfNull(sig, nameof(sig));
            return env->functions->GetFieldID(env, clazz, name, sig);
        }
    }

    public jobject GetObjectField(jobject obj, jfieldID fieldID)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetObjectField, nameof(GetObjectField));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            return env->functions->GetObjectField(env, obj, fieldID);
        }
    }

    public bool GetBooleanField(jobject obj, jfieldID fieldID)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetBooleanField, nameof(GetBooleanField));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            return env->functions->GetBooleanField(env, obj, fieldID);
        }
    }

    public sbyte GetByteField(jobject obj, jfieldID fieldID)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetByteField, nameof(GetByteField));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            return env->functions->GetByteField(env, obj, fieldID);
        }
    }

    public ushort GetCharField(jobject obj, jfieldID fieldID)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetCharField, nameof(GetCharField));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            return env->functions->GetCharField(env, obj, fieldID);
        }
    }

    public short GetShortField(jobject obj, jfieldID fieldID)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetShortField, nameof(GetShortField));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            return env->functions->GetShortField(env, obj, fieldID);
        }
    }

    public int GetIntField(jobject obj, jfieldID fieldID)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetIntField, nameof(GetIntField));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            return env->functions->GetIntField(env, obj, fieldID);
        }
    }

    public long GetLongField(jobject obj, jfieldID fieldID)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetLongField, nameof(GetLongField));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            return env->functions->GetLongField(env, obj, fieldID);
        }
    }

    public float GetFloatField(jobject obj, jfieldID fieldID)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetFloatField, nameof(GetFloatField));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            return env->functions->GetFloatField(env, obj, fieldID);
        }
    }

    public double GetDoubleField(jobject obj, jfieldID fieldID)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetDoubleField, nameof(GetDoubleField));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            return env->functions->GetDoubleField(env, obj, fieldID);
        }
    }

    public void SetObjectField(jobject obj, jfieldID fieldID, jobject value)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetObjectField, nameof(SetObjectField));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            env->functions->SetObjectField(env, obj, fieldID, value);
        }
    }

    public void SetBooleanField(jobject obj, jfieldID fieldID, bool value)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetBooleanField, nameof(SetBooleanField));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            env->functions->SetBooleanField(env, obj, fieldID, value);
        }
    }

    public void SetByteField(jobject obj, jfieldID fieldID, sbyte value)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetByteField, nameof(SetByteField));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            env->functions->SetByteField(env, obj, fieldID, value);
        }
    }

    public void SetCharField(jobject obj, jfieldID fieldID, ushort value)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetCharField, nameof(SetCharField));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            env->functions->SetCharField(env, obj, fieldID, value);
        }
    }

    public void SetShortField(jobject obj, jfieldID fieldID, short value)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetShortField, nameof(SetShortField));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            env->functions->SetShortField(env, obj, fieldID, value);
        }
    }

    public void SetIntField(jobject obj, jfieldID fieldID, int value)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetIntField, nameof(SetIntField));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            env->functions->SetIntField(env, obj, fieldID, value);
        }
    }

    public void SetLongField(jobject obj, jfieldID fieldID, long value)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetLongField, nameof(SetLongField));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            env->functions->SetLongField(env, obj, fieldID, value);
        }
    }

    public void SetFloatField(jobject obj, jfieldID fieldID, float value)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetFloatField, nameof(SetFloatField));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            env->functions->SetFloatField(env, obj, fieldID, value);
        }
    }

    public void SetDoubleField(jobject obj, jfieldID fieldID, double value)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetDoubleField, nameof(SetDoubleField));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            env->functions->SetDoubleField(env, obj, fieldID, value);
        }
    }

    public jmethodID GetStaticMethodID(jclass clazz, byte* name, byte* sig)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetStaticMethodID, nameof(GetStaticMethodID));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(name, nameof(name));
            JniNullCheck.ThrowIfNull(sig, nameof(sig));
            return env->functions->GetStaticMethodID(env, clazz, name, sig);
        }
    }

    public jobject CallStaticObjectMethodA(jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallStaticObjectMethodA, nameof(CallStaticObjectMethodA));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallStaticObjectMethodA(env, clazz, methodID, args);
        }
    }

    public bool CallStaticBooleanMethodA(jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallStaticBooleanMethodA, nameof(CallStaticBooleanMethodA));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallStaticBooleanMethodA(env, clazz, methodID, args);
        }
    }

    public sbyte CallStaticByteMethodA(jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallStaticByteMethodA, nameof(CallStaticByteMethodA));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallStaticByteMethodA(env, clazz, methodID, args);
        }
    }

    public ushort CallStaticCharMethodA(jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallStaticCharMethodA, nameof(CallStaticCharMethodA));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallStaticCharMethodA(env, clazz, methodID, args);
        }
    }

    public short CallStaticShortMethodA(jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallStaticShortMethodA, nameof(CallStaticShortMethodA));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallStaticShortMethodA(env, clazz, methodID, args);
        }
    }

    public int CallStaticIntMethodA(jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallStaticIntMethodA, nameof(CallStaticIntMethodA));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallStaticIntMethodA(env, clazz, methodID, args);
        }
    }

    public long CallStaticLongMethodA(jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallStaticLongMethodA, nameof(CallStaticLongMethodA));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallStaticLongMethodA(env, clazz, methodID, args);
        }
    }

    public float CallStaticFloatMethodA(jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallStaticFloatMethodA, nameof(CallStaticFloatMethodA));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallStaticFloatMethodA(env, clazz, methodID, args);
        }
    }

    public double CallStaticDoubleMethodA(jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallStaticDoubleMethodA, nameof(CallStaticDoubleMethodA));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            return env->functions->CallStaticDoubleMethodA(env, clazz, methodID, args);
        }
    }

    public void CallStaticVoidMethodA(jclass clazz, jmethodID methodID, jvalue* args)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->CallStaticVoidMethodA, nameof(CallStaticVoidMethodA));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(methodID, nameof(methodID));
            env->functions->CallStaticVoidMethodA(env, clazz, methodID, args);
        }
    }

    public jfieldID GetStaticFieldID(jclass clazz, byte* name, byte* sig)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetStaticFieldID, nameof(GetStaticFieldID));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(name, nameof(name));
            JniNullCheck.ThrowIfNull(sig, nameof(sig));
            return env->functions->GetStaticFieldID(env, clazz, name, sig);
        }
    }

    public jobject GetStaticObjectField(jclass clazz, jfieldID fieldID)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetStaticObjectField, nameof(GetStaticObjectField));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            return env->functions->GetStaticObjectField(env, clazz, fieldID);
        }
    }

    public bool GetStaticBooleanField(jclass clazz, jfieldID fieldID)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetStaticBooleanField, nameof(GetStaticBooleanField));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            return env->functions->GetStaticBooleanField(env, clazz, fieldID);
        }
    }

    public sbyte GetStaticByteField(jclass clazz, jfieldID fieldID)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetStaticByteField, nameof(GetStaticByteField));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            return env->functions->GetStaticByteField(env, clazz, fieldID);
        }
    }

    public ushort GetStaticCharField(jclass clazz, jfieldID fieldID)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetStaticCharField, nameof(GetStaticCharField));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            return env->functions->GetStaticCharField(env, clazz, fieldID);
        }
    }

    public short GetStaticShortField(jclass clazz, jfieldID fieldID)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetStaticShortField, nameof(GetStaticShortField));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            return env->functions->GetStaticShortField(env, clazz, fieldID);
        }
    }

    public int GetStaticIntField(jclass clazz, jfieldID fieldID)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetStaticIntField, nameof(GetStaticIntField));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            return env->functions->GetStaticIntField(env, clazz, fieldID);
        }
    }

    public long GetStaticLongField(jclass clazz, jfieldID fieldID)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetStaticLongField, nameof(GetStaticLongField));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            return env->functions->GetStaticLongField(env, clazz, fieldID);
        }
    }

    public float GetStaticFloatField(jclass clazz, jfieldID fieldID)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetStaticFloatField, nameof(GetStaticFloatField));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            return env->functions->GetStaticFloatField(env, clazz, fieldID);
        }
    }

    public double GetStaticDoubleField(jclass clazz, jfieldID fieldID)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetStaticDoubleField, nameof(GetStaticDoubleField));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            return env->functions->GetStaticDoubleField(env, clazz, fieldID);
        }
    }

    public void SetStaticObjectField(jclass clazz, jfieldID fieldID, jobject value)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetStaticObjectField, nameof(SetStaticObjectField));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            env->functions->SetStaticObjectField(env, clazz, fieldID, value);
        }
    }

    public void SetStaticBooleanField(jclass clazz, jfieldID fieldID, bool value)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetStaticBooleanField, nameof(SetStaticBooleanField));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            env->functions->SetStaticBooleanField(env, clazz, fieldID, value);
        }
    }

    public void SetStaticByteField(jclass clazz, jfieldID fieldID, sbyte value)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetStaticByteField, nameof(SetStaticByteField));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            env->functions->SetStaticByteField(env, clazz, fieldID, value);
        }
    }

    public void SetStaticCharField(jclass clazz, jfieldID fieldID, ushort value)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetStaticCharField, nameof(SetStaticCharField));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            env->functions->SetStaticCharField(env, clazz, fieldID, value);
        }
    }

    public void SetStaticShortField(jclass clazz, jfieldID fieldID, short value)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetStaticShortField, nameof(SetStaticShortField));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            env->functions->SetStaticShortField(env, clazz, fieldID, value);
        }
    }

    public void SetStaticIntField(jclass clazz, jfieldID fieldID, int value)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetStaticIntField, nameof(SetStaticIntField));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            env->functions->SetStaticIntField(env, clazz, fieldID, value);
        }
    }

    public void SetStaticLongField(jclass clazz, jfieldID fieldID, long value)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetStaticLongField, nameof(SetStaticLongField));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            env->functions->SetStaticLongField(env, clazz, fieldID, value);
        }
    }

    public void SetStaticFloatField(jclass clazz, jfieldID fieldID, float value)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetStaticFloatField, nameof(SetStaticFloatField));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            env->functions->SetStaticFloatField(env, clazz, fieldID, value);
        }
    }

    public void SetStaticDoubleField(jclass clazz, jfieldID fieldID, double value)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetStaticDoubleField, nameof(SetStaticDoubleField));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            JniNullCheck.ThrowIfNull(fieldID, nameof(fieldID));
            env->functions->SetStaticDoubleField(env, clazz, fieldID, value);
        }
    }

    public jstring NewString(ushort* unicodeChars, int len)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->NewString, nameof(NewString));
            JniNullCheck.ThrowIfNull(unicodeChars, nameof(unicodeChars));
            return env->functions->NewString(env, unicodeChars, len);
        }
    }

    public int GetStringLength(jstring str)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetStringLength, nameof(GetStringLength));
            JniNullCheck.ThrowIfNull(str, nameof(str));
            return env->functions->GetStringLength(env, str);
        }
    }

    public ushort* GetStringChars(jstring str, bool* isCopy)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetStringChars, nameof(GetStringChars));
            JniNullCheck.ThrowIfNull(str, nameof(str));
            return env->functions->GetStringChars(env, str, isCopy);
        }
    }

    public void ReleaseStringChars(jstring str, ushort* chars)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->ReleaseStringChars, nameof(ReleaseStringChars));
            JniNullCheck.ThrowIfNull(str, nameof(str));
            JniNullCheck.ThrowIfNull(chars, nameof(chars));
            env->functions->ReleaseStringChars(env, str, chars);
        }
    }

    public jstring NewStringUTF(byte* bytes)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->NewStringUTF, nameof(NewStringUTF));
            JniNullCheck.ThrowIfNull(bytes, nameof(bytes));
            return env->functions->NewStringUTF(env, bytes);
        }
    }

    public int GetStringUTFLength(jstring str)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetStringUTFLength, nameof(GetStringUTFLength));
            JniNullCheck.ThrowIfNull(str, nameof(str));
            return env->functions->GetStringUTFLength(env, str);
        }
    }

    public byte* GetStringUTFChars(jstring str, bool* isCopy)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetStringUTFChars, nameof(GetStringUTFChars));
            JniNullCheck.ThrowIfNull(str, nameof(str));
            return env->functions->GetStringUTFChars(env, str, isCopy);
        }
    }

    public void ReleaseStringUTFChars(jstring str, byte* utf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->ReleaseStringUTFChars, nameof(ReleaseStringUTFChars));
            JniNullCheck.ThrowIfNull(str, nameof(str));
            JniNullCheck.ThrowIfNull(utf, nameof(utf));
            env->functions->ReleaseStringUTFChars(env, str, utf);
        }
    }

    public int GetArrayLength(jarray array)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetArrayLength, nameof(GetArrayLength));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            return env->functions->GetArrayLength(env, array);
        }
    }

    public jobjectArray NewObjectArray(int length, jclass elementClass, jobject initialElement)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->NewObjectArray, nameof(NewObjectArray));
            JniNullCheck.ThrowIfNull(elementClass, nameof(elementClass));
            return env->functions->NewObjectArray(env, length, elementClass, initialElement);
        }
    }

    public jobject GetObjectArrayElement(jobjectArray array, int index)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetObjectArrayElement, nameof(GetObjectArrayElement));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            return env->functions->GetObjectArrayElement(env, array, index);
        }
    }

    public void SetObjectArrayElement(jobjectArray array, int index, jobject value)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetObjectArrayElement, nameof(SetObjectArrayElement));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            env->functions->SetObjectArrayElement(env, array, index, value);
        }
    }

    public jbooleanArray NewBooleanArray(int length)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->NewBooleanArray, nameof(NewBooleanArray));
            return env->functions->NewBooleanArray(env, length);
        }
    }

    public jbyteArray NewByteArray(int length)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->NewByteArray, nameof(NewByteArray));
            return env->functions->NewByteArray(env, length);
        }
    }

    public jcharArray NewCharArray(int length)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->NewCharArray, nameof(NewCharArray));
            return env->functions->NewCharArray(env, length);
        }
    }

    public jshortArray NewShortArray(int length)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->NewShortArray, nameof(NewShortArray));
            return env->functions->NewShortArray(env, length);
        }
    }

    public jintArray NewIntArray(int length)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->NewIntArray, nameof(NewIntArray));
            return env->functions->NewIntArray(env, length);
        }
    }

    public jlongArray NewLongArray(int length)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->NewLongArray, nameof(NewLongArray));
            return env->functions->NewLongArray(env, length);
        }
    }

    public jfloatArray NewFloatArray(int length)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->NewFloatArray, nameof(NewFloatArray));
            return env->functions->NewFloatArray(env, length);
        }
    }

    public jdoubleArray NewDoubleArray(int length)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->NewDoubleArray, nameof(NewDoubleArray));
            return env->functions->NewDoubleArray(env, length);
        }
    }

    public bool* GetBooleanArrayElements(jbooleanArray array, bool* isCopy)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetBooleanArrayElements, nameof(GetBooleanArrayElements));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            return env->functions->GetBooleanArrayElements(env, array, isCopy);
        }
    }

    public sbyte* GetByteArrayElements(jbyteArray array, bool* isCopy)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetByteArrayElements, nameof(GetByteArrayElements));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            return env->functions->GetByteArrayElements(env, array, isCopy);
        }
    }

    public ushort* GetCharArrayElements(jcharArray array, bool* isCopy)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetCharArrayElements, nameof(GetCharArrayElements));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            return env->functions->GetCharArrayElements(env, array, isCopy);
        }
    }

    public short* GetShortArrayElements(jshortArray array, bool* isCopy)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetShortArrayElements, nameof(GetShortArrayElements));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            return env->functions->GetShortArrayElements(env, array, isCopy);
        }
    }

    public int* GetIntArrayElements(jintArray array, bool* isCopy)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetIntArrayElements, nameof(GetIntArrayElements));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            return env->functions->GetIntArrayElements(env, array, isCopy);
        }
    }

    public long* GetLongArrayElements(jlongArray array, bool* isCopy)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetLongArrayElements, nameof(GetLongArrayElements));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            return env->functions->GetLongArrayElements(env, array, isCopy);
        }
    }

    public float* GetFloatArrayElements(jfloatArray array, bool* isCopy)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetFloatArrayElements, nameof(GetFloatArrayElements));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            return env->functions->GetFloatArrayElements(env, array, isCopy);
        }
    }

    public double* GetDoubleArrayElements(jdoubleArray array, bool* isCopy)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetDoubleArrayElements, nameof(GetDoubleArrayElements));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            return env->functions->GetDoubleArrayElements(env, array, isCopy);
        }
    }

    public void ReleaseBooleanArrayElements(jbooleanArray array, bool* elems, int mode)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->ReleaseBooleanArrayElements, nameof(ReleaseBooleanArrayElements));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(elems, nameof(elems));
            env->functions->ReleaseBooleanArrayElements(env, array, elems, mode);
        }
    }

    public void ReleaseByteArrayElements(jbyteArray array, sbyte* elems, int mode)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->ReleaseByteArrayElements, nameof(ReleaseByteArrayElements));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(elems, nameof(elems));
            env->functions->ReleaseByteArrayElements(env, array, elems, mode);
        }
    }

    public void ReleaseCharArrayElements(jcharArray array, ushort* elems, int mode)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->ReleaseCharArrayElements, nameof(ReleaseCharArrayElements));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(elems, nameof(elems));
            env->functions->ReleaseCharArrayElements(env, array, elems, mode);
        }
    }

    public void ReleaseShortArrayElements(jshortArray array, short* elems, int mode)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->ReleaseShortArrayElements, nameof(ReleaseShortArrayElements));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(elems, nameof(elems));
            env->functions->ReleaseShortArrayElements(env, array, elems, mode);
        }
    }

    public void ReleaseIntArrayElements(jintArray array, int* elems, int mode)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->ReleaseIntArrayElements, nameof(ReleaseIntArrayElements));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(elems, nameof(elems));
            env->functions->ReleaseIntArrayElements(env, array, elems, mode);
        }
    }

    public void ReleaseLongArrayElements(jlongArray array, long* elems, int mode)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->ReleaseLongArrayElements, nameof(ReleaseLongArrayElements));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(elems, nameof(elems));
            env->functions->ReleaseLongArrayElements(env, array, elems, mode);
        }
    }

    public void ReleaseFloatArrayElements(jfloatArray array, float* elems, int mode)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->ReleaseFloatArrayElements, nameof(ReleaseFloatArrayElements));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(elems, nameof(elems));
            env->functions->ReleaseFloatArrayElements(env, array, elems, mode);
        }
    }

    public void ReleaseDoubleArrayElements(jdoubleArray array, double* elems, int mode)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->ReleaseDoubleArrayElements, nameof(ReleaseDoubleArrayElements));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(elems, nameof(elems));
            env->functions->ReleaseDoubleArrayElements(env, array, elems, mode);
        }
    }

    public void GetBooleanArrayRegion(jbooleanArray array, int start, int len, bool* buf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetBooleanArrayRegion, nameof(GetBooleanArrayRegion));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            env->functions->GetBooleanArrayRegion(env, array, start, len, buf);
        }
    }

    public void GetByteArrayRegion(jbyteArray array, int start, int len, sbyte* buf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetByteArrayRegion, nameof(GetByteArrayRegion));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            env->functions->GetByteArrayRegion(env, array, start, len, buf);
        }
    }

    public void GetCharArrayRegion(jcharArray array, int start, int len, ushort* buf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetCharArrayRegion, nameof(GetCharArrayRegion));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            env->functions->GetCharArrayRegion(env, array, start, len, buf);
        }
    }

    public void GetShortArrayRegion(jshortArray array, int start, int len, short* buf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetShortArrayRegion, nameof(GetShortArrayRegion));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            env->functions->GetShortArrayRegion(env, array, start, len, buf);
        }
    }

    public void GetIntArrayRegion(jintArray array, int start, int len, int* buf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetIntArrayRegion, nameof(GetIntArrayRegion));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            env->functions->GetIntArrayRegion(env, array, start, len, buf);
        }
    }

    public void GetLongArrayRegion(jlongArray array, int start, int len, long* buf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetLongArrayRegion, nameof(GetLongArrayRegion));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            env->functions->GetLongArrayRegion(env, array, start, len, buf);
        }
    }

    public void GetFloatArrayRegion(jfloatArray array, int start, int len, float* buf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetFloatArrayRegion, nameof(GetFloatArrayRegion));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            env->functions->GetFloatArrayRegion(env, array, start, len, buf);
        }
    }

    public void GetDoubleArrayRegion(jdoubleArray array, int start, int len, double* buf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetDoubleArrayRegion, nameof(GetDoubleArrayRegion));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            env->functions->GetDoubleArrayRegion(env, array, start, len, buf);
        }
    }

    public void SetBooleanArrayRegion(jbooleanArray array, int start, int len, bool* buf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetBooleanArrayRegion, nameof(SetBooleanArrayRegion));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            env->functions->SetBooleanArrayRegion(env, array, start, len, buf);
        }
    }

    public void SetByteArrayRegion(jbyteArray array, int start, int len, sbyte* buf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetByteArrayRegion, nameof(SetByteArrayRegion));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            env->functions->SetByteArrayRegion(env, array, start, len, buf);
        }
    }

    public void SetCharArrayRegion(jcharArray array, int start, int len, ushort* buf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetCharArrayRegion, nameof(SetCharArrayRegion));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            env->functions->SetCharArrayRegion(env, array, start, len, buf);
        }
    }

    public void SetShortArrayRegion(jshortArray array, int start, int len, short* buf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetShortArrayRegion, nameof(SetShortArrayRegion));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            env->functions->SetShortArrayRegion(env, array, start, len, buf);
        }
    }

    public void SetIntArrayRegion(jintArray array, int start, int len, int* buf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetIntArrayRegion, nameof(SetIntArrayRegion));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            env->functions->SetIntArrayRegion(env, array, start, len, buf);
        }
    }

    public void SetLongArrayRegion(jlongArray array, int start, int len, long* buf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetLongArrayRegion, nameof(SetLongArrayRegion));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            env->functions->SetLongArrayRegion(env, array, start, len, buf);
        }
    }

    public void SetFloatArrayRegion(jfloatArray array, int start, int len, float* buf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetFloatArrayRegion, nameof(SetFloatArrayRegion));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            env->functions->SetFloatArrayRegion(env, array, start, len, buf);
        }
    }

    public void SetDoubleArrayRegion(jdoubleArray array, int start, int len, double* buf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->SetDoubleArrayRegion, nameof(SetDoubleArrayRegion));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            env->functions->SetDoubleArrayRegion(env, array, start, len, buf);
        }
    }

    public int RegisterNatives(jclass clazz, JNINativeMethod* methods, int nMethods)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->RegisterNatives, nameof(RegisterNatives));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            if (nMethods > 0)
            {
                JniNullCheck.ThrowIfNull(methods, nameof(methods));
                for (int i = 0; i < nMethods; i++)
                {
                    JniNullCheck.ThrowIfNull(methods[i].name, "methods[i].name");
                    JniNullCheck.ThrowIfNull(methods[i].signature, "methods[i].signature");
                    JniNullCheck.ThrowIfNull(methods[i].fnPtr, "methods[i].fnPtr");
                }
            }
            return env->functions->RegisterNatives(env, clazz, methods, nMethods);
        }
    }

    public int UnregisterNatives(jclass clazz)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->UnregisterNatives, nameof(UnregisterNatives));
            JniNullCheck.ThrowIfNull(clazz, nameof(clazz));
            return env->functions->UnregisterNatives(env, clazz);
        }
    }

    public int MonitorEnter(jobject obj)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->MonitorEnter, nameof(MonitorEnter));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            return env->functions->MonitorEnter(env, obj);
        }
    }

    public int MonitorExit(jobject obj)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->MonitorExit, nameof(MonitorExit));
            JniNullCheck.ThrowIfNull(obj, nameof(obj));
            return env->functions->MonitorExit(env, obj);
        }
    }

    public int GetJavaVM(JavaVM** vm)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetJavaVM, nameof(GetJavaVM));
            JniNullCheck.ThrowIfNull(vm, nameof(vm));
            return env->functions->GetJavaVM(env, vm);
        }
    }

    public void GetStringRegion(jstring str, int start, int len, ushort* buf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetStringRegion, nameof(GetStringRegion));
            JniNullCheck.ThrowIfNull(str, nameof(str));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            env->functions->GetStringRegion(env, str, start, len, buf);
        }
    }

    public void GetStringUTFRegion(jstring str, int start, int len, byte* buf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetStringUTFRegion, nameof(GetStringUTFRegion));
            JniNullCheck.ThrowIfNull(str, nameof(str));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            env->functions->GetStringUTFRegion(env, str, start, len, buf);
        }
    }

    public void* GetPrimitiveArrayCritical(jarray array, bool* isCopy)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetPrimitiveArrayCritical, nameof(GetPrimitiveArrayCritical));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            return env->functions->GetPrimitiveArrayCritical(env, array, isCopy);
        }
    }

    public void ReleasePrimitiveArrayCritical(jarray array, void* carray, int mode)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->ReleasePrimitiveArrayCritical, nameof(ReleasePrimitiveArrayCritical));
            JniNullCheck.ThrowIfNull(array, nameof(array));
            JniNullCheck.ThrowIfNull(carray, nameof(carray));
            env->functions->ReleasePrimitiveArrayCritical(env, array, carray, mode);
        }
    }

    public ushort* GetStringCritical(jstring str, bool* isCopy)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetStringCritical, nameof(GetStringCritical));
            JniNullCheck.ThrowIfNull(str, nameof(str));
            return env->functions->GetStringCritical(env, str, isCopy);
        }
    }

    public void ReleaseStringCritical(jstring str, ushort* carray)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->ReleaseStringCritical, nameof(ReleaseStringCritical));
            JniNullCheck.ThrowIfNull(str, nameof(str));
            JniNullCheck.ThrowIfNull(carray, nameof(carray));
            env->functions->ReleaseStringCritical(env, str, carray);
        }
    }

    public jweak NewWeakGlobalRef(jobject obj)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->NewWeakGlobalRef, nameof(NewWeakGlobalRef));
            return env->functions->NewWeakGlobalRef(env, obj);
        }
    }

    public void DeleteWeakGlobalRef(jweak obj)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->DeleteWeakGlobalRef, nameof(DeleteWeakGlobalRef));
            env->functions->DeleteWeakGlobalRef(env, obj);
        }
    }

    public bool ExceptionCheck()
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->ExceptionCheck, nameof(ExceptionCheck));
            return env->functions->ExceptionCheck(env);
        }
    }

    public jobject NewDirectByteBuffer(void* address, long capacity)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->NewDirectByteBuffer, nameof(NewDirectByteBuffer));
            JniNullCheck.ThrowIfNull(address, nameof(address));
            return env->functions->NewDirectByteBuffer(env, address, capacity);
        }
    }

    public void* GetDirectBufferAddress(jobject buf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetDirectBufferAddress, nameof(GetDirectBufferAddress));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            return env->functions->GetDirectBufferAddress(env, buf);
        }
    }

    public long GetDirectBufferCapacity(jobject buf)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetDirectBufferCapacity, nameof(GetDirectBufferCapacity));
            JniNullCheck.ThrowIfNull(buf, nameof(buf));
            return env->functions->GetDirectBufferCapacity(env, buf);
        }
    }

    public jobjectRefType GetObjectRefType(jobject obj)
    {
        fixed (JNIEnv* env = &this)
        {
            JniNullCheck.ThrowIfNull(env);
            JniNullCheck.ThrowIfNullFn(env->functions->GetObjectRefType, nameof(GetObjectRefType));
            return env->functions->GetObjectRefType(env, obj);
        }
    }

    public jobject NewObject(jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return NewObjectA(clazz, methodID, p);
    }

    public jobject CallObjectMethod(jobject obj, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallObjectMethodA(obj, methodID, p);
    }

    public bool CallBooleanMethod(jobject obj, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallBooleanMethodA(obj, methodID, p);
    }

    public sbyte CallByteMethod(jobject obj, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallByteMethodA(obj, methodID, p);
    }

    public ushort CallCharMethod(jobject obj, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallCharMethodA(obj, methodID, p);
    }

    public short CallShortMethod(jobject obj, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallShortMethodA(obj, methodID, p);
    }

    public int CallIntMethod(jobject obj, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallIntMethodA(obj, methodID, p);
    }

    public long CallLongMethod(jobject obj, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallLongMethodA(obj, methodID, p);
    }

    public float CallFloatMethod(jobject obj, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallFloatMethodA(obj, methodID, p);
    }

    public double CallDoubleMethod(jobject obj, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallDoubleMethodA(obj, methodID, p);
    }

    public void CallVoidMethod(jobject obj, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            CallVoidMethodA(obj, methodID, p);
    }

    public jobject CallNonvirtualObjectMethod(jobject obj, jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallNonvirtualObjectMethodA(obj, clazz, methodID, p);
    }

    public bool CallNonvirtualBooleanMethod(jobject obj, jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallNonvirtualBooleanMethodA(obj, clazz, methodID, p);
    }

    public sbyte CallNonvirtualByteMethod(jobject obj, jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallNonvirtualByteMethodA(obj, clazz, methodID, p);
    }

    public ushort CallNonvirtualCharMethod(jobject obj, jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallNonvirtualCharMethodA(obj, clazz, methodID, p);
    }

    public short CallNonvirtualShortMethod(jobject obj, jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallNonvirtualShortMethodA(obj, clazz, methodID, p);
    }

    public int CallNonvirtualIntMethod(jobject obj, jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallNonvirtualIntMethodA(obj, clazz, methodID, p);
    }

    public long CallNonvirtualLongMethod(jobject obj, jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallNonvirtualLongMethodA(obj, clazz, methodID, p);
    }

    public float CallNonvirtualFloatMethod(jobject obj, jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallNonvirtualFloatMethodA(obj, clazz, methodID, p);
    }

    public double CallNonvirtualDoubleMethod(jobject obj, jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallNonvirtualDoubleMethodA(obj, clazz, methodID, p);
    }

    public void CallNonvirtualVoidMethod(jobject obj, jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            CallNonvirtualVoidMethodA(obj, clazz, methodID, p);
    }

    public jobject CallStaticObjectMethod(jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallStaticObjectMethodA(clazz, methodID, p);
    }

    public bool CallStaticBooleanMethod(jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallStaticBooleanMethodA(clazz, methodID, p);
    }

    public sbyte CallStaticByteMethod(jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallStaticByteMethodA(clazz, methodID, p);
    }

    public ushort CallStaticCharMethod(jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallStaticCharMethodA(clazz, methodID, p);
    }

    public short CallStaticShortMethod(jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallStaticShortMethodA(clazz, methodID, p);
    }

    public int CallStaticIntMethod(jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallStaticIntMethodA(clazz, methodID, p);
    }

    public long CallStaticLongMethod(jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallStaticLongMethodA(clazz, methodID, p);
    }

    public float CallStaticFloatMethod(jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallStaticFloatMethodA(clazz, methodID, p);
        }

    public double CallStaticDoubleMethod(jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            return CallStaticDoubleMethodA(clazz, methodID, p);
    }

    public void CallStaticVoidMethod(jclass clazz, jmethodID methodID, params ReadOnlySpan<jvalue> args)
    {
        fixed (jvalue* p = args)
            CallStaticVoidMethodA(clazz, methodID, p);
    }

    public jclass DefineClass(string? name, jobject loader, sbyte* buf, int bufLen)
    {
        fixed (byte* n = JavaModifiedUTF8.Encode(name))
            return DefineClass(n, loader, buf, bufLen);
    }

    public jclass FindClass(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        fixed (byte* n = JavaModifiedUTF8.Encode(name))
            return FindClass(n);
    }

    public int ThrowNew(jclass clazz, string? message)
    {
        fixed (byte* m = JavaModifiedUTF8.Encode(message))
            return ThrowNew(clazz, m);
    }

    public void FatalError(string msg)
    {
        ArgumentNullException.ThrowIfNull(msg);
        fixed (byte* m = JavaModifiedUTF8.Encode(msg))
            FatalError(m);
    }

    public jmethodID GetMethodID(jclass clazz, string name, string sig)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(sig);
        fixed (byte* n = JavaModifiedUTF8.Encode(name))
        fixed (byte* s = JavaModifiedUTF8.Encode(sig))
            return GetMethodID(clazz, n, s);
    }

    public jfieldID GetFieldID(jclass clazz, string name, string sig)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(sig);
        fixed (byte* n = JavaModifiedUTF8.Encode(name))
        fixed (byte* s = JavaModifiedUTF8.Encode(sig))
            return GetFieldID(clazz, n, s);
    }

    public jmethodID GetStaticMethodID(jclass clazz, string name, string sig)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(sig);
        fixed (byte* n = JavaModifiedUTF8.Encode(name))
        fixed (byte* s = JavaModifiedUTF8.Encode(sig))
            return GetStaticMethodID(clazz, n, s);
    }

    public jfieldID GetStaticFieldID(jclass clazz, string name, string sig)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(sig);
        fixed (byte* n = JavaModifiedUTF8.Encode(name))
        fixed (byte* s = JavaModifiedUTF8.Encode(sig))
            return GetStaticFieldID(clazz, n, s);
    }

    public jstring NewStringUTF(string s)
    {
        ArgumentNullException.ThrowIfNull(s);
        fixed (char* p = s)
            return NewString((ushort*)p, s.Length);
    }
}
