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

// TODO this is all SHIT code and kinda hard to understand without multiple reads.
// TODO this should be rewritten & utilize newly created helper classes for grids to make this less SHIT!!!
[Advent(2026, 9, CanReuseInput = true)]
public class Day9 : IDayHandler
{
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        partOne = 0;
        partTwo = 0;

        int w = data[0].Length, h = data.Length;
        
        // parse into a dict and make initial options
        var size = new QPoint(w, h);
        var options = new Dictionary<QPoint, char[]>();
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                // set the possible cells for that position.
                // only check indeterminate cells bcuz that's all we care about
                options[new QPoint(x, y)] = data[y][x] == '.' ? [.. _shapes.Keys] : [data[y][x]];
            }
        }
        
        PruneUntilStable(options, size);
        
        // cell marked as solved when one shape is left
        // if not, keep it as damaged
        var grid = new char[h][];
        for (int y = 0; y < h; y++)
        {
            var line = new char[w];
            for (int x = 0; x < w; x++)
            {
                var pos = new QPoint(x, y);
                line[x] = options[pos].Length == 1 ? options[pos][0] : '.';
            }
            grid[y] = line;
        }
        partOne = CalculateTimeToPrint(grid);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                // set the possible cells for that position.
                // only check indeterminate cells bcuz that's all we care about
                options[new QPoint(x, y)] = data[y][x] == '.' ? [.. _shapes.Keys] : [data[y][x]];
            }
        }
        var repaired = SolveSingleLoop(options, size);
        if (repaired == null) throw new InvalidOperationException("p2 result is null?");
        partTwo = CalculateTimeToPrint(repaired);
    }

    private long CalculateTimeToPrint(char[][] grid)
    {
        long r = 0;
        for (int y = 0; y < grid.Length; y++)
        {
            for (int x = 0; x < grid[0].Length; x++)
            {
                var fx = 1 + (long)y + (x * 1000);
                if (_printTime.TryGetValue(grid[y][x], out var d))
                {
                    r += d * fx;
                }
            }
        }
        return r;
    }
    
    /// <summary>
    /// checks if any of the possible options can "fit" the shape provided
    /// </summary>
    private bool IsValidForShape(Dictionary<QPoint, char[]> options, QPoint check, char shape, QPoint size)
    {
        int height = size.Y, width = size.X;
        for (int dir = 0; dir < 4; dir++)
        {
            var wants = Connects(shape, dir);
            var next = check + _directions[dir];
            if (next.Y < 0 || next.Y >= height || next.X < 0 || next.X >= width)
            {
                if (wants) return false;
                continue;
            }

            var opposite = dir ^ 1;
            if (options[next].All(t => Connects(t, opposite) != wants))
                return false;
        }
        return true;
    }
    
    /// <summary>
    /// prunes impossible circuit shapes until it's valid.
    /// return `false` if any cell runs out of options of what it could be.
    /// </summary>
    private bool PruneUntilStable(Dictionary<QPoint, char[]> options, QPoint size)
    {
        int height = size.Y, width = size.X;
        bool changed;
        do
        {
            changed = false;
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                var pos = new QPoint(x, y);
                var current = options[pos];
                var next = current.Where(s => IsValidForShape(options, pos, s, size)).ToArray();
                if (next.Length == 0) return false; // ensure double-checking on dead branches
                if (next.Length != current.Length)
                {
                    changed = true;
                    options[pos] = next;
                }
            }
        } while (changed);
        return true;
    }
    
    private static Dictionary<QPoint, char[]> Clone(Dictionary<QPoint, char[]> src)
    {
        var r = new Dictionary<QPoint, char[]>(src.Count);
        foreach (var p in src)
        {
            r[p.Key] = (char[])p.Value.Clone();
        }

        return r;
    }
    
    /// <summary>
    /// (only used for pt2) decides every remaining unknown cell to form one big closed loop
    /// only returns null when somehow impossible
    /// </summary>
    private char[][]? SolveSingleLoop(Dictionary<QPoint, char[]> propagated, QPoint size)
    {
        int height = size.Y, width = size.X;
        var options = Clone(propagated);

        // all real cells must be part of the loop!
        long total = 0;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                if (!IsBlank(options[new QPoint(x,y)])) total++;

        var solved = Search(options, total, size);
        if (solved is null) return null;

        // then populate the grid from the 0th option for every point (which will always happen when solved isn't null)
        var grid = new char[height][];
        for (int y = 0; y < height; y++)
        {
            grid[y] = new char[width];
            for (int x = 0; x < width; x++)
            {
                grid[y][x] = solved[new QPoint(x, y)][0];
            }
        }
        return grid;
    }

    private bool IsBlank(char[] set) => set.Length == 1 && !_shapes.ContainsKey(set[0]);

    /// <summary>
    /// recursively search for the largest allowed shape that's one big loop
    /// </summary>
    private Dictionary<QPoint, char[]>? Search(Dictionary<QPoint, char[]> options, long total, QPoint size)
    {
        if (!PruneUntilStable(options, size) || IsClosedShortLoop(options, total, size))
            return null;

        int rows = size.Y, cols = size.X;

        // pick an unknown cell with the least amount of shapes left
        var best = int.MaxValue;
        var bestPoint = new QPoint(-1, -1);
        for (int y = 0; y < rows; y++)
        for (int x = 0; x < cols; x++)
        {
            var p = new QPoint(x, y);
            var n = options[p].Length;
            if (n <= 1 || n >= best) continue;
            
            best = n;
            bestPoint = p;
        }

        // no more closed loops, and we've rejected any smaller loops
        if (bestPoint.X < 0) return options;

        // recursively find anything bigger
        // (the least amount of damaged nodes while still being valid)
        foreach (var shape in options[bestPoint])
        {
            var branch = new Dictionary<QPoint, char[]>(options)
            {
                [bestPoint] = [shape]
            };
            var result = Search(branch, total, size);
            if (result is not null) return result;
        }
        return null;
    }

    /// <summary>
    /// check if the decided options already form a singular loop that doesn't cover all possible nodes
    /// uses a union find over edges between decided nodes. (decided by looping through all points and directions
    /// to then check if it has looped back to something it's already been seen)
    /// </summary>
    private bool IsClosedShortLoop(Dictionary<QPoint, char[]> options, long total, QPoint qSize)
    {
        int height = qSize.Y, width = qSize.X;
        var parent = new int[height * width];
        var size = new int[height * width];
        for (int i = 0; i < parent.Length; i++)
        {
            parent[i] = i;
            size[i] = 1;
        }

        // only check cells below and to the right
        ReadOnlySpan<int> checkDirections = [1, 3];

        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            var point = new QPoint(x, y);
            if (options[point].Length != 1) continue;
            var shape = options[point][0];

            foreach (var dir in checkDirections)
            {
                if (!Connects(shape, dir)) continue;
                var next = new QPoint(x, y) + _directions[dir];
                if (next.Y >= height || next.X >= width || options[next].Length != 1) continue;

                int a = FindParent(y * width + x), b = FindParent(next.Y * width + next.X);
                if (a == b)
                {
                    if (size[a] != total) return true; // closed a loop that isn't the whole board
                }
                else
                {
                    parent[a] = b;
                    size[b] += size[a];
                }
            }
        }
        return false;

        int FindParent(int x)
        {
            while (parent[x] != x) { parent[x] = parent[parent[x]]; x = parent[x]; }
            return x;
        }
    }

    private readonly FrozenDictionary<char, int> _printTime = new Dictionary<char, int>()
    {
        ['|'] = 2,
        ['-'] = 3,
        ['F'] = 5,
        ['7'] = 7,
        ['L'] = 11,
        ['J'] = 13
    }.ToFrozenDictionary();
    
    
    // can the tile provided actually connect to anything?
    // ALWAYS false when `#` or `.`
    private bool Connects(char tile, int dir) => tile != '#' && tile != '.' && _shapes.TryGetValue(tile, out var d) && d.Contains(dir);
    private readonly FrozenDictionary<char, int[]> _shapes = new Dictionary<char, int[]>
    {
        ['|'] = [0, 1],
        ['-'] = [2, 3],
        ['F'] = [1, 3],
        ['7'] = [1, 2],
        ['L'] = [0, 3],
        ['J'] = [0, 2],
    }.ToFrozenDictionary();
    
    private readonly QPoint[] _directions =
    [
        new(0, -1), // up
        new(0,  1), // down
        new(-1, 0), // left
        new( 1, 0), // right
    ];
}
