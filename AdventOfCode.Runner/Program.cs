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
using BenchmarkDotNet.Running;
using CSharpFunctionalExtensions;
using System.CommandLine;
using System.Reflection;
using static AdventOfCode.Runner.RunnerHelper;

namespace AdventOfCode.Runner;

public static class Program
{
    public static void Main(string[] args)
    {
        var now = DateTime.Now;
        if (args.Length == 0 && now is { Month: 12, Day: < 26 })
        {
            Console.WriteLine("AOC Challenge could be executed!");
            ExecuteChallenge(now.Year, now.Day);
            return;
        }

        var thread = new Thread(() =>
        {
            new RootCommand
            {
                GetRunCommand(),
                GetBenchCommand(),
                GetListCommand(),
                GetDownloadCommand(),
                GetNewFileCommand()
            }.Parse(args).Invoke();
        }, 16 * 1024 * 1024);
        thread.Start();
        thread.Join();
    }

    private static void ExecuteChallenge(int year, int day)
    {
        var builder = new AdventHandlerBuilder().WithYear(year);
        foreach (var type in GetTypes(year))
        {
            if (type.GetCustomAttribute<AdventAttribute>()?.Year != year) continue;
            builder.WithType(type);
        }
        builder.Run(day.ToString());
    }

    public static readonly Argument<int> ArgumentYear = new("year")
    {
        Description = "AOC Year. Will default to this year when it's December.\n"+
                      "Required when it's not December.",
        DefaultValueFactory = _ => DateTime.Now.Month == 12 ? DateTime.Now.Year : -1
    };
    public static readonly Argument<int> ArgumentDay = new("day")
    {
        Description = "AOC Challenge Day. Will default to today when it's December, and before the 26th.\n"+
                      "Required when it's not December, or it's after 25th December.",
        DefaultValueFactory = _ => DateTime.Now.Month == 12 && DateTime.Now.Day < 26 ? DateTime.Now.Day : -1
    };
    public static readonly Option<OptionDownloadMethodKind> OptionDownloadMethod = new("--method")
    {
        Description = "Should it download for the detected (or specified) day/year, all solutions, or all solutions just for this year.",
        DefaultValueFactory = _ => OptionDownloadMethodKind.Auto,
    };
    
    #region Command - Run
    private static Command GetRunCommand()
    {
        var command = new Command("run", "Run an AOC Solution. Input data is expected to be in \"./data/<year>/<day>.txt\"")
        {
            ArgumentDay,
            ArgumentYear
        };
        command.SetAction(RunCommandHandler);
        return command;
    }

    private static void RunCommandHandler(ParseResult result)
    {
        GetRequiredYearDay(result, out var year, out var day);
        ExecuteChallenge(year, day);
    }
    #endregion

    #region Command - Bench
    private static readonly Option<int> OptionBenchYear = new("--year")
    {
        Description = "AOC Year Filter. Will default to this year when it's December.\n"+
                      "Required when it's not December, or it's after December 25th.",
        Required = false
    };
    private static readonly Option<List<string>> OptionBenchArgs = new("--args")
    {
        Description = "Arguments for BenchmarkDotNet",
        Required = false,
        DefaultValueFactory = _ => [],
        AllowMultipleArgumentsPerToken = true
    };
    private static readonly Option<bool> OptionBenchJoined = new("--joined")
    {
        Description = "Combine the summary for all the solutions in the year specified into one result.",
        Required = false,
    };

    private static Command GetBenchCommand()
    {
        var command = new Command("bench")
        {
            OptionBenchYear,
            OptionBenchArgs,
            OptionBenchJoined
        };
        command.SetAction(result =>
        {
            var now = DateTime.Now;
            var yearValue = result.GetValue(OptionBenchYear);
            Result<int, string> year = yearValue > 0
                ? yearValue >= 2024
                    ? Result.Success<int, string>(yearValue)
                    : Result.Failure<int, string>("Year must be >= 2024")
                : now.Month == 12 && now.Day < 26
                    ? Result.Success<int, string>(now.Year)
                    : "Cannot assume year since it's not December (or it's after December 25th)";
            var extraArgs = result.GetValue(OptionBenchArgs);
            if (year.IsFailure)
            {
                Console.Error.WriteLine("Cannot parse Year: " + year.Error);
            }
            else
            {
                if (now.Month == 12)
                {
                    Console.WriteLine("[BenchCommand] Assumed year: " + now.Year);
                }
                var types = GetBenchTypes(year.Value);
                if (result.GetValue(OptionBenchJoined))
                {
                    // AdventBenchmarkRunnerGeneric.SetupGlobal(types);
                    BenchmarkSwitcher.FromTypes([..types]).RunAllJoined();
                }
                else
                {
                    BenchmarkSwitcher.FromTypes([..types]).Run(extraArgs?.ToArray());
                }
            }
        });
        return command;
    }
    #endregion

