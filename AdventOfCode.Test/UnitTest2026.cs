using AdventOfCode.Y2026;

namespace AdventOfCode.Test;

public class UnitTest2026
{
    [Test]
    public void Day1()
    {
        var h = new Day1();

        var content = new[]
        {
            "57",
            "57",
            "55",
            "57",
            "76",
            "78",
            "57",
            "45",
            "43",
            "78",
            "43",
            "76",
            "43",
            "78",
            "57",
            "45",
            "57",
            "76",
            "43",
            "43",
            "76"
        };
        
        h.Run(content, out var p1, out var p2);
        
        Assert.That(p1, Is.EqualTo(186276));
        Assert.That(p2, Is.EqualTo(193050));
        
        h.PartOne(content, out var ip1);
        Assert.That(ip1, Is.EqualTo(p1));
        h.PartTwo(content, out var ip2);
        Assert.That(ip2, Is.EqualTo(p2));
    }

    [Test]
    public void Day2()
    {
        var h = new Day2();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(h.CalculateDistanceTo(h.WaypointIndex['r'], h.WaypointIndex['o']), Is.EqualTo(1));
            Assert.That(h.CalculateDistanceTo(h.WaypointIndex['o'], h.WaypointIndex['b']), Is.EqualTo(3));
            Assert.That(h.CalculateDistanceTo(h.WaypointIndex['b'], h.WaypointIndex['b']), Is.EqualTo(6));
            Assert.That(h.CalculateDistanceTo(h.WaypointIndex['b'], h.WaypointIndex['v']), Is.EqualTo(1));
            Assert.That(h.CalculateDistanceTo(h.WaypointIndex['v'], h.WaypointIndex['b']), Is.EqualTo(5));
        }

        long p1;
        long p2;
        
