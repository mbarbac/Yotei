#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static partial class ArrayExtension
{
    /*
     
     // ---------------------------------------------------

    /// <summary>
    /// Removes all leading elements that match any of the specified values.
    /// </summary>
    /// <typeparam name="T">The type of elements in the span.</typeparam>
    /// <param name="source">The source span.</param>
    /// <param name="values">The elements to remove from the start of the source span.</param>
    /// <returns>A span with all leading matches removed.</returns>
    public static Span<T> TrimStartAny<T>(
        this Span<T> source, ReadOnlySpan<T> values) where T : IEquatable<T>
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
        this Span<T> source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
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
        this Span<T> source, ReadOnlySpan<T> values) where T : IEquatable<T>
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
        this Span<T> source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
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
        this Span<T> source, ReadOnlySpan<T> values) where T : IEquatable<T>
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
        this Span<T> source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
        => source.TrimStartAny(values, comparer).TrimEndAny(values, comparer);
     */
}