// <copyright file="Program.cs" company="M68K Contributors">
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

using M68K;

namespace Test
{
    internal class Program
    {
        private static CPU Processor;

        private static void Main(string[] args)
        {
            Console.Title = string.Format("M68K, {0} opcodes", Enum.GetNames(typeof(Opcode)).Length);
            Processor = new CPU();

            MemoryBus Bus = new MemoryBus();
            Bus.SetDefaultDevice(new RAM(32768));
            // Bus.Attach(0, ROM.FromFile("program.bin"));
            Bus.Attach(0x008000, ROM.FromFile("tutor13.bin"));
            Processor.Memory = Bus;

            Processor.DA[CPU.SP] = 0xF00F; // setup stack pointer

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("(M68K)>> ");
                Console.ResetColor();
                string In = Console.ReadLine();
                string RawIn = In;

                if (!string.IsNullOrWhiteSpace(In))
                {
                    while (In.Contains("  "))
                        In = In.Replace("  ", " ");
                    Exec(RawIn, In.ToLower().Split(' '));
                }
            }
        }

        private static void Exec(string Cmd, string[] CmdSplit)
        {
            if (CmdSplit.Length == 1 && CmdSplit[0] == "q")
                Environment.Exit(0);
            else if ((CmdSplit.Length == 2 && CmdSplit[0] == "step") || (CmdSplit.Length == 1 && CmdSplit[0] == "s"))
            {
                int Cnt = 1;
                if (CmdSplit[0] != "s")
                    Cnt = int.Parse(CmdSplit[1]);
                for (int i = 0; i < Cnt; i++)
                    Processor.Step();
            }
            else if (CmdSplit.Length == 2 && CmdSplit[0] == "regs")
            {
                const int ValSpacing = 0;
                const string NumberFormat = "0x{0:X8} ";

                if (CmdSplit[1] == "all" || CmdSplit[1].Contains("d"))
                {
                    Console.Write(" ");
                    for (int i = 0; i < 8; i++)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("D{0}", i);
                        Console.ResetColor();
                        Console.Write(" {1}", i, FmtToLen(NumberFormat, ValSpacing, Processor.DA[i]));
                    }
                    Console.WriteLine();
                }

                if (CmdSplit[1] == "all" || CmdSplit[1].Contains("a"))
                {
                    Console.Write(" ");
                    for (int i = 0; i < 8; i++)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("A{0}", i);
                        Console.ResetColor();
                        Console.Write(" {1}", i, FmtToLen(NumberFormat, ValSpacing, Processor.DA[i + 8]));
                    }
                    Console.WriteLine();
                }

                if (CmdSplit[1] == "all" || CmdSplit[1].Contains("ccr"))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("CCR ");
                    Console.ResetColor();
                    Console.WriteLine("0x{0:X8} 0b{1}", Processor.CCR, Ext.ToBinary(Processor.CCR));
                }

                if (CmdSplit[1] == "all" || CmdSplit[1].Contains("pc"))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(" PC ");
                    Console.ResetColor();
                    Console.WriteLine("0x{0:X8}", Processor.PC);
                }
            }
            else if (CmdSplit.Length == 3 && CmdSplit[0] == "mem")
            {
                int Location = ParseNum(CmdSplit[1]);
                int Len = ParseNum(CmdSplit[2]);

                for (int i = 0; i < Len; i++)
                {
                    byte[] Vals = new byte[16];
                    for (int j = 0; j < Vals.Length; j++)
                        Vals[j] = Processor.Memory.Read8(Location + i++);
                    MemoryDumpLine(Location, Vals);
                    Location += Vals.Length;
                }
            }
            else
                Console.WriteLine("Unknown command '{0}'", Cmd);
            Console.WriteLine();
        }

        private static string FmtToLen(string Fmt, int Len, params object[] Args)
        {
            string Str = string.Format(Fmt, Args);
            if (Str.Length < Len)
                Str += new string(' ', Len - Str.Length);
            return Str;
        }

        private static int ParseNum(string Num)
        {
            if (Num.StartsWith("0x"))
                return Convert.ToInt32(Num.Substring(2), 16);
            return int.Parse(Num);
        }

        private static void MemoryDumpLine(int StartAddress, params byte[] Values)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(FmtToLen("0x{0:X4}:", 12, StartAddress));
            Console.ResetColor();

            for (int i = 0; i < Values.Length; i++)
            {
                Console.Write("{0:X2} ", Values[i]);
                if (i == 7)
                    Console.Write(" ");
            }

            Console.Write("    |");
            for (int i = 0; i < Values.Length; i++)
            {
                char C = (char)Values[i];
                if (char.IsControl(C))
                    Console.Write(".");
                else
                    Console.Write(C);
            }
            Console.WriteLine("|");
        }
    }
}
