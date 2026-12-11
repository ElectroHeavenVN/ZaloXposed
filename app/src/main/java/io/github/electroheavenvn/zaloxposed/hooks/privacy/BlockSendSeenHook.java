package io.github.electroheavenvn.zaloxposed.hooks.privacy;

import org.luckypray.dexkit.query.FindMethod;
import org.luckypray.dexkit.query.enums.StringMatchType;
import org.luckypray.dexkit.query.matchers.MethodMatcher;

import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.util.List;

import io.github.electroheavenvn.zaloxposed.hooks.BaseHook;
import io.github.electroheavenvn.zaloxposed.hooks.BaseJavaHook;
import io.github.electroheavenvn.zaloxposed.utilities.Config;
import io.github.electroheavenvn.zaloxposed.utilities.DexKitCache;
import io.github.electroheavenvn.zaloxposed.utilities.Logger;

public class BlockSendSeenHook extends BaseJavaHook
{
    @Override
    public void installHooks() throws Throwable { }

    @Override
    public void installHooksOnWorkerThread() throws Throwable
    {
        List<Method> methods = DexKitCache.GetMethods("BlockSendSeen_1", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                .returnType("void")
                .paramCount(2)
                .paramTypes("java.util.ArrayList", "boolean")
                .addUsingString("SendSeenManager", StringMatchType.Equals)
                .addUsingString("MessageRepository", StringMatchType.Equals)
                .addUsingString("MsgList:", StringMatchType.Contains)
                .addUsingNumber(203)
                .addUsingNumber(107)
            )), classLoader);
        if (methods.isEmpty())
        {
            Logger.e("Target method not found 1");
            return;
        }
        for (Method method : methods)
        {
            doHook(method, chain ->
            {
                if (Config.getBlockSendSeen())
                    return null;
                return chain.proceed();
            });
        }
        methods = DexKitCache.GetMethods("BlockSendSeen_2", () -> bridge.findMethod(FindMethod.create()
            .matcher(MethodMatcher.create()
                .modifiers(Modifier.PUBLIC | Modifier.FINAL)
                .returnType("void")
                .paramCount(4)
                .paramTypes("java.util.List", "boolean", "boolean", "boolean")
                .addUsingString("MessageRepository", StringMatchType.Equals)
                .addUsingNumber(202)
                .addUsingNumber(102)
            )), classLoader);
        if (methods.isEmpty())
        {
            Logger.e("Target method not found 2");
            return;
        }
        for (Method method : methods)
        {
            doHook(method, chain ->
            {
                if (Config.getBlockSendSeen())
                {
                    Object[] args = chain.getArgs().toArray();
                    args[3] = false;
                    return chain.proceed(args);
                }
                return chain.proceed();
            });
        }
    }
}