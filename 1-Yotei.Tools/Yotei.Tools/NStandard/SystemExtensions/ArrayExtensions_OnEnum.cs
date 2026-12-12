#if NETSTANDARD2_0
using System.Buffers;
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static partial class ArrayExtensions
{
    /// <summary>
    /// Returns a new instance where all leading ocurrences of the given one have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <returns></returns>
    public static T[] TrimRangeStart<T>(
        this T[] source, IEnumerable<T> other) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.TrimRangeStart(other, comparer);
    }

    /// <summary>
    /// Returns a new instance where all leading ocurrences of the given one have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static T[] TrimRangeStart<T>(
        this T[] source, IEnumerable<T> other, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(other);
        ArgumentNullException.ThrowIfNull(comparer);

        var span = other.ToSpan(out var array);
        try
        {
            return source.TrimRangeStart(span, comparer);
        }
        finally
        {
            var clear = typeof(T).IsReferenceOrContainsReferences;
            if (array != null) ArrayPool<T>.Shared.Return(array, clear);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where all trailing ocurrences of the given one have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <returns></returns>
    public static T[] TrimRangeEnd<T>(
        this T[] source, IEnumerable<T> other) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.TrimRangeEnd(other, comparer);
    }

    /// <summary>
    /// Returns a new instance where all trailing ocurrences of the given one have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static T[] TrimRangeEnd<T>(
        this T[] source, IEnumerable<T> other, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(other);
        ArgumentNullException.ThrowIfNull(comparer);

        var span = other.ToSpan(out var array);
        try
        {
            return source.TrimRangeEnd(span, comparer);
        }
        finally
        {
            var clear = typeof(T).IsReferenceOrContainsReferences;
            if (array != null) ArrayPool<T>.Shared.Return(array, clear);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where all leading and trailing ocurrences of the given one have
    /// been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <returns></returns>
    public static T[] TrimRange<T>(
        this T[] source, IEnumerable<T> other) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.TrimRange(other, comparer);
    }

    /// <summary>
    /// Returns a new instance where all leading and trailing ocurrences of the given one have
    /// been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static T[] TrimRange<T>(
        this T[] source, IEnumerable<T> other, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(other);
        ArgumentNullException.ThrowIfNull(comparer);

        var span = other.ToSpan(out var array);
        try
        {
            return source.TrimRange(span, comparer);
        }
        finally
        {
            var clear = typeof(T).IsReferenceOrContainsReferences;
            if (array != null) ArrayPool<T>.Shared.Return(array, clear);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where all leading ocurrences of the any of the given values have
    /// been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static T[] TrimStartAny<T>(
        this T[] source, IEnumerable<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.TrimStartAny(values, comparer);
    }

    /// <summary>
    /// Returns a new instance where all leading ocurrences of the any of the given values have
    /// been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static T[] TrimStartAny<T>(
        this T[] source, IEnumerable<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        var span = source.AsSpan();
        var done = false;

    LOOP:
        foreach (var value in values)
        {
            if (span.Length == 0) break;
            if (comparer.Equals(value, span[0]))
            {
                span = span[1..];
                done = true;
                goto LOOP;
            }
        }
        return done ? span.ToArray() : (T[])source.Clone();
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where all trailing ocurrences of the any of the given values have
    /// been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static T[] TrimEndAny<T>(
        this T[] source, IEnumerable<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.TrimEndAny(values, comparer);
    }

    /// <summary>
    /// Returns a new instance where all trailing ocurrences of the any of the given values have
    /// been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static T[] TrimEndAny<T>(
        this T[] source, IEnumerable<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        var span = source.AsSpan();
        var done = false;

    LOOP:
        foreach (var value in values)
        {
            if (span.Length == 0) break;
            if (comparer.Equals(value, span[^1]))
            {
                span = span[..^1];
                done = true;
                goto LOOP;
            }
        }
        return done ? span.ToArray() : (T[])source.Clone();
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where all leading and trailing ocurrences of the any of the given
    /// values have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static T[] TrimAny<T>(
        this T[] source, IEnumerable<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.TrimAny(values, comparer);
    }

    /// <summary>
    /// Returns a new instance where all leading and trailing ocurrences of the any of the given
    /// values have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static T[] TrimAny<T>(
        this T[] source, IEnumerable<T> values, IEqualityComparer<T> comparer)
        => source.TrimStartAny(values, comparer).TrimEndAny(values, comparer);

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where the values of the given range have been added to it.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static T[] AddRange<T>(this T[] source, IEnumerable<T> range)
    {
        ArgumentNullException.ThrowIfNull(range);

        var span = range.ToSpan(out var array);
        try
        {
            var result = source.AddRange(span);
            return result;
        }
        finally
        {
            var clear = typeof(T).IsReferenceOrContainsReferences;
            if (array != null) ArrayPool<T>.Shared.Return(array, clear);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where the values of the given range have been inserted into it,
    /// starting at the given index.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="index"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static T[] InsertRange<T>(this T[] source, int index, IEnumerable<T> range)
    {
        ArgumentNullException.ThrowIfNull(range);

        var span = range.ToSpan(out var array);
        try
        {
            var result = source.InsertRange(index, span);
            return result;
        }
        finally
        {
            var clear = typeof(T).IsReferenceOrContainsReferences;
            if (array != null) ArrayPool<T>.Shared.Return(array, clear);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Removes the first ocurrence of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static T[] Remove<T>(this T[] source, IEnumerable<T> range) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.Remove(range, comparer);
    }

    /// <summary>
    /// Removes the first ocurrence of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static T[] Remove<T>(
        this T[] source, IEnumerable<T> range, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(range);

        var span = range.ToSpan(out var array);
        try
        {
            var result = source.Remove(span, comparer);
            return result;
        }
        finally
        {
            var clear = typeof(T).IsReferenceOrContainsReferences;
            if (array != null) ArrayPool<T>.Shared.Return(array, clear);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Removes the last ocurrence of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static T[] RemoveLast<T>(this T[] source, IEnumerable<T> range) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.RemoveLast(range, comparer);
    }

    /// <summary>
    /// Removes the last ocurrence of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static T[] RemoveLast<T>(
        this T[] source, IEnumerable<T> range, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(range);

        var span = range.ToSpan(out var array);
        try
        {
            var result = source.RemoveLast(span, comparer);
            return result;
        }
        finally
        {
            var clear = typeof(T).IsReferenceOrContainsReferences;
            if (array != null) ArrayPool<T>.Shared.Return(array, clear);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Removes all ocurrences of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static T[] RemoveAll<T>(this T[] source, IEnumerable<T> range) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.RemoveAll(range, comparer);
    }

    /// <summary>
    /// Removes all ocurrences of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static T[] RemoveAll<T>(
        this T[] source, IEnumerable<T> range, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(range);

        var span = range.ToSpan(out var array);
        try
        {
            var result = source.RemoveAll(span, comparer);
            return result;
        }
        finally
        {
            var clear = typeof(T).IsReferenceOrContainsReferences;
            if (array != null) ArrayPool<T>.Shared.Return(array, clear);
        }
    }
}