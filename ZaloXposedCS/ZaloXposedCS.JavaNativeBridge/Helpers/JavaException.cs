using System;

namespace EHVN.ZaloXposedCS.JavaNativeBridge.Helpers;

public class JavaException(string message) : Exception(message);