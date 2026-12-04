# AOC Shared/Runner Changelog

## 2026/12/04

**Runner**
- Move some logic outside of `Program.cs`
- Increase stack size to 16MB

**Unit Tests**
- Add GitHub Actions Workflow to run on push.

**2026 Solutions**
- Add unit tests
- Add solution for Day 4
- Fix solution for Day 2/3

## 2026/12/03

**Shared & Runner**
- Add support for benchmarks splitting processing into P1/P2.
- Clone input data when running to prevent invalid solutions after first benchmark.

**2026 Solutions**
- Implement split P1/P2 solution for P2
- Add Day 3

## 2026/12/02
**Runner**
- Add support in the `download` command to download today's input, every input for this year, or all the inputs for all the solutions supported by the C# runner.

**Shared**
- `AdventHandler.AdventRegisteredType`: Make property `DistinctIdentifier` public
- Use `long` as the output type in `IDayHandler.Run()`
  - Solutions for 2026, 2025 and 2024-new were also updated to support this.

**2026 Solutions**
- Add Day 2

## 2026/12/01
**Runner**
- Add `download` command, to fetch user input for a puzzle.
- Add `newfile` command, to create a new file for generating a day handler.

**Shared**
- Update package `BenchmarkDotNet` to `0.16.0-preview.2`
- Updated package `System.CommandLine` to `3.0.0`
- Add `net11.0` to Target Frameworks
- On .NET 11 or later, equality tolerances are used when checking if floating-point values equal eachother.
  The threshold is configured in `AdventGlobals.DoubleEqualityTolerance` 
  This affects the following properties/methods;
  - `QDEdge.IsHorizontal`
  - `QDEdge.Start`
  - `QDEdge.End`
  - `QDPoint.ValueEquals(QDPoint?, QDPoint?)`
  - `QDPoint.ValueEquals(QDPoint?, QPoint?)`
  - `QDRectangle.ValueEquals(QDRectangle?, QDRectangle)`

## 2026/10/26
**2025 Solutions**
- Target .NET 11 

**Runner**
- Target .NET 11

**Shared**
- Update package `BenchmarkDotNet` to `0.16.0-nightly.20261026.660`
- Update package `CSharpFunctionalExtensions` to `3.7.0`
- Update package `JetBrains.Annotations` to `2026.2.0`
- Update package `System.CommandLine` to `2.0.14`
