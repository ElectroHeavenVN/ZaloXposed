using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using System.Text;

namespace EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;

// Should extends java.lang.reflect.AccessibleObject
public unsafe abstract class Executable(JNIEnv* env, jobject javaObject, string expectedClassName = "java.lang.reflect.Executable") : AccessibleObject(env, javaObject, expectedClassName)
{
    public abstract Class getDeclaringClass();
    public abstract string getName();
    public abstract Class[] getParameterTypes();


    public string getSignature()
    {
        StringBuilder sb = new StringBuilder("(");
        Class[] paramTypes = getParameterTypes();
        foreach (Class paramType in paramTypes)
        {
            string desc = paramType.getDescriptor();
            if (!string.IsNullOrEmpty(desc))
                sb.Append(desc);
        }
        sb.Append(')');
        if (this is not Method method)
        {
            sb.Append('V');
            return sb.ToString();
        }
        Class ret = method.getReturnType();
        sb.Append(ret.getDescriptor());
        return sb.ToString();
    }

    public string getDescriptor()
    {
        string name = "<init>";
        if (this is Method method)
            name = method.getName();
        return $"{getDeclaringClass().getDescriptor()}->{name}{getSignature()}";
    }
}
