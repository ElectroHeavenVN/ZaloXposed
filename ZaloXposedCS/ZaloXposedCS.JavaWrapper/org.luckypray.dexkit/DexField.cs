using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;
using System;
using System.Collections.Generic;
using System.Text;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit;

public class DexField
{
    public DexField(string descriptor) { }
    public DexField(Field f) { }

    public Field getFieldInstance(ClassLoader classLoader) => throw new NotImplementedException();

    public override string ToString() => base.ToString() + "";
}
