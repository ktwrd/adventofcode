```

BenchmarkDotNet v0.16.0-preview.2, Linux Fedora Linux 44 (KDE Plasma Desktop Edition)
AMD Ryzen 7 7840HS w/ Radeon 780M Graphics 1.10GHz, 1 CPU, 16 logical and 8 physical cores
Memory: 30.64 GB Total, 14.64 GB Available
.NET SDK 11.0.100
  [Host]     : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4


```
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
