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
#pragma warning disable CS8509 // The switch expression does not handle all possible values of its input type (it is not exhaustive).

namespace AdventOfCode.Y2026;

[Advent(2026, 11)]
public class Day11
    : IDayHandler
    , IDayHandlerSplit
{
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        // partOne = SolveFor(ref data, 2026);
        partOne = SolveForNoAllocation(ref data, 2026);
        partTwo = SolveBackwards(ref data, 2026);
    }

    public void PartOne(string[] data, out long result)
    {
        result = SolveForNoAllocation(ref data, 2026);
    }
    public void PartTwo(string[] data, out long result)
    {
        result = SolveBackwards(ref data, 2026);
    }

    private long SolveForNoAllocation(ref string[] program, long start)
    {
        long accumulator = start;
        for (int i = 0; i < program.Length; i++)
        {
            if (CheckIfShouldSkip(program[i], ref accumulator))
                continue;
            accumulator = EvaluateOperation(program[i], accumulator);
        }
        return accumulator;
    }

    private bool CheckIfShouldSkip(ReadOnlySpan<char> line, ref long accumulator)
    {
        var ix = line.IndexOf('i');
        if (ix == -1) return false;
        var f0 = line.IndexOf(' ', ix + 3);
        var f1 = line.IndexOf(' ', f0 + 1);
        return (byte)line[f0+1] switch
        {
            (byte)'>' => accumulator > long.Parse(line[(f1 + 1)..]),
            (byte)'<' => accumulator < long.Parse(line[(f1 + 1)..]),
            _ => throw new NotImplementedException("ifOp: " + new string(line.Slice(f0 + 1, f1 - f0))),
        } == false;
    }

    private const int ixStart = 5; // index of the first space after the first '='
    private long EvaluateOperation(ReadOnlySpan<char> line, in long accumulator)
    {
        var space0 = line.IndexOf(' ', ixStart + 1);
        var space1 = line.IndexOf(' ', space0 + 1);
        var space2 = line.IndexOf(' ', space1 + 1);
        if (space2 == -1) space2 = line.Length;
        space2 -= 1;
        return line[space0 + 1] switch
        {
            '-' => long.Parse(line.Slice(ixStart + 1, space0 - ixStart)) - accumulator,
            '+' => accumulator + long.Parse(line.Slice(space1 + 1, space2 - space1)),
            _ => throw new InvalidOperationException(),
        };
    }

    private long SolveFor(ref string[] program, long start)
    {
        long accumulator = start;
        foreach (var line in program)
        {
            // split by spaces to more easily work with stuff.
            // could do less allocation by checking indexes
            ReadOnlySpan<string> segments = line.Split(' ');
            
            // statements w/o a filter are always 5 in length, with a filter it's 4
            if (segments.Length == 9)
            {
                // not checking for the leftmost part in the condition since
                // it's always the accumulator.
                if ((byte)segments[7][0] switch
                {
                    (byte)'>' => accumulator > long.Parse(segments[8]),
                    (byte)'<' => accumulator < long.Parse(segments[8]),
                    _ => throw new NotImplementedException("ifOp: " + segments[7]),
                } == false) continue;


                // NOTE if the positions are swapped,
                //      use this code, and comment out the block above;
                /*
                // check for first character, since it'll always be "acc"
                // and i can assume it's that when the first character is "a"
                var condLeft = segments[6][0] == 'a' ? accumulator : long.Parse(segments[6]);
                var condRight = segments[8][0] == 'a' ? accumulator : long.Parse(segments[8]);
                if ((byte)segments[7][0] switch
                {
                    (byte)'>' => condLeft > condRight,
                    (byte)'<' => condLeft < condRight,
                    _ => throw new NotImplementedException("ifOp: " + segments[7]),
                } == false) continue;
                */
            }

            // for people who don't know C#; there's no need to make separate variable
            // to store the new value since it gets modified after the new value is made

            // for addition statements, the accumulator is always on the left
            // for subtraction, it's always on the right
            accumulator = (byte)segments[3][0] switch
            {
                (byte)'+' => accumulator + long.Parse(segments[4]),
                (byte)'-' => long.Parse(segments[2]) - accumulator,
                _ => throw new NotImplementedException("setOp: " + segments[3])
            };

            // NOTE once again, if the positions are somehow swapped,
            //      use this code, and comment out the old code;
            /*
            // once again, the same assumptions are made when checking to use the accumulator value or not
            var segLeft = segments[2][0] == 'a' ? accumulator : long.Parse(segments[2]);
            var segRight = segments[4][0] == 'a' ? accumulator : long.Parse(segments[4]);
            accumulator = (byte)segments[3][0] switch
            {
                (byte)'+' => segLeft + segRight,
                (byte)'-' => segLeft - segRight,
                _ => throw new NotImplementedException("setOp: " + segments[3])
            };
            */
        }
        return accumulator;
    }

    private long SolveBackwards(ref string[] program, long produceTarget)
    {
        var intervals = new List<(long, long)>()
        {
            (produceTarget, produceTarget)
        };
        foreach (ReadOnlySpan<string> line in program.Select(q => q.Split(' ')).Reverse())
        {
            byte ifOpe = 0;
            long ifRight = 0;
            if (line.Length == 9)
            {
                ifOpe = (byte)line[7][0]; // cast char into byte
                ifRight = long.Parse(line[8]);
            }

            var ope = line[3][0];
            var isAdd = ope == '+';
            var equationValue = long.Parse(ope == '+' ? line[4] : line[2]);

            var nextIntervals = new List<(long, long)>();
            foreach (var (left, right) in intervals)
            {
                long prevLeft, prevRight, prevLeftCond, prevRightCond;
                
                prevLeftCond = prevLeft = isAdd ? left - equationValue : equationValue - right;
                prevRightCond = prevRight = isAdd ? right - equationValue : equationValue - left;

                if (ifOpe > 0)
                {
                    prevLeftCond = ifOpe switch
                    {
                        (byte)'<' => prevLeft,
                        (byte)'>' => Math.Max(prevLeft, ifRight + 1)
                    };
                    prevRightCond = ifOpe switch
                    {
                        (byte)'<' => Math.Min(prevRight, ifRight - 1),
                        (byte)'>' => prevRight
                    };
                }

                if (prevLeftCond <= prevRightCond)
                {
                    nextIntervals.Add((prevLeftCond, prevRightCond));
                }

                if (ifOpe != 0)
                {
                    prevLeftCond = ifOpe switch
                    {
                        (byte)'<' => Math.Max(left, ifRight),
                        (byte)'>' => left
                    };
                    prevRightCond = ifOpe switch
                    {
                        (byte)'<' => right,
                        (byte)'>' => Math.Min(right, ifRight)
                    };

                    if (prevLeftCond <= prevRightCond)
                        nextIntervals.Add((prevLeftCond, prevRightCond));
                }
            }
        
            intervals.Clear();
            foreach (var (curLeft, curRight) in nextIntervals.OrderBy(e => e.Item1).ThenBy(e => e.Item2))
            {
                if (intervals.Count < 1)
                {
                    intervals.Add((curLeft, curRight));
                }
                else
                {
                    var lastRight = intervals[^1].Item2;
                    if (curLeft <= lastRight + 1)
                    {
                        intervals[^1] = (
                            intervals[^1].Item1,
                            Math.Max(lastRight, curRight)
                        );
                    }
                    else
                    {
                        intervals.Add((curLeft, curRight));
                    }
                }
            }
        }
    
        return intervals.Sum(q => q.Item2 - q.Item1 + 1);
    }
}
