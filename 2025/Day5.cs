namespace AdventOfCode.TwentyTwentyFive;

[Advent(2025, 5)]
public class Day5 : IDayHandler
{
    public void Run(string[] content, out object partOneS, out object partTwoS)
    {
        var rangeCount = content.IndexOf("");
        var ranges = new RangeItem[rangeCount];
        ushort partOne = 0;
        long partTwo = 0;
        long p2c = -1;

        for (int i = 0; i < content.Length; i++)
        {
            if (i < rangeCount)
            {
                var spl = content[i].Split('-');
                ranges[i % rangeCount] = new(long.Parse(spl[0]), long.Parse(spl[1]));
            }
            if (i == rangeCount)
            {
                ranges = ranges.OrderBy(e => e.Start).ToArray();
            }
            if (i >= rangeCount + 1)
            {
                var v = long.Parse(content[i]);
                for (int x = 0; x < rangeCount; x++)
                {
                    if (v >= ranges[x].Start && v <= ranges[x].End)
                    {
                        partOne++;
                        break;
                    }
                }
            }
        }

        // part 2
        for (int i = 0; i < ranges.Length; i++)
        {
            if (p2c >= ranges[i].Start)
                ranges[i].Start = p2c + 1;
            if (ranges[i].Start <= ranges[i].End)
                partTwo += ranges[i].End - ranges[i].Start + 1;
            if (ranges[i].End > p2c)
                p2c = ranges[i].End;
        }

        partOneS = partOne;
        partTwoS = partTwo;
    }
    internal struct RangeItem(long start, long end)
    {
        public long Start = start;
        public long End = end;
    }
}