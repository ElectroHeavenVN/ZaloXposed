using System;

namespace EHVN.ZaloXposedCS.JavaNativeBridge;

internal static unsafe class JavaModifiedUTF8
{
    internal static byte[]? Encode(string? s)
    {
        if (s is null)
            return null;
        int len = 1;
        foreach (char c in s)
        {
            if (c is >= '\u0001' and <= '\u007F')
                len += 1;
            else if (c <= '\u07FF')
                len += 2;
            else
                len += 3;
        }
        var b = new byte[len];
        int i = 0;
        foreach (char c in s)
        {
            if (c is >= '\u0001' and <= '\u007F')
                b[i++] = (byte)c;
            // null (\0) -> C0 80
            else if (c <= '\u07FF')
            {
                b[i++] = (byte)(0xC0 | (c >> 6));
                b[i++] = (byte)(0x80 | (c & 0x3F));
            }
            // 3-byte UTF-16 surrogates
            else
            {
                b[i++] = (byte)(0xE0 | (c >> 12));
                b[i++] = (byte)(0x80 | ((c >> 6) & 0x3F));
                b[i++] = (byte)(0x80 | (c & 0x3F));
            }
        }
        return b;
    }

    internal static int Validate(byte* bytes, string paramName, bool allowEmpty = true)
    {
        if (bytes == null)
            throw new ArgumentNullException(paramName);

        byte* p = bytes;
        while (true)
        {
            byte b0 = *p;
            if (b0 == 0)
            {
                int byteLen = (int)(p - bytes);
                if (!allowEmpty && byteLen == 0)
                    throw new ArgumentException("Modified UTF-8 string cannot be empty.", paramName);
                return byteLen;
            }
            p++;

            if ((b0 & 0x80) == 0)
                continue;

            if ((b0 & 0xE0) == 0xC0)
            {
                byte b1 = *p++;
                if ((b1 & 0xC0) != 0x80)
                    throw new ArgumentException("Invalid Modified UTF-8 sequence (bad 2-byte continuation).", paramName);
                if (b0 == 0xC1 || (b0 == 0xC0 && b1 != 0x80))
                    throw new ArgumentException("Invalid Modified UTF-8 sequence (overlong 2-byte encoding).", paramName);
                continue;
            }

            if ((b0 & 0xF0) == 0xE0)
            {
                byte b1 = *p++;
                if ((b1 & 0xC0) != 0x80)
                    throw new ArgumentException("Invalid Modified UTF-8 sequence (bad 3-byte continuation).", paramName);
                byte b2 = *p++;
                if ((b2 & 0xC0) != 0x80)
                    throw new ArgumentException("Invalid Modified UTF-8 sequence (bad 3-byte continuation).", paramName);
                if (b0 == 0xE0 && b1 < 0xA0)
                    throw new ArgumentException("Invalid Modified UTF-8 sequence (overlong 3-byte encoding).", paramName);
                continue;
            }

            throw new ArgumentException($"Invalid Modified UTF-8 start byte 0x{b0:X2}.", paramName);
        }
    }
}