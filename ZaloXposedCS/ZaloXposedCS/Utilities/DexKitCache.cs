using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit;
using EHVN.ZaloXposedCS.Logger;
using EHVN.ZaloXposedCS.SourceGenerators;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading;

namespace EHVN.ZaloXposedCS.Utilities;

internal static class DexKitCache
{
    static JsonObject cache = new JsonObject();
    static bool needsUpdate = false;
    static SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);

    public static void Load()
    {
        string dir = ZaloXposedGlobalContext.GetZaloXposedDir();
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);
        string path = Path.Combine(dir, "dexkit_cache.json");
        if (!File.Exists(path))
            File.WriteAllText(path, "{}", Encoding.UTF8);
        string json = File.ReadAllText(path, Encoding.UTF8);
        cache = JsonNode.Parse(json)?.AsObject() ?? new JsonObject();
        bool isZaloUpdated = cache["version_code"]?.GetValue<int>() != ZaloXposedGlobalContext.GetCurrentZaloVersionCode();
        bool isModuleUpdated = cache["module_version_code"]?.GetValue<int>() != ZaloXposedGlobalContext.GetCurrentZaloXposedVersionCode();
        if (isZaloUpdated || isModuleUpdated)
        {
            cache = new JsonObject();
            needsUpdate = true;
            // TODO: call nativeClearCache
        }
        if (cache["constructors"] == null)
            cache["constructors"] = new JsonObject();
        if (cache["classes"] == null)
            cache["classes"] = new JsonObject();
        if (cache["methods"] == null)
            cache["methods"] = new JsonObject();
        if (cache["fields"] == null)
            cache["fields"] = new JsonObject();
    }

    public static void Save()
    {
        if (!needsUpdate)
            return;
        semaphore.Wait();
        try
        {
            cache["version_code"] = ZaloXposedGlobalContext.GetCurrentZaloVersionCode();
            cache["module_version_code"] = ZaloXposedGlobalContext.GetCurrentZaloXposedVersionCode();
            string path = Path.Combine(ZaloXposedGlobalContext.GetZaloXposedDir(), "dexkit_cache.json");
            File.WriteAllText(path, cache.ToJsonString(), Encoding.UTF8);
            needsUpdate = false;
            Log.D("Saved DexKit cache to " + path);
        }
        finally
        {
            semaphore.Release();
        }
    }

    public static void ClearCache()
    {
        semaphore.Wait();
        try
        {
            cache = new JsonObject();
            needsUpdate = false;
            string path = Path.Combine(ZaloXposedGlobalContext.GetZaloXposedDir(), "dexkit_cache.json");
            if (File.Exists(path))
                File.Delete(path);
        }
        catch (Exception e) { Log.E(e); }
        finally
        {
            semaphore.Release();
        }
    }

    public static void AutoSave()
    {
        new Thread(() =>
        {
            while (true)
            {
                try
                {
                    Thread.Sleep(10000);
                    Save();
                }
                catch (ThreadInterruptedException)
                {
                    break;
                }
                catch (Exception e) { Log.E(e); }
            }
        })
        { Name = "DexKitCacheAutoSave" }.Start();
    }

    public static List<Constructor> GetConstructors(string key, Func<List<MethodData>> matcher, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Constructor> list = InternalGetConstructors(key, matcher, classLoader);
        if (list.Count == 0)
        {
            LogError("Target constructors not found for key: " + key, caller);
            return [];
        }
        LogDebug("Found constructors for key: " + key + " -> " + string.Join(", ", list.Select(c => c.getName())), caller);
        return list;
    }

    public static Constructor? GetConstructor(string key, Func<List<MethodData>> matcher, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Constructor> list = InternalGetConstructors(key, matcher, classLoader);
        if (list.Count == 0)
        {
            LogError("Target constructor not found for key: " + key, caller);
            return null;
        }
        if (list.Count > 1)
            LogWarn("Multiple constructors found for key: " + key, caller);
        Constructor constructor = list[0];
        LogDebug("Found constructor for key: " + key + " -> " + constructor.getName(), caller);
        return constructor;
    }

    public static List<Class> GetClasses(string key, Func<List<ClassData>> matcher, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Class> list = InternalGetClasses(key, matcher, classLoader);
        if (list.Count == 0)
        {
            LogError("Target classes not found for key: " + key, caller);
            return [];
        }
        LogDebug("Found classes for key: " + key + " -> " + string.Join(", ", list.Select(c => c.GetName())), caller);
        return list;
    }

    public static Class? GetClass(string key, Func<List<ClassData>> matcher, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Class> list = InternalGetClasses(key, matcher, classLoader);
        if (list.Count == 0)
        {
            LogError("Target class not found for key: " + key, caller);
            return null;
        }
        if (list.Count > 1)
            LogWarn("Multiple classes found for key: " + key, caller);
        Class clazz = list[0];
        LogDebug("Found class for key: " + key + " -> " + clazz.GetName(), caller);
        return clazz;
    }

    public static List<Field> GetFields(string key, Func<List<FieldData>> matcher, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Field> list = InternalGetFields(key, matcher, classLoader);
        if (list.Count == 0)
        {
            LogError("Target fields not found for key: " + key, caller);
            return [];
        }
        LogDebug("Found fields for key: " + key + " -> " + string.Join(", ", list.Select(f => f.getDeclaringClass().GetName() + "." + f.getName())), caller);
        return list;
    }

    public static Field? GetField(string key, Func<List<FieldData>> matcher, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Field> list = InternalGetFields(key, matcher, classLoader);
        if (list.Count == 0)
        {
            LogError("Target field not found for key: " + key, caller);
            return null;
        }
        if (list.Count > 1)
            LogWarn("Multiple fields found for key: " + key, caller);
        Field field = list[0];
        LogDebug("Found field for key: " + key + " -> " + field.getDeclaringClass().GetName() + "." + field.getName(), caller);
        return field;
    }

    public static List<Method> GetMethods(string key, Func<List<MethodData>> matcher, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Method> list = InternalGetMethods(key, matcher, classLoader);
        if (list.Count == 0)
        {
            LogError("Target methods not found for key: " + key, caller);
            return [];
        }
        LogDebug("Found methods for key: " + key + " -> " + string.Join(", ", list.Select(m => m.getDeclaringClass().GetName() + "." + m.getName())), caller);
        return list;
    }

    public static Method? GetMethod(string key, Func<List<MethodData>> matcher, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Method> list = InternalGetMethods(key, matcher, classLoader);
        if (list.Count == 0)
        {
            LogError("Target method not found for key: " + key, caller);
            return null;
        }
        if (list.Count > 1)
            LogWarn("Multiple methods found for key: " + key, caller);
        Method method = list[0];
        LogDebug("Found method for key: " + key + " -> " + method.getDeclaringClass().GetName() + "." + method.getName(), caller);
        return method;
    }

    public static List<Constructor> GetConstructorsRaw(string key, ClassLoader classLoader)
    {
        try
        {
            if (cache["constructors"] is JsonObject constructorsObj && constructorsObj[key] is JsonArray cached && cached.Count > 0)
            {
                List<Constructor> constructors = [];
                foreach (var item in cached)
                {
                    string? descriptor = item?.GetValue<string>();
                    if (string.IsNullOrEmpty(descriptor))
                        continue;
                    Constructor constructor = new DexMethod(descriptor).getConstructorInstance(classLoader);
                    constructor.setAccessible(true);
                    constructors.Add(constructor);
                }
                return constructors;
            }
        }
        catch (Exception e) { Log.E(e); }
        return [];
    }

    public static Constructor? GetConstructorRaw(string key, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Constructor> list = GetConstructorsRaw(key, classLoader);
        if (list.Count == 0)
            return null;
        if (list.Count > 1)
            LogWarn("Multiple constructors found for key: " + key, caller);
        return list[0];
    }

    public static void SetConstructorsRaw(string key, List<Constructor> constructors)
    {
        try
        {
            List<string> descriptors = [];
            foreach (var constructor in constructors)
                descriptors.Add(new DexMethod(constructor).ToString());
            cache["constructors"] ??= new JsonObject();
            cache["constructors"]![key] = JsonValue.Create(descriptors, SrcGenCtx.Default.ListString);
            needsUpdate = true;
        }
        catch (Exception e) { Log.E(e); }
    }

    public static void SetConstructorRaw(string key, Constructor constructor)
    {
        SetConstructorsRaw(key, [constructor]);
    }

    public static List<Class> GetClassesRaw(string key, ClassLoader classLoader)
    {
        try
        {
            if (cache["classes"] is JsonObject classesObj && classesObj[key] is JsonArray cached && cached.Count > 0)
            {
                List<Class> classes = [];
                foreach (var item in cached)
                {
                    string? descriptor = item?.GetValue<string>();
                    if (string.IsNullOrEmpty(descriptor))
                        continue;
                    classes.Add(new DexClass(descriptor).getInstance(classLoader));
                }
                return classes;
            }
        }
        catch (Exception e) { Log.E(e); }
        return [];
    }

    public static Class? GetClassRaw(string key, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Class> list = GetClassesRaw(key, classLoader);
        if (list.Count == 0)
            return null;
        if (list.Count > 1)
            LogWarn("Multiple classes found for key: " + key, caller);
        return list[0];
    }

    public static void SetClassesRaw(string key, List<Class> classes)
    {
        try
        {
            List<string> descriptors = [];
            foreach (Class c in classes)
                descriptors.Add(new DexClass(c).ToString());
            cache["classes"] ??= new JsonObject();
            cache["classes"]![key] = JsonValue.Create(descriptors, SrcGenCtx.Default.ListString);
            needsUpdate = true;
        }
        catch (Exception e) { Log.E(e); }
    }

    public static void SetClassRaw(string key, Class clazz)
    {
        SetClassesRaw(key, [clazz]);
    }

    public static List<Field> GetFieldsRaw(string key, ClassLoader classLoader)
    {
        try
        {
            if (cache["fields"] is JsonObject fieldsObj && fieldsObj[key] is JsonArray cached && cached.Count > 0)
            {
                List<Field> fields = [];
                foreach (var item in cached)
                {
                    string? descriptor = item?.GetValue<string>();
                    if (string.IsNullOrEmpty(descriptor))
                        continue;
                    Field field = new DexField(descriptor).getFieldInstance(classLoader);
                    field.setAccessible(true);
                    fields.Add(field);
                }
                return fields;
            }
        }
        catch (Exception e) { Log.E(e); }
        return [];
    }

    public static Field? GetFieldRaw(string key, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Field> list = GetFieldsRaw(key, classLoader);
        if (list.Count == 0)
            return null;
        if (list.Count > 1)
            LogWarn("Multiple fields found for key: " + key, caller);
        return list[0];
    }

    public static void SetFieldsRaw(string key, List<Field> fields)
    {
        try
        {
            List<string> descriptors = [];
            foreach (Field f in fields)
                descriptors.Add(new DexField(f).ToString());
            cache["fields"] ??= new JsonObject();
            cache["fields"]![key] = JsonValue.Create(descriptors, SrcGenCtx.Default.ListString);
            needsUpdate = true;
        }
        catch (Exception e) { Log.E(e); }
    }

    public static void SetFieldRaw(string key, Field field)
    {
        SetFieldsRaw(key, [field]);
    }

    public static List<Method> GetMethodsRaw(string key, ClassLoader classLoader)
    {
        try
        {
            if (cache["methods"] is JsonObject methodsObj && methodsObj[key] is JsonArray cached && cached.Count > 0)
            {
                List<Method> methods = [];
                foreach (var item in cached)
                {
                    string? descriptor = item?.GetValue<string>();
                    if (string.IsNullOrEmpty(descriptor))
                        continue;
                    Method method = new DexMethod(descriptor).getMethodInstance(classLoader);
                    method.setAccessible(true);
                    methods.Add(method);
                }
                return methods;
            }
        }
        catch (Exception e) { Log.E(e); }
        return [];
    }

    public static Method? GetMethodRaw(string key, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Method> list = GetMethodsRaw(key, classLoader);
        if (list.Count == 0)
            return null;
        if (list.Count > 1)
            LogWarn("Multiple methods found for key: " + key, caller);
        return list[0];
    }

    public static void SetMethodsRaw(string key, List<Method> methods)
    {
        try
        {
            List<string> descriptors = [];
            foreach (Method m in methods)
                descriptors.Add(new DexMethod(m).ToString());
            cache["methods"] ??= new JsonObject();
            cache["methods"]![key] = JsonValue.Create(descriptors, SrcGenCtx.Default.ListString);
            needsUpdate = true;
        }
        catch (Exception e) { Log.E(e); }
    }

    public static void SetMethodRaw(string key, Method method)
    {
        SetMethodsRaw(key, [method]);
    }

    private static List<Constructor> InternalGetConstructors(string key, Func<List<MethodData>> matcher, ClassLoader classLoader)
    {
        try
        {
            if (cache["constructors"] is JsonObject constructorsObj && constructorsObj[key] is JsonArray cached && cached.Count > 0)
            {
                List<Constructor> constructors = [];
                foreach (var item in cached)
                {
                    string? descriptor = item?.GetValue<string>();
                    if (string.IsNullOrEmpty(descriptor))
                        continue;
                    Constructor constructor = new DexMethod(descriptor).getConstructorInstance(classLoader);
                    constructor.setAccessible(true);
                    constructors.Add(constructor);
                }
                return constructors;
            }
        }
        catch (Exception e) { Log.E(e); }
        try
        {
            List<MethodData> methodDataList = matcher();
            if (methodDataList == null)
                return [];
            List<Constructor> result = [];
            List<string> descriptors = [];
            foreach (MethodData md in methodDataList)
            {
                try
                {
                    Constructor constructor = md.getConstructorInstance(classLoader);
                    constructor.setAccessible(true);
                    result.Add(constructor);
                    descriptors.Add(md.getDescriptor());
                }
                catch (Exception e) { Log.E(e); }
            }
            cache["constructors"] ??= new JsonObject();
            cache["constructors"]![key] = JsonValue.Create(descriptors, SrcGenCtx.Default.ListString);
            needsUpdate = true;
            return result;
        }
        catch (Exception e) { Log.E(e); }
        return [];
    }

    private static List<Class> InternalGetClasses(string key, Func<List<ClassData>> matcher, ClassLoader classLoader)
    {
        try
        {
            if (cache["classes"] is JsonObject classesObj && classesObj[key] is JsonArray cached && cached.Count > 0)
            {
                List<Class> classes = [];
                foreach (var item in cached)
                {
                    string? descriptor = item?.GetValue<string>();
                    if (string.IsNullOrEmpty(descriptor))
                        continue;
                    classes.Add(new DexClass(descriptor).getInstance(classLoader));
                }
                return classes;
            }
        }
        catch (Exception e) { Log.E(e); }
        try
        {
            List<ClassData> classDataList = matcher();
            if (classDataList == null)
                return [];
            List<Class> result = [];
            List<string> descriptors = [];
            foreach (ClassData cd in classDataList)
            {
                try
                {
                    Class clazz = cd.getInstance(classLoader);
                    result.Add(clazz);
                    descriptors.Add(cd.getDescriptor());
                }
                catch (Exception e) { Log.E(e); }
            }
            cache["classes"] ??= new JsonObject();
            cache["classes"]![key] = JsonValue.Create(descriptors, SrcGenCtx.Default.ListString);
            needsUpdate = true;
            return result;
        }
        catch (Exception e) { Log.E(e); }
        return [];
    }

    private static List<Field> InternalGetFields(string key, Func<List<FieldData>> matcher, ClassLoader classLoader)
    {
        try
        {
            if (cache["fields"] is JsonObject fieldsObj && fieldsObj[key] is JsonArray cached && cached.Count > 0)
            {
                List<Field> fields = [];
                foreach (var item in cached)
                {
                    string? descriptor = item?.GetValue<string>();
                    if (string.IsNullOrEmpty(descriptor))
                        continue;
                    Field field = new DexField(descriptor).getFieldInstance(classLoader);
                    field.setAccessible(true);
                    fields.Add(field);
                }
                return fields;
            }
        }
        catch (Exception e) { Log.E(e); }
        try
        {
            List<FieldData> fieldDataList = matcher();
            if (fieldDataList == null)
                return [];
            List<Field> result = [];
            List<string> descriptors = [];
            foreach (FieldData fd in fieldDataList)
            {
                try
                {
                    Field field = fd.getFieldInstance(classLoader);
                    field.setAccessible(true);
                    result.Add(field);
                    descriptors.Add(fd.getDescriptor());
                }
                catch (Exception e) { Log.E(e); }
            }
            cache["fields"] ??= new JsonObject();
            cache["fields"]![key] = JsonValue.Create(descriptors, SrcGenCtx.Default.ListString);
            needsUpdate = true;
            return result;
        }
        catch (Exception e) { Log.E(e); }
        return [];
    }

    private static List<Method> InternalGetMethods(string key, Func<List<MethodData>> matcher, ClassLoader classLoader)
    {
        try
        {
            if (cache["methods"] is JsonObject methodsObj && methodsObj[key] is JsonArray cached && cached.Count > 0)
            {
                List<Method> methods = [];
                foreach (var item in cached)
                {
                    string? descriptor = item?.GetValue<string>();
                    if (string.IsNullOrEmpty(descriptor))
                        continue;
                    Method method = new DexMethod(descriptor).getMethodInstance(classLoader);
                    method.setAccessible(true);
                    methods.Add(method);
                }
                return methods;
            }
        }
        catch (Exception e) { Log.E(e); }
        try
        {
            List<MethodData> methodDataList = matcher();
            if (methodDataList == null)
                return [];
            List<Method> result = [];
            List<string> descriptors = [];
            foreach (MethodData md in methodDataList)
            {
                try
                {
                    Method method = md.getMethodInstance(classLoader);
                    method.setAccessible(true);
                    result.Add(method);
                    descriptors.Add(md.getDescriptor());
                }
                catch (Exception e) { Log.E(e); }
            }
            cache["methods"] ??= new JsonObject();
            cache["methods"]![key] = JsonValue.Create(descriptors, SrcGenCtx.Default.ListString);
            needsUpdate = true;
            return result;
        }
        catch (Exception e) { Log.E(e); }
        return [];
    }

    private static void LogDebug(string msg, string caller) => Log.D(msg, caller);
    private static void LogWarn(string msg, string caller) => Log.W(msg, caller);
    private static void LogError(string msg, string caller) => Log.E(msg, caller);
}