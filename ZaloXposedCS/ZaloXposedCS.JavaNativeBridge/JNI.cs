using System;
using System.Runtime.InteropServices;

namespace EHVN.ZaloXposedCS.JavaNativeBridge;

public static unsafe partial class JNI
{
    public const bool JNI_FALSE = false;
    public const bool JNI_TRUE = true;

    public const int JNI_VERSION_1_1 = 0x00010001;
    public const int JNI_VERSION_1_2 = 0x00010002;
    public const int JNI_VERSION_1_4 = 0x00010004;
    public const int JNI_VERSION_1_6 = 0x00010006;

    public const int JNI_OK = 0;
    public const int JNI_ERR = -1;
    public const int JNI_EDETACHED = -2;
    public const int JNI_EVERSION = -3;
    public const int JNI_ENOMEM = -4;
    public const int JNI_EEXIST = -5;
    public const int JNI_EINVAL = -6;

    public const int JNI_COMMIT = 1;
    public const int JNI_ABORT = 2;

    private const string Lib = "nativehelper";   // Android API 31+

    [Obsolete("Maybe we don't need this function")]
    [LibraryImport(Lib)]
    public static partial int JNI_GetDefaultJavaVMInitArgs(void* args);

    [Obsolete("Maybe we don't need this function")]
    [LibraryImport(Lib)]
    public static partial int JNI_CreateJavaVM(JavaVM** vm, JNIEnv** env, void* args);

    [Obsolete("Maybe we don't need this function")]
    [LibraryImport(Lib)]
    public static partial int JNI_GetCreatedJavaVMs(JavaVM** vmBuf, int bufLen, int* nVMs);
}