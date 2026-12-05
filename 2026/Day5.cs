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

namespace AdventOfCode.Y2026;

[Advent(2026, 5)]
public class Day5 : IDayHandler
{
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        var operations = data[0].Split(' ').Select(e => e.Trim('[', ']')).ToArray().AsSpan();
        var count = operations.Length;
        var seen = new HashSet<int>();
        for (int i = 0; i < count; i++)
        {
            for (int j = 0; j < count; j++)
            {
                for (int k = 0; k < count; k++)
                {
                    var res = Process(Process(Process(0, operations[k]), operations[j]), operations[i]);
                    seen.Add(res);
                }
            }
        }
        partOne = seen.Sum();
        seen.Clear();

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
        partTwo = seen.Sum();
        return;
    }
    private int Process(int value, string instruction)
    {
        if (instruction.StartsWith('/'))
        {
            return Convert.ToInt32(Math.Floor(value / (float)int.Parse(instruction[1..])));
        }

        if (instruction.StartsWith('*'))
        {
            return value * int.Parse(instruction[1..]);
        }

        if (instruction.Length == 1)
        {
            return value * 10 + int.Parse(instruction);
        }

        if (instruction == "oct")
        {
            return int.Parse(Convert.ToString(value, 8));
        }

        var q = instruction.IndexOf("->", StringComparison.Ordinal);
        if (q != -1)
        {
            return int.Parse(
                value.ToString("D")
                   .Replace(
                        instruction[..q],
                        instruction[(q + 2)..]));
        }

        if (instruction == "bksp")
        {
            return Convert.ToInt32(Math.Floor(value / 10f));
        }

        throw new NotImplementedException($"n={value} - instruction={instruction}");
    }
}
