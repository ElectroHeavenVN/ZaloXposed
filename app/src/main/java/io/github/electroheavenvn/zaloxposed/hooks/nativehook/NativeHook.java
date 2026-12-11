package io.github.electroheavenvn.zaloxposed.hooks.nativehook;

public class NativeHook extends BaseNativeHook
{
    @Override
    public native void installHooks() throws Throwable;
    @Override
    public native void installHooksOnWorkerThread() throws Throwable;
}