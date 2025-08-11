// <copyright file="Moo68kTools.cs" company="Moo68k Contributors">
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

using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Moo68k.Tools
{
    /// <summary>
    /// Compilers, decompilers, S-Record file maker, etc.
    /// </summary>
    public static class Moo68kTools
    {
        /* Notes
         * - Abuse << to push in bits while compiling
         */

        private const int DATA_BUS_WIDTH = 16;

        public enum FileFormat : byte
        { S19 = 16, S28 = 24, S37 = 32 }

        private static class SRecord
        {
            public static string Compile(string source, string path)
            {
                //TODO: Compile(string)

                throw new NotImplementedException();
            }

            public static void CompileToSRecord(string source, string path)
            {
                CompileToSRecord(source, path, FileFormat.S28, Encoding.ASCII);
            }

            public static void CompileToSRecord(string source, string path,
                FileFormat format)
            {
                CompileToSRecord(source, path, format, Encoding.ASCII);
            }

            public static void CompileToSRecord(string source, string path,
                FileFormat format, Encoding encoding, bool capitalized = true)
            {
                //TODO: CompileToFile(string)

                throw new NotImplementedException();

                using (var sw = new StreamWriter(path, false, encoding))
                {
                }
            }
        }

        public static int HexStringToInt(this string s)
        {
            s = PrepareHexString(s);

            return (int)HexToULong(s.Length > 8 ? s.Substring(s.Length - 8) : s);
        }

        public static uint HexStringToUInt(this string s)
        {
            s = PrepareHexString(s);

            return (uint)HexToULong(s.Length > 8 ? s.Substring(s.Length - 8) : s);
        }

        public static long HexStringToLong(this string s)
        {
            s = PrepareHexString(s);

            return (long)HexToULong(s.Length > 16 ? s.Substring(s.Length - 16) : s);
        }

        public static ulong HexStringToULong(this string s)
        {
            s = PrepareHexString(s);

            return HexToULong(s.Length > 16 ? s.Substring(s.Length - 16) : s);
        }

        private static Regex HexRegex = new Regex(@"[^\dA-Fa-f]",
                RegexOptions.ECMAScript | RegexOptions.Compiled);

        private static string PrepareHexString(string s)
        {
            return HexRegex.Replace(s, "");
        }

        private static ulong HexToULong(string s)
        {
            ulong o = 0;

            for (int h = 0, i = s.Length - 1; i >= 0; --i, ++h)
            {
                switch (s[i])
                {
                    case '0': break; // Ignore
                    case '1': o |= (ulong)0x1 << (h * 4); break;
                    case '2': o |= (ulong)0x2 << (h * 4); break;
                    case '3': o |= (ulong)0x3 << (h * 4); break;
                    case '4': o |= (ulong)0x4 << (h * 4); break;
                    case '5': o |= (ulong)0x5 << (h * 4); break;
                    case '6': o |= (ulong)0x6 << (h * 4); break;
                    case '7': o |= (ulong)0x7 << (h * 4); break;
                    case '8': o |= (ulong)0x8 << (h * 4); break;
                    case '9': o |= (ulong)0x9 << (h * 4); break;
                    case 'A':
                    case 'a': o |= (ulong)0xA << (h * 4); break;
                    case 'B':
                    case 'b': o |= (ulong)0xB << (h * 4); break;
                    case 'C':
                    case 'c': o |= (ulong)0xC << (h * 4); break;
                    case 'D':
                    case 'd': o |= (ulong)0xD << (h * 4); break;
                    case 'E':
                    case 'e': o |= (ulong)0xE << (h * 4); break;
                    case 'F':
                    case 'f': o |= (ulong)0xF << (h * 4); break;

                    default: // Should never happen, as the Regex takes everything else out.
                        throw new ArgumentException($"'{s[i]}' is not a valid hexadecimal character.");
                }
            }

            return o;
        }
    }
}