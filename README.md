# [Advent of Code](https://adventofcode.com/) Solutions

[![brainmade.org](https://img.shields.io/badge/brainmade.org-FFFFFF?style=plastic&logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHdpZHRoPSIxZW0iIGhlaWdodD0iNzkiIHZpZXdCb3g9IjAgMCA2NyA3OSIgZmlsbD0ibm9uZSI%2BPHBhdGggZmlsbD0iIzAwMCIgZD0iTTUyLjYxMiA3OC43ODJIMjMuMzNhMi41NTkgMi41NTkgMCAwIDEtMi41Ni0yLjU1OHYtNy42NzdoLTcuOTczYTIuNTYgMi41NiAwIDAgMS0yLjU2LTIuNTZWNTUuMzE1bC04LjgyLTQuMzk3YTIuNTU5IDIuNTU5IDAgMCAxLS45ODYtMy43MWw5LjgwNy0xNC43MTR2LTQuMzVDMTAuMjQgMTIuNTk5IDIyLjg0MyAwIDM4LjM4OCAwIDUzLjkzMiAwIDY2LjUzNCAxMi42IDY2LjUzOCAyOC4xNDNjLS42MzIgMjcuODI0LTEwLjc2IDIzLjUxNi0xMS4xOCAzNC4wNDVsLS4xODcgMTQuMDM1YTIuNTkgMi41OSAwIDAgMS0uNzUgMS44MSAyLjU1IDIuNTUgMCAwIDEtMS44MDkuNzVabS0yNi43MjMtNS4xMTdoMjQuMTY0bC4yODYtMTQuNTQyYy0uMjYzLTYuNjU2IDExLjcxNi04LjI0MyAxMS4wOC0zMC43MzQtLjM1OC0xMi43MTMtMTAuMzEzLTIzLjI3MS0yMy4wMzEtMjMuMjcxLTEyLjcxOCAwLTIzLjAyOSAxMC4zMDctMjMuMDMyIDIzLjAyNXY1LjExN2MwIC41MDYtLjE1IDEtLjQzIDEuNDJsLTguNjMgMTIuOTQxIDcuNjQ1IDMuODJhMi41NTkgMi41NTkgMCAwIDEgMS40MTUgMi4yOTF2OS42OTdoNy45NzRhMi41NTkgMi41NTkgMCAwIDEgMi41NiAyLjU1OXY3LjY3N1oiLz48cGF0aCBmaWxsPSIjMDAwIiBkPSJNNDAuMzcyIDU4LjIyMlYzOC45MzRjLjExOCAwIC4yMzcuMDE4LjM1NS4wMTggOS43NjktLjAxMiAxNy4wNS05LjAxMiAxNS4wMjItMTguNTY3YTIuMzY2IDIuMzY2IDAgMCAwLTEuODIxLTEuODIyYy04LjEwNi0xLjczLTE2LjEyMSAzLjI5Mi0xOC4wOTggMTEuMzQxLS4wMjQtLjAyNC0uMDQzLS4wNS0uMDY2LS4wNzNhMTUuMzIzIDE1LjMyMyAwIDAgMC0xNC4wNi00LjE3IDIuMzY1IDIuMzY1IDAgMCAwLTEuODIxIDEuODJjLTIuMDI4IDkuNTU1IDUuMjUyIDE4LjU1NCAxNS4wMiAxOC41NjguMjM2IDAgLjQ5Mi0uMDI4LjczOC0uMDR2MTIuMjEzaDQuNzMxWm0yLjgzOS0zMi4xNDNhMTAuNjQ2IDEwLjY0NiAwIDAgMSA4LjEyNC0zLjEwNmMuMzUgNi4zNC00Ljg4OCAxMS41NzctMTEuMjI4IDExLjIzYTEwLjU4IDEwLjU4IDAgMCAxIDMuMTA0LTguMTI0Wk0yNy40MDMgMzguMTkzYTEwLjYwNyAxMC42MDcgMCAwIDEtMy4xMTgtOC4xMjNjNi4zNDQtLjM1OCAxMS41ODcgNC44ODYgMTEuMjI4IDExLjIzLTMuMDIzLjE2OS01Ljk3My0uOTYxLTguMTEtMy4xMDdaIi8%2BPC9zdmc%2B)](https://brainmade.org/) ![GitHub License](https://img.shields.io/github/license/ktwrd/adventofcode?style=plastic)

> [!IMPORTANT]
> Advent of Code 2026 is currently ongoing.
> Please do not use my solutions to cheat. It defeats the whole point of you participating.

Please do not use my code to get your solution to submit, that defeats the whole point of AoC! Use my code as a learning reference after you've made your own solution.

**If you train any of this code for a large language model (or similar), then you are wavering over your rights and possessions being to be the slave of Kate Ward.**

### 2026

You can run the 2026 solutions in the exact same way as 2025, for example, if you want to run Day 1 for 2026, use the following command;
```bash
cd AdventOfCode.Runner

# with explicit year
dotnet run -- run 1 2026
# ONLY works if 2026 is the current year (and it's December!)
dotnet run -- run 1

# benchmark
dotnet run -c Release -- bench --year 2026

# download input data (session token required in ".aoc-token" in AdventOfCode.Runner folder)
# usage: dotnet run -- download [<day> [<year>]]
dotnet run -- download
```

The input data is also structured exactly the same as 2025. It only scans in the folder;
```
./AdventOfCode.Runner/data/2026/<day>.txt
```

Where you replace `<day>` with the actual day the input is for, like `./AdventOfCode.Runner/data/2026/1.txt`

---

The runner can now also download your challenge input!
This requires a file in the `AdventOfCode.Runner` folder called `.aoc-session`, which contains **your** account session token from Advent of Code. It is only used to download your unique challenge input for the specified year and/or day.
```bash
cd AdventOfCode.Runner
# usage: dotnet run -- download [<day> [<year>]]

# download today's input if it's december and it's before the 26th
dotnet run -- download

# download the input data for the 1st of december for the current year
dotnet run -- download 1

# specify both year and day for downloading the input data
dotnet run -- download 2026 9

# download all the input data!
dotnet run -- download --method=All
```

#### 2026 - Benchmarks

```

BenchmarkDotNet v0.16.0-preview.2, Linux Fedora Linux 44 (KDE Plasma Desktop Edition)
AMD Ryzen 7 7840HS w/ Radeon 780M Graphics 1.10GHz, 1 CPU, 16 logical and 8 physical cores
Memory: 30.64 GB Total, 14.64 GB Available
.NET SDK 11.0.100
  [Host]     : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4


```

Benchmark results for Day 9 are not included due to how much memory it used (30 GiB)

| Type                                   | Method  | Year | Day | Mean               | Error            | StdDev           | Allocated   |
|--------------------------------------- |-------- |----- |---- |-------------------:|-----------------:|-----------------:|------------:|
| **BenchmarkSplit&lt;Day1&gt;**                   | **PartOne** | **2026** | **1**   |        **26,129.9 ns** |        **193.52 ns** |        **181.02 ns** |     **43008 B** |
| BenchmarkWhole&lt;Day1&gt;                   | Solve   | 2026 | 1   |        31,649.2 ns |        306.71 ns |        286.90 ns |     45016 B |
| BenchmarkSplit&lt;Day1&gt;                   | PartTwo | 2026 | 1   |        26,323.0 ns |        218.44 ns |        204.32 ns |     43008 B |
| **BenchmarkSplit&lt;Day2&gt;**                   | **PartOne** | **2026** | **2**   |         **1,820.2 ns** |         **23.56 ns** |         **20.89 ns** |           **-** |
| BenchmarkWhole&lt;Day2&gt;                   | Solve   | 2026 | 2   |         6,440.8 ns |        121.73 ns |        113.86 ns |           - |
| BenchmarkSplit&lt;Day2&gt;                   | PartTwo | 2026 | 2   |         5,197.6 ns |         27.53 ns |         25.75 ns |           - |
| **BenchmarkSplit&lt;Day3&gt;**                   | **PartOne** | **2026** | **3**   |        **39,874.4 ns** |        **184.10 ns** |        **172.21 ns** |           **-** |
| BenchmarkWhole&lt;Day3&gt;                   | Solve   | 2026 | 3   |     5,331,674.1 ns |     12,742.28 ns |     10,640.38 ns |           - |
| BenchmarkSplit&lt;Day3&gt;                   | PartTwo | 2026 | 3   |     5,374,127.8 ns |     23,556.13 ns |     22,034.42 ns |           - |
| **BenchmarkSplit&lt;Day4&gt;**                   | **PartOne** | **2026** | **4**   |        **92,047.3 ns** |        **278.28 ns** |        **246.69 ns** |           **-** |
| BenchmarkWhole&lt;Day4&gt;                   | Solve   | 2026 | 4   |     5,588,783.0 ns |      8,871.61 ns |      7,864.45 ns |     40056 B |
| BenchmarkSplit&lt;Day4&gt;                   | PartTwo | 2026 | 4   |     5,373,648.7 ns |     18,245.84 ns |     16,174.46 ns |     40024 B |
| **BenchmarkSplit&lt;Day5&gt;**                   | **PartOne** | **2026** | **5**   |        **22,110.6 ns** |         **74.29 ns** |         **65.86 ns** |     **17480 B** |
| BenchmarkWhole&lt;Day5&gt;                   | Solve   | 2026 | 5   |     1,462,851.5 ns |      3,014.82 ns |      2,517.51 ns |   1568354 B |
| BenchmarkSplit&lt;Day5&gt;                   | PartTwo | 2026 | 5   |     1,334,581.8 ns |      1,652.12 ns |      1,379.60 ns |   1551986 B |
| **BenchmarkSplit&lt;Day6, Int64, QPoint&gt;**    | **PartOne** | **2026** | **6**   |       **597,301.8 ns** |      **7,906.55 ns** |      **7,395.79 ns** |   **1343356 B** |
| BenchmarkWhole&lt;Day6, Int64, QPoint&gt;    | Solve   | 2026 | 6   |       610,021.7 ns |      8,222.11 ns |      7,690.96 ns |   1434198 B |
| BenchmarkSplit&lt;Day6, Int64, QPoint&gt;    | PartTwo | 2026 | 6   |       610,428.2 ns |      8,003.25 ns |      7,486.25 ns |   1434198 B |
| **BenchmarkSplit&lt;Day7, QLPoint, QLPoint&gt;** | **PartOne** | **2026** | **7**   |    **14,222,940.1 ns** |     **53,174.39 ns** |     **49,739.36 ns** |   **1417297 B** |
| BenchmarkWhole&lt;Day7, QLPoint, QLPoint&gt; | Solve   | 2026 | 7   | 1,254,561,186.2 ns |  3,274,328.19 ns |  7,781,787.96 ns |  20687144 B |
| BenchmarkSplit&lt;Day7, QLPoint, QLPoint&gt; | PartTwo | 2026 | 7   | 3,716,500,625.6 ns | 19,920,527.54 ns | 18,633,673.83 ns |  19544464 B |
| **BenchmarkSplit&lt;Day8, String, String&gt;**   | **PartOne** | **2026** | **8**   |           **448.3 ns** |          **1.11 ns** |          **0.93 ns** |       **160 B** |
| BenchmarkWhole&lt;Day8, String, String&gt;   | Solve   | 2026 | 8   |         1,466.3 ns |          4.03 ns |          3.58 ns |       216 B |
| BenchmarkSplit&lt;Day8, String, String&gt;   | PartTwo | 2026 | 8   |         1,062.0 ns |          1.39 ns |          1.23 ns |       160 B |
| **BenchmarkSplit&lt;Day10&gt;**                  | **PartOne** | **2026** | **10**  |     **1,747,212.8 ns** |      **7,160.81 ns** |      **6,698.22 ns** |   **5936271 B** |
| BenchmarkWhole&lt;Day10&gt;                  | Solve   | 2026 | 10  |   489,508,697.5 ns |  6,595,513.12 ns |  6,169,447.06 ns | 639958496 B |
| BenchmarkSplit&lt;Day10&gt;                  | PartTwo | 2026 | 10  |   480,861,098.2 ns |  8,395,336.83 ns |  7,853,003.28 ns | 638948896 B |
| **BenchmarkSplit&lt;Day11&gt;**                  | **PartOne** | **2026** | **11**  |         **4,065.3 ns** |          **5.37 ns** |          **4.76 ns** |           **-** |
| BenchmarkWhole&lt;Day11&gt;                  | Solve   | 2026 | 11  |    17,259,269.5 ns |    343,761.45 ns |    409,223.59 ns |  40404621 B |
| BenchmarkSplit&lt;Day11&gt;                  | PartTwo | 2026 | 11  |    17,342,044.1 ns |    337,341.64 ns |    315,549.58 ns |  40406183 B |
| **BenchmarkWhole&lt;Day12&gt;**                  | **Solve**   | **2026** | **12**  |    **56,454,220.7 ns** |    **307,968.16 ns** |    **288,073.61 ns** |  **55116216 B** |


### 2025
Requires similar folder structure as 2024, but you can no longer use the `INPUT_PATH` environment variable.

To run a solution, use the `AdventOfCode.Runner` project and run with the following arguments `run <day> <year>`
(like: `dotnet run -- run 3 2025`)

Required Folder Structure in `AdventOfCode.Runner` project.
```
./data/2025/<day>.txt
```

Advent days are declared by putting `AdventAttribute` on a class that implements `IDayHandler`.

#### 2025 - Benchmarks

>[!NOTE]
> Some of these benchmarks have been manually updated and executed on a different machine with a different .NET runtime version.
> These will be updated at some point, and the specs the machine was using will be specified.

Day 10 was not included, since it takes about ~2min to find a solution :/

| Method | Year | Day | Mean          | Error        | StdDev       | Allocated    |
|------- |----- |---- |--------------:|-------------:|-------------:|-------------:|
| Solve  | 2025 | 1   |     346.16 us |     5.967 us |     5.289 us |    127.77 KB |
| Solve  | 2025 | 2   |  64,475.59 us |   788.956 us |   737.990 us | 323920.28 KB |
| Solve  | 2025 | 3   |     236.50 us |     2.667 us |     2.495 us |    121.46 KB |
| Solve  | 2025 | 4   |   8,426.39 us |    85.514 us |    79.990 us |     42.54 KB |
| Solve  | 2025 | 5   |      77.74 us |     1.542 us |     2.445 us |     37.07 KB |
| Solve  | 2025 | 6   |      237.3 us |     4.70 us  |     5.59 us  |    425.69 KB |
| Solve  | 2025 | 7   |      83.11 us |     1.258 us |     1.449 us |    435.55 KB |
| Solve  | 2025 | 8   | 235,341.42 us | 4,613.047 us | 5,998.264 us |  165970.4 KB |
| Solve  | 2025 | 9   | 158,844.63 us | 1,966.628 us | 1,743.364 us |  88283.16 KB |
| Solve  | 2025 | 10  |           N/A |          N/A |          N/A |          N/A |
| Solve  | 2025 | 11  |   2,359.69 us |    20.808 us |    19.464 us |     353.7 KB |
| Solve  | 2025 | 12  |     157.45 us |     1.866 us |     1.745 us |    477.59 KB |

### 2024
Done with C#. Input file location can be defined with the environment variable `INPUT_PATH`, or can be placed in the `data` directory with the filename formatted like `<day>.txt` where `<day>` is replaced with the calender day of the puzzle (e.g; `05.txt` or `5.txt` for day 5).

If a solution hasn't been implemented, then it will say so (but only after the input data has loaded).

### 2022
Done with Node.JS v16.

Input filenames can be found in the code, usually the day, like `04.txt` for Day 4.

Place them in the 2022 folder (like `./2022/04.txt`)

Some scripts have their parts in different files, like Day 3. Take a look at it's code to see what input file it looks for.
