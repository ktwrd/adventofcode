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
using System.Numerics;
using JetBrains.Annotations;
// ReSharper disable ConvertToExtensionBlock

namespace AdventOfCode;
#nullable disable

public static class Extensions
{
    public static int IndexOf<T>(this ReadOnlySpan<T> span, T value, int startIndex)
        where T : IEquatable<T>
    {
        int index = span[startIndex..].IndexOf(value);
        return index == -1 ? -1 : startIndex + index;
    }

    extension(QVector3 self)
    {
        [PublicAPI]
        public long StraightLineDistanceL(QVector3 other, long @default = 0)
        {
            if (self == other) return @default;
            var deltaX = (long)self.X - other.X;
            var deltaY = (long)self.Y - other.Y;
            var deltaZ = (long)self.Z - other.Z;
            return (deltaX * deltaX) + (deltaY * deltaY) + (deltaZ * deltaZ);
        }

        [PublicAPI]
        public int StraightLineDistance(QVector3 other, int @default = 0)
        {
            if (self == other) return @default;
            var deltaX = self.X - other.X;
            var deltaY = self.Y - other.Y;
            var deltaZ = self.Z - other.Z;
            return (deltaX * deltaX) + (deltaY * deltaY) + (deltaZ * deltaZ);
        }
    }

    [PublicAPI]
    public static void ValueAddSafe<TKey, TValue, TValueItem>(
        this Dictionary<TKey, TValue> dictionary,
        TKey key,
        TValueItem valueToAdd)
        where TKey : notnull
        where TValue : ICollection<TValueItem>, new()
    {
        if (dictionary.TryGetValue(key, out TValue collection)) collection.Add(valueToAdd);
        else dictionary[key] = [ valueToAdd ];
    }

    [PublicAPI]
    public static IEnumerable<QDEdge> GetEdges(this QPoint[] points)
        => points.Select((e, i) => new QDEdge(e, points[(i + 1) % points.Length]));

    [PublicAPI]
    public static bool PolygonIntersects(this IEnumerable<QEdge> polygon, QEdge edge)
    {
        ArgumentNullException.ThrowIfNull(polygon);
        return polygon.Any(e => e.Intersects(edge));
    }

    [PublicAPI]
    public static bool PolygonIntersects(this IEnumerable<QDEdge> polygon, QDEdge edge)
    {
        ArgumentNullException.ThrowIfNull(polygon);
        return polygon.Any(e => e.Intersects(edge));
    }

    #region Third Party
    /// <remarks>
    /// This method is licensed under MIT
    /// Copyright (c) 2019 Martin Wallgren
    /// https://github.com/sehra/advent-of-code/blob/a9aaf972b7f1a36e74799d155ea6193ad861e8b8/AdventOfCode/Extensions.cs#L250-L256
    /// </remarks>
    [PublicAPI]
    public static T Multiply<T>(this IEnumerable<T> source)
        where T : IMultiplyOperators<T, T, T>
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.Aggregate((accum, value) => accum * value);
    }
    /// <remarks>
    /// This method is licensed under MIT
    /// Copyright (c) 2019 Martin Wallgren
    /// https://github.com/sehra/advent-of-code/blob/a9aaf972b7f1a36e74799d155ea6193ad861e8b8/AdventOfCode/Extensions.cs#L258-L265
    /// </remarks>
    [PublicAPI]
    public static TU Multiply<T, TU>(this IEnumerable<T> source, Func<T, TU> selector)
        where TU : IMultiplyOperators<TU, TU, TU>, IMultiplicativeIdentity<TU, TU>
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);

        return source.Aggregate(TU.MultiplicativeIdentity, (acc, value) => acc * selector(value));
    }
    #endregion

    [PublicAPI]
    public static IEnumerable<IEnumerable<T>> Permute<T>(this IEnumerable<T> sequence)
    {
        if (sequence == null)
        {
            yield break;
        }

        var list = sequence.ToArray();

        if (list.Length == 0)
        {
            yield return [];
        }
        else
        {
            var startingElementIndex = 0;

            foreach (var startingElement in list)
            {
                var index = startingElementIndex;
                var remainingItems = list.Where((_, i) => i != index);

                foreach (var permutationOfRemainder in remainingItems.Permute())
                {
                    yield return permutationOfRemainder.Prepend(startingElement);
                }

                startingElementIndex++;
            }
        }
    }

    public static TP1 GetPartOne<TP1, TP2>(this IDayHandlerSplit<TP1, TP2> self, params string[] data)
    {
        self.PartOne(data, out var value);
        return value;
    }
    public static TP2 GetPartTwo<TP1, TP2>(this IDayHandlerSplit<TP1, TP2> self, params string[] data)
    {
        self.PartTwo(data, out var value);
        return value;
    }
}
