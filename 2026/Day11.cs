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

[Advent(2026, 11, CanReuseInput = true)]
public class Day11
    : IDayHandler
    , IDayHandlerSplit
{
    #region IDayHandler
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        partOne = SolveFor(ref data, 2026);
        partTwo = SolveBackwards(ref data, 2026);
    }

    public void PartOne(string[] data, out long result)
    {
        result = SolveFor(ref data, 2026);
    }
    public void PartTwo(string[] data, out long result)
    {
        result = SolveBackwards(ref data, 2026);
    }
    #endregion

    private static long SolveFor(ref string[] program, long start)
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

    private const int ixStart = 5; // index of the first space after the first '='
    private static bool CheckIfShouldSkip(ReadOnlySpan<char> line, ref long accumulator)
    {
        var ix = line.IndexOf('i');
        if (ix == -1) return false;
        var f0 = line.IndexOf(' ', ix + 3);
        var f1 = line.IndexOf(' ', f0 + 1);
        return (byte)line[f0+1] switch
        {
            (byte)'>' => accumulator < long.Parse(line[(f1 + 1)..]),
            (byte)'<' => accumulator > long.Parse(line[(f1 + 1)..]),
            _ => throw new NotImplementedException("ifOp: " + new string(line.Slice(f0 + 1, f1 - f0))),
        };
    }

    private static long EvaluateOperation(ReadOnlySpan<char> line, in long accumulator)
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

    private readonly record struct IntervalItem(long Left, long Right);

    private static long SolveBackwards(ref string[] program, long produceTarget)
    {
        var intervals = new List<IntervalItem>()
        {
            new(produceTarget, produceTarget)
        };
        foreach (ReadOnlySpan<char> line in program.Reverse())
        {
            byte ifOpe = 0;
            long ifRight = 0;
            
            var space0 = line.IndexOf(' ', ixStart + 1);
            var space1 = line.IndexOf(' ', space0 + 1);
            var space2 = line.IndexOf(' ', space1 + 1);
            if (space2 == -1) space2 = line.Length;
            space2 -= 1;
            
            var ifIndex = line.IndexOf('i');
            int f0, f1 = -1;
            if (ifIndex != -1)
            {
                f0 = line.IndexOf(' ', ifIndex + 3);
                f1 = line.IndexOf(' ', f0 + 1);
                ifOpe = (byte)line[f0 + 1];
                ifRight = long.Parse(line[(f1 + 1)..]);
            }

            // var ope = line[space0 + 1];
            // var isAdd = ope == '+';
            var equationValue = long.Parse(line[space0 + 1] == '+'
                ? line.Slice(space1 + 1, space2 - space1)
                : line.Slice(ixStart + 1, space0 - ixStart)
            );

            var nextIntervals = new List<IntervalItem>();
            foreach (var (left, right) in intervals)
            {
                // long prevLeft, prevRight, prevLeftCond, prevRightCond;
                long prevLeft, prevRight;
                
                long prevLeftCond = prevLeft = line[space0 + 1] == '+' ? left - equationValue : equationValue - right;
                long prevRightCond = prevRight = line[space0 + 1] == '+' ? right - equationValue : equationValue - left;
                // prevLeftCond = prevLeft = isAdd ? left - equationValue : equationValue - right;
                // prevRightCond = prevRight = isAdd ? right - equationValue : equationValue - left;

                if (ifOpe != 0)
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
                    nextIntervals.Add(new(prevLeftCond, prevRightCond));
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
                        nextIntervals.Add(new(prevLeftCond, prevRightCond));
                }
            }

            intervals.Clear();
            foreach (var (curLeft, curRight) in nextIntervals.OrderBy(e => e.Left))
            {
                if (intervals.Count == 0)
                {
                    intervals.Add(new(curLeft, curRight));
                }
                else
                {
                    var (lastLeft, lastRight) = intervals[^1];
                    if (curLeft <= lastRight + 1)
                    {
                        intervals[^1] = new(
                            lastLeft,
                            Math.Max(lastRight, curRight)
                        );
                    }
                    else
                    {
                        intervals.Add(new(curLeft, curRight));
                    }
                }
            }
        }

        return intervals.Sum(q => q.Right - q.Left + 1);
    }
}
