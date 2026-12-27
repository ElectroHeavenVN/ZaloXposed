package io.github.electroheavenvn.zaloxposed.hooks.morphe;

import android.content.UriMatcher;
import android.net.Uri;

import java.lang.reflect.Field;

import io.github.electroheavenvn.zaloxposed.ZaloXposedGlobalContext;
import io.github.electroheavenvn.zaloxposed.hooks.BaseJavaHook;

public class FixProviderHook extends BaseJavaHook
{
    @Override
    public void installHooks() throws Throwable
    {
        if (ZaloXposedGlobalContext.getZaloPackageName().equals("com.zing.zalo"))
            return;
        Class<?> internalProvider = Class.forName("com.zing.zalo.provider.InternalProvider", false, classLoader);
        doHookClInit(internalProvider, 2, chain ->
        {
            Object result = chain.proceed();
            Field uriField = null;
            Field uriMatcherField = null;
            for (Field field : internalProvider.getDeclaredFields())
            {
                if (field.getType().getName().equals("android.net.Uri"))
                    uriField = field;
                else if (field.getType().getName().equals("android.content.UriMatcher"))
                    uriMatcherField = field;
            }
            if (uriField != null)
            {
                uriField.setAccessible(true);
                uriField.set(null, Uri.parse("content://" + ZaloXposedGlobalContext.getZaloPackageName() + ".provider.InternalProvider"));
            }
            if (uriMatcherField != null)
            {
                uriMatcherField.setAccessible(true);
                UriMatcher uriMatcher = new UriMatcher(-1);
                uriMatcher.addURI(ZaloXposedGlobalContext.getZaloPackageName() + ".provider.InternalProvider", "main-pid", 1);
                uriMatcher.addURI(ZaloXposedGlobalContext.getZaloPackageName() + ".provider.InternalProvider", "current-uid", 2);
                uriMatcherField.set(null, uriMatcher);
            }
            return result;
        });
        Class<?> preferencesProvider = Class.forName("com.zing.zalo.db.PreferencesProvider", false, classLoader);
        doHookClInit(internalProvider, 2, chain ->
        {
            Object result = chain.proceed();
            Field uriField1 = null;
            Field uriField2 = null;
            Field uriMatcherField = null;
            for (Field field : preferencesProvider.getDeclaredFields())
            {
                if (field.getType().getName().equals("android.net.Uri"))
                {
                    Uri uri = (Uri) field.get(null);
                    if (uri != null && uri.toString().equals("content://com.zing.zalo.db.preferencesprovider"))
                        uriField1 = field;
                    else if (uri != null && uri.toString().equals("content://com.zing.zalo.db.preferencesprovider/key"))
                        uriField2 = field;
                }
                else if (field.getType().getName().equals("android.content.UriMatcher"))
                    uriMatcherField = field;
            }
            if (uriField1 != null)
            {
                uriField1.setAccessible(true);
                uriField1.set(null, Uri.parse("content://" + ZaloXposedGlobalContext.getZaloPackageName() + ".db.preferencesprovider"));
            }
            if (uriField2 != null)
            {
                uriField2.setAccessible(true);
                uriField2.set(null, Uri.parse("content://" + ZaloXposedGlobalContext.getZaloPackageName() + ".db.preferencesprovider/key"));
            }
            if (uriMatcherField != null)
            {
                uriMatcherField.setAccessible(true);
                UriMatcher uriMatcher = new UriMatcher(-1);
                uriMatcher.addURI(ZaloXposedGlobalContext.getZaloPackageName() + ".db.preferencesprovider", null, 0);
                uriMatcher.addURI(ZaloXposedGlobalContext.getZaloPackageName() + ".db.preferencesprovider", "key/*", 1);
                uriMatcherField.set(null, uriMatcher);
            }
            return result;
        });
    }

    @Override
    public void installHooksOnWorkerThread() throws Throwable { }
}