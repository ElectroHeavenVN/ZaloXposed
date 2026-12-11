package io.github.electroheavenvn.zaloxposed.hooks.functional;

import android.text.TextUtils;

import io.github.electroheavenvn.zaloxposed.hooks.BaseHook;
import io.github.electroheavenvn.zaloxposed.hooks.BaseJavaHook;
import io.github.electroheavenvn.zaloxposed.utilities.Config;
import io.github.electroheavenvn.zaloxposed.utilities.CoreUtilityHelper;
import io.github.electroheavenvn.zaloxposed.utilities.Logger;

import org.json.JSONObject;

import java.lang.reflect.Constructor;

public class FakeOwnerHook extends BaseJavaHook
{
    @Override
    public void installHooks() throws Throwable { }

    @Override
    public void installHooksOnWorkerThread() throws Throwable
    {
        Constructor<?> constructor = JSONObject.class.getConstructor(String.class);
        doHook(constructor, chain ->
        {
            if (!Config.getEnableFakeGroupRole())
                return chain.proceed();
            if (Config.getFakeGroupRoleLevel() != 1)
                return chain.proceed();
            String jsonString = (String) chain.getArg(0);
            if (!jsonString.contains("\"creatorId\":"))
                return chain.proceed();
            if (!jsonString.contains(",\"ts\":"))
                return chain.proceed();
            String userId = CoreUtilityHelper.GetCurrentUserID();
            if (TextUtils.isEmpty(userId) || "0".equals(userId))
                return chain.proceed();
            String modifiedJsonString = jsonString.replaceAll("\"creatorId\":\\d+", "\"creatorId\":" + userId);
            return chain.proceed(new Object[] { modifiedJsonString });
        });
    }
}