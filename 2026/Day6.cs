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

[Advent(2026, 6)]
public class Day6
    // : IDayHandler<long, string>
    : IDayHandler
    , IDayHandlerSplit<long, QPoint>
{
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        partOne = 0;
        partTwo = 0;

        var connections = ParseConnections(ref data);
        var grid = BuildGrid(connections);
        partOne = grid[grid[0].Length / 2][grid.Length / 2];
        
        var u = FindPositionOf(ref grid, 2026);
        Console.WriteLine("2026/Day6/Part2: " + u); // generic IDayHandler broken for execution
        // partTwo = u.ToString();
    }

    public void PartOne(string[] data, out long result)
    {
        var connections = ParseConnections(ref data);
        var grid = BuildGrid(connections);
        result = grid[grid[0].Length / 2][grid.Length / 2];
    }
    public void PartTwo(string[] data, out QPoint result)
    {
        var connections = ParseConnections(ref data);
        var grid = BuildGrid(connections);
        result = FindPositionOf(ref grid, 2026);
    }

    private Dictionary<int, HashSet<int>> ParseConnections(ref string[] data)
    {
        var connections = new Dictionary<int, HashSet<int>>();
        foreach (var line in data)
        {
            var s = line.Split(',');
            var lr = s[0].Split('-');
            var (l, r) = (int.Parse(lr[0]), int.Parse(lr[1]));
            connections.TryAdd(l, []);
            connections.TryAdd(r, []);
            connections[l].Add(r);
            connections[r].Add(l);
            foreach (var x in s.Skip(1).Select(int.Parse))
            {
                connections.TryAdd(x, []);
                connections[l].Add(x);
                connections[x].Add(l);
            }
        }
        return connections;
    }

    private readonly FrozenDictionary<int, QPoint> KnownLights
        = new Dictionary<int, QPoint>()
        {
            { 1, new(47, 30) },
            { 2, new(29, 59) },
            { 3, new(56, 35) }
        }.ToFrozenDictionary();


    private QPoint FindPositionOf(ref int[][] grid, int targetId)
    {
        var pos = new Dictionary<int, QPoint>();
        for (int r = 0; r < grid.Length; r++)
            for (int c = 0; c < grid[r].Length; c++)
                pos[grid[r][c]] = new(r, c);

        var q = ToColumns(pos[2] - pos[1], pos[3] - pos[1]);
        var p = ToColumns(KnownLights[2]  - KnownLights[1],  KnownLights[3]  - KnownLights[1]);
        var rot = RightDivide(p, q);
        var trans = KnownLights[1] - ApplyMatrix(rot, pos[1]);
        return ApplyMatrix(rot, pos[targetId]) + trans;
    }

    private static int[][] BuildGrid(Dictionary<int, HashSet<int>> connections)
    {
        int size = Convert.ToInt32(Math.Round(Math.Sqrt(connections.Count)));
        while (size * size > connections.Count) size--;
        while ((size + 1) * (size + 1) <= connections.Count) size++;
        if (size * size != connections.Count)
            throw new InvalidOperationException("graph not square");

        var corners = connections.Where(e => e.Value.Count == 2).Select(e => e.Key).ToArray();

        var distA = FindDistances(connections, corners[0]);
        Dictionary<int, int>? topEdge = null;
        foreach (int c in corners)
        {
            if (distA[c] == size - 1)
            {
                topEdge = FindDistances(connections, c);
                break;
            }
        }
        if (topEdge == null) throw new InvalidOperationException("topEdge == null");

        var grid = new int[size][];
        for (int i = 0; i < size; i++) grid[i] = new int[size];

        foreach (int n in connections.Keys)
        {
            int da = distA[n], db = topEdge[n];
            grid[(da + db - size + 1) / 2][(da - db + size - 1) / 2] = n;
        }
        return grid;
    }

    private static Dictionary<int, int> FindDistances(Dictionary<int, HashSet<int>> connections, int start)
    {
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

    private static int[][] Multiply(int[][] left, int[][] right)
    {
        var result = new int[left.Length][];
        for (int i = 0; i < left.Length; i++)
        {
            result[i] = new int[right[0].Length];
            for (int j = 0; j < right[0].Length; j++)
            {
                for (int k = 0; k < right.Length; k++)
                {
                    result[i][j] += left[i][k] * right[k][j];
                }
            }
        }
        return result;
    }

    private static int[][] ToColumns(QPoint u, QPoint v)
        => [
            [u.X, v.X],
            [u.Y, v.Y],
        ];

    private static QPoint ApplyMatrix(int[][] matrix, QPoint vector)
    {
        var r = Multiply(matrix, [[vector.X], [vector.Y]]);
        return new QPoint(r[0][0], r[1][0]);
    }

    private static int[][] RightDivide(int[][] p, int[][] q)
    {
        int a = q[0][0], b = q[0][1], c = q[1][0], d = q[1][1];
        int det = a * d - b * c;
        var adj = new int[][]
        {
            [d, -b],
            [-c, a],
        };
        var prod = Multiply(p, adj);
        var result = new int[prod.Length][];
        for (int i = 0; i < prod.Length; i++)
        {
            result[i] = new int[prod[i].Length];
            for (int j = 0; j < prod[i].Length; j++)
                result[i][j] = Convert.ToInt32(Math.Floor(prod[i][j] / (float)det));
        }
        return result;
    }
}
