package io.github.electroheavenvn.zaloxposed.hooks.permanent;

import org.luckypray.dexkit.query.FindMethod;
import org.luckypray.dexkit.query.enums.StringMatchType;
import org.luckypray.dexkit.query.matchers.MethodMatcher;

import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.util.List;

import io.github.electroheavenvn.zaloxposed.hooks.BaseHook;
import io.github.electroheavenvn.zaloxposed.hooks.BaseJavaHook;
import io.github.electroheavenvn.zaloxposed.utilities.DexKitCache;
import io.github.electroheavenvn.zaloxposed.utilities.Logger;
import io.github.electroheavenvn.zaloxposed.utilities.Utils;

public class EnableSetNicknameInGroupHook extends BaseJavaHook
{
    @Override
    public void installHooks() throws Throwable { }

    @Override
    public void installHooksOnWorkerThread() throws Throwable
    {
        List<Method> methods = DexKitCache.GetMethods("EnableSetNicknameInGroup_1", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .declaredClass(Utils.GetConfigClass())
                .modifiers(Modifier.PUBLIC | Modifier.STATIC)
                .returnType("int")
                .paramCount(0)
                .addUsingString("ENABLE_NICKNAME_IN_GROUP", StringMatchType.Equals)
            )), classLoader);
        for (Method method : methods)
            doHook(method, chain -> 1);
    }
}