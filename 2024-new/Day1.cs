namespace AdventOfCode.Y2024;

[Advent(2024, 1)]
public class Day1 : IDayHandler
{
    public void Run(string[] data, out object partOne, out object partTwo)
    {
        var length = data.Length;
        var dataA = new int[length];
        var dataB = new int[length];
        for (int i = 0; i < length; i++)
        {
            dataA[i] = int.Parse(data[i][..data[i].IndexOf(' ')]);
            dataB[i] = int.Parse(data[i][data[i].LastIndexOf(' ')..]);
        }
        int p2 = 0;
        foreach (var i in dataA)
        {
            int c = 0;
            foreach (var j in dataB) if (j == i) c++;
            p2 += i * c;
        }
        partTwo = p2;

        dataA = [..dataA.OrderBy(e => e)];
        dataB = [..dataB.OrderBy(e => e)];

        int p1 = 0;
        for (int i = 0; i < length; i++)
        {
            p1 += Math.Abs(dataA[i] - dataB[i]);
        }
        partOne = p1;
    }
    internal readonly record struct DataPair(int A, int B);
}