        h.Run(["obbvb"], out p1, out p2);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(p1, Is.EqualTo(16));
            Assert.That(h.GetPartOne("obbvb"), Is.EqualTo(p1));
        }
        
        h.Run(["roygbv"], out p1, out p2);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(p1, Is.EqualTo(11));
            Assert.That(h.GetPartOne("roygbv"), Is.EqualTo(p1));
        }
        
        h.Run(["vbgyor"], out p1, out p2);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(p1, Is.EqualTo(30));
            Assert.That(h.GetPartOne("vbgyor"), Is.EqualTo(p1));
        }
        
        h.Run(["vvvvvv"], out p1, out p2);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(p1, Is.EqualTo(35));
            Assert.That(h.GetPartOne("vvvvvv"), Is.EqualTo(p1));
        }
        
        
        
        
        
        h.Run(["rybryb"], out p1, out p2);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(p2, Is.EqualTo(32));
            Assert.That(h.GetPartTwo("rybryb"), Is.EqualTo(p2));
        }
        
        
        h.Run(["vrvbvg"], out p1, out p2);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(p2, Is.EqualTo(33));
            Assert.That(h.GetPartTwo("vrvbvg"), Is.EqualTo(p2));
        }

        h.Run(["groovyyoyo"], out p1, out p2);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(p2, Is.EqualTo(55));
            Assert.That(h.GetPartTwo("groovyyoyo"), Is.EqualTo(p2));
        }
        
        h.Run(["roygbvroygbvroygbv"], out p1, out p2);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(p2, Is.EqualTo(103));
            Assert.That(h.GetPartTwo("roygbvroygbvroygbv"), Is.EqualTo(p2));
        }
    }

    [Test]
    public void Day3()
    {
        var h = new Day3();
        var t = new string[][][]
        {
            // 1 squares
            [
                [
                    "#...#",
                    ".....",
                    ".....",
                    ".....",
                    "#...#",
                ],
                [
                    ".#..#",
                    ".....",
                    ".....",
                    ".#..#",
                    ".....",
                ],
                [
                    ".....",
                    ".....",
                    ".##..",
                    ".##..",
                    ".....",
                ],
                [
                    "#.###",
                    ".##.#",
                    "##.##",
                    ".#.#.",
                    ".##.#",
                ]
            ],
            
            // 2 squares
            [
                [
                    "#..#",
                    ".##.",
                    ".##.",
                    "#..#",
                ],
                [
                    "#...#",
                    ".....",
                    "..#.#",
                    ".....",
                    "#.#.#",
                ],
                [
                    "#...#..",
                    ".......",
                    "..#...#",
                    ".......",
                    "#...#..",
                    ".......",
                    "..#...#",
                ],
                [
                    ".##..",
                    ".##.#",
                    ".....",
                    "#.##.",
                    "..##.",
                ]
            ],
            
            [
                [
                    "#.#.#",
                    ".....",
                    "#.#.#",
                    ".....",
                    "#.#.#"
                ]
            ],
            
            [[
                "#####",
                "#####",
                "#####",
                "#####",
                "#####",
            ]]
        };

        using (Assert.EnterMultipleScope())
        {
            Assert.That(h.GetPartOne(t[0][0]), Is.EqualTo(1));
            Assert.That(h.GetPartOne(t[0][1]), Is.EqualTo(1));
            Assert.That(h.GetPartOne(t[0][2]), Is.EqualTo(1));
            Assert.That(h.GetPartOne(t[0][3]), Is.EqualTo(1));
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(h.GetPartOne(t[1][0]), Is.EqualTo(2));
            Assert.That(h.GetPartOne(t[1][1]), Is.EqualTo(2));
            Assert.That(h.GetPartOne(t[1][2]), Is.EqualTo(2));
            Assert.That(h.GetPartOne(t[1][3]), Is.EqualTo(2));
        }
        
        Assert.That(h.GetPartOne(t[2][0]), Is.EqualTo(5));
        
        Assert.That(h.GetPartOne(t[3][0]), Is.EqualTo(30));

        var t2 = new string[][][]
        {
            [
                [
                    "#...#",
                    ".....",
                    ".....",
                    ".....",
                    "#...#",
                ],
                [
                    ".#...",
                    "....#",
                    ".....",
                    "#....",
                    "...#.",
                ],
                [
                    "..#..",
                    ".....",
                    "#...#",
                    ".....",
                    "..#..",
                ],
                [
                    "....#..",
                    ".......",
                    "#......",
                    ".......",
                    "......#",
                    ".......",
                    "..#....",
                ]
            ],
            [
                [
                    "#..#..#",
                    ".......",
                    ".......",
                    "#..#..#",
                    ".......",
                    ".......",
                    "#..#..#",
                ],
                [
                    "..#....",
                    "....#..",
                    ".#....#",
                    "...#...",
                    "#....#.",
                    "..#....",
                    "....#..",
                ]
            ],
            [
                [
                    "#.###",
                    ".##.#",
                    "##.##",
                    ".#.#.",
                    ".##.#",
                ]
            ],
            [
                [
                    "#######",
                    "#######",
                    "#######",
                    "#######",
                    "#######",
                    "#######",
                    "#######",
                ]
            ]
        };

        using (Assert.EnterMultipleScope())
        {
            Assert.That(h.GetPartTwo(t2[0][0]), Is.EqualTo(1));
            Assert.That(h.GetPartTwo(t2[0][1]), Is.EqualTo(1));
            Assert.That(h.GetPartTwo(t2[0][2]), Is.EqualTo(1));
            Assert.That(h.GetPartTwo(t2[0][3]), Is.EqualTo(1));
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(h.GetPartTwo(t2[1][0]), Is.EqualTo(6));
            Assert.That(h.GetPartTwo(t2[1][1]), Is.EqualTo(6));
        }
        
        Assert.That(h.GetPartTwo(t2[2][0]), Is.EqualTo(5));
        
        Assert.That(h.GetPartTwo(t2[3][0]), Is.EqualTo(196));
    }

    [Test]
    public void Day4()
    {
        var h = new Day4();
        var d1 = new[]
        {
            "rgbrgbrgbr",
            "?rv",
            "o??v???y",
            "??bg?v??",
            "??b?????",
            "???",
        };
        var d2 = new[]
        {
            "rro??",
            "?g",
            "?g???",
            "??r?????",
            "??g?",
            "??",
            "yy?v?o",
            "???v",
            "b?g??",
            "?y??v?or",
            "????r?o",
            "??",
            "?????",
            "?r??v?r",
        };
        
        h.Run(d1, out var p1, out var _);
        h.Run(d2, out var _, out var p2);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(p1, Is.EqualTo(16));
            Assert.That(h.GetPartOne(d1), Is.EqualTo(p1));
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(p2, Is.EqualTo(16));
            Assert.That(h.GetPartTwo(d2), Is.EqualTo(p2));
        }
    }

    [Test]
    public void Day5()
    {
        var h = new Day5();
        
        const string input1 = "[9] [*9] [/2] [1->9] [oct] [bksp]";
        h.Run([input1], out var p1, out var p2);
        
        using (Assert.EnterMultipleScope())
        {
            Assert.That(p1, Is.EqualTo(4268));
            Assert.That(p2, Is.EqualTo(35332647));
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(h.GetPartOne(input1), Is.EqualTo(p1));
            Assert.That(h.GetPartTwo(input1), Is.EqualTo(p2));
        }
    }

    [Test]
    public void Day6()
    {
        var h = new Day6();
        var input1 = new[]
        {
            "7-8",
            "6-9,8",
            "1-4,6",
            "5-7,6,2",
            "9-2,4",
            "3-1",
            "8-3",
        };

        using (Assert.EnterMultipleScope())
        {
            var grid = Y2026.Day6.BuildGrid(Y2026.Day6.ParseConnections(ref input1));
            Assert.That(grid[grid.GetLength(0) / 2,grid.GetLength(1) / 2], Is.EqualTo(6));
        }
        
        using (Assert.EnterMultipleScope())
        {
            var lights = new Dictionary<int, QPoint>()
            {
                { 1, new QPoint(11,20) },
                { 2, new QPoint(10,22) },
                { 3, new QPoint(12,20) },
            };
            var grid = Y2026.Day6.BuildGrid(Y2026.Day6.ParseConnections(ref input1));
            Assert.That(h.FindPositionOf(ref grid, 7, lights), Is.EqualTo(new QPoint(12, 22)));
        }
    }
    
    [Test]
    public void Day7()
    {
        var input1 = new[]
        {
            "A is at 10606,13707",
            "B is +17,-161 from A",
            "C is -91,+60 from D",
            "E is at 10379,13888",
            "G is +0,-0 from H",
            "SHOVEL is between F and C",
            "F is at 9960,13817",
            "D is between E and B",
        };
        var h = new Day7();
        Assert.That(h.GetPartOne(input1), Is.EqualTo(new QLPoint(10185,13797)));
    }

    [Test]
    public void Day8()
    {
        var input = new[]
        {
            "Seed: abcde",
            "Password start: 60",
            "Password length: 8"
        };

        var h = new Day8();
        Assert.That(h.GetPartOne(input), Is.EqualTo("dceacbed"));
        
        Assert.That(h.GetPartTwo(input), Is.EqualTo("edebcaac"));
    }
}