    #region Command - List
    private static Command GetListCommand()
    {
        var command = new Command("list");
        command.SetAction(ListCommandHandler);
        return command;
    }
    private static void ListCommandHandler(ParseResult _)
    {
        var sortedTypes = GetTypes()
            .Select(e => new
            {
                Type = e,
                Attr = e.GetCustomAttribute<AdventAttribute>()
                    ?? throw new InvalidOperationException($"Missing {typeof(AdventAttribute)} on type {e}")
            })
            .OrderBy(e => e.Attr.Year).ThenBy(e => e.Attr.Day)
            .ToList();

        var yearItemCount = string.Join(" | ", sortedTypes.GroupBy(e => e.Attr.Year).Select(e => $"{e.Key}={e.Count():n0}"));
        var plural = Math.Abs(sortedTypes.Count) == 1 ? "" : "s";
        var head = $"-- {sortedTypes.Count} available solution{plural} ({yearItemCount})";

        Console.WriteLine(head);
        Console.WriteLine(string.Join(Environment.NewLine,
            sortedTypes.Select(e => $"{e.Attr.Year} - {e.Attr.Day}")));
        Console.WriteLine(head);
    }
    #endregion

    #region Command - Download
    private static Command GetDownloadCommand()
    {
        var command = new Command("download")
        {
            ArgumentDay,
            ArgumentYear,
            OptionDownloadMethod
        };
        command.SetAction(result =>
        {
            using var h = new DownloadCommandHandler();
            h.Execute(result);
        });
        return command;
    }
    #endregion

    #region Command - New File
    private static Command GetNewFileCommand()
    {
        var command = new Command("newfile")
        {
            ArgumentDay,
            ArgumentYear
        };
        command.SetAction(NewFileCommandHandler);
        return command;
    }

    private static void NewFileCommandHandler(ParseResult result)
    {
        GetRequiredYearDay(result, out var year, out var day);

        var directory = "../" + year;
        var projectFilename = directory + "/AdventOfCode." + year + ".csproj";
        if (!Directory.Exists(directory))
        {
            Console.Error.WriteLine($"No project folder exists for Year={year}");
            Environment.Exit(1);
            return;
        }
        if (!File.Exists(projectFilename))
        {
            Console.Error.WriteLine($"Could not find file: {projectFilename}");
            Environment.Exit(1);
            return;
        }

        var dayFilename = $"{directory}/Day{day}.cs";
        if (File.Exists(dayFilename))
        {
            Console.Error.WriteLine($"[ERROR] File already exists: {dayFilename}");
            Environment.Exit(1);
            return;
        }

        var indent = string.Empty.PadLeft(4, ' ');
        const string licenseHeaderFilename = "./data/license-header.txt";
        if (!File.Exists(licenseHeaderFilename))
        {
            Console.Error.WriteLine($"[ERROR] Required file is missing: {licenseHeaderFilename}");
            Environment.Exit(1);
            return;
        }
        var copyright = File.ReadAllText(licenseHeaderFilename).Replace("{year}", year.ToString()).ReplaceLineEndings("\n").Trim('\n').Split('\n');
        string[] dayContent = [
            ..copyright,
            "",
            $"namespace AdventOfCode.Y{year};",
            "",
            $"[Advent({year}, {day})]",
            $"public class Day{day} : IDayHandler",
            "{",
            indent+"public void Run(string[] data, out long partOne, out long partTwo)",
            indent+"{",
            indent+indent+"partOne = 0;",
            indent+indent+"partTwo = 0;",
            indent+"}",
            "}",
        ];
        File.WriteAllLines(dayFilename, dayContent);
        Console.WriteLine($"Created file: {dayFilename}");
    }
    #endregion
}

public enum OptionDownloadMethodKind
{
    Auto,
    Specific,
    Everything,
    ThisYear,
    Today
}
