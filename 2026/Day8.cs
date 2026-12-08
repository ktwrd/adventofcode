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

using System.Text;

namespace AdventOfCode.Y2026;

[Advent(2026, 8)]
public class Day8
    : IDayHandler
    , IDayHandler<string, string>
    , IDayHandlerSplit<string, string>
{
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        Run(data, out string p1, out string p2);
        Console.WriteLine("Part1=" + p1);
        Console.WriteLine("Part2=" + p2);
        partOne = 0;
        partTwo = 0;
    }
    public void Run(string[] data, out string partOne, out string partTwo)
    {
        Parse(data, out var seed, out var passStart, out var targetPassLength);
        partOne = Process(seed, passStart, targetPassLength);
        partTwo = Process(seed, 100000000000000 + passStart, targetPassLength);
    }

    public void PartOne(string[] data, out string result)
    {
        Parse(data, out var seed, out var passStart, out var targetPassLength);
        result = Process(seed, passStart, targetPassLength);;
    }
    public void PartTwo(string[] data, out string result)
    {
        Parse(data, out var seed, out var passStart, out var targetPassLength);
        result = Process(seed, 100000000000000 + passStart, targetPassLength);
    }
    

    private static void Parse(string[] data, out string seed, out long passStart, out long targetPassLength)
    {
        seed = data[0][6..];
        passStart = long.Parse(data[1][16..]);
        targetPassLength = long.Parse(data[2][17..]);
    }


    private static string Process(string seed, long start, long length)
    {
        var result = new StringBuilder();
        for (long p = start; p < start + length; p++)
        {
            var pn = p;
            var l0 = seed.Length;
            while (pn > l0)
            {
                var m = pn - l0;
                var n = Math.Floor((Math.Sqrt(8D * m + 1) - 1) / 2D);
                while (n * (n + 1) / 2D < m) n++;
                while ((n-1) * n / 2D >= m) n--;
                var k = m - (n - 1) * n / 2D;
                pn = Convert.ToInt64(Math.Round(2D * n - k));
            }


            result.Append(seed[(int)pn - 1]);
        }
        return result.ToString();
    }
}
