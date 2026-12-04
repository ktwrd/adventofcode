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
using System.CommandLine;
using CSharpFunctionalExtensions;

namespace AdventOfCode.Runner;

public static class RunnerHelper
{
    public static Result<int, string> GetArgumentDay(ParseResult result)
    {
            var now = DateTime.Now;
        var dayValue = result.GetValue(Program.ArgumentDay);
        if (dayValue > -1)
        {
            var requiredDay = result.GetRequiredValue(Program.ArgumentDay);
            return requiredDay < 1
                ? "Day must be >= 1"
                : requiredDay <= 25 ? requiredDay : "Day must be <= 25";
        }

        return now.Month != 12
            ? "Must provide day since it's not December."
            : now.Day < 26 ? now.Day : "Cannot assume day, since it's after the 25th.";
    }

    public static Result<int, string> GetArgumentYear(ParseResult result)
    {
        var now = DateTime.Now;
        var yearValue = result.GetValue(Program.ArgumentYear);

        return yearValue > -1
            ? result.GetRequiredValue(Program.ArgumentYear) < 2024
                ? Result.Failure<int, string>("Year must be >= 2024")
                : Result.Success<int, string>(result.GetRequiredValue(Program.ArgumentYear))
            : now.Month == 12
                ? Result.Success<int, string>(now.Year)
                : "Cannot assume year since it's not December.";
    }

    public static void GetRequiredYearDay(ParseResult result, out int year, out int day)
    {
        year = 0;
        day = 0;
        var yearResult = GetArgumentYear(result);
        var dayResult = GetArgumentDay(result);
        if (yearResult.IsFailure)
        {
            Console.Error.WriteLine("Cannot parse Year: " + yearResult.Error);
        }
        if (dayResult.IsFailure)
        {
            Console.Error.WriteLine("Cannot parse Day: " + dayResult.Error);
        }

        if (yearResult.IsFailure || dayResult.IsFailure)
        {
            Environment.Exit(1);
            return;
        }
        year = yearResult.Value;
        day = dayResult.Value;
    }
    
    public static string FindSessionToken()
    {
        const string eKey = "AOC_SESSION";
        const string sessionEquals = "session=";
        var eValue = Environment.GetEnvironmentVariable(eKey);
        if (eValue?.Trim().StartsWith(sessionEquals, StringComparison.OrdinalIgnoreCase) == true)
        {
            eValue = eValue.Trim()[sessionEquals.Length..];
        }

        if (!string.IsNullOrWhiteSpace(eValue))
        {
            Console.WriteLine($"[{nameof(FindSessionToken)}] Got environment variable: {eKey}");
            return eValue;
        }

        var filenames = new[]
        {
            ".aoc-session",
            ".aoc-cookie",
            ".aoc-api-key"
        };

        foreach (var filename in filenames)
        {
            if (File.Exists(filename))
            {
                var value = File.ReadAllText(filename);
                if (value.Trim().StartsWith(sessionEquals, StringComparison.OrdinalIgnoreCase))
                {
                    value = value.Trim()[sessionEquals.Length..];
                }

                if (!string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine($"[{nameof(FindSessionToken)}] Got value from file: {filename}");
                    return value;
                }
            }
        }

        throw new InvalidOperationException(
            $"Could not find Advent of Code Session Token in environment variable {eKey} or in any of the following files;\n" +
            string.Join("\n", filenames));

    }
    
    public static ICollection<Type> GetTypes(int? yearFilter = null)
    {
        var result = new List<Type>();
        if (yearFilter == null || yearFilter == 2026) result.Add2026Types();
        if (yearFilter == null || yearFilter == 2025) result.Add2025Types();
        if (yearFilter == null || yearFilter == 2024) result.Add2024Types();
        return result;
    }
    public static ICollection<Type> GetBenchTypes(int? yearFilter = null)
    {
        var result = new List<Type>();
        if (yearFilter == null || yearFilter == 2026) result.Add2026BenchTypes();
        if (yearFilter == null || yearFilter == 2025) result.Add2025BenchTypes();
        if (yearFilter == null || yearFilter == 2024) result.Add2024BenchTypes();
        return result;
    }
}