namespace EHVN.ZaloXposedCS.JavaNativeBridge;

public readonly record struct jobject(nint Handle)
{
    public bool IsNull => Handle == 0;
}

public readonly struct jweak
{
    public readonly nint Handle;
    public jweak(nint handle) => Handle = handle;

    public bool IsNull => Handle == 0;
    public static implicit operator jobject(jweak v) => new jobject(v.Handle);
    public static explicit operator jweak(jobject v) => new jweak(v.Handle);
}

public readonly record struct jclass(nint Handle)
{
    public bool IsNull => Handle == 0;
    public static implicit operator jobject(jclass v) => new(v.Handle);
    public static explicit operator jclass(jobject v) => new(v.Handle);
}

public readonly record struct jstring(nint Handle)
{
    public bool IsNull => Handle == 0;
    public static implicit operator jobject(jstring v) => new(v.Handle);
    public static explicit operator jstring(jobject v) => new(v.Handle);
}

public readonly record struct jthrowable(nint Handle)
{
    public bool IsNull => Handle == 0;
    public static implicit operator jobject(jthrowable v) => new(v.Handle);
    public static explicit operator jthrowable(jobject v) => new(v.Handle);
}

public readonly record struct jarray(nint Handle)
{
    public bool IsNull => Handle == 0;
    public static implicit operator jobject(jarray v) => new(v.Handle);
    public static explicit operator jarray(jobject v) => new(v.Handle);
}

public readonly record struct jobjectArray(nint Handle)
{
    public bool IsNull => Handle == 0;
    public static implicit operator jarray(jobjectArray v) => new(v.Handle);
    public static implicit operator jobject(jobjectArray v) => new(v.Handle);
    public static explicit operator jobjectArray(jarray v) => new(v.Handle);
    public static explicit operator jobjectArray(jobject v) => new(v.Handle);
}

public readonly record struct jbooleanArray(nint Handle)
{
    public bool IsNull => Handle == 0;
    public static implicit operator jarray(jbooleanArray v) => new(v.Handle);
    public static implicit operator jobject(jbooleanArray v) => new(v.Handle);
    public static explicit operator jbooleanArray(jarray v) => new(v.Handle);
    public static explicit operator jbooleanArray(jobject v) => new(v.Handle);
}

public readonly record struct jbyteArray(nint Handle)
{
    public bool IsNull => Handle == 0;
    public static implicit operator jarray(jbyteArray v) => new(v.Handle);
    public static implicit operator jobject(jbyteArray v) => new(v.Handle);
    public static explicit operator jbyteArray(jarray v) => new(v.Handle);
    public static explicit operator jbyteArray(jobject v) => new(v.Handle);
}

public readonly record struct jcharArray(nint Handle)
{
    public bool IsNull => Handle == 0;
    public static implicit operator jarray(jcharArray v) => new(v.Handle);
    public static implicit operator jobject(jcharArray v) => new(v.Handle);
    public static explicit operator jcharArray(jarray v) => new(v.Handle);
    public static explicit operator jcharArray(jobject v) => new(v.Handle);
}

public readonly record struct jshortArray(nint Handle)
{
    public bool IsNull => Handle == 0;
    public static implicit operator jarray(jshortArray v) => new(v.Handle);
    public static implicit operator jobject(jshortArray v) => new(v.Handle);
    public static explicit operator jshortArray(jarray v) => new(v.Handle);
    public static explicit operator jshortArray(jobject v) => new(v.Handle);
}

public readonly record struct jintArray(nint Handle)
{
    public bool IsNull => Handle == 0;
    public static implicit operator jarray(jintArray v) => new(v.Handle);
    public static implicit operator jobject(jintArray v) => new(v.Handle);
    public static explicit operator jintArray(jarray v) => new(v.Handle);
    public static explicit operator jintArray(jobject v) => new(v.Handle);
}

public readonly record struct jlongArray(nint Handle)
{
    public bool IsNull => Handle == 0;
    public static implicit operator jarray(jlongArray v) => new(v.Handle);
    public static implicit operator jobject(jlongArray v) => new(v.Handle);
    public static explicit operator jlongArray(jarray v) => new(v.Handle);
    public static explicit operator jlongArray(jobject v) => new(v.Handle);
}

public readonly record struct jfloatArray(nint Handle)
{
    public bool IsNull => Handle == 0;
    public static implicit operator jarray(jfloatArray v) => new(v.Handle);
    public static implicit operator jobject(jfloatArray v) => new(v.Handle);
    public static explicit operator jfloatArray(jarray v) => new(v.Handle);
    public static explicit operator jfloatArray(jobject v) => new(v.Handle);
}

public readonly record struct jdoubleArray(nint Handle)
{
    public bool IsNull => Handle == 0;
    public static implicit operator jarray(jdoubleArray v) => new(v.Handle);
    public static implicit operator jobject(jdoubleArray v) => new(v.Handle);
    public static explicit operator jdoubleArray(jarray v) => new(v.Handle);
    public static explicit operator jdoubleArray(jobject v) => new(v.Handle);
}
