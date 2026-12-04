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

using System.Collections.Frozen;
using System.Text;

namespace AdventOfCode.Y2026;

[Advent(2026, 4)]
public class Day4
    : IDayHandler
    , IDayHandlerSplit
{
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        partOne = Solve(data);
        partTwo = Solve(string.Concat(data));
    }

    public void PartOne(string[] content, out long result)
    {
        result = Solve(content);
    }

    public void PartTwo(string[] content, out long result)
    {
        result = Solve(string.Concat(content));
    }

    private long Solve(params IEnumerable<string> data)
    {
        long result = 0;
        foreach (var line in data)
        {
            for (int pl = 1; pl <= line.Length; pl++)
            {
                ComputeSingle(pl, line, out var doBreak, ref result);
                if (doBreak)
                    break;
            }
        }

        return result;
    }

    private void ComputeSingle(int pl, in string line, out bool doBreak, ref long result)
    {
        doBreak = false;
        // Span<byte> initial = pl >= 1024 ? new byte[pl] : stackalloc byte[pl];
        Span<byte> initial = stackalloc byte[pl];
        for (int a = 0; a < pl; a++) initial[a] = _waypointIndex[line[a]];
        var works = true;
        for (int x = 0; x < line.Length; x++)
        {
            var q = _waypointIndex[line[x]];
            if (initial[x % pl] == 0)
            {
                initial[x % pl] = q;
            }

            if (initial[x % pl] != q && q > 0)
            {
                works = false;
                break;
            }
        }

        if (works)
        {
            result += pl;
            doBreak = true;
        }
    }
    
    private const string Waypoints = "?roygbv";
    private readonly FrozenDictionary<char, byte> _waypointIndex = Waypoints.ToDictionary(e => e, e => (byte)Waypoints.IndexOf(e)).ToFrozenDictionary();

}
