using System;

namespace EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;

/// <summary>
/// java.lang.reflect.Modifier
/// </summary>
[Flags]
public enum Modifier : int
{
    PUBLIC = 0x00000001,
    PRIVATE = 0x00000002,
    PROTECTED = 0x00000004,
    STATIC = 0x00000008,
    FINAL = 0x00000010,
    SYNCHRONIZED = 0x00000020,
    VOLATILE = 0x00000040,
    TRANSIENT = 0x00000080,
    NATIVE = 0x00000100,
    INTERFACE = 0x00000200,
    ABSTRACT = 0x00000400,
    STRICT = 0x00000800,
}
