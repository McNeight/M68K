// <copyright file="BinaryPatterns.cs" company="M68K Contributors">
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

using System.Runtime.CompilerServices;

namespace M68K
{
    public static partial class Ext
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool BinaryMatch(this byte Value, byte Mask, byte Pattern)
        {
            return (byte)(Value & Mask) == Pattern;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool BinaryMatch(this ushort Value, ushort Mask, ushort Pattern)
        {
            return (ushort)(Value & Mask) == Pattern;
        }

        public static void GenerateMaskPattern(string PatternString, out byte Mask, out byte Pattern)
        {
            Mask = 0xFF;
            Pattern = 0;

            for (int i = 0; i < PatternString.Length; i++)
            {
                if (PatternString[PatternString.Length - i - 1] == '?')
                    Mask = Mask.SetBit(i, false);
                Pattern = Pattern.SetBit(i, PatternString[PatternString.Length - i - 1] == '1');
            }
        }
    }
}