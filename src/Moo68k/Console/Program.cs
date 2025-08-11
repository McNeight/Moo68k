// <copyright file="Program.cs" company="Moo68k Contributors">
// MIT License
//
// Copyright (c) 2016-2017 guitarxhero
// Copyright (c) 2018, 2025 Neil McNeight
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.
// </copyright>

using static System.Console;

namespace Moo68k.Console
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Write("Creating MC68000... ");
            var m68k = new MC68000();
            WriteLine("OK");

            m68k.FlagIsSupervisor = true;
            //m68k.FlagTracingEnabled = true;

            WriteLine();
            WriteLine("What would you like to do?");
            WriteLine();
            WriteLine("1. Generate instructions randomly.");
            WriteLine("2. Interpret machine code.");
            WriteLine();

            string n = null;
            while (n == null || n.Length == 0)
            {
                Write("Input [1-2]: ");
                n = ReadLine();
            }

            switch (n[0])
            {
                case '1':
                    RandomTester.Run();
                    break;

                case '2':
                    InterpreterPrompt.Enter();
                    break;
            }
        }
    }
}