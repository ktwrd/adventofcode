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

/// <summary>
/// Benchmark runner for <see cref="IDayHandler"/>
/// </summary>
/// <typeparam name="TAdvent">
/// Type of the solution to run.
/// Must have a parameterless constructor and implement <see cref="IDayHandler"/>
/// </typeparam>
[MemoryDiagnoser(false)]
public class BenchmarkWhole<TAdvent>
    : BenchmarkWhole<TAdvent, long, long>
    where TAdvent : IDayHandler, new()
{
}

/// <summary>
/// Benchmark runner for <see cref="IDayHandler{TP1, TP2}"/>
/// </summary>
/// <typeparam name="TAdvent">
/// Type of the solution to run.
/// Must have a parameterless constructor and implement <see cref="IDayHandler{TP1, TP2}"/>
/// </typeparam>
/// <typeparam name="TP1">Output type for Part One</typeparam>
/// <typeparam name="TP2">Output Type for Part Two</typeparam>
[MemoryDiagnoser(false)]
public class BenchmarkWhole<TAdvent, TP1, TP2>
    where TAdvent : IDayHandler<TP1, TP2>, new()
{
    private readonly TAdvent _puzzle = new();
    private string[] _rawInput = [];
    private bool _recycleInput = false;

    [GlobalSetup]
    public void Setup()
    {
        var adventHandler = AdventHandler.CreateDefault();
        var attribute = typeof(TAdvent).GetCustomAttribute<AdventAttribute>()!;
        var type = new AdventHandler.AdventRegisteredType(
            typeof(TAdvent),
            attribute ?? throw new InvalidOperationException($"Could not find AdventAttribute on {typeof(TAdvent)}"));
        _rawInput = adventHandler.GetData(ref type);
        _recycleInput = attribute.CanReuseInput;
    }
    
    // NOTE: the parameters are purely for display purposes!
    [ParamsSource(nameof(ValuesForYear))]
    public int Year { get; set; }
    [ParamsSource(nameof(ValuesForDay))]
    public int Day { get; set; }
    public IEnumerable<int> ValuesForYear => [ typeof(TAdvent).GetCustomAttribute<AdventAttribute>()!.Year ];
    public IEnumerable<int> ValuesForDay => [ typeof(TAdvent).GetCustomAttribute<AdventAttribute>()!.Day ];

    /// <summary>
    /// Run the solution: <see cref="TAdvent.Run(string[], out TP1, out TP2)"/>
    /// </summary>
    /// <returns>Tuple of solution. Respectively, Pt.1 and Pt.2</returns>
    /// <remarks>
    /// NOTE: raw input is cloned in the event when a solution modifies it
    /// </remarks>
    [Benchmark]
    public (TP1, TP2) Solve()
    {
        _puzzle.Run(_recycleInput ? _rawInput : (string[])_rawInput.Clone(), out var p1, out var p2);
        return (p1, p2);
    }
}