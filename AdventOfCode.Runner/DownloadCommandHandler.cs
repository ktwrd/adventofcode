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
using System.Net;
using System.Net.Http.Headers;
using System.Reflection;
using CSharpFunctionalExtensions;
using static AdventOfCode.Runner.RunnerHelper;

namespace AdventOfCode.Runner;

public class DownloadCommandHandler : IDisposable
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
    private const string AocEndpoint = "https://adventofcode.com";
    private string _sessionToken = string.Empty;
    private HttpClient? _client;
    private HttpClientHandler? _clientHandler;
#pragma warning disable IDE0017 // Simplify object initialization
    private void SetupHttpClient()
    {
        _sessionToken = FindSessionToken();

        var cookieContainer = new CookieContainer();
        cookieContainer.Add(new Uri(AocEndpoint), new Cookie("session", _sessionToken));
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
        var method = result.GetRequiredValue(Program.OptionDownloadMethod);
        var targets = Array.Empty<YearDayPair>();

        var allSolutions = GetTypes(yearFilter: null)
            .Select(e => new { Type = e, Attribute = e.GetCustomAttribute<AdventAttribute>() })
            .Where(e => e.Attribute != null)
            .Select(e => new AdventHandler.AdventRegisteredType(e.Type, e.Attribute!))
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

        var url = $"{AocEndpoint}/{year}/day/{day}/input";
        var request = new HttpRequestMessage
        {
            RequestUri = new Uri(url, UriKind.Absolute),
            Method = HttpMethod.Get
        };
        var response = _client.Send(request);
        var responseText = response.Content.ReadAsStringAsync().Result;
        if (!response.IsSuccessStatusCode)
        {
            var statusCode = (int)response.StatusCode;
            if (statusCode is >= 400 and < 500)
            {
                return Result.Failure<string, string>($"(Year={year},Day={day} StatusCode={statusCode}) Failed to get input: {responseText}");
            }

            Console.Error.WriteLine(
                string.Empty.PadLeft(20, '-') + " Begin Response text" +
                Environment.NewLine + responseText + Environment.NewLine +
                string.Empty.PadLeft(20, '-') + " End Response text");
            Console.Error.WriteLine($"Failed to get input for Year={year},Day={day} (unhandled status code: {statusCode})");
            Environment.Exit(1);
        }
        return Result.Success<string, string>(responseText.ReplaceLineEndings("\n"));
    }

    private readonly record struct YearDayPair(int Year, int Day);
}