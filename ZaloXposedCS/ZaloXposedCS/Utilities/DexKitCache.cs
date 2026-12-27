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

    delegate jobject JniMemberResolver(JNIEnv* env, jobject loader, string descriptor);
    delegate T JavaWrapperFactory<out T>(JNIEnv* env, jobject obj);
    delegate string JniDescriptorReader(JNIEnv* env, jobject obj);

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

    public static List<Constructor> GetConstructors(JNIEnv* env, string key, Func<List<MethodData>> matcher, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Constructor> list = InternalGetConstructors(env, key, matcher, classLoader);
        if (list.Count == 0)
        {
            LogError("Target constructors not found for key: " + key, caller);
            return [];
        }
        LogDebug("Found constructors for key: " + key + " -> " + string.Join(", ", list.Select(c => c.getName())), caller);
        return list;
    }

    public static Constructor? GetConstructor(JNIEnv* env, string key, Func<List<MethodData>> matcher, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Constructor> list = InternalGetConstructors(env, key, matcher, classLoader);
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

    public static List<Class> GetClasses(JNIEnv* env, string key, Func<List<ClassData>> matcher, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Class> list = InternalGetClasses(env, key, matcher, classLoader);
        if (list.Count == 0)
        {
            LogError("Target classes not found for key: " + key, caller);
            return [];
        }
        LogDebug("Found classes for key: " + key + " -> " + string.Join(", ", list.Select(c => c.getName())), caller);
        return list;
    }

    public static Class? GetClass(JNIEnv* env, string key, Func<List<ClassData>> matcher, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Class> list = InternalGetClasses(env, key, matcher, classLoader);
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

    public static List<Field> GetFields(JNIEnv* env, string key, Func<List<FieldData>> matcher, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Field> list = InternalGetFields(env, key, matcher, classLoader);
        if (list.Count == 0)
        {
            LogError("Target fields not found for key: " + key, caller);
            return [];
        }
        LogDebug("Found fields for key: " + key + " -> " + string.Join(", ", list.Select(f => f.getDeclaringClass().getName() + "." + f.getName())), caller);
        return list;
    }

    public static Field? GetField(JNIEnv* env, string key, Func<List<FieldData>> matcher, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Field> list = InternalGetFields(env, key, matcher, classLoader);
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

    public static List<Method> GetMethods(JNIEnv* env, string key, Func<List<MethodData>> matcher, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Method> list = InternalGetMethods(env, key, matcher, classLoader);
        if (list.Count == 0)
        {
            LogError("Target methods not found for key: " + key, caller);
            return [];
        }
        LogDebug("Found methods for key: " + key + " -> " + string.Join(", ", list.Select(m => m.getDeclaringClass().getName() + "." + m.getName())), caller);
        return list;
    }

    public static Method? GetMethod(JNIEnv* env, string key, Func<List<MethodData>> matcher, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Method> list = InternalGetMethods(env, key, matcher, classLoader);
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

    public static List<Constructor> GetConstructorsRaw(JNIEnv* env, string key, ClassLoader classLoader)
    {
        return GetCachedRaw(env, "constructors", key, classLoader, JniReflection.GetConstructor, static (env, obj) =>
        {
            Constructor constructor = new Constructor(env, obj);
            constructor.setAccessible(true);
            return constructor;
        });
    }

    public static Constructor? GetConstructorRaw(JNIEnv* env, string key, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Constructor> list = GetConstructorsRaw(env, key, classLoader);
        if (list.Count == 0)
            return null;
        if (list.Count > 1)
            LogWarn("Multiple constructors found for key: " + key, caller);
        return list[0];
    }

    public static void SetConstructorsRaw(JNIEnv* env, string key, List<Constructor> constructors)
    {
        SetCachedRaw(env, "constructors", key, constructors, static (env, obj) => JniReflection.GetMethodDescriptor(env, obj, knownIsCtor: true));
    }

    public static void SetConstructorRaw(JNIEnv* env, string key, Constructor constructor)
    {
        SetConstructorsRaw(env, key, [constructor]);
    }

    public static List<Class> GetClassesRaw(JNIEnv* env, string key, ClassLoader classLoader)
    {
        return GetCachedRaw(env, "classes", key, classLoader, static (env, loader, desc) => JniReflection.GetClass(env, loader, desc), static (env, obj) => new Class(env, obj));
    }

    public static Class? GetClassRaw(JNIEnv* env, string key, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Class> list = GetClassesRaw(env, key, classLoader);
        if (list.Count == 0)
            return null;
        if (list.Count > 1)
            LogWarn("Multiple classes found for key: " + key, caller);
        return list[0];
    }

    public static void SetClassesRaw(JNIEnv* env, string key, List<Class> classes)
    {
        SetCachedRaw(env, "classes", key, classes, static (env, obj) => JniReflection.GetClassDescriptor(env, (jclass)obj));
    }

    public static void SetClassRaw(JNIEnv* env, string key, Class clazz)
    {
        SetClassesRaw(env, key, [clazz]);
    }

    public static List<Field> GetFieldsRaw(JNIEnv* env, string key, ClassLoader classLoader)
    {
        return GetCachedRaw(env, "fields", key, classLoader, JniReflection.GetField, static (env, obj) =>
        {
            Field field = new Field(env, obj);
            field.setAccessible(true);
            return field;
        });
    }

    public static Field? GetFieldRaw(JNIEnv* env, string key, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Field> list = GetFieldsRaw(env, key, classLoader);
        if (list.Count == 0)
            return null;
        if (list.Count > 1)
            LogWarn("Multiple fields found for key: " + key, caller);
        return list[0];
    }

    public static void SetFieldsRaw(JNIEnv* env, string key, List<Field> fields)
    {
        SetCachedRaw(env, "fields", key, fields, JniReflection.GetFieldDescriptor);
    }

    public static void SetFieldRaw(JNIEnv* env, string key, Field field)
    {
        SetFieldsRaw(env, key, [field]);
    }

    public static List<Method> GetMethodsRaw(JNIEnv* env, string key, ClassLoader classLoader)
    {
        return GetCachedRaw(env, "methods", key, classLoader, JniReflection.GetMethod, static (env, obj) =>
        {
            Method method = new Method(env, obj);
            method.setAccessible(true);
            return method;
        });
    }

    public static Method? GetMethodRaw(JNIEnv* env, string key, ClassLoader classLoader, [CallerMemberName] string caller = "")
    {
        List<Method> list = GetMethodsRaw(env, key, classLoader);
        if (list.Count == 0)
            return null;
        if (list.Count > 1)
            LogWarn("Multiple methods found for key: " + key, caller);
        return list[0];
    }

    public static void SetMethodsRaw(JNIEnv* env, string key, List<Method> methods)
    {
        SetCachedRaw(env, "methods", key, methods, static (env, obj) => JniReflection.GetMethodDescriptor(env, obj, knownIsCtor: false));
    }

    public static void SetMethodRaw(JNIEnv* env, string key, Method method)
    {
        SetMethodsRaw(env, key, [method]);
    }

    static List<T> GetCachedRaw<T>(JNIEnv* env, string category, string key, ClassLoader classLoader, JniMemberResolver resolver, JavaWrapperFactory<T> factory)
    {
        try
        {
            if (cache[category] is JsonObject obj && obj[key] is JsonArray cached && cached.Count > 0)
            {
                jobject loaderObj = classLoader is not null ? (jobject)classLoader : default;
                List<T> items = [];
                foreach (var item in cached)
                {
                    string? descriptor = item?.GetValue<string>();
                    if (string.IsNullOrEmpty(descriptor))
                        continue;
                    jobject memberObj = resolver(env, loaderObj, descriptor);
                    if (memberObj.IsNull)
                        continue;
                    try
                    {
                        items.Add(factory(env, memberObj));
                    }
                    finally
                    {
                        env->DeleteLocalRef(memberObj);
                    }
                }
                return items;
            }
        }
        catch (Exception e) { Log.E(e); }
        return [];
    }

    static void SetCachedRaw<T>(JNIEnv* env, string category, string key, List<T> items, JniDescriptorReader reader) where T : JavaClassWrapper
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

    static List<Constructor> InternalGetConstructors(JNIEnv* env, string key, Func<List<MethodData>> matcher, ClassLoader classLoader)
    {
        List<Constructor> cached = GetConstructorsRaw(env, key, classLoader);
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

    static List<Class> InternalGetClasses(JNIEnv* env, string key, Func<List<ClassData>> matcher, ClassLoader classLoader)
    {
        List<Class> cached = GetClassesRaw(env, key, classLoader);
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

    static List<Field> InternalGetFields(JNIEnv* env, string key, Func<List<FieldData>> matcher, ClassLoader classLoader)
    {
        List<Field> cached = GetFieldsRaw(env, key, classLoader);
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

    static List<Method> InternalGetMethods(JNIEnv* env, string key, Func<List<MethodData>> matcher, ClassLoader classLoader)
    {
        List<Method> cached = GetMethodsRaw(env, key, classLoader);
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

    static void LogDebug(string msg, string caller) => Log.D(msg, caller);
    static void LogWarn(string msg, string caller) => Log.W(msg, caller);
    static void LogError(string msg, string caller) => Log.E(msg, caller);

    /// <summary>
    /// Ported from DexKitCacheNative.cpp
    /// </summary>
    static unsafe class JniReflection
    {
        static jobject CallObj(JNIEnv* env, jobject obj, string cls, string name, string sig)
        {
            if (obj.IsNull)
                return default;
            jclass c = env->FindClass(cls);
            if (c.IsNull)
            {
                if (env->ExceptionCheck())
                    env->ExceptionClear();
                return default;
            }
            jmethodID m = env->GetMethodID(c, name, sig);
            jobject r = !m.IsNull ? env->CallObjectMethod(obj, m) : default;
            env->DeleteLocalRef(c);
            if (env->ExceptionCheck())
            {
                env->ExceptionClear();
                if (!r.IsNull)
                    env->DeleteLocalRef(r);
                return default;
            }
            return r;
        }

        static jobject GetDefaultLoader(JNIEnv* env)
        {
            jobject loader = default;
            jclass threadCls = env->FindClass("java/lang/Thread");
            if (!threadCls.IsNull)
            {
                jmethodID curThreadMid = env->GetStaticMethodID(threadCls, "currentThread", "()Ljava/lang/Thread;");
                jobject curThread = !curThreadMid.IsNull ? env->CallStaticObjectMethod(threadCls, curThreadMid) : default;
                env->DeleteLocalRef(threadCls);
                if (env->ExceptionCheck())
                {
                    env->ExceptionClear();
                    if (!curThread.IsNull)
                    {
                        env->DeleteLocalRef(curThread);
                        curThread = default;
                    }
                }
                if (!curThread.IsNull)
                {
                    loader = CallObj(env, curThread, "java/lang/Thread", "getContextClassLoader", "()Ljava/lang/ClassLoader;");
                    env->DeleteLocalRef(curThread);
                }
            }
            else if (env->ExceptionCheck())
                env->ExceptionClear();
            if (loader.IsNull)
            {
                jclass clCls = env->FindClass("java/lang/ClassLoader");
                if (!clCls.IsNull)
                {
                    jmethodID sysClMid = env->GetStaticMethodID(clCls, "getSystemClassLoader", "()Ljava/lang/ClassLoader;");
                    loader = !sysClMid.IsNull ? env->CallStaticObjectMethod(clCls, sysClMid) : default;
                    env->DeleteLocalRef(clCls);
                    if (env->ExceptionCheck())
                    {
                        env->ExceptionClear();
                        if (!loader.IsNull)
                        {
                            env->DeleteLocalRef(loader);
                            loader = default;
                        }
                    }
                }
                else if (env->ExceptionCheck())
                    env->ExceptionClear();
            }
            return loader;
        }

        static jobject WalkHierarchy(JNIEnv* env, jclass rootCls, Func<jclass, jobject> finder)
        {
            jclass cur = (jclass)env->NewLocalRef(rootCls);
            List<jclass> ifaces = [];
            jobject found = default;

            void CollectInterfaces(jclass target)
            {
                jobjectArray arr = (jobjectArray)CallObj(env, target, "java/lang/Class", "getInterfaces", "()[Ljava/lang/Class;");
                if (arr.IsNull)
                    return;
                try
                {
                    int n = env->GetArrayLength(arr);
                    for (int i = 0; i < n; ++i)
                    {
                        jclass itf = (jclass)env->GetObjectArrayElement(arr, i);
                        if (itf.IsNull)
                            continue;
                        bool seen = false;
                        foreach (jclass existing in ifaces)
                        {
                            if (env->IsSameObject(existing, itf))
                            {
                                seen = true;
                                break;
                            }
                        }
                        if (!seen)
                            ifaces.Add(itf);
                        else
                            env->DeleteLocalRef(itf);
                    }
                }
                finally
                {
                    env->DeleteLocalRef(arr);
                }
            }

            try
            {
                while (!cur.IsNull && found.IsNull)
                {
                    found = finder(cur);
                    if (!found.IsNull)
                        break;
                    CollectInterfaces(cur);
                    jclass superCls = (jclass)CallObj(env, cur, "java/lang/Class", "getSuperclass", "()Ljava/lang/Class;");
                    env->DeleteLocalRef(cur);
                    cur = superCls;
                }
                for (int idx = 0; idx < ifaces.Count && found.IsNull; ++idx)
                {
                    found = finder(ifaces[idx]);
                    if (found.IsNull)
                        CollectInterfaces(ifaces[idx]);
                }
                return found;
            }
            finally
            {
                if (!cur.IsNull)
                    env->DeleteLocalRef(cur);
                foreach (jclass itf in ifaces)
                    env->DeleteLocalRef(itf);
            }
        }

        public static string GetClassDescriptor(JNIEnv* env, jclass cls)
        {
            if (cls.IsNull)
                return "";
            string name = JniHelper.ToString(env, CallObj(env, cls, "java/lang/Class", "getName", "()Ljava/lang/String;")) ?? "";
            if (string.IsNullOrEmpty(name))
                return "";
            return name switch
            {
                "void" => "V",
                "boolean" => "Z",
                "byte" => "B",
                "char" => "C",
                "short" => "S",
                "int" => "I",
                "long" => "J",
                "float" => "F",
                "double" => "D",
                _ => name.StartsWith('[') ? name.Replace('.', '/') : $"L{name.Replace('.', '/')};"
            };
        }

        static string BuildMethodSignature(JNIEnv* env, jobject method, bool isCtor)
        {
            string cls = isCtor ? "java/lang/reflect/Constructor" : "java/lang/reflect/Method";
            StringBuilder sb = new("(");
            jobjectArray paramTypes = (jobjectArray)CallObj(env, method, cls, "getParameterTypes", "()[Ljava/lang/Class;");
            if (!paramTypes.IsNull)
            {
                try
                {
                    int n = env->GetArrayLength(paramTypes);
                    for (int i = 0; i < n; ++i)
                    {
                        jclass p = (jclass)env->GetObjectArrayElement(paramTypes, i);
                        if (!p.IsNull)
                        {
                            sb.Append(GetClassDescriptor(env, p));
                            env->DeleteLocalRef(p);
                        }
                    }
                }
                finally
                {
                    env->DeleteLocalRef(paramTypes);
                }
            }
            sb.Append(')');
            if (isCtor)
            {
                sb.Append('V');
                return sb.ToString();
            }
            jclass ret = (jclass)CallObj(env, method, cls, "getReturnType", "()Ljava/lang/Class;");
            if (!ret.IsNull)
            {
                sb.Append(GetClassDescriptor(env, ret));
                env->DeleteLocalRef(ret);
            }
            return sb.ToString();
        }

        public static jclass GetClass(JNIEnv* env, jobject loader, string classDesc)
        {
            if (string.IsNullOrEmpty(classDesc))
                return default;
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
                jclass wCls = env->FindClass(primitiveWrapper);
                if (wCls.IsNull)
                {
                    if (env->ExceptionCheck())
                        env->ExceptionClear();
                    return default;
                }
                jfieldID typeFid = env->GetStaticFieldID(wCls, "TYPE", "Ljava/lang/Class;");
                jclass primCls = !typeFid.IsNull ? (jclass)env->GetStaticObjectField(wCls, typeFid) : default;
                env->DeleteLocalRef(wCls);
                if (env->ExceptionCheck())
                {
                    env->ExceptionClear();
                    if (!primCls.IsNull)
                        env->DeleteLocalRef(primCls);
                    return default;
                }
                return primCls;
            }
            string name = classDesc;
            if (name.Length >= 2 && name[0] == 'L' && name[^1] == ';')
                name = name[1..^1];
            name = name.Replace('/', '.');
            jclass clsClass = env->FindClass("java/lang/Class");
            if (clsClass.IsNull)
            {
                if (env->ExceptionCheck())
                    env->ExceptionClear();
                return default;
            }
            jmethodID forName = env->GetStaticMethodID(clsClass, "forName", "(Ljava/lang/String;ZLjava/lang/ClassLoader;)Ljava/lang/Class;");
            if (forName.IsNull)
            {
                if (env->ExceptionCheck())
                    env->ExceptionClear();
                env->DeleteLocalRef(clsClass);
                return default;
            }
            jstring jname = env->NewStringUTF(name);
            jobject fallbackLoader = default;
            jobject activeLoader = loader;
            if (activeLoader.IsNull)
            {
                fallbackLoader = GetDefaultLoader(env);
                activeLoader = fallbackLoader;
            }
            try
            {
                jclass result = (jclass)env->CallStaticObjectMethod(clsClass, forName, jname, JNI.JNI_FALSE, activeLoader);
                if (env->ExceptionCheck())
                {
                    if (!result.IsNull)
                    {
                        env->DeleteLocalRef(result);
                        result = default;
                    }
                    if (loader.IsNull && !activeLoader.IsNull)
                    {
                        env->ExceptionClear();
                        result = (jclass)env->CallStaticObjectMethod(clsClass, forName, jname, JNI.JNI_FALSE, default(jobject));
                    }
                    if (env->ExceptionCheck())
                    {
                        env->ExceptionDescribe();
                        env->ExceptionClear();
                        if (!result.IsNull)
                            env->DeleteLocalRef(result);
                        result = default;
                    }
                }
                return result;
            }
            finally
            {
                if (!fallbackLoader.IsNull)
                    env->DeleteLocalRef(fallbackLoader);
                if (!jname.IsNull)
                    env->DeleteLocalRef(jname);
                env->DeleteLocalRef(clsClass);
            }
        }

        public static jobject GetMethod(JNIEnv* env, jobject loader, string desc)
        {
            if (string.IsNullOrEmpty(desc))
                return default;
            int arrow = desc.IndexOf("->", StringComparison.Ordinal);
            if (arrow < 0)
                return default;
            int paren = desc.IndexOf('(', arrow + 2);
            if (paren < 0)
                return default;
            string name = desc[(arrow + 2)..paren];
            string sig = desc[paren..];
            jclass cls = GetClass(env, loader, desc[..arrow]);
            if (cls.IsNull)
                return default;

            try
            {
                if (name == "<init>")
                {
                    jobject result = default;
                    jobjectArray arr = (jobjectArray)CallObj(env, cls, "java/lang/Class", "getDeclaredConstructors", "()[Ljava/lang/reflect/Constructor;");
                    if (!arr.IsNull)
                    {
                        try
                        {
                            int n = env->GetArrayLength(arr);
                            for (int i = 0; i < n; ++i)
                            {
                                jobject ctor = env->GetObjectArrayElement(arr, i);
                                if (ctor.IsNull)
                                    continue;
                                if (BuildMethodSignature(env, ctor, isCtor: true) == sig)
                                {
                                    result = ctor;
                                    break;
                                }
                                env->DeleteLocalRef(ctor);
                            }
                        }
                        finally
                        {
                            env->DeleteLocalRef(arr);
                        }
                    }
                    return result;
                }
                return WalkHierarchy(env, cls, cur =>
                {
                    jobjectArray arr = (jobjectArray)CallObj(env, cur, "java/lang/Class", "getDeclaredMethods", "()[Ljava/lang/reflect/Method;");
                    if (arr.IsNull)
                        return default;
                    jobject matched = default;
                    try
                    {
                        int n = env->GetArrayLength(arr);
                        for (int i = 0; i < n; ++i)
                        {
                            jobject m = env->GetObjectArrayElement(arr, i);
                            if (m.IsNull)
                                continue;
                            string mName = JniHelper.ToString(env, CallObj(env, m, "java/lang/reflect/Method", "getName", "()Ljava/lang/String;")) ?? "";
                            if (mName == name && BuildMethodSignature(env, m, isCtor: false) == sig)
                            {
                                matched = m;
                                break;
                            }
                            env->DeleteLocalRef(m);
                        }
                    }
                    finally
                    {
                        env->DeleteLocalRef(arr);
                    }
                    return matched;
                });
            }
            finally
            {
                env->DeleteLocalRef(cls);
            }
        }

        public static jobject GetConstructor(JNIEnv* env, jobject loader, string desc)
        {
            return GetMethod(env, loader, desc);
        }

        public static jobject GetField(JNIEnv* env, jobject loader, string desc)
        {
            if (string.IsNullOrEmpty(desc))
                return default;
            int arrow = desc.IndexOf("->", StringComparison.Ordinal);
            if (arrow < 0)
                return default;
            int colon = desc.IndexOf(':', arrow + 2);
            if (colon < 0)
                return default;
            string name = desc[(arrow + 2)..colon];
            string sig = desc[(colon + 1)..];
            jclass cls = GetClass(env, loader, desc[..arrow]);
            if (cls.IsNull)
                return default;
            try
            {
                return WalkHierarchy(env, cls, cur =>
                {
                    jobjectArray arr = (jobjectArray)CallObj(env, cur, "java/lang/Class", "getDeclaredFields", "()[Ljava/lang/reflect/Field;");
                    if (arr.IsNull)
                        return default;
                    jobject matched = default;
                    try
                    {
                        int n = env->GetArrayLength(arr);
                        for (int i = 0; i < n; ++i)
                        {
                            jobject f = env->GetObjectArrayElement(arr, i);
                            if (f.IsNull)
                                continue;
                            string fName = JniHelper.ToString(env, CallObj(env, f, "java/lang/reflect/Field", "getName", "()Ljava/lang/String;")) ?? "";
                            if (fName == name)
                            {
                                jclass type = (jclass)CallObj(env, f, "java/lang/reflect/Field", "getType", "()Ljava/lang/Class;");
                                string fSig = GetClassDescriptor(env, type);
                                if (!type.IsNull)
                                    env->DeleteLocalRef(type);
                                if (fSig == sig)
                                {
                                    matched = f;
                                    break;
                                }
                            }
                            env->DeleteLocalRef(f);
                        }
                    }
                    finally
                    {
                        env->DeleteLocalRef(arr);
                    }
                    return matched;
                });
            }
            finally
            {
                env->DeleteLocalRef(cls);
            }
        }

        public static string GetMethodDescriptor(JNIEnv* env, jobject method, bool? knownIsCtor = null)
        {
            if (method.IsNull)
                return "";
            bool isCtor;
            if (knownIsCtor.HasValue)
                isCtor = knownIsCtor.Value;
            else
            {
                jclass ctorCls = env->FindClass("java/lang/reflect/Constructor");
                if (ctorCls.IsNull)
                {
                    if (env->ExceptionCheck())
                        env->ExceptionClear();
                    return "";
                }
                isCtor = env->IsInstanceOf(method, ctorCls);
                env->DeleteLocalRef(ctorCls);
            }
            string cls = isCtor ? "java/lang/reflect/Constructor" : "java/lang/reflect/Method";
            jclass decl = (jclass)CallObj(env, method, cls, "getDeclaringClass", "()Ljava/lang/Class;");
            if (decl.IsNull)
                return "";
            string declDesc = GetClassDescriptor(env, decl);
            env->DeleteLocalRef(decl);
            string name = isCtor ? "<init>" : JniHelper.ToString(env, CallObj(env, method, cls, "getName", "()Ljava/lang/String;")) ?? "";
            return $"{declDesc}->{name}{BuildMethodSignature(env, method, isCtor)}";
        }

        public static string GetFieldDescriptor(JNIEnv* env, jobject field)
        {
            if (field.IsNull)
                return "";
            const string cls = "java/lang/reflect/Field";
            jclass decl = (jclass)CallObj(env, field, cls, "getDeclaringClass", "()Ljava/lang/Class;");
            if (decl.IsNull)
                return "";
            string declDesc = GetClassDescriptor(env, decl);
            env->DeleteLocalRef(decl);
            string name = JniHelper.ToString(env, CallObj(env, field, cls, "getName", "()Ljava/lang/String;")) ?? "";
            jclass type = (jclass)CallObj(env, field, cls, "getType", "()Ljava/lang/Class;");
            string typeDesc = GetClassDescriptor(env, type);
            if (!type.IsNull)
                env->DeleteLocalRef(type);
            return $"{declDesc}->{name}:{typeDesc}";
        }
    }
}