// <copyright file="MemoryMappedDevice.cs" company="M68K Contributors">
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

namespace M68K
{
    public abstract class MemoryMappedDevice
    {
        public abstract int Size { get; }

        public virtual ulong Read(OpSize Size, int Address)
        {
            switch (Size)
            {
                case OpSize._8:
                    return Read8(Address);

                case OpSize._16:
                    return Read16(Address);

                case OpSize._32:
                    return Read32(Address);

                default:
                    throw new NotImplementedException();
            }
        }

        public virtual void Write(OpSize Size, int Address, ulong Value)
        {
            switch (Size)
            {
                case OpSize._8:
                    Write8(Address, (byte)Value);
                    break;

                case OpSize._16:
                    Write16(Address, (ushort)Value);
                    break;

                case OpSize._32:
                    Write32(Address, (uint)Value);
                    break;

                default:
                    throw new NotImplementedException();
            }
        }

        public virtual byte Read8(int Address)
        {
            throw new NotImplementedException();
        }

        public virtual void Write8(int Address, byte Value)
        {
            throw new NotImplementedException();
        }

        public virtual ushort Read16(int Address)
        {
            ushort A = Read8(Address);
            ushort B = Read8(Address + 1);
            return (ushort)((A << 8) | B);
        }

        public virtual void Write16(int Address, ushort Value)
        {
            Write8(Address, (byte)((Value >> 8) & 0xFF));
            Write8(Address + 1, (byte)(Value & 0xFF));
        }

        public virtual uint Read32(int Address)
        {
            uint A = Read16(Address);
            uint B = Read16(Address + 2);
            return (A << 16) | B;
        }

        public virtual void Write32(int Address, uint Value)
        {
            Write16(Address, (ushort)((Value >> 16) & 0xFFFF));
            Write16(Address + 2, (ushort)(Value & 0xFFFF));
        }
    }
}