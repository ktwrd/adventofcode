/*
 * MIT License
 * 
 * Copyright (c) 2022-2026 Kate Ward <kate@dariox.club>
 * 
 * Permission is hereby granted, free of charge, to any person obtaining a copy
 * of this software and associated documentation files (the "Software"), to deal
 * in the Software without restriction, including without limitation the rights
 * to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
 * copies of the Software, and to permit persons to whom the Software is
 * furnished to do so, subject to the following conditions:
 * 
 * The above copyright notice and this permission notice shall be included in all
 * copies or substantial portions of the Software.
 * 
 * THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
 * IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
 * FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
 * AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
 * LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
 * OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
 * SOFTWARE.
 */
using System.Runtime.CompilerServices;
using System.Text;

namespace AdventOfCode.Y2026;

[Advent(2026, 8, CanReuseInput = true)]
public class Day8
    : IDayHandler
    , IDayHandler<string, string>
    , IDayHandlerSplit<string, string>
{
    #region Boilerplate
    #region IDayHandler
    [MethodImpl(MethodImplOptions.NoInlining)]
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        Parse(data, out var seed, out var passStart, out var targetPassLength);
        var p1 = Process(seed, passStart, targetPassLength);
        var p2 = Process(seed, 100000000000000 + passStart, targetPassLength);
        Console.WriteLine("Part1=" + p1);
        Console.WriteLine("Part2=" + p2);
        partOne = 0;
        partTwo = 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public void Run(string[] data, out string partOne, out string partTwo)
    {
        Parse(data, out var seed, out var passStart, out var targetPassLength);
        partOne = Process(seed, passStart, targetPassLength);
        partTwo = Process(seed, 100000000000000 + passStart, targetPassLength);
    }
    #endregion

    #region IDayHandlerSplit
    [MethodImpl(MethodImplOptions.NoInlining)]
    public void PartOne(string[] data, out string result)
    {
        Parse(data, out var seed, out var passStart, out var targetPassLength);
        result = Process(seed, passStart, targetPassLength);;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public void PartTwo(string[] data, out string result)
    {
        Parse(data, out var seed, out var passStart, out var targetPassLength);
        result = Process(seed, 100000000000000 + passStart, targetPassLength);
    }
    #endregion

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Parse(string[] data, out string seed, out long passStart, out long targetPassLength)
    {
        seed = data[0][6..];
        passStart = long.Parse(data[1][16..]);
        targetPassLength = long.Parse(data[2][17..]);
    }
    #endregion

    private static string Process(string seed, long start, long length)
    {
        // var result = new StringBuilder();
        Span<char> result = stackalloc char[(int)length];
        for (long p = 0; p < length; p++)
        {
            var index = p + start; // 1-based
            var seedLength = seed.Length;
            while (index > seedLength)
            {
                var shapeIndex = index - seedLength;
                // delta
                var delta = Math.Floor((Math.Sqrt(8D * shapeIndex + 1) - 1) / 2D);
                // figure out row index
                while (delta * (delta + 1) / 2D < shapeIndex) delta++;
                while ((delta - 1) * delta / 2D >= shapeIndex) delta--;
                
                // column index
                var colIdx = shapeIndex - (delta - 1) * delta / 2D;
                index = Convert.ToInt64(Math.Round(2D * delta - colIdx));
            }
            result[(int)p] = seed[(int)index - 1];

            // result.Append(seed[(int)index - 1]);
        }
        return new string(result);
        // return result.ToString();
    }
}
