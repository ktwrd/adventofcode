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

[Advent(2026, 1)]
public class Day1
    : IDayHandler
    , IDayHandlerSplit
{
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        var dat = data
            .CountBy(e => e, StringComparer.Ordinal)
            .OrderBy(e => e.Value)
            .Select(e => int.Parse(e.Key))
            .ToArray()
            .AsSpan();
        partOne = 1;
        partTwo = 1;
        for (int i = 1; i <= 3; i++)
        {
            partOne *= dat[i-1];
            partTwo *= dat[^i];
        }
    }
    public void PartOne(string[] data, out long partOne)
    {
        partOne = data
            .CountBy(e => e, StringComparer.Ordinal)
            .OrderByDescending(e => e.Value)
            .Take(3)
            .Select(e => int.Parse(e.Key))
            .Multiply();
    }
    public void PartTwo(string[] data, out long partTwo)
    {
        partTwo = data
            .CountBy(e => e, StringComparer.Ordinal)
            .OrderBy(e => e.Value)
            .Take(3)
            .Select(e => int.Parse(e.Key))
            .Multiply();
    }
}