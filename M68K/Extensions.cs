// <copyright file="Extensions.cs" company="M68K Contributors">
// This is free and unencumbered software released into the public domain.
//
// Anyone is free to copy, modify, publish, use, compile, sell, or
// distribute this software, either in source code form or as a compiled
// binary, for any purpose, commercial or non-commercial, and by any
// means.
//
// In jurisdictions that recognize copyright laws, the author or authors
// of this software dedicate any and all copyright interest in the
// software to the public domain. We make this dedication for the benefit
// of the public at large and to the detriment of our heirs and
// successors. We intend this dedication to be an overt act of
// relinquishment in perpetuity of all present and future rights to this
// software under copyright law.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
// EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
// MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT.
// IN NO EVENT SHALL THE AUTHORS BE LIABLE FOR ANY CLAIM, DAMAGES OR
// OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE,
// ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR
// OTHER DEALINGS IN THE SOFTWARE.
//
// For more information, please refer to <https://unlicense.org/>
// </copyright>

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace M68K
{
    public static partial class Ext
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool GetBit(this ulong Num, int Bit)
        {
            return (Num & (0x1u << Bit)) != 0x0u;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool GetBit(this int Num, int Bit)
        {
            return ((ulong)Num).GetBit(Bit);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool GetBit(this ushort Num, int Bit)
        {
            return ((ulong)Num).GetBit(Bit);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong SetBit(this ulong Num, int Bit, bool Val)
        {
            if (Val)
                return Num | (0x1u << Bit);
            return Num & ~(0x1u << Bit);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int SetBit(this int Num, int Bit, bool Val)
        {
            return (int)((ulong)Num).SetBit(Bit, Val);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte SetBit(this byte Num, int Bit, bool Val)
        {
            return (byte)((ulong)Num).SetBit(Bit, Val);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong FlipBit(this ulong Num, int Bit)
        {
            return Num ^ (0x1u << Bit);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte LowerByte(this ushort Val)
        {
            return (byte)(Val & 0xFF);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte HigherByte(this ushort Val)
        {
            return (byte)((Val >> 8) & 0xFF);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ushort LowerShort(this uint Val)
        {
            return (ushort)(Val & 0xFFFF);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ushort HigherShort(this uint Val)
        {
            return (ushort)((Val >> 16) & 0xFFFF);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong GetBits(this ulong Num, int EndBit, int StartBit)
        {
            ulong Mask = 0;
            for (int i = StartBit; i <= EndBit; i++)
                Mask |= (0x1ul << i);
            return (Num & Mask) >> StartBit;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ushort GetBits(this ushort Num, int EndBit, int StartBit)
        {
            return (ushort)((ulong)Num).GetBits(EndBit, StartBit);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNegative(this OpSize Size, ulong Num)
        {
            switch (Size)
            {
                case OpSize._8:
                    return ((sbyte)Num) < 0;

                case OpSize._16:
                    return ((short)Num) < 0;

                case OpSize._32:
                    return ((int)Num) < 0;
            }
            return false;
        }

        public static string ToBinary<T>(T Num) where T : struct
        {
            int Bits = Marshal.SizeOf<T>() * 8;
            string StringBits = "";

            for (int i = Bits - 1; i >= 0; i--)
                StringBits += GetBit((ulong)Convert.ChangeType(Num, typeof(ulong)), i) ? 1 : 0;

            return StringBits;
        }

        public static T FromBinary<T>(string Binary) where T : struct
        {
            ulong Num = 0;

            for (int i = 0; i < Binary.Length; i++)
                Num = Num.SetBit(i, Binary.Substring(Binary.Length - i - 1, 1) == "1");

            return (T)Convert.ChangeType(Num, typeof(T));
        }
    }
}