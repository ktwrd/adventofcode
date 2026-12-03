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
namespace AdventOfCode.Y2026;

[Advent(2026, 3)]
public class Day3
    : IDayHandler
    , IDayHandlerSplit<long, long>
{
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        partOne = 0;
        partTwo = 0;

        var w = data[0].Length;
        var h = data.Length;
        for (int x = 0; x < w - 1; x++)
        for (int y = 0; y < h - 1; y++)
        {
            if (data[y][x] != '#') continue;
            
            var maxSize = Math.Min(w - x, h - y);
            for (int size = 1; size < maxSize; size++)
            {
                if (data[y + size][x + size] == '#' &&
                    data[y       ][x + size] == '#' &&
                    data[y + size][x       ] == '#')
                {
                    partOne += 1;
                }
            }
            
            for (int offsetX = 1; offsetX < w - x; offsetX++)
            for (int offsetY = 0; offsetY < h - y; offsetY++)
            {
                if (data[y + offsetY][x + offsetX] != '#') continue;
                
                if (x - offsetY            < 0 || y + offsetX >= h) continue;
                if (x - offsetX - offsetY >= w || y + offsetX + offsetY >= h) continue;

                if (data[y + offsetX          ][x - offsetY          ] != '#') continue;
                if (data[y + offsetX + offsetY][x + offsetX - offsetY] != '#') continue;

                partTwo += 1;
            }
        }
    }
    public void PartOne(string[] data, out long partOne)
    {
        partOne = 0;

        var w = data[0].Length;
        var h = data.Length;
        for (int x = 0; x < w - 1; x++)
        for (int y = 0; y < h - 1; y++)
        {
            if (data[y][x] != '#') continue;
            
            var maxSize = Math.Min(w - x, h - y);
            for (int size = 1; size < maxSize; size++)
            {
                if (data[y + size][x + size] == '#' &&
                    data[y       ][x + size] == '#' &&
                    data[y + size][x       ] == '#')
                {
                    partOne += 1;
                }
            }
        }
    }
    public void PartTwo(string[] data, out long partTwo)
    {
        partTwo = 0;
        var w = data[0].Length;
        var h = data.Length;
        for (int x = 0; x < w - 1; x++)
        for (int y = 0; y < h - 1; y++)
        {
            if (data[y][x] != '#') continue;
            
            for (int offsetX = 1; offsetX < w - x; offsetX++)
            for (int offsetY = 0; offsetY < h - y; offsetY++)
            {
                if (data[y + offsetY][x + offsetX] != '#') continue;
                
                if (x - offsetY            < 0 || y + offsetX >= h) continue;
                if (x - offsetX - offsetY >= w || y + offsetX + offsetY >= h) continue;

                if (data[y + offsetX          ][x - offsetY          ] != '#') continue;
                if (data[y + offsetX + offsetY][x + offsetX - offsetY] != '#') continue;

                partTwo += 1;
            }
        }
    }
}
