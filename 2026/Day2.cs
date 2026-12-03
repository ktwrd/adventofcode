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

// NOTE: This was not my first iteration of anything in here.
// The first commit to this file with an actual solution was maybe
//   my 2nd or 3rd pass of optimizations.
[Advent(2026, 2)]
public class Day2
    : IDayHandler
    , IDayHandlerSplit<long, long>
{
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        // the same span is used across both parts of day 2
        // as to reduce memory allocation, and increase performance
        
        // stackalloc was used instead of an array due to;
        //  !zero! pressure on the garbage collector
        //    this includes for allocating it, and cleaning it up!!!!
        //      fast allocation = faster "startup" time before the solving happens
        //  lives on the stack instead of the heap,
        //    which means it's effectively a window of memory (super fast for us)
        // 
        // IF you input is longer than 1024 characters, do this instead; (source: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/stackalloc)
        // Span<int> program = new int[data[0].Length];
        Span<byte> program = stackalloc byte[data[0].Length];

        // program is all the values in the input, but the chars are converted to their integer counterparts
        // r = 0, o = 1, etc...
        for (int i = 0; i < program.Length; i++) program[i] = WaypointIndex[data[0][i]];
        ComputeBoth(program, out partOne, out partTwo);
        // partOne = ComputeProgram(program);
        // partTwo = ComputeP2(program);
    }
    private void ComputeBoth(
        Span<byte> program, out long p1, out long p2)
    {
        p1 = 0;
        p2 = 0;
        int solution;

        // part one is being computed first, since the `program` is going to be updated in part 2
        // to find the longest distances possible
        
        // compute part one, which is just the distance to the next node from the current node
        // current node is then updated to what the next node in the program is
        calcDist:
        // solution is always reset since this is called twice
        solution = 0;

        // compute stuff for finding the distance traveled for the program
        byte current = 0;
        for (int i = 0; i < program.Length; i++)
        {
            solution += CalculateDistanceTo(current, program[i]);
            current = program[i];
        }
        // efficient way to set the solutions (it should never be zero, if it is then wtf lol)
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
        // create a new span of waypoint indexes (see comment in `Run`) to track their reference count
        // being treated like `Dictionary<int, int>`
        //      where the `Key` is the color,
        //      and the `Value` is the reference count
        Span<int> counts = stackalloc int[WaypointsLength];
        foreach (var c in program) counts[c]++;
        for (int i = 0; i < program.Length; i++)
        {
            var p1pc = program[i];
            // make sure current position is the default
            var max = (program[i], 0);
            // iterate through all the possible waypoints,
            // ignore any that we can't re-use (since we can't modify instructions, only reshuffle)
            for (byte x = 0; x < WaypointsLength; x++)
            {
                if (counts[x] < 1) continue;
                var dist = CalculateDistanceTo(0, x);
                // then set the "new" instruction to the furthest one away
                if (dist > max.Item2)
                {
                    max = (x, dist);
                }
            }

            program[i] = max.Item1;
            // "use" up an instance of that color,
            // so further checks don't pluck colors out of thin air
            counts[program[i]]--;
        }
        goto calcDist;
    }
    private static int CalculateDistanceTo(int ci, int ni)
    {
        // only calc if it can be further than the max possible distance
        // (which can only be 6 since "roybgv" repeats forever)
        if (ci == ni) return WaypointsLength;
        if (ni < ci)
        {
            return WaypointsLength - ci - ni;
        }
        return ni - ci;
    }
    private const int WaypointsLength = 6;
    private const string Waypoints = "roygbv";
    // precompute char to index when constructed
    private readonly FrozenDictionary<char, byte> WaypointIndex = Waypoints.ToDictionary(e => e, e => (byte)Waypoints.IndexOf(e)).ToFrozenDictionary();
    
    
    public void PartOne(string[] data, out long result)
    {
        Span<byte> program = stackalloc byte[data[0].Length];
        for (int i = 0; i < program.Length; i++) program[i] = WaypointIndex[data[0][i]];
        result = 0; // distance between hops in program
        int current = 0;
        for (int i = 0; i < program.Length; i++)
        {
            result += CalculateDistanceTo(current, program[i]);
            current = program[i];
        }
    }
    public void PartTwo(string[] data, out long result)
    {
        Span<byte> program = stackalloc byte[data[0].Length];
        for (int i = 0; i < program.Length; i++) program[i] = WaypointIndex[data[0][i]];

        Span<int> counts = stackalloc int[WaypointsLength];
        foreach (var c in program) counts[c]++;
        for (int i = 0; i < program.Length; i++)
        {
            var p1pc = program[i];
            var max = (program[i], 0);
            for (byte x = 0; x < WaypointsLength; x++)
            {
                if (counts[x] < 1) continue;
                var dist = CalculateDistanceTo(0, x);
                if (dist > max.Item2)
                {
                    max = (x, dist);
                }
            }

            program[i] = max.Item1;
            counts[program[i]]--;
        }
        result = 0;
        int current = 0;
        for (int i = 0; i < program.Length; i++)
        {
            result += CalculateDistanceTo(current, program[i]);
            current = program[i];
        }
    }
    
    /*
    // Simplified version of Part 1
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
    // Simplified version of Part 2, but also calls Part 1 at the end to compute the result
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