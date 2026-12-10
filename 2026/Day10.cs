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
        partOne = 0;
        partTwo = 0;

        var regions = ParseRegions(data);

        long x = 1;
        foreach (var region in regions)
        {
            x *= FindBest(region.Grid);
        }

        partOne = x;

        partTwo = ProcessPartTwo(ParseForPartTwo(regions[0].Grid));
    }

    public long FindBest(MazeElement[,] maze /* , int[] wallsX */)
    {
        var startPoints = new HashSet<QPoint>();
        var shelters = new HashSet<QPoint>();
        for (int x = 0; x < maze.GetLength(0); x++)
        {
            for (int y = 0; y < maze.GetLength(1); y++)
            {
                if (maze[x,y] == MazeElement.Start)
                {
                    var s = new QPoint(x, y);
                    startPoints.Add(s);
                }
                else if (maze[x, y] == MazeElement.End)
                {
                    shelters.Add(new(x,y));
                }
            }
        }

        long result = 0;
        foreach (var startPoint in startPoints)
        {
            var queue = new Queue<(QPoint Robot, long Distance)>();
            queue.Enqueue((startPoint, 0));
            var seen = new HashSet<QPoint>();
            while (queue.Count > 0)
            {
                var (pos, dist) = queue.Dequeue();
                if (seen.Contains(pos))
                {
                    continue;
                }
                seen.Add(pos);


                if (shelters.Contains(pos))
                {
                    // Console.WriteLine("found: " + pos);
                    result += dist;
                    break;
                }

                var directions = new[]
                {
                    new QPoint(-1,  0),
                    new QPoint( 1,  0),
                    new QPoint( 0,  1),
                    new QPoint( 0, -1),
                };
                foreach (var dir in directions)
                {
                    var next = pos + dir;
                    if (AdventHelper.InsideBounds(maze, next) &&
                        maze[next.X, next.Y] != MazeElement.Wall)
                    {
                        queue.Enqueue((next, dist + 1));
                    }
                }
            }
            // results.Add((seen, bestPath));
        }
    
        return result;
        // return results.Sum(e => e.BestPath.Count);
    }

    private long ProcessPartTwo(List<MazeElement>[,] maze)
    {
        var startPoints = new HashSet<QPoint>();
        var shelters = new HashSet<QPoint>();
        for (int x = 0; x < maze.GetLength(0); x++)
        {
            for (int y = 0; y < maze.GetLength(1); y++)
            {
                if (x == 1 && y == 0)
                foreach (var p in maze[x,y])
                {
                    Console.WriteLine($"{p}: {x} {y}");
                }
                if (maze[x,y].All(q => q == MazeElement.Start))
                {
                    var s = new QPoint(x, y);
                    startPoints.Add(s);
                    Console.WriteLine("Start point: " + s);
                }
                else if (maze[x, y].All(q => q == MazeElement.End))
                {
                    shelters.Add(new(x,y));
                    Console.WriteLine("End point: " + new QPoint(x, y));
                }
            }
        }

        
        long result = 0;
        var queue = new Queue<(QPoint Robot, long Distance)>();
        queue.Enqueue((startPoints.First(), 0));
        var seen = new HashSet<QPoint>();
        while (queue.Count > 0)
        {
            var (pos, dist) = queue.Dequeue();
            if (seen.Contains(pos))
            {
                continue;
            }
            seen.Add(pos);


            if (shelters.Contains(pos))
            {
                result += dist;
                break;
            }

            var directions = new[]
            {
                new QPoint(-1,  0),
                new QPoint( 1,  0),
                new QPoint( 0,  1),
                new QPoint( 0, -1),
            };
            foreach (var dir in directions)
            {
                var next = pos + dir;
                if (AdventHelper.InsideBounds(maze, next) && maze[next.X, next.Y].All(x => x != MazeElement.Wall))
                {
                    queue.Enqueue((next, dist + 1));
                }
            }
        }

        return result;
    }

    private List<MazeElement>[,] ParseForPartTwo(MazeElement[,] maze)
    {
        var wallsX = new List<int>();
        for (int x = 0; x < maze.GetLength(0); x++)
        {
            var count = 0;
            for (int y = 0; y < maze.GetLength(1); y++)
            {
                if (maze[x, y] == MazeElement.Wall)
                {
                    count++;
                }
            }
            if (count == maze.GetLength(1))
            {
                wallsX.Add(x);
            }
        }

        
        PrintGrid(maze);

        var width = wallsX[1];
        var height = maze.GetLength(1);
        var relativeGrids = new List<MazeElement>[width, height];
        for (int x = 0; x < width; x++) for (int y = 0; y < height; y++)
        {
            relativeGrids[x, y] = [];
        }
        
        for (int rx = 0; rx < maze.GetLength(0); rx++)
        {
            var x = rx % width;
            for (int y = 0; y < height; y++)
            {
                relativeGrids[x, y].Add(maze[rx, y]);
            }
        }

        PrintGrid(relativeGrids);


        return relativeGrids;
    }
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
    
    /*
    public (Dictionary<(QPoint position, QPoint direction), long> seen, List<QPoint> bestPath) Find(MazeElement[,] maze)
    {
        var bestScore = long.MaxValue;
        var bestPath = new List<QPoint>();
        var queue = new Queue<(QPoint position, QPoint direction, List<QPoint> path, long score)>();
        queue.Enqueue((_start, new(1, 0), [], 0));

        var seen = new Dictionary<(QPoint position, QPoint direction), long>();
        while (queue.Count > 0)
        {
            var (position, direction, path, score) = queue.Dequeue();
            if (seen.ContainsKey((position, direction)))
            {
                if (seen[(position, direction)] < score)
                {
                    continue;
                }
            }
            
            seen[(position, direction)] = score;

            if (position == _end)
            {
                if (score < bestScore)
                {
                    bestScore = score;
                    bestPath.Clear();
                    bestPath.AddRange(path);
                }
                else if (score == bestScore)
                {
                    bestPath.AddRange(path.Where(e => bestPath.Contains(e) == false));
                }

                continue;
            }
            
            var newpos = new QPoint(position.X + direction.X, position.Y + direction.Y);
            if (AdventHelper.InsideBounds(maze, newpos))
            {
                if (maze[newpos.X, newpos.Y] != MazeElement.Wall)
                {
                    queue.Enqueue((newpos, direction, [..path, position], score + 1));
                }
            }
            
            queue.Enqueue((position, new QPoint(direction.Y, -direction.X), path, score + 1000));
            queue.Enqueue((position, new QPoint(-direction.Y, direction.X), path, score + 1000));
        }

        return (seen, bestPath);
    }
    */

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
