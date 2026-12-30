package io.github.electroheavenvn.zaloxposed.utilities.csharp;

import java.lang.reflect.InvocationHandler;
import java.lang.reflect.Method;
import java.lang.reflect.Proxy;

public final class CSharpFunctionalInterfaceBridge
{
    private CSharpFunctionalInterfaceBridge() { }

    public static Object CreateProxy(Class<?> targetToProxy, long callbackPtr)
    {
        ClassLoader loader = targetToProxy.getClassLoader();
        InvocationHandler handler = (Object proxy, Method method, Object[] args) ->
        {
            return switch (method.getName())
            {
                case "hashCode" -> System.identityHashCode(proxy);
                case "equals" -> proxy == args[0];
                case "toString" -> "CSharpFunctionalInterfaceBridgeProxy[" + targetToProxy.getName() + "] - callbackPtr: " + callbackPtr;
                default -> csInvoke(callbackPtr, method, args);
            };
        };
        return Proxy.newProxyInstance(loader, new Class<?>[] { targetToProxy }, handler);
    }

    private static native Object csInvoke(long callbackPtr, Method method, Object[] args);
}