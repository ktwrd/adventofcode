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

[Advent(2026, 10)]
public class Day10 : IDayHandler
{
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        var regions = ParseRegions(data);
        
        long x = 1;
        long q = 1;
        var distanceList = new List<FrozenDictionary<QPoint, int>>();
        foreach (var region in regions)
        {
            var (s, distances) = FindBest(region.Grid);
            x *= s;
            Console.WriteLine("P1: " + x);
            distanceList.Add(distances.ToFrozenDictionary());
        }
        partOne = x;
        for (int i = 0; i < regions.Length; i++)
        {
            q *= SolvePartTwo(regions[i].Grid, distanceList[i]);
            Console.WriteLine("P2: " + q);
        }
        partTwo = q;
    }

    public (long Sum, Dictionary<QPoint, int> Distances) FindBest(MazeElement[,] maze)
    {
        var startPoints = new HashSet<QPoint>();
        var shelters = new HashSet<QPoint>();
        for (int x = 0; x < maze.GetLength(0); x++)
        {
            for (int y = 0; y < maze.GetLength(1); y++)
            {
                if (maze[x,y] == MazeElement.Start)
                {
                    startPoints.Add(new QPoint(x, y));
                }
                else if (maze[x, y] == MazeElement.End)
                {
                    shelters.Add(new(x,y));
                }
            }
        }

        long result = 0;
        var distDict = new Dictionary<QPoint, int>();
        foreach (var startPoint in startPoints)
        {
            var queue = new Stack<(QPoint Robot, long Distance)>();
            var seen = new HashSet<QPoint>();
            
            queue.Push((startPoint, 0));
            while (queue.Count > 0)
            {
                var (pos, dist) = queue.Pop();
                seen.Add(pos);
                distDict[pos] = (int)dist;


                if (shelters.Contains(pos))
                {
                    result += dist;
                }

                foreach (var dir in directions)
                {
                    var next = pos + dir;
                    if (maze[next.X, next.Y] != MazeElement.Wall &&
                        !seen.Contains(next))
                    {
                        queue.Push((next, dist + 1));
                    }
                }
            }
        }
    
        return (result, distDict);
    }

    private static void FindSheltersAndStartPoints(
        MazeElement[,] maze,
        out HashSet<QPoint> robots,
        out FrozenSet<QPoint> shelters,
        out FrozenDictionary<QPoint, MazeElement> mazeDict)
    {
        robots = [];
        var shelterSet = new HashSet<QPoint>();
        var wMazeDict = new Dictionary<QPoint, MazeElement>();
        for (int x = 0; x < maze.GetLength(0); x++)
        {
            for (int y = 0; y < maze.GetLength(1); y++)
            {
                var p = new QPoint(x, y);
                if (maze[x, y] == MazeElement.Start) robots.Add(p);
                else if (maze[x, y] == MazeElement.End) shelterSet.Add(p);
                wMazeDict[p] = maze[x,y];
            }
        }
        shelters = shelterSet.ToFrozenSet();
        mazeDict = wMazeDict.ToFrozenDictionary();
    }

    // A*
    private int SolvePartTwo(in MazeElement[,] maze, FrozenDictionary<QPoint, int> distances)
    {
        FindSheltersAndStartPoints(maze, out var _, out var _, out var oMM);
        var robots = oMM.Where(e => e.Value == MazeElement.Start).Select(e => e.Key).ToHashSet();
        var shelters = oMM.Where(e => e.Value == MazeElement.End).Select(e => e.Key).ToHashSet();
        var mazeMap = oMM.Where(e => e.Value != MazeElement.Wall).ToFrozenDictionary(e => e.Key, e => e.Value);

        var heap = new PriorityQueue<HashSet<QPoint>, int>();
        var targetScore = new Dictionary<HashSet<QPoint>, int>(HashSet<QPoint>.CreateSetComparer())
        {
            [robots] = 0
        };
        // var visited = new HashSet<HashSet<QPoint>>(HashSet<QPoint>.CreateSetComparer());
        
        heap.Enqueue(robots, GetMaxDist(robots, distances));
        while (heap.TryDequeue(out var locations, out var _))
        {
            if (locations.SetEquals(shelters)) return targetScore[locations];
            
            foreach (var next in directions.Select(direction => CreateMoves(mazeMap, locations, direction)))
            {
                var nextScore = targetScore[locations] + 1;
                if (nextScore < targetScore.GetValueOrDefault(next, int.MaxValue))
                {
                    targetScore[next] = targetScore[locations] + 1;
                    // if (visited.Add(next))
                    heap.Enqueue(next, targetScore[next] + GetMaxDist(next, distances));
                }
            }
        }
        return -1;
    }
    private static int GetMaxDist(in IEnumerable<QPoint> locations, FrozenDictionary<QPoint, int> distances)
        => locations.Max(a => distances[a]);
    private static HashSet<QPoint> CreateMoves(
        in FrozenDictionary<QPoint, MazeElement> maze,
        in IEnumerable<QPoint> robots,
        QPoint offset)
    {
        var s = new HashSet<QPoint>();
        foreach (var (robot, next) in robots.Select(robot => (robot, new QPoint(robot.X + offset.X, robot.Y + offset.Y))))
        {
            s.Add(maze.GetValueOrDefault(next, MazeElement.Wall) == MazeElement.Wall
                ? robot : next);
        }
        return s;
    }

    private readonly FrozenSet<QPoint> directions = [
        new QPoint( 0,  1),
        new QPoint(-1,  0),
        new QPoint( 0, -1),
        new QPoint( 1,  0),
    ];

    private static void PrintGrid(List<MazeElement>[,] grid)
    {
        var width = grid.GetLength(0);
        var height = grid.GetLength(1);
        
        var table = new Table();
        table.AddColumns([string.Empty, ..Enumerable.Range(0, width).Select(e => e.ToString())]);
        for (int y = 0; y < height; y++)
        {
            var row = new string[width + 1];
            row[0] = y.ToString();
            for (int x = 0; x < width; x++)
            {
                row[x+1] = new string(grid[x, y].Select(e => ElementToChar[e]).ToArray());
            }
            table.AddRow(row);
        }
        AnsiConsole.Write(table);
    }
    private static void PrintGrid(MazeElement[,] grid)
    {
        var width = grid.GetLength(0);
        var height = grid.GetLength(1);
        
        var table = new Table();
        table.AddColumns([string.Empty, ..Enumerable.Range(0, width).Select(e => e.ToString())]);
        for (int y = 0; y < height; y++)
        {
            var row = new string[width + 1];
            row[0] = y.ToString();
            for (int x = 0; x < width; x++)
            {
                row[x+1] = new string([ElementToChar[grid[x, y]]]);
            }
            table.AddRow(row);
        }
        AnsiConsole.Write(table);
    }
    
    private SGrid[] ParseRegions(string[] data)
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
    private SGrid BuildGrid(string[] data)
    {
        var w = data[0].Length;
        var h = data.Length;
        var grid = new MazeElement[w,h];
        var walls = new List<int>();
        for (int x = 0; x < w; x++)
        {
            var wallCount = 0;
            for (int y = 0; y < h; y++)
            {
                grid[x,y] = MazeAction[data[y][x]];
                if (grid[x,y] == MazeElement.Wall) wallCount++;
            }
            if (wallCount == h)
            {
                walls.Add(x);
            }
        }
        return new(grid, walls.Distinct().ToArray());
    }

    public readonly record struct SGrid(MazeElement[,] Grid, int[] WallsXPos);

    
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
