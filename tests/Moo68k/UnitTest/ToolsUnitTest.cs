// <copyright file="ToolsUnitTest.cs" company="Moo68k Contributors">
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

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Moo68k.Tools;

namespace Moo86k.UnitTest
{
    [TestClass]
    public class ToolsUnitTest
    {
        [TestMethod]
        [TestCategory("Tools")]
        public void TestCompiler()
        {
        }

        [TestMethod]
        [TestCategory("Parser")]
        public void TestHexParser()
        {
            // Int

            Assert.AreEqual(0, "0".HexStringToInt());
            Assert.AreEqual(15, "0x_F".HexStringToInt());
            Assert.AreEqual(291, "0x123".HexStringToInt());
            Assert.AreEqual(32848, "8050".HexStringToInt());

            // Long

            Assert.AreEqual(uint.MaxValue, "0xFFFF_FFFF".HexStringToLong());
            Assert.AreEqual(-1, "0xFFFF_FFFF_FFFF_FFFF".HexStringToLong());

            // ULong

            Assert.AreEqual(uint.MaxValue, "0xFFFF_FFFF".HexStringToULong());
            Assert.AreEqual(ulong.MaxValue, "0xFFFF_FFFF_FFFF_FFFF".HexStringToULong());

            // Formatted hex strings longer than 16 characters are trimmed off.
            Assert.AreEqual(ulong.MaxValue, "0xFAC_FFFF_FFFF_FFFF_FFFFul".HexStringToULong());
        }
    }
}
