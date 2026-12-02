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

namespace AdventOfCode.Y2026;

[Advent(2026, 2)]
public class Day2 : IDayHandler
{
    public void Run(string[] data, out object partOne, out object partTwo)
    {
        Span<int> program = stackalloc int[data[0].Length];
        for (int i = 0; i < data[0].Length; i++) program[i] = WaypointIndex[data[0][i]];
        ComputeBoth(program, out int p1, out int p2);
        partOne = p1;
        partTwo = p2;
        // partOne = ComputeProgram(program);
        // partTwo = ComputeP2(program);
    }
    private void ComputeBoth(
        Span<int> program, out int p1, out int p2)
    {
        p1 = 0;
        p2 = 0;
        int solution;
        
        calcDist:
        solution = 0;
        byte current = 0;
        for (int i = 0; i < program.Length; i++)
        {
            solution += CalculateDistanceTo(current, program[i]);
            current = (byte)program[i];
        }
        if (p1 == 0)
        {
            p1 = solution;
            goto calcP2;
        }
        else if (p2 == 0)
        {
            p2 = solution;
            return;
        }

        calcP2:
        Span<int> counts = stackalloc int[WaypointsLength];
        foreach (var c in program) counts[c]++;
        for (int i = 0; i < program.Length; i++)
        {
            var p1pc = program[i];
            var max = DefaultMax;
            for (int x = 0; x < WaypointsLength; x++)
            {
                if (counts[x] < 1) continue;
                var dist = CalculateDistanceTo(0, x);
                if (dist > max.Item2)
                {
                    max = (x, dist);
                }
            }

            if (max.Item1 == ' ')
            {
                program[i] = p1pc;
            }
            else
            {
                program[i] = max.Item1;
            }
            counts[program[i]]--;
        }
        goto calcDist;
    }
    private static readonly (int, int) DefaultMax = (-1, 0);
    private static int CalculateDistanceTo(int ci, int ni)
    {
        var expectedDistance = WaypointsLength;
        if (ci != ni)
        {
            if (ni < ci)
            {
                expectedDistance -= ci - ni;
            }
            else if (ni > ci)
            {
                expectedDistance = ni - ci;
            }
        }
        return expectedDistance;
    }
    private const int WaypointsLength = 6;
    private const string Waypoints = "roygbv";
    private static readonly FrozenDictionary<char, byte> WaypointIndex = Waypoints.ToDictionary(e => e, e => (byte)Waypoints.IndexOf(e)).ToFrozenDictionary();
    /*
    private int ComputeProgram(ReadOnlySpan<int> program)
    {
        int p1 = 0; // distance between hops in program
        int p1current = 0;
        for (int i = 0; i < program.Length; i++)
        {
            p1 += CalculateDistanceTo(p1current, program[i]);
            p1current = program[i];
        }
        return p1;
    }
    private int ComputeP2(Span<int> program)
    {
        Span<int> counts = stackalloc int[WaypointsLength];
        foreach (var c in program) counts[c]++;
        for (int i = 0; i < program.Length; i++)
        {
            var p1pc = program[i];
            var max = (-1, 0);
            for (int x = 0; x < WaypointsLength; x++)
            {
                if (counts[x] < 1) continue;
                var dist = CalculateDistanceTo(0, x);
                if (dist > max.Item2)
                {
                    max = (x, dist);
                }
            }

            if (max.Item1 == ' ')
            {
                program[i] = p1pc;
            }
            else
            {
                program[i] = max.Item1;
            }
            counts[program[i]]--;
        }
        return ComputeProgram(program);
    }
    */
}