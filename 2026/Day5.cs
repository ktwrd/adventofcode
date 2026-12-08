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

using System.Globalization;

namespace AdventOfCode.Y2026;

[Advent(2026, 5, CanReuseInput = true)]
public class Day5
    : IDayHandler
    , IDayHandlerSplit
{
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        var operations = ParseOperations(data);
        partOne = PartOne(ref operations);
        partTwo = PartTwo(ref operations);
    }

    private static ReadOnlySpan<char[]> ParseOperations(string[] data)
    {
        return data[0].Split(' ').Select(e => e[1..^1].ToArray()).ToArray();
    }

    #region IDayHandlerSplit
    public void PartOne(string[] data, out long result)
    {
        var operations = ParseOperations(data);
        result = PartOne(ref operations);
    }
    public void PartTwo(string[] data, out long result)
    {
        var operations = ParseOperations(data);
        result = PartTwo(ref operations);
    }
    #endregion

    
    private long PartOne(ref ReadOnlySpan<char[]> operations)
    {
        var count = operations.Length;
        var seen = new HashSet<int>();
        long result = 0;
        for (int i = 0; i < count; i++)
        {
            for (int j = 0; j < count; j++)
            {
                for (int k = 0; k < count; k++)
                {
                    var res = Process(Process(Process(0, operations[k]), operations[j]), operations[i]);
                    if (seen.Add(res)) result += res;
                }
            }
        }
        return result;
    }
    private long PartTwo(ref ReadOnlySpan<char[]> operations)
    {
        var seen = new HashSet<int>();
        var queue = new Queue<int>();
        queue.Enqueue(0);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var ope in operations)
            {
                var res = Process(current, ope);
                if (res >= 10_000) continue;
                if (seen.Add(res))
                {
                    queue.Enqueue(res);
                }
            }
        }
        return seen.Sum();
    }

    private static int Process(int value, ReadOnlySpan<char> instruction)
    {
        if (instruction.Length == 1)
        {
            return value * 10 + int.Parse(instruction);
        }

        if (instruction[0] == (byte)'/')
        {
            return Convert.ToInt32(Math.Floor(value / (float)int.Parse(instruction[1..])));
        }

        if (instruction[0] == (byte)'*')
        {
            return value * int.Parse(instruction[1..]);
        }

        if (/*instruction == "oct"*/  instruction.Length == 3 && instruction[0] == (byte)'o')
        {
            return int.Parse(Convert.ToString(value, 8));
        }
        if (/*instruction == "bksp"*/ instruction.Length == 4 && instruction[0] == (byte)'b')
        {
            return Convert.ToInt32(Math.Floor(value / 10f));
        }

        var q = instruction.IndexOf('-');
        if (q != -1)
        {
            return int.Parse(value.ToString("D", NumberFormatInfo.InvariantInfo)
                .Replace(instruction[..q][0], instruction[(q + 2)..][0]));
            /*
            Span<char> p = value.ToString("D", NumberFormatInfo.InvariantInfo).ToCharArray();
            p.Replace(instruction[..q][0], instruction[(q + 2)..][0]);
            return int.Parse(p);
            */
        }

        throw new NotImplementedException($"n={value} - instruction={instruction}");
    }
}
