using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace EHVN.ZaloXposedCS.Logger;

//TODO: Also write logs to file
public static partial class Log
{
    public enum LogPriority
    {
        Verbose = 2,
        Debug = 3,
        Info = 4,
        Warn = 5,
        Error = 6,
        Fatal = 7
    }

    public const string TAG = "ZaloXposedCS";

    const string TAG_COLOR = "\u001B[38;2;115;85;221m";
    const string RESET = "\u001B[0m";
    const string GRAY = "\u001B[90m";
    const string RED = "\u001B[31m";
    const string GREEN = "\u001B[32m";
    const string YELLOW = "\u001B[33m";
    const string ORANGE = "\u001B[38;5;208m";

    public static void V(string msg, [CallerMemberName] string caller = "", params object[] args) 
        => __android_log_write((int)LogPriority.Verbose, TAG, $"{TAG_COLOR}[{caller}]{RESET} {GRAY}{string.Format(msg, args)}{RESET}");
    public static void D(string msg, [CallerMemberName] string caller = "", params object[] args) 
        => __android_log_write((int)LogPriority.Debug, TAG, $"{TAG_COLOR}[{caller}]{RESET} {GREEN}{string.Format(msg, args)}{RESET}");
    public static void I(string msg, [CallerMemberName] string caller = "", params object[] args) 
        => __android_log_write((int)LogPriority.Info, TAG, $"{TAG_COLOR}[{caller}]{RESET} {string.Format(msg, args)}");
    public static void W(string msg, [CallerMemberName] string caller = "", params object[] args)
        => __android_log_write((int)LogPriority.Warn, TAG, $"{TAG_COLOR}[{caller}]{RESET} {YELLOW}{string.Format(msg, args)}{RESET}");
    public static void E(string msg, [CallerMemberName] string caller = "", params object[] args)
        => __android_log_write((int)LogPriority.Error, TAG, $"{TAG_COLOR}[{caller}]{RESET} {RED}{string.Format(msg, args)}{RESET}");

    public static void E(string msg, Exception e, [CallerMemberName] string caller = "", params object[] args)
    {
        string colored = $"{TAG_COLOR}[{caller}]{RESET} {RED}{string.Format(msg, args)}{RESET}";
        if (e != null)
            colored += $"\n{ORANGE}{e.StackTrace?.Trim()}{RESET}";
        __android_log_write((int)LogPriority.Error, TAG, colored);
    }

    public static void E(Exception e, [CallerMemberName] string caller = "")
    {
        string colored;
        if (e != null)
            colored = $"{TAG_COLOR}[{caller}]{RESET}\n{ORANGE}{e.StackTrace?.Trim()}{RESET}";
        else
            colored = $"{TAG_COLOR}{caller}{RESET}{RED}null{RESET}";
        __android_log_write((int)LogPriority.Error, TAG, colored);
    }

    [LibraryImport("liblog.so", StringMarshalling = StringMarshalling.Utf8)]
    private static partial int __android_log_write(int prio, string tag, string text);
}