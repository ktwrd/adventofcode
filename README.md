# [Advent of Code](https://adventofcode.com/) Solutions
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

# specifiy both year and day for downloading the input data
dotnet run -- download 2025 9
```

#### 2026 - Benchmarks

> [!NOTE]
> System specifications and benchmarks may vary wildly depending on what machine I'm using.
> These benchmark results should be consistent by the time AoC 2026 has finished.

| Method | Year | Day | Mean     | Error    | StdDev   | Allocated |
|------- |-----:|----:|---------:|---------:|---------:|----------:|
| Solve  | 2026 | 1   | 49.97 us | 0.209 us | 0.195 us |  50.21 KB |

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
