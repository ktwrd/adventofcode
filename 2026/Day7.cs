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
using System.Runtime.CompilerServices;
using MathNet.Numerics.LinearAlgebra;

namespace AdventOfCode.Y2026;

[Advent(2026, 7, CanReuseInput = true)]
public class Day7
    : IDayHandler
    , IDayHandler<QLPoint, QLPoint>
    , IDayHandlerSplit<QLPoint, QLPoint>
{
    #region IDayHandler
    private const string PartOneID = "SHOVEL";
    private const string PartTwoID = "X";
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        partOne = 0;
        partTwo = 0;
        ProcessData(ref data, out var hints, out var constructed);
        var p1 = SolveFor(
            PartOneID.GetHashCode(),
            hints,
            constructed);
        Console.WriteLine("Part1 = " + p1 );
        var p2 = SolveFor(
            PartTwoID.GetHashCode(),
            hints,
            constructed);
        Console.WriteLine("Part2 = " + p2 );
    }
    public void Run(string[] data, out QLPoint partOne, out QLPoint partTwo)
    {
        ProcessData(ref data, out var hints, out var constructed);
        partOne = SolveFor(
            PartOneID.GetHashCode(),
            hints,
            constructed);
        partTwo = SolveFor(
            PartTwoID.GetHashCode(),
            hints,
            constructed);
    }
    #region IDayHandlerSplit
    public void PartOne(string[] data, out QLPoint result)
    {
        result = SolveFor(data, PartOneID);
    }
    public void PartTwo(string[] data, out QLPoint result)
    {
        result = SolveFor(data, PartTwoID);
    }
    #endregion
    #endregion

    private static void ProcessData(
        ref string[] data,
        out ReadOnlySpan<IHint> hints,
        out IReadOnlyDictionary<int, QLPoint> constructed)
    {
        var hintSet = new HashSet<IHint>();
        var constructedDict = new Dictionary<int, QLPoint>();
        foreach (var line in data)
        {
            ProcessLine(line, ref hintSet, ref constructedDict);
        }
        hints = hintSet.ToArray();
        constructed = constructedDict.AsReadOnly();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static QLPoint SolveFor(
        string[] data,
        string target)
    {
        // index of the target in identifiers. using int instead of string to make stuff FAST
        ProcessData(ref data, out var hints, out var constructed);
        
        return SolveFor(
            target.GetHashCode(),
            hints,
            constructed);
    }
    private static Dictionary<int, ReadOnlyMemory<int>> FindNeighbors(
        ref ReadOnlySpan<IHint> hints)
    {
        var neighbors = new Dictionary<int, HashSet<int>>();
        foreach (var hint in hints)
        {
            neighbors.TryAdd(hint.Identifier, []);
            if (hint is BetweenHint between)
            {
                neighbors.TryAdd(between.Left, []);
                neighbors.TryAdd(between.Right, []);
                Link(between.Identifier, between.Left);
                Link(between.Identifier, between.Right);
            }
            if (hint is RelativeHint relative)
            {
                neighbors.TryAdd(relative.RelativeTo, []);
                Link(relative.Identifier, relative.RelativeTo);
            }
        }
        return neighbors.ToDictionary(e => e.Key, e => new ReadOnlyMemory<int>([.. e.Value]));
        void Link(int one, int two)
        {
            neighbors[one].Add(two);
            neighbors[two].Add(one);
        }
    }
    private static QLPoint SolveFor(
        int targetID,
        ReadOnlySpan<IHint> hints,
        IReadOnlyDictionary<int, QLPoint> constructed)
    {
        // build tree of connections/neighbors
        var neighbors = FindNeighbors(ref hints);

        // only find things related to the target
        var names = new List<int>(100) { targetID };
        var index = new Dictionary<int, int>(100) { { targetID, 0 } };
        for (int i = 0; i < names.Count; i++)
        {
            var q = neighbors[names[i]].Length;
            for (int t = 0; t < q; t++)
            {
                if (index.TryAdd(neighbors[names[i]].Span[t], names.Count))
                {
                    names.Add(neighbors[names[i]].Span[t]);
                }
            }
        }

        // points we know the known value of, that are somehow referenced by the target
        ReadOnlySpan<KeyValuePair<int, QLPoint>> knownPositions = constructed.Where(c => index.ContainsKey(c.Key)).ToArray();
        
        // all hints that are referenced by the dependents of the target
        var relatedHintList = new List<IHint>();
        for (int i = 0; i < hints.Length; i++)
        {
            if (index.ContainsKey(hints[i].Identifier))
            {
                relatedHintList.Add(hints[i]);
            }
        }
        ReadOnlySpan<IHint> relatedHints = relatedHintList.ToArray();
        

        var rows = knownPositions.Length + relatedHints.Length;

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
        var x = index[targetID];
        return new QLPoint(
            Convert.ToInt64(Math.Round(solution[x, 0])),
            Convert.ToInt64(Math.Round(solution[x, 1])));
        
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ProcessLine(
        in string line,
        ref HashSet<IHint> hints,
        ref Dictionary<int, QLPoint> constructed)
    {
        ReadOnlySpan<string> split = line.Split(' ');
        if (split[2][0] == (byte)'a')
        {
            constructed[split[0].GetHashCode()] = ParsePosition(split[^1]);
        }
        else if (split[2][0] == (byte)'b')
        {
            hints.Add(new BetweenHint(
                split[0].GetHashCode(),
                split[3].GetHashCode(),
                split[5].GetHashCode()));
        }
        else if (split[2][0] is '-' or '+')
        {
            hints.Add(new RelativeHint(
                split[0].GetHashCode(),
                ParsePosition(split[2]),
                split[^1].GetHashCode()));
        }
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static QLPoint ParsePosition(in ReadOnlySpan<char> source)
    {
        var i = source.IndexOf(',', EqualityComparer<char>.Default);
        return new QLPoint(
            source[..i][0] == '+'
                ? int.Parse(source[..i][1..], NumberStyles.Integer, NumberFormatInfo.InvariantInfo)
                : int.Parse(source[..i], NumberStyles.Integer, NumberFormatInfo.InvariantInfo),
            source[(i+1)..][0] == '+'
                ? int.Parse(source[(i + 1)..][1..], NumberStyles.Integer, NumberFormatInfo.InvariantInfo)
                : int.Parse(source[(i + 1)..], NumberStyles.Integer, NumberFormatInfo.InvariantInfo));
    }

    public readonly struct RelativeHint(int ident, QLPoint offset, int relativeTo) : IHint
    {
        public int Identifier { get; } = ident;
        public QLPoint Offset { get; } = offset;
        public int RelativeTo { get; } = relativeTo;
    }
    public readonly struct BetweenHint(int ident, int left, int right) : IHint
    {
        public int Identifier { get; } = ident;
        public int Left { get; } = left;
        public int Right { get; } = right;
    }
    public interface IHint
    {
        int Identifier { get; }
    }
}
