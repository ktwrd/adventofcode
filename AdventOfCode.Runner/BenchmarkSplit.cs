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
/// Benchmark runner for <see cref="IDayHandlerSplit"/>,
/// which splits the logic for Part One and Part Two into separate methods.
/// </summary>
/// <typeparam name="TAdvent">
/// Type of the solution to run.
/// Must have a parameterless constructor and implement <see cref="IDayHandlerSplit"/>
/// </typeparam>
[MemoryDiagnoser(false)]
public class BenchmarkSplit<TAdvent>
    : BenchmarkSplit<TAdvent, long, long>
    where TAdvent : IDayHandlerSplit, new()
{
}

/// <summary>
/// Benchmark runner for <see cref="IDayHandlerSplit{TP1, TP2}"/>,
/// which splits the logic for Part One and Part Two into separate methods.
/// </summary>
/// <typeparam name="TAdvent">
/// Type of the solution to run.
/// Must have a parameterless constructor and implement <see cref="IDayHandlerSplit{TP1, TP2}"/>
/// </typeparam>
/// <typeparam name="TP1">Output type for Part One</typeparam>
/// <typeparam name="TP2">Output Type for Part Two</typeparam>
[MemoryDiagnoser(false)]
public class BenchmarkSplit<TAdvent, TP1, TP2>
    where TAdvent : IDayHandlerSplit<TP1, TP2>, new()
{
    private readonly TAdvent _puzzle = new();
    private string[] _rawInput = [];
    private bool _recycleInput = false;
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
    /// Run part-one benchmark: <see cref="TAdvent.PartOne(string[], out TP1)"/>
    /// </summary>
    /// <returns>Solution</returns>
    /// <remarks>
    /// NOTE: raw input is cloned in the event when a solution modifies it
    /// </remarks>
    [Benchmark]
    public TP1 PartOne()
    {
        _puzzle.PartOne(_recycleInput ? _rawInput : (string[])_rawInput.Clone(), out var result);
        return result;
    }
    
    /// <summary>
    /// Run part-two benchmark: <see cref="TAdvent.PartTwo(string[], out TP2)"/>
    /// </summary>
    /// <returns>Solution</returns>
    /// <remarks>
    /// NOTE: raw input is cloned in the event when a solution modifies it
    /// </remarks>
    [Benchmark]
    public TP2 PartTwo()
    {
        _puzzle.PartTwo(_recycleInput ? _rawInput : (string[])_rawInput.Clone(), out var result);
        return result;
    }
}