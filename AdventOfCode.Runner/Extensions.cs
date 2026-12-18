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
namespace AdventOfCode.Runner;

public static class Extensions
{
    public static T Add2026BenchTypes<T>(this T types)
        where T : ICollection<Type>
    {
        types.Add(typeof(BenchmarkWhole<Y2026.Day1>));
        types.Add(typeof(BenchmarkWhole<Y2026.Day2>));
        types.Add(typeof(BenchmarkWhole<Y2026.Day3>));
        types.Add(typeof(BenchmarkWhole<Y2026.Day4>));
        types.Add(typeof(BenchmarkWhole<Y2026.Day5>));
        types.Add(typeof(BenchmarkWhole<Y2026.Day6, long, QPoint>)); // NOTE doesn't actually return value, need to fix
        types.Add(typeof(BenchmarkWhole<Y2026.Day7, QLPoint, QLPoint>));
        types.Add(typeof(BenchmarkWhole<Y2026.Day8, string, string>));
        // types.Add(typeof(BenchmarkWhole<Y2026.Day9>));  // NOTE DO NOT BENCHMARK THIS!!!! 30GB OF MEMORY!!!! FUUUUUUUUUUUCK
        types.Add(typeof(BenchmarkWhole<Y2026.Day10>));
        types.Add(typeof(BenchmarkWhole<Y2026.Day11>));
        types.Add(typeof(BenchmarkWhole<Y2026.Day12>));

        types.Add(typeof(BenchmarkSplit<Y2026.Day1>));
        types.Add(typeof(BenchmarkSplit<Y2026.Day2>));
        types.Add(typeof(BenchmarkSplit<Y2026.Day3>));
        types.Add(typeof(BenchmarkSplit<Y2026.Day4>));
        types.Add(typeof(BenchmarkSplit<Y2026.Day5>));
        types.Add(typeof(BenchmarkSplit<Y2026.Day6, long, QPoint>));
        types.Add(typeof(BenchmarkSplit<Y2026.Day7, QLPoint, QLPoint>));
        types.Add(typeof(BenchmarkSplit<Y2026.Day8, string, string>));
        types.Add(typeof(BenchmarkSplit<Y2026.Day10>));
        types.Add(typeof(BenchmarkSplit<Y2026.Day11>));
        
        return types;
    }

    public static T Add2025BenchTypes<T>(this T types)
        where T : ICollection<Type>
    {
        types.Add(typeof(BenchmarkWhole<TwentyTwentyFive.Day1>));
        types.Add(typeof(BenchmarkWhole<TwentyTwentyFive.Day2>));
        types.Add(typeof(BenchmarkWhole<TwentyTwentyFive.Day3>));
        types.Add(typeof(BenchmarkWhole<TwentyTwentyFive.Day4>));
        types.Add(typeof(BenchmarkWhole<TwentyTwentyFive.Day5>));
        types.Add(typeof(BenchmarkWhole<TwentyTwentyFive.Day6>));
        types.Add(typeof(BenchmarkWhole<TwentyTwentyFive.Day7>));
        types.Add(typeof(BenchmarkWhole<TwentyTwentyFive.Day8>));
        types.Add(typeof(BenchmarkWhole<TwentyTwentyFive.Day9>));
        types.Add(typeof(BenchmarkWhole<TwentyTwentyFive.Day10>));
        types.Add(typeof(BenchmarkWhole<TwentyTwentyFive.Day11>));
        types.Add(typeof(BenchmarkWhole<TwentyTwentyFive.Day12>));
        return types;
    }
    public static T Add2024BenchTypes<T>(this T types)
        where T : ICollection<Type>
    {
        types.Add(typeof(BenchmarkWhole<Y2024.Day1>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day2>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day3>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day4>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day5>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day6>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day7>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day8>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day9>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day10>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day11>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day12>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day13>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day14>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day15>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day16>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day17>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day18>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day19>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day20>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day21>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day22>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day23>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day24>));
        // types.Add(typeof(BenchmarkWhole<Y2024.Day25>));
        return types;
    }
}