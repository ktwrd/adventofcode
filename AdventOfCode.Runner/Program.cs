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
using static AdventOfCode.AdventHandler;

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
            if (type.GetCustomAttribute<AdventAttribute>()?.Year != year) continue;
            builder.WithType(type);
        }
        builder.Run(day.ToString());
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
    private static readonly Option<OptionDownloadMethodKind> OptionDownloadMethod = new("--method")
    {
        Description = "Should it download for the detected (or specified) day/year, all solutions, or all solutions just for this year.",
        DefaultValueFactory = _ => OptionDownloadMethodKind.Auto,
    };

    internal enum OptionDownloadMethodKind
    {
        Auto,
        Specific,
        Everything,
        ThisYear,
        Today
    }
    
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
        using (var h = new DownloadCommandHandler())
        {
            h.Execute(result);
        }
        });
        return command;
    }
    private class DownloadCommandHandler : IDisposable
    {
        public DownloadCommandHandler()
        {
            SetupHttpClient();
        }
        public void Dispose()
        {
            _sessionToken = string.Empty;
            _client?.Dispose();
            GC.SuppressFinalize(this);
        }
        const string aocEndpoint = "https://adventofcode.com";
        private string _sessionToken = string.Empty;
        private HttpClient? _client;
        private HttpClientHandler? _clientHandler;
#pragma warning disable IDE0017 // Simplify object initialization
        private void SetupHttpClient()
        {
            _sessionToken = FindSessionToken();

            var cookieContainer = new CookieContainer();
            cookieContainer.Add(new Uri(aocEndpoint), new Cookie("session", _sessionToken));
            _clientHandler = new HttpClientHandler();
            _clientHandler.CookieContainer = cookieContainer;
            _clientHandler.UseCookies = true;

            _client = new HttpClient(_clientHandler);
            
            var productHeader = new ProductHeaderValue("katedotpet.AdventOfCode.Runner", "1.0.0.0");
            var userAgent = new ProductInfoHeaderValue(productHeader);
            _client.DefaultRequestHeaders.UserAgent.Add(userAgent);
        }
#pragma warning restore IDE0017 // Simplify object initialization
        public void Execute(ParseResult result)
        {
            SetupHttpClient();
            var now = DateTime.Now;
            var method = result.GetRequiredValue(OptionDownloadMethod);
            var targets = Array.Empty<YearDayPair>();

            var allSolutions = GetTypes(yearFilter: null)
                .Select(e => new { Type = e, Attribute = e.GetCustomAttribute<AdventAttribute>() })
                .Where(e => e.Attribute != null)
                .Select(e => new AdventRegisteredType(e.Type, e.Attribute!))
                .ToArray();

            if (method == OptionDownloadMethodKind.Auto || method == OptionDownloadMethodKind.Specific)
            {
                GetRequiredYearDay(result, out var year, out var day);
                targets = [new(year, day)];
            }
            else if (method == OptionDownloadMethodKind.Everything)
            {
                targets = [
                    .. allSolutions
                        .DistinctBy(e => e.DistinctIdentifier)
                        .Select(e => new YearDayPair(e.Attribute.Year, e.Attribute.Day))
                ];
                if (targets.Length < 1)
                {
                    Console.Error.WriteLine("Weird error. Available types:\n" + string.Join("\n", allSolutions.Select(e => e.Type.ToString())));
                    Console.Error.WriteLine(string.Empty.PadRight(40, '-'));
                    Console.Error.WriteLine($"No solutions found? That's weird...");
                    Environment.Exit(1);
                    return;
                }
            }
            else if (method == OptionDownloadMethodKind.ThisYear)
            {
                targets = [
                    .. allSolutions
                        .DistinctBy(e => e.DistinctIdentifier)
                        .Where(e => e.Attribute.Year == now.Year)
                        .Select(e => new YearDayPair(e.Attribute.Year, e.Attribute.Day))
                ];
                if (targets.Length < 1)
                {
                    Console.Error.WriteLine($"No solutions found for current year! ({now.Year})");
                    Environment.Exit(1);
                    return;
                }
            }
            else if (method == OptionDownloadMethodKind.Today)
            {
                if (now.Month != 12)
                {
                    Console.Error.WriteLine($"`--method=Today` is not a valid option, since it's not December!");
                    Environment.Exit(1);
                    return;
                }

                targets = [
                    .. allSolutions
                        .DistinctBy(e => e.DistinctIdentifier)
                        .Where(e => e.Attribute.Year == now.Year && e.Attribute.Day == now.Day)
                        .Select(e => new YearDayPair(e.Attribute.Year, e.Attribute.Day))
                ];
                if (targets.Length < 1)
                {
                    Console.Error.WriteLine($"No solutions found for current today! ({now.Year}/12/{now.Day})");
                    Environment.Exit(1);
                    return;
                }
            }

            foreach (var target in targets)
            {
                var response = DownloadInputForSpecific(target.Year, target.Day);
                if (response.IsFailure)
                {
                    Console.Error.WriteLine("[ERROR] " + response.Error);
                    continue;
                }
                if (WriteFile(response.Value, target.Year, target.Day))
                {
                    Console.WriteLine($"[SUCCESS] Year={target.Year},Day={target.Day}");
                }
                else
                {
                    Console.WriteLine($"[WARN] Year={target.Year},Day={target.Day} - File already exists: ./data/{target.Year}/{target.Day}.txt");
                }
            }
        }

        private static bool WriteFile(string content, int year, int day)
        {
            var dirs = new[]
            {
                "./data",
                "./data/" + year
            };
            foreach (var d in dirs) if (!Directory.Exists(d)) Directory.CreateDirectory(d);
            var fn = $"{dirs[^1]}/{day}.txt";
            if (!File.Exists(fn))
            {
                File.WriteAllText(fn, content);
                return true;
            }
            return false;
        }
        
        private Result<string, string> DownloadInputForSpecific(
            int year,
            int day)
        {
            if (_client == null) throw new InvalidOperationException($"{nameof(_client)} == null");

            var url = $"{aocEndpoint}/{year}/day/{day}/input";
            var request = new HttpRequestMessage
            {
                RequestUri = new Uri(url, UriKind.Absolute),
                Method = HttpMethod.Get
            };
            var response = _client.Send(request);
            var responseText = response.Content.ReadAsStringAsync().Result;
            if (!response.IsSuccessStatusCode)
            {
                var sc = (int)response.StatusCode;
                if (sc >= 400 && sc < 500)
                {
                    return Result.Failure<string, string>($"(Year={year},Day={day} StatusCode={(int)response.StatusCode}) Failed to get input: {responseText}");
                }

                Console.Error.WriteLine(
                    string.Empty.PadLeft(20, '-') + " Begin Response text" +
                    Environment.NewLine + responseText + Environment.NewLine +
                    string.Empty.PadLeft(20, '-') + " End Response text");
                Console.Error.WriteLine($"Failed to get input for Year={year},Day={day} (unhandled status code: {(int)response.StatusCode})");
                Environment.Exit(1);
            }
            return Result.Success<string, string>(responseText.ReplaceLineEndings("\n"));
        }

        internal readonly record struct YearDayPair(int Year, int Day);
        internal readonly record struct AdventTypeItem(Type Type, AdventAttribute Attribute);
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

        var directory = "../" + year.ToString();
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
    public static ICollection<Type> GetBenchTypes(int? yearFilter = null)
    {
        var result = new List<Type>();
        if (yearFilter == null || yearFilter == 2026) result.Add2026BenchTypes();
        // if (yearFilter == null || yearFilter == 2025) result.Add2025BenchTypes();
        // if (yearFilter == null || yearFilter == 2024) result.Add2024BenchTypes();
        return result;
    }
    
    public static T Add2026BenchTypes<T>(this T types)
        where T : ICollection<Type>
    {
        types.Add(typeof(AdventBenchmarkRunner<Y2026.Day1>));
        types.Add(typeof(AdventBenchmarkRunnerForSplit<Y2026.Day2, long, long>));
        types.Add(typeof(AdventBenchmarkRunnerForSplit<Y2026.Day3, long, long>));
        // types.Add(typeof(Day4));
        // types.Add(typeof(Day5));
        // types.Add(typeof(Day6));
        // types.Add(typeof(Day7));
        // types.Add(typeof(Day8));
        // types.Add(typeof(Day9));
        // types.Add(typeof(Day10));
        // types.Add(typeof(Day11));
        // types.Add(typeof(Day12));
        return types;
    }
    #endregion
}
