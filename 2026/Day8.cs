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
public class Day8 : IDayHandler
{
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        var seed = data[0][6..];
        var passStart = int.Parse(data[1][16..]);
        var targetPassLen = int.Parse(data[2][17..]);
        Console.WriteLine("seed=" + seed);
        Console.WriteLine("passStart=" + passStart);
        Console.WriteLine("targetPassLen=" + targetPassLen);

        var p1 = ProcessPartOne(seed, passStart, targetPassLen);
        Console.WriteLine("Part1=" + p1);
        var p2 = ProcessPartTwo(seed, 100000000000000 + passStart, targetPassLen);
        Console.WriteLine("Part2=" + p2);

        partOne = 0;
        partTwo = 0;
    }

    private string ProcessPartOne(string seed, long passStart, long targetPassLen)
    {
        var windowSize = 1;
        var windowOffset = 0;

        ReadOnlySpan<char> str = seed.ToCharArray();
        do
        {
            var iq = new char[windowSize];
            for (int i = 0; i < windowSize; i++)
            {
                iq[i] = str[i];
            }
            Array.Reverse(iq);

            var q = new char[(str.Length - 1) + windowSize];
            for (int i = 1; i < str.Length; i++)
            {
                q[i-1] = str[i];
            }
            Array.Copy(iq, 0, q, str.Length - 1, iq.Length);
            str = q;
            // Console.WriteLine($"{windowSize},{windowOffset} - {new string(str.ToArray())}");
            windowSize++;
            windowOffset++;
        } while(str.Length < passStart + targetPassLen);

        var result = new char[targetPassLen];

        var resultStart = passStart - 1 - windowOffset;
        for (long i = 0; i < targetPassLen; i++)
        {
            result[i] = str[(int)i + (int)resultStart];
        }

        return new string(result);
    }

    private string ProcessPartTwo(string seed, long start, long length)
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

    /*
    
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        var seed = data[0][6..];
        var passStart = int.Parse(data[1][16..]);
        var targetPassLen = int.Parse(data[2][17..]);
        Console.WriteLine("seed=" + seed);
        Console.WriteLine("passStart=" + passStart);
        Console.WriteLine("targetPassLen=" + targetPassLen);

        var step = 1;
        var windowSize = 1;
        var windowOffset = 0;

        var str = new List<char>(seed);
        do
        {
            var q = new char[windowSize];
            for (int x = 0; x < windowSize; x++)
            {
                q[x] = str[x + windowOffset];
            }
            str.AddRange(q.Reverse());
            Console.WriteLine($"{windowSize},{windowOffset} - {new string(str.ToArray())}");
            step++;
            windowSize++;
            windowOffset++;
        } while(str.Count < passStart + targetPassLen);

        var p1 = new string(str.ToArray()).Substring(passStart-1, targetPassLen);
        Console.WriteLine(p1);


        partOne = 0;
        partTwo = 0;
    }
    */
}
