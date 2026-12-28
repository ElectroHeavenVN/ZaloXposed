using EHVN.ZaloXposedCS.JavaNativeBridge;
using EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;
using EHVN.ZaloXposedCS.JavaWrapper;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang;
using EHVN.ZaloXposedCS.JavaWrapper.java.lang.reflect;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit;
using EHVN.ZaloXposedCS.JavaWrapper.org.luckypray.dexkit.result;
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

internal static unsafe class DexKitCache
{
    const string CACHE_FILE_NAME = "DexKitCache.json";

    delegate JavaObject? JniMemberResolver(JNIEnv* env, ClassLoader loader, string descriptor);
    delegate T JavaWrapperFactory<out T>(JNIEnv* env, jobject obj);
    delegate string JniDescriptorReader(JNIEnv* env, JavaObject obj);

    static JsonObject cache = [];
    static bool needsUpdate = false;
    static readonly SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);

    public static void Load()
    {
        string dir = ZaloXposedGlobalContext.GetZaloXposedDir();
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);
        string path = Path.Combine(dir, CACHE_FILE_NAME);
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
            string path = Path.Combine(ZaloXposedGlobalContext.GetZaloXposedDir(), CACHE_FILE_NAME);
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
        new System.Threading.Thread(() =>
        {
            while (true)
            {
                try
                {
                    System.Threading.Thread.Sleep(10000);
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

    public static List<Constructor> GetConstructors(JNIEnv* env, string key, Func<List<MethodData>> matcher, [CallerMemberName] string caller = "")
    {
        List<Constructor> list = InternalGetConstructors(env, key, matcher);
        if (list.Count == 0)
        {
            LogError("Target constructors not found for key: " + key, caller);
            return [];
        }
        LogDebug("Found constructors for key: " + key + " -> " + string.Join(", ", list.Select(c => c.getName())), caller);
        return list;
    }

    public static Constructor? GetConstructor(JNIEnv* env, string key, Func<List<MethodData>> matcher, [CallerMemberName] string caller = "")
    {
        List<Constructor> list = InternalGetConstructors(env, key, matcher);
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

    public static List<Class> GetClasses(JNIEnv* env, string key, Func<List<ClassData>> matcher, [CallerMemberName] string caller = "")
    {
        List<Class> list = InternalGetClasses(env, key, matcher);
        if (list.Count == 0)
        {
            LogError("Target classes not found for key: " + key, caller);
            return [];
        }
        LogDebug("Found classes for key: " + key + " -> " + string.Join(", ", list.Select(c => c.getName())), caller);
        return list;
    }

    public static Class? GetClass(JNIEnv* env, string key, Func<List<ClassData>> matcher, [CallerMemberName] string caller = "")
    {
        List<Class> list = InternalGetClasses(env, key, matcher);
        if (list.Count == 0)
        {
            LogError("Target class not found for key: " + key, caller);
            return null;
        }
        if (list.Count > 1)
            LogWarn("Multiple classes found for key: " + key, caller);
        Class clazz = list[0];
        LogDebug("Found class for key: " + key + " -> " + clazz.getName(), caller);
        return clazz;
    }

    public static List<Field> GetFields(JNIEnv* env, string key, Func<List<FieldData>> matcher, [CallerMemberName] string caller = "")
    {
        List<Field> list = InternalGetFields(env, key, matcher);
        if (list.Count == 0)
        {
            LogError("Target fields not found for key: " + key, caller);
            return [];
        }
        LogDebug("Found fields for key: " + key + " -> " + string.Join(", ", list.Select(f => f.getDeclaringClass().getName() + "." + f.getName())), caller);
        return list;
    }

    public static Field? GetField(JNIEnv* env, string key, Func<List<FieldData>> matcher, [CallerMemberName] string caller = "")
    {
        List<Field> list = InternalGetFields(env, key, matcher);
        if (list.Count == 0)
        {
            LogError("Target field not found for key: " + key, caller);
            return null;
        }
        if (list.Count > 1)
            LogWarn("Multiple fields found for key: " + key, caller);
        Field field = list[0];
        LogDebug("Found field for key: " + key + " -> " + field.getDeclaringClass().getName() + "." + field.getName(), caller);
        return field;
    }

    public static List<Method> GetMethods(JNIEnv* env, string key, Func<List<MethodData>> matcher, [CallerMemberName] string caller = "")
    {
        List<Method> list = InternalGetMethods(env, key, matcher);
        if (list.Count == 0)
        {
            LogError("Target methods not found for key: " + key, caller);
            return [];
        }
        LogDebug("Found methods for key: " + key + " -> " + string.Join(", ", list.Select(m => m.getDeclaringClass().getName() + "." + m.getName())), caller);
        return list;
    }

    public static Method? GetMethod(JNIEnv* env, string key, Func<List<MethodData>> matcher, [CallerMemberName] string caller = "")
    {
        List<Method> list = InternalGetMethods(env, key, matcher);
        if (list.Count == 0)
        {
            LogError("Target method not found for key: " + key, caller);
            return null;
        }
        if (list.Count > 1)
            LogWarn("Multiple methods found for key: " + key, caller);
        Method method = list[0];
        LogDebug("Found method for key: " + key + " -> " + method.getDeclaringClass().getName() + "." + method.getName(), caller);
        return method;
    }

    public static List<Constructor> GetConstructorsRaw(JNIEnv* env, string key)
    {
        return GetCachedRaw(env, "constructors", key, JniReflection.GetConstructor, static (env, obj) =>
        {
            Constructor constructor = new Constructor(env, obj);
            constructor.setAccessible(true);
            return constructor;
        });
    }

    public static Constructor? GetConstructorRaw(JNIEnv* env, string key, [CallerMemberName] string caller = "")
    {
        List<Constructor> list = GetConstructorsRaw(env, key);
        if (list.Count == 0)
            return null;
        if (list.Count > 1)
            LogWarn("Multiple constructors found for key: " + key, caller);
        return list[0];
    }

    public static void SetConstructorsRaw(JNIEnv* env, string key, List<Constructor> constructors)
    {
        SetCachedRaw(env, "constructors", key, constructors, static (env, obj) => ((Constructor)obj).getDescriptor());
    }

    public static void SetConstructorRaw(JNIEnv* env, string key, Constructor constructor)
    {
        SetConstructorsRaw(env, key, [constructor]);
    }

    public static List<Class> GetClassesRaw(JNIEnv* env, string key)
    {
        return GetCachedRaw(env, "classes", key, static (env, loader, desc) => JniReflection.GetClass(env, loader, desc), static (env, obj) => new Class(env, obj));
    }

    public static Class? GetClassRaw(JNIEnv* env, string key, [CallerMemberName] string caller = "")
    {
        List<Class> list = GetClassesRaw(env, key);
        if (list.Count == 0)
            return null;
        if (list.Count > 1)
            LogWarn("Multiple classes found for key: " + key, caller);
        return list[0];
    }

    public static void SetClassesRaw(JNIEnv* env, string key, List<Class> classes)
    {
        SetCachedRaw(env, "classes", key, classes, static (env, obj) => ((Class)obj).getDescriptor());
    }

    public static void SetClassRaw(JNIEnv* env, string key, Class clazz)
    {
        SetClassesRaw(env, key, [clazz]);
    }

    public static List<Field> GetFieldsRaw(JNIEnv* env, string key)
    {
        return GetCachedRaw(env, "fields", key, JniReflection.GetField, static (env, obj) =>
        {
            Field field = new Field(env, obj);
            field.setAccessible(true);
            return field;
        });
    }

    public static Field? GetFieldRaw(JNIEnv* env, string key, [CallerMemberName] string caller = "")
    {
        List<Field> list = GetFieldsRaw(env, key);
        if (list.Count == 0)
            return null;
        if (list.Count > 1)
            LogWarn("Multiple fields found for key: " + key, caller);
        return list[0];
    }

    public static void SetFieldsRaw(JNIEnv* env, string key, List<Field> fields)
    {
        SetCachedRaw(env, "fields", key, fields, static (env, obj) => ((Field)obj).getDescriptor());
    }

    public static void SetFieldRaw(JNIEnv* env, string key, Field field)
    {
        SetFieldsRaw(env, key, [field]);
    }

    public static List<Method> GetMethodsRaw(JNIEnv* env, string key)
    {
        return GetCachedRaw(env, "methods", key, JniReflection.GetMethod, static (env, obj) =>
        {
            Method method = new Method(env, obj);
            method.setAccessible(true);
            return method;
        });
    }

    public static Method? GetMethodRaw(JNIEnv* env, string key, [CallerMemberName] string caller = "")
    {
        List<Method> list = GetMethodsRaw(env, key);
        if (list.Count == 0)
            return null;
        if (list.Count > 1)
            LogWarn("Multiple methods found for key: " + key, caller);
        return list[0];
    }

    public static void SetMethodsRaw(JNIEnv* env, string key, List<Method> methods)
    {
        SetCachedRaw(env, "methods", key, methods, static (env, obj) => ((Method)obj).getDescriptor());
    }

    public static void SetMethodRaw(JNIEnv* env, string key, Method method)
    {
        SetMethodsRaw(env, key, [method]);
    }

    static List<T> GetCachedRaw<T>(JNIEnv* env, string category, string key, JniMemberResolver resolver, JavaWrapperFactory<T> factory)
    {
        try
        {
            if (cache[category] is JsonObject obj && obj[key] is JsonArray cached && cached.Count > 0)
            {
                List<T> items = [];
                foreach (var item in cached)
                {
                    string? descriptor = item?.GetValue<string>();
                    if (string.IsNullOrEmpty(descriptor))
                        continue;
                    JavaObject? member = resolver(env, ZaloXposedGlobalContext.GetClassLoader(), descriptor);
                    if (member == null)
                        continue;
                    items.Add(factory(env, member));
                }
                return items;
            }
        }
        catch (Exception e) { Log.E(e); }
        return [];
    }

    static void SetCachedRaw<T>(JNIEnv* env, string category, string key, List<T> items, JniDescriptorReader reader) where T : JavaObject
    {
        try
        {
            List<string> descriptors = [];
            foreach (T item in items)
            {
                if (item is null)
                    continue;
                string descriptor = reader(env, item);
                if (!string.IsNullOrEmpty(descriptor))
                    descriptors.Add(descriptor);
            }
            cache[category] ??= new JsonObject();
            cache[category]![key] = JsonValue.Create(descriptors, SrcGenCtx.Default.ListString);
            needsUpdate = true;
        }
        catch (Exception e) { Log.E(e); }
    }

    static List<Constructor> InternalGetConstructors(JNIEnv* env, string key, Func<List<MethodData>> matcher)
    {
        List<Constructor> cached = GetConstructorsRaw(env, key);
        if (cached.Count > 0)
            return cached;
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
                    Constructor constructor = md.getConstructorInstance(ZaloXposedGlobalContext.GetClassLoader());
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

    static List<Class> InternalGetClasses(JNIEnv* env, string key, Func<List<ClassData>> matcher)
    {
        List<Class> cached = GetClassesRaw(env, key);
        if (cached.Count > 0)
            return cached;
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
                    Class clazz = cd.getInstance(ZaloXposedGlobalContext.GetClassLoader());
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

    static List<Field> InternalGetFields(JNIEnv* env, string key, Func<List<FieldData>> matcher)
    {
        List<Field> cached = GetFieldsRaw(env, key);
        if (cached.Count > 0)
            return cached;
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
                    Field field = fd.getFieldInstance(ZaloXposedGlobalContext.GetClassLoader());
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

    static List<Method> InternalGetMethods(JNIEnv* env, string key, Func<List<MethodData>> matcher)
    {
        List<Method> cached = GetMethodsRaw(env, key);
        if (cached.Count > 0)
            return cached;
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
                    Method method = md.getMethodInstance(ZaloXposedGlobalContext.GetClassLoader());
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

    static void LogDebug(string msg, string caller) => Log.D(msg, caller);
    static void LogWarn(string msg, string caller) => Log.W(msg, caller);
    static void LogError(string msg, string caller) => Log.E(msg, caller);

    /// <summary>
    /// Ported from DexKitCacheNative.cpp
    /// </summary>
    static class JniReflection
    {
        static ClassLoader GetDefaultLoader(JNIEnv* env)
        {
            ClassLoader? loader = JavaWrapper.java.lang.Thread.currentThread(env).getContextClassLoader();
            loader ??= ClassLoader.getSystemClassLoader(env);
            return loader;
        }

        static T? WalkHierarchy<T>(Class rootCls, Func<Class, T?> finder)
        {
            Class? cur = rootCls;
            List<Class> ifaces = [];
            T? found = default;

            void CollectInterfaces(Class target)
            {
                var arr = target.getInterfaces();
                for (int i = 0; i < arr.Length; ++i)
                {
                    bool seen = false;
                    foreach (Class existing in ifaces)
                    {
                        if (arr[i].Equals(existing))
                        {
                            seen = true;
                            break;
                        }
                    }
                    if (!seen)
                        ifaces.Add(arr[i]);
                }
            }

            while (cur != null && found == null)
            {
                found = finder(cur);
                if (found != null)
                    break;
                CollectInterfaces(cur);
                cur = cur.getSuperclass();
            }
            for (int idx = 0; idx < ifaces.Count && found == null; ++idx)
            {
                found = finder(ifaces[idx]);
                if (found == null)
                    CollectInterfaces(ifaces[idx]);
            }
            return found;
        }

        public static Class? GetClass(JNIEnv* env, ClassLoader loader, string classDesc)
        {
            if (string.IsNullOrEmpty(classDesc))
                return null;
            string? primitiveWrapper = classDesc switch
            {
                "V" => "java/lang/Void",
                "Z" => "java/lang/Boolean",
                "B" => "java/lang/Byte",
                "C" => "java/lang/Character",
                "S" => "java/lang/Short",
                "I" => "java/lang/Integer",
                "J" => "java/lang/Long",
                "F" => "java/lang/Float",
                "D" => "java/lang/Double",
                _ => null
            };
            if (primitiveWrapper != null)
            {
                using JniHelper helper = new JniHelper(env);
                jclass wCls = env->FindClass(primitiveWrapper);
                if (wCls.IsNull)
                {
                    if (env->ExceptionCheck())
                        env->ExceptionClear();
                    return null;
                }
                jfieldID typeFid = env->GetStaticFieldID(wCls, "TYPE", "Ljava/lang/Class;");
                jclass primCls = !typeFid.IsNull ? (jclass)env->GetStaticObjectField(wCls, typeFid) : default;
                if (env->ExceptionCheck())
                {
                    env->ExceptionClear();
                    return null;
                }
                return primCls.IsNull ? null : new Class(env, primCls);
            }
            string name = classDesc;
            if (name.Length >= 2 && name[0] == 'L' && name[^1] == ';')
                name = name[1..^1];
            name = name.Replace('/', '.');
            return Class.forName(env, name, false, loader ?? GetDefaultLoader(env));
        }

        public static Executable? GetExecutable(JNIEnv* env, ClassLoader loader, string desc)
        {
            if (string.IsNullOrEmpty(desc))
                return null;
            int arrow = desc.IndexOf("->", StringComparison.Ordinal);
            if (arrow < 0)
                return null;
            int paren = desc.IndexOf('(', arrow + 2);
            if (paren < 0)
                return null;
            string name = desc[(arrow + 2)..paren];
            string sig = desc[paren..];
            Class? cls = GetClass(env, loader, desc[..arrow]);
            if (cls == null)
                return null;
            if (name == "<init>")
            {
                Constructor? result = null;
                Constructor[] arr = cls.getDeclaredConstructors();
                foreach (Constructor ctor in arr)
                {
                    if (ctor.getSignature() == sig)
                    {
                        result = ctor;
                        break;
                    }
                }
                return result;
            }
            return WalkHierarchy(cls, cur =>
            {
                Method[] arr = cur.getDeclaredMethods();
                foreach (Method m in arr)
                {
                    if (m.getName() == name && m.getSignature() == sig)
                        return m;
                }
                return null;
            });
        }

        public static Method? GetMethod(JNIEnv* env, ClassLoader loader, string desc)
        {
            Executable? executable = GetExecutable(env, loader, desc);
            if (executable is Method method)
                return method;
            return null;
        }

        public static Constructor? GetConstructor(JNIEnv* env, ClassLoader loader, string desc)
        {
            Executable? executable = GetExecutable(env, loader, desc);
            if (executable is Constructor ctor)
                return ctor;
            return null;
        }

        public static Field? GetField(JNIEnv* env, ClassLoader loader, string desc)
        {
            if (string.IsNullOrEmpty(desc))
                return null;
            int arrow = desc.IndexOf("->", StringComparison.Ordinal);
            if (arrow < 0)
                return null;
            int colon = desc.IndexOf(':', arrow + 2);
            if (colon < 0)
                return null;
            string name = desc[(arrow + 2)..colon];
            string sig = desc[(colon + 1)..];
            Class? cls = GetClass(env, loader, desc[..arrow]);
            if (cls == null)
                return null;
            return WalkHierarchy(cls, cur =>
            {
                Field[] arr = cur.getDeclaredFields();
                foreach (Field f in arr)
                {
                    if (f.getName() == name && f.getSignature() == sig)
                        return f;
                }
                return null;
            });
        }
    }
}