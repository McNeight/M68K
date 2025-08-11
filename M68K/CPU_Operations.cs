// <copyright file="CPU_Operations.cs" company="M68K Contributors">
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
    public enum OpSize
    {
        BYTE = 1,
        WORD = 2,
        LONG = 4,

        _8 = BYTE,
        _16 = WORD,
        _32 = LONG,
    }

    public partial class CPU
    {
        public const ulong MODE_REGISTER_D = 0;
        public const ulong MODE_REGISTER_A = 1 << 8;
        public const ulong MODE_IMMEDIATE = (7 << 8) | 4;
        public const ulong MODE_ADDR16 = (7 << 8);
        public const ulong MODE_ADDR32 = (7 << 8) | 1;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static OpSize Decode_Size(ulong Val)
        {
            if (Val == 0)
                return OpSize.BYTE;
            return (OpSize)(Val * 2);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static ushort Decode_DestEAddr(ulong Value)
        {
            return Decode_EAddr(Value.GetBits(2, 0), Value.GetBits(5, 3));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static ushort Decode_SrcEAddr(ulong Value)
        {
            return Decode_EAddr(Value.GetBits(5, 3), Value.GetBits(2, 0));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static ushort Decode_EAddr(ulong Value)
        {
            return Decode_SrcEAddr(Value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static ushort Decode_EAddr(ulong Mode, ulong Reg)
        {
            return (ushort)(((Mode & 0xFF) << 8) | (Reg & 0xFF));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal ulong DecodeAddrData(OpSize Size, ulong Mode, ulong Addr)
        {
            if (Mode == MODE_ADDR16 || Mode == MODE_ADDR32)
                return Memory.Read(Size, (int)Addr);
            return Addr;
        }

        public virtual void Move(OpSize Size, ulong Instruction)
        {
            ulong SrcEAddr = Decode_SrcEAddr(Instruction.GetBits(5, 0));
            ulong DstEAddr = Decode_DestEAddr(Instruction.GetBits(11, 6));

            ulong SrcData = DecodeAddrData(Size, SrcEAddr, GetData(Size, SrcEAddr));
            SetData(Size, DstEAddr, SrcData);

            CCR_N_Sign = Size.IsNegative(SrcData);
            CCR_Z_Zero = SrcData == 0;
            CCR_V_Overflow = CCR_C_Carry = false;
        }

        public virtual void Trap(int Num)
        {
            TrapQueue.Enqueue(Num);
        }
    }
}