namespace AdventOfCode.Y2024;

[Advent(2024, 1)]
public class Day1 : IDayHandler
{
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        partOne = partTwo = 0;
        var length = data.Length;
        var dataA = new int[length];
        var dataB = new int[length];
        for (int i = 0; i < length; i++)
        {
            dataA[i] = int.Parse(data[i][..data[i].IndexOf(' ')]);
            dataB[i] = int.Parse(data[i][data[i].LastIndexOf(' ')..]);
        }
        foreach (var i in dataA)
        {
            int c = 0;
            foreach (var j in dataB) if (j == i) c++;
            partTwo += i * c;
        }

        dataA = [..dataA.OrderBy(e => e)];
        dataB = [..dataB.OrderBy(e => e)];

        for (int i = 0; i < length; i++)
        {
            partOne += Math.Abs(dataA[i] - dataB[i]);
        }
    }
    internal readonly record struct DataPair(int A, int B);
}
