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
using System.Net;
using System.Net.Http.Headers;
using System.Reflection;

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
        new RootCommand()
        {
            GetRunCommand(),
            GetBenchCommand(),
            GetListCommand(),
            GetDownloadCommand(),
            GetNewFileCommand()
        }.Parse(args).Invoke();
    }

    private static void ExecuteChallenge(int year, int day)
    {
        var builder = new AdventHandlerBuilder().WithYear(year);
        foreach (var type in GetTypes(year))
        {
            builder.WithType(type);
        }
        builder.Run([day.ToString()]);
    }

    private static readonly Argument<int> ArgumentYear = new("year")
    {
        Description = "AOC Year. Will default to this year when it's December.\n"+
                      "Required when it's not December.",
        DefaultValueFactory = _ => DateTime.Now.Month == 12 ? DateTime.Now.Year : -1
    };
    private static readonly Argument<int> ArgumentDay = new("day")
    {
        Description = "AOC Challenge Day. Will default to today when it's December, and before the 26th.\n"+
                      "Required when it's not December, or it's after 25th December.",
        DefaultValueFactory = _ => DateTime.Now.Month == 12 && DateTime.Now.Day < 26 ? DateTime.Now.Day : -1
    };
    
    #region Command - Run
    private static Command GetRunCommand()
    {
        var command = new Command("run", "Run an AOC Solution. Input data is expected to be in \"./data/<year>/<day>.txt\"")
        {
            ArgumentDay,
            ArgumentYear
        };
        command.SetAction(result =>
        {
            var year = GetArgumentYear(result);
            var day = GetArgumentDay(result);
            if (year.IsFailure)
            {
                Console.Error.WriteLine("Cannot parse Year: " + year.Error);
            }
            if (day.IsFailure)
            {
                Console.Error.WriteLine("Cannot parse Day: " + year.Error);
            }
            if (year.IsSuccess && day.IsSuccess)
            {
                ExecuteChallenge(year.Value, day.Value);
            }
        });
        return command;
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
    private static readonly Option<bool> OptionBenchYearParallel = new("--parallel")
    {
        Description = "Run all solutions for the \"--year\" value.",
        Required = false,
    };

    private static Command GetBenchCommand()
    {
        var command = new Command("bench")
        {
            OptionBenchYear,
            OptionBenchArgs,
            OptionBenchYearParallel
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
                var types = GetTypes(year.Value);
                if (result.GetValue(OptionBenchYearParallel))
                {
                    types.Remove(typeof(TwentyTwentyFive.Day10)); // ignore 2025/10 since it's so fucking slow
                    AdventBenchmarkRunnerGeneric.SetupGlobal(types);
                    BenchmarkSwitcher.FromTypes([typeof(AdventBenchmarkRunnerGeneric)]).RunAllJoined();
                }
                else
                {
                    BenchmarkSwitcher
                        .FromTypes([..
                            types.Select(e => typeof(AdventBenchmarkRunner<>).MakeGenericType(e))
                        ]).Run(extraArgs?.ToArray());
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
            ArgumentYear
        };
        command.SetAction(DownloadCommandHandler);
        return command;
    }
    private static void DownloadCommandHandler(ParseResult result)
    {
        GetRequiredYearDay(result, out var year, out var day);
        
        var sessionToken = FindSessionToken();
        
        var cookieContainer = new CookieContainer();
        const string aocEndpoint = "https://adventofcode.com";
        cookieContainer.Add(new Uri(aocEndpoint), new Cookie("session", sessionToken));
        using var handler = new HttpClientHandler();
        handler.CookieContainer = cookieContainer;
        handler.UseCookies = true;

        // ReSharper disable once ShortLivedHttpClient
        using var client = new HttpClient(handler);
        var url = $"{aocEndpoint}/{year}/day/{day}/input";
        var request = new HttpRequestMessage
        {
            RequestUri = new Uri(url, UriKind.Absolute),
            Method = HttpMethod.Get
        };
        
        var header = new ProductHeaderValue("katedotpet.AdventOfCode.Runner", "1.0.0.0");
        var userAgent = new ProductInfoHeaderValue(header);
        request.Headers.UserAgent.Add(userAgent);

        var response = client.Send(request);
        var responseText = response.Content.ReadAsStringAsync().Result;
        if (!response.IsSuccessStatusCode)
        {
            Console.Error.WriteLine(
                string.Empty.PadLeft(20, '-') + " Begin Response text" +
                Environment.NewLine + responseText + Environment.NewLine +
                string.Empty.PadLeft(20, '-') + " End Response text");
            Console.Error.WriteLine($"Failed to get input for Year={year},Day={day} (status code: {(int)response.StatusCode})");
            Environment.Exit(1);
            return;
        }

        var directory = "./data/" + year;
        if (!Directory.Exists("./data"))
        {
            Directory.CreateDirectory("./data");
            Console.WriteLine("Created directory: ./data");
        }
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
            Console.WriteLine("Created directory: " + directory);
        }
        var filename = $"{directory}/{day}.txt";
        File.WriteAllText(filename, responseText);
        var fileSize = new FileInfo(filename).Length;
        Console.WriteLine($"Wrote {NeoSmart.PrettySize.PrettySize.Bytes(fileSize)} to file: {filename}");
    }

    private static string FindSessionToken()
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

        var projectName = "AdventOfCode." + year;
        var directory = "../" + projectName;
        if (!Directory.Exists(directory))
        {
            Console.Error.WriteLine($"Project \"{projectName}\" has not been configured!");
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
        var licenseHeaderFilename = "./data/license-header.txt";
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
            indent+"public void Run(string[] data, out object partOne, out object partTwo)",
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
    
    #region Helper Methods
    private static Result<int, string> GetArgumentDay(ParseResult result)
    {
            var now = DateTime.Now;
        var dayValue = result.GetValue(ArgumentDay);
        if (dayValue > -1)
        {
            var requiredDay = result.GetRequiredValue(ArgumentDay);
            return requiredDay < 1
                ? "Day must be >= 1"
                : requiredDay <= 25 ? requiredDay : "Day must be <= 25";
        }

        return now.Month != 12
            ? "Must provide day since it's not December."
            : now.Day < 26 ? now.Day : "Cannot assume day, since it's after the 25th.";
    }

    private static Result<int, string> GetArgumentYear(ParseResult result)
    {
        var now = DateTime.Now;
        var yearValue = result.GetValue(ArgumentYear);

        return yearValue > -1
            ? result.GetRequiredValue(ArgumentYear) < 2024
                ? Result.Failure<int, string>("Year must be >= 2024")
                : Result.Success<int, string>(result.GetRequiredValue(ArgumentYear))
            : now.Month == 12
                ? Result.Success<int, string>(now.Year)
                : "Cannot assume year since it's not December.";
    }

    private static void GetRequiredYearDay(ParseResult result, out int year, out int day)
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
    
    public static ICollection<Type> GetTypes(int? yearFilter = null)
    {
        var result = new List<Type>();
        if (yearFilter == null || yearFilter == 2026) result.Add2026Types();
        if (yearFilter == null || yearFilter == 2025) result.Add2025Types();
        if (yearFilter == null || yearFilter == 2024) result.Add2024Types();
        return result;
    }
    #endregion
}