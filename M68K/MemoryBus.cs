// <copyright file="MemoryBus.cs" company="M68K Contributors">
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

using System.Collections.Generic;

namespace M68K
{
    public class MemoryBus : MemoryMappedDevice
    {
        public struct BusSlot
        {
            public int Start;
            public int End;
            public MemoryMappedDevice MemoryDevice;

            public BusSlot(int Start, int End, MemoryMappedDevice Mem)
            {
                this.Start = Start;
                this.End = End;
                this.MemoryDevice = Mem;
            }

            public bool InRange(int Address)
            {
                return Address >= Start && Address < End;
            }

            public int OffsetAddress(int Address)
            {
                return Address - Start;
            }
        }

        private List<BusSlot> MemoryDevices;
        private BusSlot DefaultDevice;

        public MemoryBus()
        {
            MemoryDevices = new List<BusSlot>();
        }

        public override int Size
        {
            get
            {
                return -1;
            }
        }

        public virtual void Attach(int Start, int End, MemoryMappedDevice Mem)
        {
            MemoryDevices.Add(new BusSlot(Start, End, Mem));
        }

        public virtual void Attach(int Start, MemoryMappedDevice Mem)
        {
            Attach(Start, Start + Mem.Size, Mem);
        }

        public virtual void SetDefaultDevice(MemoryMappedDevice Device)
        {
            DefaultDevice = new BusSlot(0, Device.Size, Device);
        }

        public virtual BusSlot FindDevice(int MemoryLocation)
        {
            foreach (var Dev in MemoryDevices)
                if (Dev.InRange(MemoryLocation))
                    return Dev;
            return DefaultDevice;
        }

        public override byte Read8(int Address)
        {
            BusSlot Dev = FindDevice(Address);
            return Dev.MemoryDevice.Read8(Dev.OffsetAddress(Address));
        }

        public override void Write8(int Address, byte Value)
        {
            BusSlot Dev = FindDevice(Address);
            Dev.MemoryDevice.Write8(Dev.OffsetAddress(Address), Value);
        }
    }
}