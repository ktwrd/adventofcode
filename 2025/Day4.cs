using System.Collections;

namespace AdventOfCode.TwentyTwentyFive;

[Advent(2025, 4)]
public class Day4 : IDayHandler
{
    public void Run(string[] contentR, out object partOneS, out object partTwoS)
    {
        var width = contentR[0].Length;
        var height = contentR.Length;
        var memory = new BitArray[height];
        var toDot = new BitArray[height];
        for (int y = 0; y < height; y++)
        {
            memory[y] = new BitArray(width);
            toDot[y] = new BitArray(width);
            for (int x = 0; x < width; x++)
                memory[y][x] = contentR[y][x] == at;
        }
        short partOne = 0;
        short partTwo = 0;
        var anyDeleted = true;
        var doingPartOne = true;
        while (anyDeleted)
        {
            short ac = 0;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (memory[y][x])
                    {
                        byte rollCount = 0;
                        for (int i = 0; i < 9; i++)
                        {
                            if (i == 4) continue;
                            int im = i % 3;
                            var ry = i < 3 ? -1 : i < 6 ? 0 : 1;
                            var py = ry + y;
                            if (py < 0 || py >= height) continue;

                            var rx = im == 0 ? -1 : im == 2 ? 1 : 0;
                            var px = rx + x;
                            if (px < 0 || px >= width) continue;

                            if (memory[py][px]) rollCount++;
                        }
                        if (rollCount < 4)
                        {
                            toDot[y][x] |= true;
                            if (doingPartOne)
                            {
                                partOne++;
                            }
                        }
                    }
                }
            }
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (!toDot[y][x]) continue;
                    memory[y][x] = false;
                    toDot[y][x] = false;
                    ac++;
                }
            }
            anyDeleted = ac > 0;
            partTwo += ac;
            doingPartOne = false;
        }
        partOneS = partOne;
        partTwoS = partTwo;
    }

    private const char at = '@';
    private const char dot = '.';
}