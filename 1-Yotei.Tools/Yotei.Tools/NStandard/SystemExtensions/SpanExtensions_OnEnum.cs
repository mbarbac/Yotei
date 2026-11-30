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
    /// Removes all leading elements that match any of the specified values.
    /// </summary>
    /// <typeparam name="T">The type of elements in the span.</typeparam>
    /// <param name="source">The source span.</param>
    /// <param name="values">The elements to remove from the start of the source span.</param>
    /// <returns>A span with all leading matches removed.</returns>
    public static Span<T> TrimStartAny<T>(
        this Span<T> source, IEnumerable<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparerEx.New<T>();
        return source.TrimStartAny(values, comparer);
    }

    /// <summary>
    /// Removes all leading ocurrences of any of the given values.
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

    LOOP:
        foreach (var value in values)
        {
            if (source.Length == 0) break;
            if (comparer.Equals(value, source[0])) { source = source[1..]; goto LOOP; }
        }
        return source;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Removes all trailing elements that match any of the specified values.
    /// </summary>
    /// <typeparam name="T">The type of elements in the span.</typeparam>
    /// <param name="source">The source span.</param>
    /// <param name="values">The elements to remove from the start of the source span.</param>
    /// <returns>A span with all leading matches removed.</returns>
    public static Span<T> TrimEndAny<T>(
        this Span<T> source, IEnumerable<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparerEx.New<T>();
        return source.TrimEndAny(values, comparer);
    }

    /// <summary>
    /// Removes all trailing ocurrences of any of the given values.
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

    LOOP:
        foreach (var value in values)
        {
            if (source.Length == 0) break;
            if (comparer.Equals(value, source[^1])) { source = source[..^1]; goto LOOP; }
        }
        return source;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Removes all leading and trailing elements that match any of the specified values.
    /// </summary>
    /// <typeparam name="T">The type of elements in the span.</typeparam>
    /// <param name="source">The source span.</param>
    /// <param name="values">The elements to remove from the start of the source span.</param>
    /// <returns>A span with all leading matches removed.</returns>
    public static Span<T> TrimAny<T>(
        this Span<T> source, IEnumerable<T> values) where T : IEquatable<T>
        => source.TrimStartAny(values).TrimEndAny(values);

    /// <summary>
    /// Removes all leading and trailing ocurrences of any of the given values.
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
    /// Removes all leading ocurrences of the given sequence of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static Span<T> TrimStartRange<T>(
        this Span<T> source, IEnumerable<T> range) where T : IEquatable<T>
    {
        var comparer = EqualityComparerEx.New<T>();
        return source.TrimStartRange(range, comparer);
    }

    /// <summary>
    /// Removes all leading ocurrences of the given sequence of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static Span<T> TrimStartRange<T>(
        this Span<T> source, IEnumerable<T> range, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        var span = range.ToSpan(out var array);
        try
        {
            while (source.Length > 0)
            {
                var index = source.IndexOf(span, comparer);
                if (index == 0) source = source[span.Length..];
                else break;
            }
            return source;
        }
        finally
        {
            var clear = RuntimeHelpers.IsReferenceOrContainsReferences<T>();
            if (array != null) ArrayPool<T>.Shared.Return(array, clear);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Removes all trailing ocurrences of the given sequence of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static Span<T> TrimEndRange<T>(
        this Span<T> source, IEnumerable<T> range) where T : IEquatable<T>
    {
        var comparer = EqualityComparerEx.New<T>();
        return source.TrimEndRange(range, comparer);
    }

    /// <summary>
    /// Removes all trailing ocurrences of the given sequence of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static Span<T> TrimEndRange<T>(
        this Span<T> source, IEnumerable<T> range, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        var span = range.ToSpan(out var array);
        try
        {
            while (source.Length > 0)
            {
                var index = source.LastIndexOf(span, comparer);
                if (index == source.Length - span.Length) source = source[..^span.Length];
                else break;
            }
            return source;
        }
        finally
        {
            var clear = RuntimeHelpers.IsReferenceOrContainsReferences<T>();
            if (array != null) ArrayPool<T>.Shared.Return(array, clear);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Removes all leading and trailing ocurrences of the given sequence of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static Span<T> TrimRange<T>(
        this Span<T> source, IEnumerable<T> range) where T : IEquatable<T>
        => source.TrimStartRange(range).TrimEndRange(range);

    /// <summary>
    /// Removes all leading and trailing ocurrences of the given sequence of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static Span<T> TrimRange<T>(
        this Span<T> source, IEnumerable<T> range, IEqualityComparer<T> comparer)
        => source.TrimStartRange(range, comparer).TrimEndRange(range, comparer);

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