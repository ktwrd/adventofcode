```

BenchmarkDotNet v0.16.0-preview.2, Linux Fedora Linux 44 (KDE Plasma Desktop Edition)
AMD Ryzen 7 7840HS w/ Radeon 780M Graphics 1.10GHz, 1 CPU, 16 logical and 8 physical cores
Memory: 30.64 GB Total, 11.64 GB Available
.NET SDK 11.0.100
  [Host]     : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4


```
| Method | Year | Day | Mean      | Error     | StdDev    | Allocated |
|------- |----- |---- |----------:|----------:|----------:|----------:|
| **Solve**  | **2026** | **1**   | **32.103 μs** | **0.2834 μs** | **0.2512 μs** |   **45016 B** |
| **Solve**  | **2026** | **2**   |  **6.545 μs** | **0.0425 μs** | **0.0397 μs** |         **-** |
