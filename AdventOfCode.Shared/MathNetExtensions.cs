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
using MathNet.Numerics.LinearAlgebra;

namespace AdventOfCode;

public static class MathNetExtensions
{
    public static QPoint ToQPoint(this Vector<double> v)
        => new(
            Convert.ToInt32(Math.Round(v[0])),
            Convert.ToInt32(Math.Round(v[1])));
    public static QPoint ToQPointFloor(this Vector<double> v)
        => new(
            Convert.ToInt32(Math.Floor(v[0])),
            Convert.ToInt32(Math.Floor(v[1])));
    public static QPoint ToQPointCeil(this Vector<double> v)
        => new(
            Convert.ToInt32(Math.Ceiling(v[0])),
            Convert.ToInt32(Math.Ceiling(v[1])));
    
    
    public static Vector<double> ToVector(this QPoint point)
        => Vector<double>.Build.Dense([point.X, point.Y]);
        
    public static Vector<double> ToVector(this QLPoint point)
        => Vector<double>.Build.Dense([point.X, point.Y]);
    
    public static Vector<double> ToVector(this QDPoint point)
        => Vector<double>.Build.Dense([point.X, point.Y]);
}