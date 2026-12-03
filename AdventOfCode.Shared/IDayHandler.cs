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

/// <summary>
/// When implementing this, please make sure that it's on a class, and you have <see cref="AdventAttribute"/> on it.
/// </summary>
public interface IDayHandler : IDayHandler<long, long>
{
}

/// <summary>
/// When implementing this, please make sure that it's on a class, and you have <see cref="AdventAttribute"/> on it.
/// </summary>
public interface IDayHandler<TP1, TP2>
{
    void Run(string[] content, out TP1 partOne, out TP2 partTwo);
}

/// <summary>
/// When implementing this, please make sure that it's on a class, and you have <see cref="AdventAttribute"/> on it.
/// </summary>
public interface IDayHandlerSplit : IDayHandlerSplit<long, long>
{
}

/// <summary>
/// When implementing this, please make sure that it's on a class, and you have <see cref="AdventAttribute"/> on it.
/// </summary>
public interface IDayHandlerSplit<TP1, TP2>
{
    public void PartOne(string[] content, out TP1 result);
    public void PartTwo(string[] content, out TP2 result);
}