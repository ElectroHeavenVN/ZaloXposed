using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;
using System;
using System.Collections.Generic;
using System.Text;

namespace EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit;

public class DexMethod
{
    public DexMethod(string descriptor) { }
    public DexMethod(Constructor c) { }
    public DexMethod(Method m) { }

    public Constructor getConstructorInstance(ClassLoader classLoader) => throw new NotImplementedException();

    public override string ToString() => base.ToString() + "";
    public Method getMethodInstance(ClassLoader classLoader) => throw new NotImplementedException();
}
