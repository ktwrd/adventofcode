namespace AdventOfCode.TwentyTwentyFive;

[Advent(2025, 11)]
public class Day11 : IDayHandler
{
    public void Run(string[] content, out object partOne, out object partTwo)
    {
        ServerRack[] racks = [..content.Select(e => new ServerRack(e))];
        partOne = SolvePartOne(ref racks);
        partTwo = SolvePartTwo(ref racks);
    }
    public readonly struct QueueItem(string path, ServerRack rack)
    {
        public readonly string Path = path;
        public readonly ServerRack Rack = rack;
    }

    private int SolvePartOne(ref ServerRack[] racks)
    {
        var pathsVisited = new HashSet<string>();
        var queue = new Queue<QueueItem>();
        queue.Enqueue(new(string.Empty, racks.Single(e => KeywordYou.Equals(e.Name))));
        var total = 0;
        while (queue.Count > 0)
        {
            var item = queue.Dequeue();
            if (item.Rack.Outputs.Any(e => e == KeywordOut))
            {
                total++;
                continue;
            }

            var sp = item.Path + item.Rack.Name;
            foreach (var r in racks.Where(e => item.Rack.Outputs.Contains(e.Name)))
            {
                queue.Enqueue(new(sp, r));
            }
        }
        return total;
    }

    private const string KeywordYou = "you";
    private const string KeywordServer = "svr";
    private const string KeywordOut = "out";
    private const string KeywordFft = "fft";
    private const string KeywordDac = "dac";

    private readonly Dictionary<string, long> _p2Dict = [];

    private long SolvePartTwo(
        ref ServerRack[] racks)
    {
        return SolvePartTwo(ref racks, KeywordServer);
    }

    private long SolvePartTwo(
        ref ServerRack[] racks,
        string name,
        bool a = false,
        bool b = false)
    {
        var h = name + a + b;
        if (_p2Dict.TryGetValue(h, out var result))
            return result;

        if (name == KeywordOut)
        {
            return a && b ? 1 : 0;
        }

        var rack = racks.Single(e => e.Name == name);

        result = 0;
        foreach (var output in rack.Outputs)
        {
            result += SolvePartTwo(
                ref racks,
                output, 
                rack.Name == KeywordFft || a, rack.Name == KeywordDac || b);
        }
        _p2Dict[h] = result;
        return result;
    }


    public readonly struct ServerRack
    {
        public ServerRack(string line)
        {
            var i = line.IndexOf(':');
            Name = line[..i];
            Outputs = [..line[(i + 2)..].Split(' ')];
        }
        public readonly string Name;
        public readonly string[] Outputs;
    }
}
