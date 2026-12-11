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
using Spectre.Console;

namespace AdventOfCode.Y2026;

[Advent(2026, 10, CanReuseInput = true)]
public class Day10
    : IDayHandler
    , IDayHandlerSplit
{
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        partOne = 1; partTwo = 1;
        foreach (var region in ParseRegions(data))
        {
            partOne *= FindBest(region);
            partTwo *= SolvePartTwo(region);
        }
    }

    public void PartOne(string[] data, out long result)
    {
        result = ParseRegions(data).Select(FindBest).Multiply();
    }
    public void PartTwo(string[] data, out long result)
    {
        result = ParseRegions(data).Select(SolvePartTwo).Multiply();
    }

    public long FindBest(FrozenDictionary<QPoint, MazeElement> maze)
    {
        return maze
            .Where(e => e.Value == MazeElement.Start)
            .Select(e => e.Key)
            .SelectMany(p => CalculateDistance(maze, p)
                                .Where(q => maze[q.Key] == MazeElement.End)
                                .Select(q => q.Value))
            .Sum();
    }

    // A*
    private long SolvePartTwo(FrozenDictionary<QPoint, MazeElement> maze)
    {
        var robots = FindPointsOfNode(maze, MazeElement.Start).ToArray();
        var shelters = FindPointsOfNode(maze, MazeElement.End).ToArray();
        var ourDistances = FindPointsOfNode(maze, MazeElement.End).Select(pos => CalculateDistance(maze, pos)).ToArray();
        
        var heap = new PriorityQueue<BroadcastQueueItem, long>();
        var visited = new HashSet<string>();
        
        heap.Enqueue(new(robots, 0), FindMaxDistance(robots));
        while (heap.Count > 0)
        {
            var (positions, distance) = heap.Dequeue();
            var key = MakeKey(positions);
            if (visited.Contains(key)) continue;
            visited.Add(key);

            // faster version of `if (positions.All(shelters.Contains)) return distance`
            var pc = 0;
            foreach (var p in positions) if (shelters.Contains(p)) pc++;
            if (pc == positions.Length) return distance;
            
            foreach (var direction in directions)
            {
                // only get the next legal position
                var next = positions
                    .Select(pos => maze.GetValueOrDefault(pos + direction, MazeElement.Wall) != MazeElement.Wall ? pos + direction : pos)
                    .ToArray();
                if (!visited.Contains(MakeKey(next)))
                {
                    heap.Enqueue(new(next, distance + 1), distance + 1 + FindMaxDistance(next));
                }
            }
        }
        return -1;

        long FindMaxDistance(QPoint[] points)
        {
            return points.Zip(ourDistances, (r, d) => d.GetValueOrDefault(r, int.MaxValue)).Max();
        }
    }
    private readonly record struct BroadcastQueueItem(QPoint[] Points, int Distance);

    private static string MakeKey(IEnumerable<QPoint> points)
    {
        return string.Concat(points.Select(x => x.X + "," + x.Y + "~"));
    }


    private static IEnumerable<QPoint> FindPointsOfNode(FrozenDictionary<QPoint, MazeElement> map, MazeElement element)
    {
        return map.Where(q => q.Value == element).Select(q => q.Key).OrderBy(p => p.X);
    }

    // calc distance w/ bfs (at least iirc)
    private Dictionary<QPoint, long> CalculateDistance(FrozenDictionary<QPoint, MazeElement> map, QPoint start) {
        var queue = new Queue<DistanceQueueItem>();
        var visited = new HashSet<QPoint>();
        var result = new Dictionary<QPoint, long>();
        queue.Enqueue(new(start, 0));
        while (queue.Count > 0) {
            var (position, dist) = queue.Dequeue();
            if (visited.Contains(position)) continue;
            
            visited.Add(position);
            result[position] = dist;

            foreach (var next in directions.Select(direction => direction + position))
            {
                if (map.GetValueOrDefault(next, MazeElement.Wall) == MazeElement.Wall)
                    continue;
                if (!visited.Contains(next)) {
                    queue.Enqueue(new(next, dist + 1));
                }
            }
        }
        return result;
    }
    private readonly record struct DistanceQueueItem(QPoint Position, int Distance);

    private readonly FrozenSet<QPoint> directions = [
        new QPoint( 0,  1),
        new QPoint(-1,  0),
        new QPoint( 0, -1),
        new QPoint( 1,  0),
    ];
    
    private FrozenDictionary<QPoint, MazeElement>[] ParseRegions(string[] data)
    {
        var rl = new List<string[]>();
        var r = new List<string>();
        for (int i = 0; i < data.Length; i++)
        {
            if (i == data.Length - 1 || string.IsNullOrWhiteSpace(data[i]))
            {
                if (i == data.Length - 1)
                {
                    r.Add(data[i]);
                }
                rl.Add([.. r]);
                r.Clear();
                continue;
            }
            r.Add(data[i]);
        }

        return rl.Select(BuildGrid).ToArray();
    }


    private FrozenDictionary<QPoint, MazeElement> BuildGrid(string[] data)
    {
        var mazeDict = new Dictionary<QPoint, MazeElement>();
        for (int y = 0; y < data.Length; y++) for (int x = 0; x < data[y].Length; x++)
        {
            mazeDict[new(x,y)] = MazeAction[data[y][x]];
        }
        return mazeDict.ToFrozenDictionary();
    }

    
    public static FrozenDictionary<char, MazeElement> MazeAction => new Dictionary<char, MazeElement>()
    {
        ['#'] = MazeElement.Wall,
        ['.'] = MazeElement.Empty,
        ['@'] = MazeElement.Start,
        ['S'] = MazeElement.End,
        ['s'] = MazeElement.End,
    }.ToFrozenDictionary();
    public static FrozenDictionary<MazeElement, char> ElementToChar => new Dictionary<MazeElement, char>()
    {
        [MazeElement.Wall] = '#',
        [MazeElement.Empty] = '.',
        [MazeElement.Start] = '@',
        [MazeElement.End] = 'S'
    }.ToFrozenDictionary();
    public enum MazeElement
    {
        Wall,
        Empty,
        Start,
        End
    }
}
