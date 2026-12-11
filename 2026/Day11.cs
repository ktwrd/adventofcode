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

    private long SolveFor(ref string[] program, long start)
    {
        long accumulator = start;
        foreach (var line in program)
        {
            var split = line.Split(' ');
            var indexIf = split.IndexOf("if", StringComparer.Ordinal);

            if (indexIf != -1)
            {
                // ifLeft is always "acc" in my input...
                // var ifLeft = split[indexIf + 1] == "acc" ? proposed : long.Parse(split[indexIf + 1]);
                var ifRight = split[indexIf + 3] == "acc" ? accumulator : long.Parse(split[indexIf + 3]);

                var cond = split[indexIf + 2][0] switch
                {
                    '>' => accumulator > ifRight,
                    '<' => accumulator < ifRight,
                    _ => throw new NotImplementedException("ifOp: " + split[indexIf + 2]),
                };
                if (!cond) continue;
            }

            var setLeft = split[2] == "acc" ? accumulator : long.Parse(split[2]);
            var setRight = split[4] == "acc" ? accumulator : long.Parse(split[4]);

            accumulator = split[3][0] switch
            {
                '+' => setLeft + setRight,
                '-' => setLeft - setRight,
                _ => throw new NotImplementedException("setOp: " + split[3])
            };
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
            char? ifOpe = null;
            long? ifRight = null;
            if (line.Length == 9)
            {
                ifOpe = line[7][0];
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

                if (ifOpe.HasValue)
                {
                    prevLeftCond = ifOpe.Value switch
                    {
                        '<' => prevLeft,
                        '>' => Math.Max(prevLeft, ifRight!.Value + 1)
                    };
                    prevRightCond = ifOpe.Value switch
                    {
                        '<' => Math.Min(prevRight, ifRight!.Value - 1),
                        '>' => prevRight
                    };
                }

                if (prevLeftCond <= prevRightCond)
                {
                    nextIntervals.Add((prevLeftCond, prevRightCond));
                }



                if (ifOpe.HasValue)
                {
                    prevLeftCond = ifOpe.Value switch
                    {
                        '<' => Math.Max(left, ifRight!.Value),
                        '>' => left
                    };
                    prevRightCond = ifOpe.Value switch
                    {
                        '<' => right,
                        '>' => Math.Min(right, ifRight!.Value)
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
