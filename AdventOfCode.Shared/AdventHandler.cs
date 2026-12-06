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
using NeoSmart.PrettySize;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using JetBrains.Annotations;
#pragma warning disable CA1822

namespace AdventOfCode;

public class AdventHandler
{
    public AdventHandler(DirectoryInfo dataDirectory)
    {
        DataDirectory = dataDirectory;
        RegisteredTypes = [];
        var entryAsm = Assembly.GetEntryAssembly();
        if (entryAsm != null)
        {
            RegisterTypes(entryAsm.GetTypes());
        }
    }

    public const string DefaultDataDirectory = "./data";

    public static AdventHandler CreateDefault()
    {
        var dataDirectoryAbsolute = Path.GetFullPath(DefaultDataDirectory);
        if (!Directory.Exists(dataDirectoryAbsolute))
        {
            throw new MissingDataDirectoryException(dataDirectoryAbsolute);
        }
        return new AdventHandler(new DirectoryInfo(dataDirectoryAbsolute));
    }

    // ReSharper disable once UnusedAutoPropertyAccessor.Global
    public DirectoryInfo DataDirectory { get; private set; }
    public IReadOnlyCollection<AdventRegisteredType> RegisteredTypes { get; private set; }

    public readonly struct AdventRegisteredType(Type type, AdventAttribute attribute)
    {
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)]
        public readonly Type Type = type;
        public readonly AdventAttribute Attribute = attribute;

        public string DistinctIdentifier => $"{Attribute.Year},{Attribute.Day}";

        public IDayHandler CreateInstance()
        {
            return Activator.CreateInstance(Type) as IDayHandler
                ?? throw new InvalidOperationException($"{Type} does not implement {typeof(IDayHandler)}");
        }
    }

    public void RegisterTypes(params IEnumerable<Type> types)
    {
        var registeredTypes = new List<AdventRegisteredType>(RegisteredTypes);
        foreach (var type in types)
        {
            if (!type.IsClass)
                continue;
            
            if (!typeof(IDayHandler).IsAssignableFrom(type) &&
                !type.GetInterfaces().Any(e => e.IsGenericType && e.GetGenericTypeDefinition() == typeof(IDayHandler<,>)))
                continue;
            var attr = type.GetCustomAttribute<AdventAttribute>();
            if (attr == null) continue;

            if (registeredTypes.Any(e => e.Attribute.ValueEquals(attr)))
                continue;
            registeredTypes.Add(new AdventRegisteredType(type, attr));
        }

        RegisteredTypes = [.. registeredTypes.DistinctBy(e => e.DistinctIdentifier)];
    }

    /// <summary>
    /// Get the input data for the provided advent registered type.
    /// </summary>
    /// <exception cref="InputDataNotFoundException">Thrown when no files could be found.</exception>
    public string[] GetData(ref AdventRegisteredType type)
    {
        var filenames = new[]
        {
            $"./{type.Attribute.Year}-{type.Attribute.Day}.txt",
            $"./{type.Attribute.Year}-{type.Attribute.Day.ToString().PadLeft(2, '0')}.txt",
            $"./{type.Attribute.Year}/{type.Attribute.Day}.txt",
            $"./{type.Attribute.Year}/{type.Attribute.Day.ToString().PadLeft(2, '0')}.txt",
        };
        
        string? targetFilename = null;
        foreach (var location in filenames.Select(e => Path.GetFullPath(e, basePath: DataDirectory.FullName)))
        {
            if (!File.Exists(location)) continue;
            targetFilename = location;
            break;
        }
        if (!string.IsNullOrWhiteSpace(targetFilename))
            return File.ReadAllLines(targetFilename);

        throw new InputDataNotFoundException(
            $"Could not find input data for day identifier \"{type.DistinctIdentifier}\"",
            filenames);
    }

    [PublicAPI]
    public void Execute(ref AdventRegisteredType type)
    {
        Execute(ref type, GetData(ref type));
    }

    public static void Execute(ref AdventRegisteredType type, string[] content)
    {
        Console.WriteLine($"[Perf] Executing year={type.Attribute.Year},day={type.Attribute.Day}");
        var instance = type.CreateInstance();
        
        GC.Collect(2, GCCollectionMode.Forced, true);
        GC.WaitForPendingFinalizers();
        GC.RefreshMemoryLimit();

        var allocStart = GC.GetTotalAllocatedBytes();
        var sw = Stopwatch.StartNew();

        instance.Run((string[])content.Clone(), out var p1, out var p2);

        sw.Stop();
        Console.WriteLine($"[Solution - Pt. 1] {p1}");
        Console.WriteLine($"[Solution - Pt. 2] {p2}");
        GC.Collect(2, GCCollectionMode.Forced, true);
        GC.WaitForPendingFinalizers();
        GC.RefreshMemoryLimit();

        var alloc = GC.GetTotalAllocatedBytes() - allocStart;
        Console.WriteLine($"[Perf] Memory Allocated: {PrettySize.Bytes(alloc)}");
        Console.WriteLine($"[Perf] Took: {sw.Elapsed.TotalMilliseconds}ms");

        
        instance.Run((string[])content.Clone(), out var p1x, out var p2x);
        if (p1x != p1)
        {
            Console.Error.WriteLine("[WARN] Pt.1 is different on subsequent run: " + p1x);
        }
        if (p2x != p2)
        {
            Console.Error.WriteLine("[WARN] Pt.1 is different on subsequent run: " + p2x);
        }

        //TODO find an easier way to do this. currently refuses to work when AdventBenchmarkRunner is in AdventOfCode.Shared
        //Console.WriteLine("Should benchmark? (1 = yes)");
        //var shouldBenchmark = Console.ReadLine() == "1";
        //if (shouldBenchmark)
        //{
        //    BenchmarkSwitcher
        //        .FromTypes([typeof(AdventBenchmarkRunner<>).MakeGenericType(type.Type)])
        //        .Run();
        //}
    }
}
#pragma warning restore CA1822
