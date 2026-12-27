using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;
using System;
using System.Collections.Generic;
using System.Text;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit;

public class DexClass
{
    public DexClass(string descriptor) { }
    public DexClass(Class c) { }

    public Class getInstance(ClassLoader classLoader) => throw new NotImplementedException();
    public string ToString() => base.ToString() + "";
}
