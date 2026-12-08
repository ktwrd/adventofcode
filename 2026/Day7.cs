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
using MathNet.Numerics.LinearAlgebra;

namespace AdventOfCode.Y2026;

[Advent(2026, 7)]
public class Day7
    : IDayHandler
    , IDayHandler<QLPoint, QLPoint>
    , IDayHandlerSplit<QLPoint, QLPoint>
{
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        partOne = 0;
        partTwo = 0;
        Run(data, out QLPoint p1, out QLPoint p2);
        Console.WriteLine("Part1 = " + p1 );
        Console.WriteLine("Part2 = " + p2 );
    }
    public void Run(string[] data, out QLPoint partOne, out QLPoint partTwo)
    {
        partOne = SolvePartOne(data);
        partTwo = SolvePartTwo(data);
    }

    public void PartOne(string[] data, out QLPoint result)
    {
        result = SolvePartOne(data);
    }
    public void PartTwo(string[] data, out QLPoint result)
    {
        result = SolvePartTwo(data);
    }
    
    private QLPoint SolvePartOne(string[] data)
    {
        var validLines = new HashSet<int>();
        var impossibleLines = new HashSet<int>();
        var queue = new List<Instruction>(data.Length + 10);
        var impossibles = new Dictionary<int, int>();
        var constructed = new Dictionary<string, QLPoint>();
        var idents = new HashSet<string>();
        
        bool has;
        do
        {
            for (int i = 0; i < data.Length; i++)
            {
                if (validLines.Contains(i)) continue;
                if (impossibleLines.Contains(i)) continue;
                ProcessLine(i, data[i], ref queue, ref constructed, ref idents);
            }
            ProcessQueue();
            has = constructed.ContainsKey("SHOVEL");
        } while (!has);
        return constructed["SHOVEL"];
        
        void ProcessQueue()
        {
            while (queue.Count > 0)
            {
                var node = queue[0];
                if (impossibles.TryGetValue(node.Line, out var impossibleCount))
                {
                    if (impossibleCount > 500)
                    {
                        queue.Remove(node);
                        continue;
                    }
                }
                queue.Remove(node);
                if (node is BetweenHint between)
                {
                    if (constructed.TryGetValue(between.Left, out var left) &&
                        constructed.TryGetValue(between.Right, out var right))
                    {
                        var d = new QLPoint(
                            Math.Max(left.X, right.X) - Math.Min(left.X, right.X),
                            Math.Max(left.Y, right.Y) - Math.Min(left.Y, right.Y)
                        );
                        var n = new QLPoint(
                            Math.Min(left.X, right.X) + (d.X == 0 ? 1 : d.X / 2),
                            Math.Min(left.Y, right.Y) + (d.Y == 0 ? 1 : d.Y / 2)
                        );
                        constructed[between.Identifier] = n;
                        validLines.Add(node.Line);
                        // Console.WriteLine($"between proc {between.Identifier} - {n}");
                    }
                    else
                    {
                        var leftNode = queue.FirstOrDefault(q => q.Identifier == between.Left);
                        var rightNode = queue.FirstOrDefault(q => q.Identifier == between.Right);
                        if (leftNode != null && rightNode != null)
                        {
                            queue.Insert(
                                Math.Max(queue.IndexOf(leftNode), queue.IndexOf(rightNode)) + 1,
                                node);
                        }
                        else
                        {
                            // Console.WriteLine("impossible: "+between.Identifier);
                            impossibles.TryAdd(node.Line, 0);
                            impossibles[node.Line]++;
                            if (impossibles[node.Line] > 1000)
                            {
                                impossibleLines.Add(node.Line);
                            }
                        }
                    }
                }
                else if (node is RelativeHint relative)
                {
                    if (constructed.TryGetValue(relative.RelativeTo, out var to))
                    {
                        var n = to + relative.Offset;
                        constructed[relative.Identifier] = n;
                        validLines.Add(node.Line);
                    }
                    else
                    {
                        var refNode = queue.FirstOrDefault(q => q.Identifier == relative.RelativeTo);
                        if (refNode != null)
                        {
                            queue.Insert(queue.IndexOf(refNode) + 1, node);
                        }
                        else
                        {
                            impossibles.TryAdd(node.Line, 0);
                            impossibles[node.Line]++;
                            if (impossibles[node.Line] > 1000)
                            {
                                impossibleLines.Add(node.Line);
                            }
                        }
                    }
                }
            }
        }
    }

    private QLPoint SolvePartTwo(string[] data)
    {
        var hints = new List<Instruction>();
        var constructed = new Dictionary<string, QLPoint>();
        var identifiers = new HashSet<string>();
        for (int i = 0; i < data.Length; i++)
        {
            ProcessLine(i, data[i], ref hints, ref constructed, ref identifiers);
        }
        
        // build tree of connections/neighbours
        var neighbours = new Dictionary<string, HashSet<string>>();
        foreach (var id in identifiers) neighbours[id] = [];
        foreach (var hint in hints)
        {
            if (hint is BetweenHint between)
            {
                Link(between.Identifier, between.Left);
                Link(between.Identifier, between.Right);
            }
            if (hint is RelativeHint relative)
            {
                Link(relative.Identifier, relative.RelativeTo);
            }
        }
        void Link(string one, string two)
        {
            neighbours[one].Add(two);
            neighbours[two].Add(one);
        }

        // only find things related to "X"
        var names = new List<string> { "X" };
        var index = new Dictionary<string, int> { ["X"] = 0 };
        for (int i = 0; i < names.Count; i++)
        {
            foreach (var next in neighbours[names[i]])
            {
                if (index.TryAdd(next, names.Count)) names.Add(next);
            }
        }

        // points we know the known value of, that are somehow referenced by "X"
        var knownPositions = constructed.Where(c => index.ContainsKey(c.Key)).ToList();
        
        // all hints that are referenced by the dependents of "X"
        var relatedHints = hints.Where(h => index.ContainsKey(h.Identifier)).ToList();
        var rows = knownPositions.Count + relatedHints.Count;

        // one row per rule in the input, one column per identifier.
        var processed = Matrix<double>.Build.Dense(rows, names.Count);
        // positions of all the rules in the input. columns are respectively X and Y 
        var rulePos = Matrix<double>.Build.Dense(rows, 2);

        var row = 0;
        // populate all of the known positions
        foreach (var (name, point) in knownPositions)
        {
            // name = (x, y)
            processed[row, index[name]] = 1;
            rulePos[row, 0] = point.X;
            rulePos[row, 1] = point.Y;
            row++;
        }

        foreach (var hint in relatedHints)
        {
            if (hint is RelativeHint relative)
            {
                // name - source = offset
                processed[row, index[relative.Identifier]] = 1;
                processed[row, index[relative.RelativeTo]] = -1;
                rulePos[row, 0] = relative.Offset.X;
                rulePos[row, 1] = relative.Offset.Y;
            }
            else if (hint is BetweenHint between)
            {
                // 2 * name - left - right = 0
                processed[row, index[between.Identifier]] = 2;
                processed[row, index[between.Left]] -= 1;
                processed[row, index[between.Right]] -= 1;
            }

            row++;
        }

        var solution = processed.Svd().Solve(rulePos);
        var x = index["X"];
        return new QLPoint(
            (long)Math.Round(solution[x, 0]),
            (long)Math.Round(solution[x, 1]));
    }

    private void ProcessLine(
        int index,
        string line,
        ref List<Instruction> instructions,
        ref Dictionary<string, QLPoint> constructed,
        ref HashSet<string> identifiers)
    {
        var s = line.Split(' ');
        if (s[2] == "at")
        {
            var p = s.Last().Split(',').Select(int.Parse).ToArray();
            constructed[s[0]] = new QLPoint(
                p[0],
                p[1]
            );
            identifiers.Add(s[0]);
        }
        else if (s[2] == "between")
        {
            var instruction = new BetweenHint(index, s[0], s[3], s[5]);
            identifiers.Add(instruction.Identifier);
            identifiers.Add(instruction.Left);
            identifiers.Add(instruction.Right);
            instructions.Add(instruction);
        }
        else if (s[2][0] == '-' || s[2][0] == '+')
        {
            var q = s[2].Split(',').Select(e => int.Parse(e.TrimStart('+'))).ToArray();
            var offset = new QLPoint(q[0], q[1]);
            var instruction = new RelativeHint(index, s[0], offset, s.Last());
            identifiers.Add(instruction.Identifier);
            identifiers.Add(instruction.RelativeTo);
            instructions.Add(instruction);
        }
    }
    
    public record RelativeHint(int Line, string Identifier, QLPoint Offset, string RelativeTo) : Instruction(Line, Identifier);
    public record BetweenHint(int Line, string Identifier, string Left, string Right) : Instruction(Line, Identifier);
    public record Instruction(int Line, string Identifier);
}
