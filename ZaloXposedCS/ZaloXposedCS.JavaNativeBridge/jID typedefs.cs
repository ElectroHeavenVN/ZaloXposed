namespace EHVN.ZaloXposedCS.JavaNativeBridge;

public readonly record struct jmethodID(nint Handle)
{
    public bool IsNull => Handle == 0;
}

public readonly record struct jfieldID(nint Handle)
{
    public bool IsNull => Handle == 0;
}