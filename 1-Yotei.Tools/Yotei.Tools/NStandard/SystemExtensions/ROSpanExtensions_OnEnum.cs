#if NETSTANDARD2_0
using System.Buffers;
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static partial class ReadOnlySpanExtensions
{
    /// <summary>
    /// Determines if the elements of this instance are the same as the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static bool SequenceEqual<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparerEx.New<T>();
        return source.SequenceEqual(values, comparer);
    }

    /// <summary>
    /// Determines if the elements of this instance are the same as the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool SequenceEqual<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(comparer);

        var len = source.Length;
        var iter = values.GetEnumerator();

        for (int i = 0; i < len; i++)
        {
            if (!iter.MoveNext()) return false;

            var xvalue = source[i];
            var yvalue = iter.Current;
            var result = comparer.Equals(xvalue, yvalue);
            if (!result) return false;
        }
        if (iter.MoveNext()) return false;
        return true;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Determines the order of this span relative to the given sequence of values:
    /// <br/>- Less than 0: span precedes the values' sequence.
    /// <br/>- Equal to 0: span equals the values' sequence.
    /// <br/>- Greater than 0: span follows the values' sequence.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static int SequenceCompareTo<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IComparable<T>
    {
        var comparer = ComparerEx.New<T>();
        return source.SequenceCompareTo(values, comparer);
    }

    /// <summary>
    /// Determines the order of this span relative to the given sequence of values:
    /// <br/>- Less than 0: span precedes the values' sequence.
    /// <br/>- Equal to 0: span equals the values' sequence.
    /// <br/>- Greater than 0: span follows the values' sequence.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int SequenceCompareTo<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(comparer);

        var len = source.Length;
        var iter = values.GetEnumerator();

        for (int i = 0; i < len; i++)
        {
            if (!iter.MoveNext()) return +1;

            var xvalue = source[i];
            var yvalue = iter.Current;
            var result = comparer.Compare(xvalue, yvalue);
            if (result != 0) return result < 0 ? -1 : +1;
        }
        if (iter.MoveNext()) return -1;
        return 0;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns the index of the first ocurrence of the given sequence, or -1 if any.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int IndexOf<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparerEx.New<T>();
        return source.IndexOf(values, comparer);
    }

    /// <summary>
    /// Returns the index of the first ocurrence of the given sequence, or -1 if any.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int IndexOf<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(comparer);

        var span = values.ToSpan(out var buffer);
        try { return source.IndexOf(span, comparer); }
        finally
        {
            var clear = typeof(T).IsReferenceOrContainsReferences;
            if (buffer != null) ArrayPool<T>.Shared.Return(buffer, clear);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns the index of the last ocurrence of the given sequence, or -1 if any.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int LastIndexOf<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparerEx.New<T>();
        return source.LastIndexOf(values, comparer);
    }

    /// <summary>
    /// Returns the index of the last ocurrence of the given sequence, or -1 if any.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int LastIndexOf<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(comparer);

        var span = values.ToSpan(out var buffer);
        try { return source.LastIndexOf(span, comparer); }
        finally
        {
            var clear = typeof(T).IsReferenceOrContainsReferences;
            if (buffer != null) ArrayPool<T>.Shared.Return(buffer, clear);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Determines if the array contains the given sequence of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static bool Contains<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparerEx.New<T>();
        return source.Contains(values, comparer);
    }

    /// <summary>
    /// Determines if the array contains the given sequence of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool Contains<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
    {
        var span = values.ToSpan(out var array);
        try
        {
            return
                source.Length > 0 &&
                span.Length > 0 &&
                source.IndexOf(values, comparer) >= 0;
        }
        finally
        {
            var clear = typeof(T).IsReferenceOrContainsReferences;
            if (array != null) ArrayPool<T>.Shared.Return(array, clear);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Determines if the array starts with the given sequence of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static bool StartsWith<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
        => source.IndexOf(values) == 0;

    /// <summary>
    /// Determines if the array starts with the given sequence of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool StartsWith<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
        => source.IndexOf(values, comparer) == 0;

    // ----------------------------------------------------

    /// <summary>
    /// Determines if the array ends with the given sequence of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static bool EndsWith<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparerEx.New<T>();
        return source.EndsWith(values, comparer);
    }

    /// <summary>
    /// Determines if the array ends with the given sequence of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool EndsWith<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(comparer);

        var span = values.ToSpan(out var buffer);
        try
        {
            return
                source.Length > 0 &&
                source.IndexOf(span, comparer) == source.Length - span.Length;
        }
        finally
        {
            var clear = typeof(T).IsReferenceOrContainsReferences;
            if (buffer != null) ArrayPool<T>.Shared.Return(buffer, clear);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns the index of the first ocurrence of any of the given values, or -1 if none.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static int IndexOfAny<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparerEx.New<T>();
        return source.IndexOfAny(values, comparer);
    }

    /// <summary>
    /// Returns the index of the first ocurrence of any of the given values, or -1 if none.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int IndexOfAny<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        for (int i = 0; i < source.Length; i++)
        {
            var item = source[i];
            foreach (var value in values) if (comparer.Equals(item, value)) return i;
        }
        return -1;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns the index of the last ocurrence of any of the given values, or -1 if none.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static int LastIndexOfAny<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparerEx.New<T>();
        return source.LastIndexOfAny(values, comparer);
    }

    /// <summary>
    /// Returns the index of the last ocurrence of any of the given values, or -1 if none.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int LastIndexOfAny<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        for (int i = 0; i < source.Length; i++)
        {
            var item = source[i];
            foreach (var value in values) if (comparer.Equals(item, value)) return i;
        }
        return -1;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns the indexes of the ocurrences of any of the given values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static List<int> IndexesOfAny<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparerEx.New<T>();
        return source.IndexesOfAny(values, comparer);
    }

    /// <summary>
    /// Returns the indexes of the ocurrences of any of the given values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static List<int> IndexesOfAny<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        List<int> nums = []; for (int i = 0; i < source.Length; i++)
        {
            var item = source[i];
            foreach (var value in values) if (comparer.Equals(value, item))
            {
                nums.Add(i);
                break;
            }
        }
        return nums;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Determines if the array contains any of the given values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static bool ContainsAny<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparerEx.New<T>();
        return source.ContainsAny(values, comparer);
    }

    /// <summary>
    /// Determines if the array contains any of the given values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool ContainsAny<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
    {
        var span = values.ToSpan(out var array);
        try
        {
            return 
                source.Length > 0 &&
                span.Length > 0 &&
                source.IndexOfAny(values, comparer) >= 0;
        }
        finally
        {
            var clear = typeof(T).IsReferenceOrContainsReferences;
            if (array != null) ArrayPool<T>.Shared.Return(array, clear);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Determines if the array starts with any of the given values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static bool StartsWithAny<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
        => source.IndexOfAny(values) == 0;

    /// <summary>
    /// Determines if the array starts with any of the given values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool StartsWithAny<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
        => source.IndexOfAny(values, comparer) == 0;

    // ----------------------------------------------------

    /// <summary>
    /// Determines if the array ends with any of the given values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static bool EndsWithAny<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
        => source.Length > 0 && source.IndexOfAny(values) == source.Length - 1;

    /// <summary>
    /// Determines if the array ends with any of the given values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool EndsWithAny<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
        => source.Length > 0 && source.IndexOfAny(values, comparer) == source.Length - 1;

    // ----------------------------------------------------

    /// <summary>
    /// Returns the index of the first value that is NOT any of the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static int IndexOfAnyExcept<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparerEx.New<T>();
        return source.IndexOfAnyExcept(values, comparer);
    }

    /// <summary>
    /// Returns the index of the first value that is NOT any of the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int IndexOfAnyExcept<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(comparer);

        var span = values.ToSpan(out var buffer);
        try { return source.IndexOfAnyExcept(span, comparer); }
        finally
        {
            var clear = typeof(T).IsReferenceOrContainsReferences;
            if (buffer != null) ArrayPool<T>.Shared.Return(buffer, clear);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns the index of the last value that is NOT any of the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static int LastIndexOfAnyExcept<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparerEx.New<T>();
        return source.LastIndexOfAnyExcept(values, comparer);
    }

    /// <summary>
    /// Returns the index of the last value that is NOT any of the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int LastIndexOfAnyExcept<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(comparer);

        var span = values.ToSpan(out var buffer);
        try { return source.LastIndexOfAnyExcept(span, comparer); }
        finally
        {
            var clear = typeof(T).IsReferenceOrContainsReferences;
            if (buffer != null) ArrayPool<T>.Shared.Return(buffer, clear);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns the indexes of all values that are NOT any of the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static List<int> IndexesOfAnyExcept<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparerEx.New<T>();
        return source.IndexesOfAnyExcept(values, comparer);
    }

    /// <summary>
    /// Returns the indexes of all values that are NOT any of the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static List<int> IndexesOfAnyExcept<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(comparer);

        var span = values.ToSpan(out var buffer);
        try { return source.IndexesOfAnyExcept(span, comparer); }
        finally
        {
            var clear = typeof(T).IsReferenceOrContainsReferences;
            if (buffer != null) ArrayPool<T>.Shared.Return(buffer, clear);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Determines if the array contains any value EXCEPT the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static bool ContainsAnyExcept<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
        => source.IndexOfAnyExcept(values) >= 0;

    /// <summary>
    /// Determines if the array contains any value EXCEPT the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool ContainsAnyExcept<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        var span = values.ToSpan(out var array);
        try
        {
            return
                source.Length > 0 &&
                span.Length > 0 &&
                source.IndexOfAnyExcept(values, comparer) >= 0;
        }
        finally
        {
            var clear = typeof(T).IsReferenceOrContainsReferences;
            if (array != null) ArrayPool<T>.Shared.Return(array, clear);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Determines if the array starts with any value EXCEPT the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static bool StartsWithAnyExcept<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
        => source.IndexOfAnyExcept(values) == 0;

    /// <summary>
    /// Determines if the array starts with any value EXCEPT the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool StartsWithAnyExcept<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
        => source.IndexOfAnyExcept(values, comparer) == 0;

    // ----------------------------------------------------

    /// <summary>
    /// Determines if the array ends with any value EXCEPT the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static bool EndsWithAnyExcept<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
        => source.Length > 0
        && source.IndexOfAnyExcept(values) == source.Length - 1;

    /// <summary>
    /// Determines if the array ends with any value EXCEPT the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool EndsWithAnyExcept<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
        => source.Length > 0
        && source.IndexOfAnyExcept(values, comparer) == source.Length - 1;

    // ----------------------------------------------------

    /// <summary>
    /// Removes all leading elements that match any of the specified values.
    /// </summary>
    /// <typeparam name="T">The type of elements in the span.</typeparam>
    /// <param name="source">The source span.</param>
    /// <param name="values">The elements to remove from the start of the source span.</param>
    /// <returns>A span with all leading matches removed.</returns>
    public static ReadOnlySpan<T> TrimStartAny<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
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
    public static ReadOnlySpan<T> TrimStartAny<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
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
    public static ReadOnlySpan<T> TrimEndAny<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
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
    public static ReadOnlySpan<T> TrimEndAny<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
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
    public static ReadOnlySpan<T> TrimAny<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values) where T : IEquatable<T>
        => source.TrimStartAny(values).TrimEndAny(values);

    /// <summary>
    /// Removes all leading and trailing ocurrences of any of the given values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> TrimAny<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> values, IEqualityComparer<T> comparer)
        => source.TrimStartAny(values, comparer).TrimEndAny(values, comparer);

    // ----------------------------------------------------

    /// <summary>
    /// Removes all leading ocurrences of the given sequence of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> TrimStartRange<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> range) where T : IEquatable<T>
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
    public static ReadOnlySpan<T> TrimStartRange<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> range, IEqualityComparer<T> comparer)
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
            var clear = typeof(T).IsReferenceOrContainsReferences;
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
    public static ReadOnlySpan<T> TrimEndRange<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> range) where T : IEquatable<T>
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
    public static ReadOnlySpan<T> TrimEndRange<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> range, IEqualityComparer<T> comparer)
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
            var clear = typeof(T).IsReferenceOrContainsReferences;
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
    public static ReadOnlySpan<T> TrimRange<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> range) where T : IEquatable<T>
        => source.TrimStartRange(range).TrimEndRange(range);

    /// <summary>
    /// Removes all leading and trailing ocurrences of the given sequence of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> TrimRange<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> range, IEqualityComparer<T> comparer)
        => source.TrimStartRange(range, comparer).TrimEndRange(range, comparer);

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new array where the values of the given range have been added to it.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> AddRange<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> range) => source.ToArray().AddRange(range);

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
    public static ReadOnlySpan<T> InsertRange<T>(
        this ReadOnlySpan<T> source, int index, IEnumerable<T> range)
        => source.ToArray().InsertRange(index, range);

    // ----------------------------------------------------

    /// <summary>
    /// Removes the first ocurrence of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> Remove<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> range) where T : IEquatable<T>
        => source.ToArray().Remove(range);

    /// <summary>
    /// Removes the first ocurrence of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> Remove<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> range, IEqualityComparer<T> comparer)
        => source.ToArray().Remove(range, comparer);

    // ----------------------------------------------------

    /// <summary>
    /// Removes the last ocurrence of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> RemoveLast<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> range) where T : IEquatable<T>
        => source.ToArray().RemoveLast(range);

    /// <summary>
    /// Removes the last ocurrence of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> RemoveLast<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> range, IEqualityComparer<T> comparer)
        => source.ToArray().RemoveLast(range, comparer);

    // ----------------------------------------------------

    /// <summary>
    /// Removes all ocurrences of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> RemoveAll<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> range) where T : IEquatable<T>
        => source.ToArray().RemoveAll(range);

    /// <summary>
    /// Removes all ocurrences of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> RemoveAll<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> range, IEqualityComparer<T> comparer)
        => source.ToArray().RemoveAll(range, comparer);
}