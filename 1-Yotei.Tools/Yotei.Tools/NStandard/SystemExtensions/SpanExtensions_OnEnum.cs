#if NETSTANDARD2_0
using System.Buffers;
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static partial class SpanExtensions
{
    /// <summary>
    /// Returns a new instance where all leading ocurrences of the given one have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <returns></returns>
    public static Span<T> TrimRangeStart<T>(
        this Span<T> source, IEnumerable<T> other) where T : IEquatable<T>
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
    public static Span<T> TrimRangeStart<T>(
        this Span<T> source, IEnumerable<T> other, IEqualityComparer<T> comparer)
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
    public static Span<T> TrimRangeEnd<T>(
        this Span<T> source, IEnumerable<T> other) where T : IEquatable<T>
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
    public static Span<T> TrimRangeEnd<T>(
        this Span<T> source, IEnumerable<T> other, IEqualityComparer<T> comparer)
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
    public static Span<T> TrimRange<T>(
        this Span<T> source, IEnumerable<T> other) where T : IEquatable<T>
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
    public static Span<T> TrimRange<T>(
        this Span<T> source, IEnumerable<T> other, IEqualityComparer<T> comparer)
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
    public static Span<T> TrimStartAny<T>(
        this Span<T> source, IEnumerable<T> values) where T : IEquatable<T>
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
    public static Span<T> TrimStartAny<T>(
        this Span<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        var done = false;

    LOOP:
        foreach (var value in values)
        {
            if (source.Length == 0) break;
            if (comparer.Equals(value, source[0]))
            {
                source = source[1..];
                done = true;
                goto LOOP;
            }
        }
        return done ? source : source.Clone();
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
    public static Span<T> TrimEndAny<T>(
        this Span<T> source, IEnumerable<T> values) where T : IEquatable<T>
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
    public static Span<T> TrimEndAny<T>(
        this Span<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        var done = false;

    LOOP:
        foreach (var value in values)
        {
            if (source.Length == 0) break;
            if (comparer.Equals(value, source[^1]))
            {
                source = source[..^1];
                done = true;
                goto LOOP;
            }
        }
        return done ? source : source.Clone();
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
    public static Span<T> TrimAny<T>(
        this Span<T> source, IEnumerable<T> values) where T : IEquatable<T>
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
    public static Span<T> TrimAny<T>(
        this Span<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
        => source.TrimStartAny(values, comparer).TrimEndAny(values, comparer);
    
    // ----------------------------------------------------

    /// <summary>
    /// Returns a new array where the values of the given range have been added to it.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static Span<T> AddRange<T>(
        this Span<T> source, IEnumerable<T> range) => source.ToArray().AddRange(range);

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new array where the values of the given range have been inserted into it,
    /// starting at the given index.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="index"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static Span<T> InsertRange<T>(
        this Span<T> source, int index, IEnumerable<T> range)
        => source.ToArray().InsertRange(index, range);

    // ----------------------------------------------------

    /// <summary>
    /// Removes the first ocurrence of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static Span<T> Remove<T>(
        this Span<T> source, IEnumerable<T> range) where T : IEquatable<T>
        => source.ToArray().Remove(range);

    /// <summary>
    /// Removes the first ocurrence of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static Span<T> Remove<T>(
        this Span<T> source, IEnumerable<T> range, IEqualityComparer<T> comparer)
        => source.ToArray().Remove(range, comparer);

    // ----------------------------------------------------

    /// <summary>
    /// Removes the last ocurrence of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static Span<T> RemoveLast<T>(
        this Span<T> source, IEnumerable<T> range) where T : IEquatable<T>
        => source.ToArray().RemoveLast(range);

    /// <summary>
    /// Removes the last ocurrence of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static Span<T> RemoveLast<T>(
        this Span<T> source, IEnumerable<T> range, IEqualityComparer<T> comparer)
        => source.ToArray().RemoveLast(range, comparer);

    // ----------------------------------------------------

    /// <summary>
    /// Removes all ocurrences of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static Span<T> RemoveAll<T>(
        this Span<T> source, IEnumerable<T> range) where T : IEquatable<T>
        => source.ToArray().RemoveAll(range);

    /// <summary>
    /// Removes all ocurrences of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static Span<T> RemoveAll<T>(
        this Span<T> source, IEnumerable<T> range, IEqualityComparer<T> comparer)
        => source.ToArray().RemoveAll(range, comparer);
}