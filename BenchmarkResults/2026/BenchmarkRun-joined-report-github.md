```

BenchmarkDotNet v0.16.0-preview.2, Linux Fedora Linux 44 (KDE Plasma Desktop Edition)
AMD Ryzen 7 7840HS w/ Radeon 780M Graphics 1.10GHz, 1 CPU, 16 logical and 8 physical cores
Memory: 30.64 GB Total, 22.08 GB Available
.NET SDK 11.0.100
  [Host]     : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4


```
| Type                 | Method  | Year | Day | Mean         | Error      | StdDev     | Allocated |
|--------------------- |-------- |----- |---- |-------------:|-----------:|-----------:|----------:|
| **BenchmarkSplit&lt;Day1&gt;** | **PartOne** | **2026** | **1**   |    **26.574 μs** |  **0.2421 μs** |  **0.2264 μs** |   **59024 B** |
| BenchmarkWhole&lt;Day1&gt; | Solve   | 2026 | 1   |    32.303 μs |  0.4065 μs |  0.3803 μs |   61032 B |
| BenchmarkSplit&lt;Day1&gt; | PartTwo | 2026 | 1   |    26.975 μs |  0.2211 μs |  0.2068 μs |   59024 B |
| **BenchmarkSplit&lt;Day2&gt;** | **PartOne** | **2026** | **2**   |     **1.858 μs** |  **0.0354 μs** |  **0.0364 μs** |      **32 B** |
| BenchmarkWhole&lt;Day2&gt; | Solve   | 2026 | 2   |     6.020 μs |  0.0416 μs |  0.0390 μs |      32 B |
| BenchmarkSplit&lt;Day2&gt; | PartTwo | 2026 | 2   |     5.338 μs |  0.0634 μs |  0.0593 μs |      32 B |
| **BenchmarkSplit&lt;Day3&gt;** | **PartOne** | **2026** | **3**   |    **41.001 μs** |  **0.1171 μs** |  **0.1038 μs** |    **1152 B** |
| BenchmarkWhole&lt;Day3&gt; | Solve   | 2026 | 3   | 5,485.062 μs | 70.9995 μs | 62.9392 μs |    1152 B |
| BenchmarkSplit&lt;Day3&gt; | PartTwo | 2026 | 3   | 5,371.637 μs | 84.8088 μs | 75.1808 μs |    1152 B |
| **BenchmarkSplit&lt;Day4&gt;** | **PartOne** | **2026** | **4**   |    **94.810 μs** |  **0.9022 μs** |  **0.8439 μs** |   **32032 B** |
| BenchmarkWhole&lt;Day4&gt; | Solve   | 2026 | 4   | 5,724.988 μs |  7.9955 μs |  7.0878 μs |   72056 B |
| BenchmarkSplit&lt;Day4&gt; | PartTwo | 2026 | 4   | 5,600.221 μs |  9.5169 μs |  8.4365 μs |   72056 B |
