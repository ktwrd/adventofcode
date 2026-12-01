/*
 * MIT License
 * 
 * Copyright (c) 2022-2025 Kate Ward <kate@dariox.club>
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
namespace AdventOfCode;

public static class Extensions
{
    public static long StraightLineDistanceL(this QVector3 self, QVector3 other)
    {
        if (self == other) return 0;
        var deltaX = (long)self.X - other.X;
        var deltaY = (long)self.Y - other.Y;
        var deltaZ = (long)self.Z - other.Z;
        return (deltaX * deltaX) + (deltaY * deltaY) + (deltaZ * deltaZ);
    }
    public static int StraightLineDistance(this QVector3 self, QVector3 other)
    {
        if (self == other) return 0;
        var deltaX = self.X - other.X;
        var deltaY = self.Y - other.Y;
        var deltaZ = self.Z - other.Z;
        return (deltaX * deltaX) + (deltaY * deltaY) + (deltaZ * deltaZ);
    }

    public static QDEdge[] GetEdges(this QPoint[] points)
        => points.Select((e, i) => new QDEdge(e, points[(i + 1) % points.Length]))
                 .ToArray();

    public static bool PolygonIntersects(this IEnumerable<QEdge> polygon, QEdge edge) => polygon.Any(e => e.Intersects(edge));
    public static bool PolygonIntersects(this IEnumerable<QDEdge> polygon, QDEdge edge) => polygon.Any(e => e.Intersects(edge));

    public static IEnumerable<IEnumerable<T>> Permute<T>(this IEnumerable<T> sequence)
{
    // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
    if (sequence == null)
    {
        yield break;
    }

    var list = sequence.ToList();

    if (!list.Any())
    {
        yield return Enumerable.Empty<T>();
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
}
