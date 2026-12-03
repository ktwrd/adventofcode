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
using System.Reflection;
using BenchmarkDotNet.Attributes;
// ReSharper disable UnusedAutoPropertyAccessor.Global

namespace AdventOfCode.Runner;

/// <remarks>
/// god. I hate that having this in the target assembly is the easiest way to
/// use benchmarkdotnet without rewriting everything.
/// </remarks>
[MemoryDiagnoser(false)]
public class AdventBenchmarkRunner<TAdvent>
    where TAdvent : IDayHandler, new()
{
    private readonly TAdvent _puzzle = new();
    private string[] _rawInput = [];

    [GlobalSetup]
    public void Setup()
    {
        var adventHandler = AdventHandler.CreateDefault();
        var attribute = typeof(TAdvent).GetCustomAttribute<AdventAttribute>()!;
        var type = new AdventHandler.AdventRegisteredType(
            typeof(TAdvent),
            attribute ?? throw new InvalidOperationException($"Could not find AdventAttribute on {typeof(TAdvent)}"));
        _rawInput = adventHandler.GetData(ref type);
    }

    [Benchmark]
    public (long, long) Solve()
    {
        _puzzle.Run(_rawInput, out var p1, out var p2);
        return (p1, p2);
    }
}
public class AdventBenchmarkRunnerForSplit<TAdvent>
    : AdventBenchmarkRunnerForSplit<TAdvent, long, long>
    where TAdvent : IDayHandlerSplit, new()
{
}
public class AdventBenchmarkRunnerForSplit<TAdvent, TP1, TP2>
    where TAdvent : IDayHandlerSplit<TP1, TP2>, new()
{
    private readonly TAdvent _puzzle = new();
    private string[] _rawInput = [];
    private AdventHandler _adventHandler = null!;
    
    [GlobalSetup]
    public void Setup()
    {
        _adventHandler = AdventHandler.CreateDefault();
        var attribute = typeof(TAdvent).GetCustomAttribute<AdventAttribute>()!;
        var type = new AdventHandler.AdventRegisteredType(
            typeof(TAdvent),
            attribute ?? throw new InvalidOperationException($"Could not find AdventAttribute on {typeof(TAdvent)}"));
        _rawInput = _adventHandler.GetData(ref type);
    }

    [Benchmark]
    public TP1 PartOne()
    {
        _puzzle.PartOne((string[])_rawInput.Clone(), out var result);
        return result;
    }
    [Benchmark]
    public TP2 PartTwo()
    {
        _puzzle.PartTwo((string[])_rawInput.Clone(), out var result);
        return result;
    }
}