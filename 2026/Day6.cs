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
using System.Runtime.CompilerServices;
using MathNet.Numerics.LinearAlgebra;

namespace AdventOfCode.Y2026;

[Advent(2026, 6, CanReuseInput = true)]
public class Day6
    // : IDayHandler<long, string>
    : IDayHandler
    , IDayHandler<long, QPoint>
    , IDayHandlerSplit<long, QPoint>
{
    #region IDayHandler / IDayHandlerSplit<long, QPoint>
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        partOne = 0;
        partTwo = 0;

        var connections = ParseConnections(ref data);
        var grid = BuildGrid(connections);
        partOne = grid[grid.GetLength(0) / 2,grid.GetLength(1) / 2];
        
        var u = FindPositionOf(ref grid, 2026);
        Console.WriteLine("2026/Day6/Part2: " + u); // generic IDayHandler broken for execution
    }
    public void Run(string[] data, out long partOne, out QPoint partTwo)
    {
        var grid = BuildGrid(ParseConnections(ref data));
        partOne = grid[grid.GetLength(0) / 2,grid.GetLength(1) / 2];
        partTwo = FindPositionOf(ref grid, 2026);
    }

    public void PartOne(string[] data, out long result)
    {
        var grid = BuildGrid(ParseConnections(ref data));
        result = grid[grid.GetLength(0) / 2,grid.GetLength(1) / 2];
    }
    public void PartTwo(string[] data, out QPoint result)
    {
        var grid = BuildGrid(ParseConnections(ref data));
        result = FindPositionOf(ref grid, 2026);
    }
    #endregion

    public static IReadOnlyDictionary<int, int[]> ParseConnections(ref string[] data)
    {
        var connections = new Dictionary<int, HashSet<int>>();
        foreach (var line in data)
        {
            var bi = line.IndexOf('-');
            var s = line.Split(',');
            var l = int.Parse(s[0][..bi]);
            var r = int.Parse(s[0][(bi + 1)..]);

            connections.ValueAddSafe(l, r);
            connections.ValueAddSafe(r, l);
            foreach (var x in s.Skip(1).Select(int.Parse))
            {
                connections[l].Add(x);
                connections.ValueAddSafe(x, l);
            }
        }
        return connections.ToDictionary(e => e.Key, e => e.Value.ToArray()).AsReadOnly();
    }

    private readonly FrozenDictionary<int, QPoint> KnownLights
        = new Dictionary<int, QPoint>()
        {
            { 1, new(47, 30) },
            { 2, new(29, 59) },
            { 3, new(56, 35) }
        }.ToFrozenDictionary();

    private static Matrix<double> Columns(QPoint u, QPoint v) =>
        Matrix<double>.Build.DenseOfRowMajor(2, 2, [ u.X, v.X, u.Y, v.Y ]);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public QPoint FindPositionOf(ref int[,] grid, int targetId) => FindPositionOf(ref grid, targetId, KnownLights);
    public QPoint FindPositionOf(ref int[,] grid, int targetId, IReadOnlyDictionary<int, QPoint> knownLights)
    {
        // key: id
        var pos = new Dictionary<int, QPoint>();
        var gridLength = grid.GetLength(0);
        for (int x = 0; x < gridLength; x++)
        {
            for (int y = 0; y < gridLength; y++)
            {
                pos[grid[x,y]] = new(x, y);
            }
        }

        QPoint q1 = pos[1],         q2 = pos[2],         q3 = pos[3];
        QPoint p1 = knownLights[1], p2 = knownLights[2], p3 = knownLights[3];

        var q = Columns(q2 - q1, q3 - q1);
        var p = Columns(p2 - p1, p3 - p1);
        var rot = (p * q.Inverse()).Map(Math.Round);
        var trans = p1.ToVector() - rot * q1.ToVector();
        return (rot * pos[targetId].ToVector() + trans).ToQPoint();
    }

    private static int FindGridSize(ref IReadOnlyDictionary<int, int[]> connections)
    {
        var size = Convert.ToInt32(Math.Round(Math.Sqrt(connections.Count)));
        while (size * size > connections.Count) size--;
        while ((size + 1) * (size + 1) <= connections.Count) size++;
        if (size * size != connections.Count) throw new InvalidOperationException("graph not square");
        return size;
    }
    public static int[,] BuildGrid(IReadOnlyDictionary<int, int[]> connections)
    {
        // find size
        var size = FindGridSize(ref connections);


        var corners = connections.Where(e => e.Value.Length == 2).Select(e => e.Key).ToArray();
        var distA = FindDistances(ref connections, corners[0]);
        Dictionary<int, int>? distB = null;
        foreach (int c in corners)
        {
            if (distA[c] == size - 1)
            {
                distB = FindDistances(ref connections, c);
                break;
            }
        }
        if (distB == null) throw new InvalidOperationException("distB == null");


        var grid = new int[size,size];

        foreach (int n in connections.Keys)
        {
            int da = distA[n], db = distB[n];
            grid[(da + db - size + 1) / 2,(da - db + size - 1) / 2] = n;
        }
        return grid;
    }

    public static Dictionary<int, int> FindDistances(
        ref IReadOnlyDictionary<int, int[]> connections,
        int start)
    {
        // bfs / dijkstra unweighted
        var distance = new Dictionary<int, int>();
        var queue = new PriorityQueue<int, int>();
        queue.Enqueue(start, 0);
        distance[start] = 0;
        
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (int next in connections[current])
            {
                if (distance.ContainsKey(next)) continue;
                
                distance[next] = distance[current] + 1;
                queue.Enqueue(next, distance[next]);
            }
        }
        return distance;
    }
}
