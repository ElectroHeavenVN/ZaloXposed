package io.github.electroheavenvn.zaloxposed.hooks;

import android.util.Log;

import java.lang.reflect.Executable;
import java.util.List;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.CopyOnWriteArrayList;

import io.github.electroheavenvn.zaloxposed.utilities.Logger;
import io.github.libxposed.api.XposedInterface;
import io.github.libxposed.api.XposedModule;

public abstract class BaseJavaHook extends BaseHook
{
    private static final ConcurrentHashMap<Executable, List<XposedInterface.HookHandle>> hooks = new ConcurrentHashMap<>();
    private static volatile XposedModule module;
    public static void setModule(XposedModule module) { BaseJavaHook.module = module; }
    public abstract void installHooks() throws Throwable;
    public abstract void installHooksOnWorkerThread() throws Throwable;

    protected XposedInterface.HookHandle doHook(Executable origin, XposedInterface.Hooker hooker)
    {
        if (origin == null)
            return null;
        logHook(origin, XposedInterface.PRIORITY_DEFAULT, hooker);
        XposedInterface.HookHandle handle = module.hook(origin).intercept(hooker);
        recordHook(origin, handle);
        return handle;
    }

    protected XposedInterface.HookHandle doHook(Executable origin, int priority, XposedInterface.Hooker hooker)
    {
        if (origin == null)
            return null;
        logHook(origin, priority, hooker);
        XposedInterface.HookHandle handle = module.hook(origin).setPriority(priority).intercept(hooker);
        recordHook(origin, handle);
        return handle;
    }

    protected XposedInterface.HookHandle doHookClInit(Class<?> origin, XposedInterface.Hooker hooker)
    {
        if (origin == null)
            return null;
        logHook(origin, XposedInterface.PRIORITY_DEFAULT, hooker);
        XposedInterface.HookHandle handle = module.hookClassInitializer(origin).intercept(hooker);
        recordHook(handle.getExecutable(), handle);
        return handle;
    }

    protected XposedInterface.HookHandle doHookClInit(Class<?> origin, int priority, XposedInterface.Hooker hooker)
    {
        if (origin == null)
            return null;
        logHook(origin, priority, hooker);
        XposedInterface.HookHandle handle = module.hookClassInitializer(origin).setPriority(priority).intercept(hooker);
        recordHook(handle.getExecutable(), handle);
        return handle;
    }

    public static boolean unhook(XposedInterface.HookHandle handle)
    {
        if (handle == null)
            return false;
        logUnhook(handle);
        handle.unhook();
        Executable exe = handle.getExecutable();
        final boolean[] removed = { false };
        hooks.computeIfPresent(exe, (k, handles) ->
        {
            removed[0] = handles.remove(handle);
            return handles.isEmpty() ? null : handles;
        });
        return removed[0];
    }

    public static boolean unhook(Executable origin)
    {
        if (origin == null)
            return false;
        List<XposedInterface.HookHandle> handles = hooks.get(origin);
        if (handles == null || handles.isEmpty())
            return false;
        boolean failed = false;
        for (XposedInterface.HookHandle handle : handles)
        {
            failed |= !unhook(handle);
        }
        return !failed;
    }

    private void logHook(Object origin, int priority, XposedInterface.Hooker hooker)
    {
        final String LIME = "\u001B[38;2;166;226;46m";
        final String PURPLE = "\u001B[38;2;174;129;255m";
        final String CYAN = "\u001B[38;2;0;255;255m";
        final String RESET = "\u001B[0m";
        final String GRAY = "\u001B[90m";
        String target = "";
        if (origin instanceof Executable exe)
            target = exe.toString();
        else if (origin instanceof Class<?> clazz)
            target = clazz + ".<clinit>()";
        target = target.replace("java.lang.String", "String");
        String callerInfo = getCallerInfo();
        String str = "Hooking: ";
        if (priority != XposedInterface.PRIORITY_DEFAULT)
            str = "Hooking [priority " + priority + "]: ";
        String hookerName = hooker.getClass().toString().replace("io.github.electroheavenvn.zaloxposed.hooks", "$zaloxposed");
        if (hookerName.startsWith("class "))
            hookerName = hookerName.substring("class ".length());
        Log.i(Logger.TAG, CYAN + callerInfo + LIME + str + PURPLE + target + GRAY + " (" + hookerName + ")" + RESET);
        if (module != null)
            module.log(Log.INFO, Logger.TAG, callerInfo + str + target + " (" + hookerName + ")");
    }

    private static void recordHook(Executable executable, XposedInterface.HookHandle handle)
    {
        hooks.compute(executable, (k, existing) ->
        {
            List<XposedInterface.HookHandle> handles = existing != null ? existing : new CopyOnWriteArrayList<>();
            handles.add(handle);
            return handles;
        });
    }

    private static void logUnhook(XposedInterface.HookHandle handle)
    {
        final String LIME = "\u001B[38;2;166;226;46m";
        final String PURPLE = "\u001B[38;2;174;129;255m";
        final String CYAN = "\u001B[38;2;0;255;255m";
        final String RESET = "\u001B[0m";
        final String GRAY = "\u001B[90m";

        String callerInfo = getCallerInfo();
        String target = handle.getExecutable().toString().replace("java.lang.String", "String");
        Log.i(Logger.TAG, CYAN + callerInfo + LIME + "Unhooking: " + PURPLE + target + RESET);
        if (module != null)
            module.log(Log.INFO, Logger.TAG, callerInfo + "Unhooking: " + target);
    }

    private static String getCallerInfo()
    {
        StackTraceElement[] stackTrace = Thread.currentThread().getStackTrace();
        for (int i = 3; i < stackTrace.length; i++)
        {
            StackTraceElement element = stackTrace[i];
            String className = element.getClassName();
            if (className.equals(BaseHook.class.getName()) || className.equals(BaseJavaHook.class.getName()))
                continue;
            String simpleName = className.substring(className.lastIndexOf('.') + 1);
            return "[" + simpleName + "] ";
        }
        return "";
    }
}