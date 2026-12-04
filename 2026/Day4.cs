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

[Advent(2026, 4)]
public class Day4 : IDayHandler
{
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        partOne = Solve(data);
        partTwo = Solve([string.Join("", data)]);
    }

    private long Solve(string[] data)
    {
        long result = 0;
        for (int i = 0; i < data.Length; i++)
        {
            var line = data[i].ToCharArray();

            for (int pl = 1; pl <= line.Length; pl++)
            {
                var initial = new char[pl];
                Array.Copy(line, 0, initial, 0, pl);
                var works = true;
                for (int x = 0; x < line.Length; x++)
                {
                    if (initial[x % pl] == '?')
                    {
                        initial[x % pl] = line[x];
                    }

                    if (initial[x % pl] != line[x] && line[x] != '?')
                    {
                        works = false;
                        break;
                    }
                }

                if (works)
                {
                    result += pl;
                    break;
                }
            }
        }

        return result;
    }

    private const string BarcodeValues = "roygbv";
}
