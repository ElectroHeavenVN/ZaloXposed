using System.Runtime.InteropServices;

namespace EHVN.ZaloXposedCS.JavaNativeBridge;

[ExtendedLayout(ExtendedLayoutKind.CUnion)]
public struct jvalue
{
    [MarshalAs(UnmanagedType.U1)]
    public bool z;
    public sbyte b;
    public ushort c;
    public short s;
    public int i;
    public long j;
    public float f;
    public double d;
    public jobject l;

    public static implicit operator jvalue(bool v) => new() { z = v };
    public static implicit operator jvalue(byte v) => new() { b = unchecked((sbyte)v) };
    public static implicit operator jvalue(sbyte v) => new() { b = v };
    public static implicit operator jvalue(char v) => new() { c = v };
    public static implicit operator jvalue(ushort v) => new() { c = v };
    public static implicit operator jvalue(short v) => new() { s = v };
    public static implicit operator jvalue(int v) => new() { i = v };
    public static implicit operator jvalue(long v) => new() { j = v };
    public static implicit operator jvalue(float v) => new() { f = v };
    public static implicit operator jvalue(double v) => new() { d = v };
    public static implicit operator jvalue(jobject v) => new() { l = v };
    public static implicit operator jvalue(jclass v) => new() { l = new jobject(v.Handle) };
    public static implicit operator jvalue(jstring v) => new() { l = new jobject(v.Handle) };
    public static implicit operator jvalue(jthrowable v) => new() { l = new jobject(v.Handle) };
    public static implicit operator jvalue(jarray v) => new() { l = new jobject(v.Handle) };
    public static implicit operator jvalue(jobjectArray v) => new() { l = new jobject(v.Handle) };
    public static implicit operator jvalue(jbooleanArray v) => new() { l = new jobject(v.Handle) };
    public static implicit operator jvalue(jbyteArray v) => new() { l = new jobject(v.Handle) };
    public static implicit operator jvalue(jcharArray v) => new() { l = new jobject(v.Handle) };
    public static implicit operator jvalue(jshortArray v) => new() { l = new jobject(v.Handle) };
    public static implicit operator jvalue(jintArray v) => new() { l = new jobject(v.Handle) };
    public static implicit operator jvalue(jlongArray v) => new() { l = new jobject(v.Handle) };
    public static implicit operator jvalue(jfloatArray v) => new() { l = new jobject(v.Handle) };
    public static implicit operator jvalue(jdoubleArray v) => new() { l = new jobject(v.Handle) };
}