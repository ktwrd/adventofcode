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

[Advent(2026, 12, CanReuseInput = true)]
public class Day12 : IDayHandler
{
    public void Run(string[] data, out long partOne, out long partTwo)
    {
        var content = ParseContent(data);
        
        var links = content.ToDictionary(e => e.Key, q => FindMundaneLinks(q.Value.Mundane));
        var levelLinks = new List<Dictionary<char, Dictionary<LinkKey, long>>>
        {
            links
        };
        foreach (var _ in Enumerable.Range(0, 8))
        {
            links = content.ToDictionary(e => e.Key, e => FindRecursiveLinks(e.Value.Recursive, links));
            levelLinks.Add(links);
        }
        
        var workshop = content['T'].Recursive;
        var last = workshop[0].Length - 1;
        var best = FindShortestPaths(
            workshop,
            links,
            [..Enumerable.Range(0, workshop.Length).Select(e => new DoorPosition(new QPoint(0, e), Side.West))]);
        
        partOne = best
            .Where(e => e.Key.Position.X == last && e.Key.Side == Side.East)
            .Min(e => e.Value);
        partTwo = 0;
    }
    
    private static Dictionary<LinkKey, long> FindMundaneLinks(string[] room)
    {
        // NOTE rooms are square
        var last = room[0].Length - 1;
        // dict of the first doors on their side
        // (ex. north side X is first '.' sorted Y asc, east side Y is first '.' sorted X asc, etc...)
        var doors = new KeyValuePair<Side, QPoint>[]
        {
            new(Side.North, new(room[0].IndexOf('.'),  0)),
            new(Side.East,  new(last,                  Enumerable.Range(0, room.Length).Where(y => room[y][^1] == '.').FirstOrDefault(-1))),
            new(Side.South, new(room[^1].IndexOf('.'), last)),
            new(Side.West,  new(0,                     Enumerable.Range(0, room.Length).Where(y => room[y][0] == '.').FirstOrDefault(-1))),
        };

        var links = new Dictionary<(Side From, Side To), long>();
        foreach (var (fromSide, start) in doors)
        {
            var distances = new Dictionary<QPoint, int>()
            {
                [start] = 0
            };
            var queue = new Queue<QPoint>();
            queue.Enqueue(start);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                foreach (var neighbor in directions.Select(q => new QPoint(current.X + q.X, current.Y + q.Y)))
                {
                    if (!WithinBounds(ref room, neighbor)) continue;
                    if (room[neighbor.Y][neighbor.X] != '.') continue;
                    if (distances.ContainsKey(neighbor)) continue;

                    distances[neighbor] = distances[current] + 1;
                    queue.Enqueue(neighbor);
                }
            }

            foreach (var (toSide, end) in doors)
            {
                if (toSide != fromSide && distances.TryGetValue(end, out int value))
                {
                    links[(fromSide, toSide)] = value;
                }
            }
        }
        return links.ToDictionary(e => new LinkKey(e.Key.From, e.Key.To), e => e.Value);
    }

    private static Dictionary<LinkKey, long> FindRecursiveLinks(string[] recursive, Dictionary<char, Dictionary<LinkKey, long>> links)
    {
        // NOTE rooms are square
        var last = recursive[0].Length - 1;
        var center = Convert.ToInt32(Math.Floor(last / 2f));
        var doors = new KeyValuePair<Side, DoorPosition>[]
        {
            new(Side.North, new(new QPoint(center, 0),      Side.North)),
            new(Side.East,  new(new QPoint(last,   center), Side.East)),
            new(Side.South, new(new QPoint(center, last),   Side.South)),
            new(Side.West,  new(new QPoint(0,      center), Side.West)),
        };

        var result = new Dictionary<LinkKey, long>();
        foreach (var (fromSide, start) in doors)
        {
            var best = FindShortestPaths(recursive, links, [ start ]);
            foreach (var (toSide, end) in doors)
            {
                if (toSide != fromSide && best.TryGetValue(end, out long value))
                {
                    result[new(fromSide, toSide)] = value;
                }
            }
        }
        return result;
    }
    private readonly record struct DoorPosition(QPoint Position, Side Side);
    private readonly record struct LinkKey(Side From, Side To);

    private static Dictionary<DoorPosition, long> FindShortestPaths(
        string[] recursive,
        Dictionary<char, Dictionary<LinkKey, long>> links,
        IEnumerable<DoorPosition> starts)
    {
        var queue = new PriorityQueue<(long Priority, QPoint Position, Side Direction), long>();
        foreach (var start in starts) queue.Enqueue((0, start.Position, start.Side), 0);
        
        var best = new Dictionary<DoorPosition, long>();
        while (queue.Count > 0)
        {
            var (cost, pos, side) = queue.Dequeue();
            
            var bestKey = new DoorPosition(pos, side);
            if (best.ContainsKey(bestKey)) continue;
            
            best[bestKey] = cost;

            foreach (var ((fromSide, toSide), distance) in links[recursive[pos.Y][pos.X]])
            {
                if (fromSide == side)
                {
                    var newCost = cost + distance;
                    queue.Enqueue((newCost, pos, toSide), newCost);
                }
            }
            
            var next = Apply(pos, side);
            if (WithinBounds(ref recursive, next) && recursive[next.Y][next.X] != '#')
            {
                var newCost = cost + 1;
                queue.Enqueue((newCost, next, Opposite(side)), newCost);
            }
        }
        return best;
    }
    private static bool WithinBounds(ref string[] content, in QPoint point)
    {
        return point.X >= 0 && point.X < content[0].Length
            && point.Y >= 0 && point.Y < content.Length;
    }
    
    private static readonly FrozenSet<QPoint> directions = [
        new QPoint( 0, -1),
        new QPoint( 1,  0),
        new QPoint( 0,  1),
        new QPoint(-1,  0),
    ];

    private static FrozenDictionary<char, RoomValue> ParseContent(string[] data)
    {
        var joined = string.Join('\n', data);
        var rooms = joined.Split("\n\n\n");
        var result = new Dictionary<char, RoomValue>();
        foreach (var room in rooms)
        {
            var roomName = GetRoomName(room);
            if (roomName == null) continue;
            var a = room.Split("\n\n");
            result[roomName[0]] = new RoomValue(a[1].Split('\n'), a[2].Split('\n'));
        }
        return result.ToFrozenDictionary();
    }
    private static string? GetRoomName(string line)
    {
        // get the single char that is between double-quotes
        // just a faster way to do this; /^Room "([a-zA-Z0-9])":$/
        var qi = line.IndexOf('"', StringComparison.Ordinal);
        if (qi < 0) return null;
        return line[(qi + 1)..line.IndexOf('"', qi + 2, StringComparison.Ordinal)];
    }
    private readonly record struct RoomValue(string[] Recursive, string[] Mundane);
    
    public enum Side : byte
    {
        North,
        East,
        South,
        West
    }
    
    private static QPoint Apply(QPoint point, Side direction)
    {
        return new QPoint(
            direction switch
            {
                Side.East => point.X + 1,
                Side.West => point.X - 1,
                _ => point.X
            },
            direction switch
            {
                Side.North => point.Y - 1,
                Side.South => point.Y + 1,
                _ => point.Y
            }
        );
    }
    
    public static Side Opposite(Side value)
    {
        return value switch
        {
            Side.North => Side.South,
            Side.East  => Side.West,
            Side.South => Side.North,
            Side.West  => Side.East,
            _ => throw new InvalidOperationException("value=" + value)
        };
    }

}
