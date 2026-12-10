#if NETSTANDARD2_0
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
        this T[] source, ReadOnlySpan<T> other) where T : IEquatable<T>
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
        this T[] source, ReadOnlySpan<T> other, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        var span = source.AsSpan();
        var done = false;
        
        while (span.Length > 0)
        {
            var index = span.IndexOf(other, comparer);
            if (index == 0) { done = true; span = span[other.Length..]; }
            else break;
        }
        return done ? span.ToArray() : (T[])source.Clone();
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
        this T[] source, ReadOnlySpan<T> other) where T : IEquatable<T>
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
        this T[] source, ReadOnlySpan<T> other, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        var span = source.AsSpan();
        var done = false;
        
        while (span.Length > 0)
        {
            var index = span.LastIndexOf(other, comparer);
            if (index == span.Length - other.Length)
            {
                done = true;
                span = span[..other.Length];
            }
            else break;
        }
        return done ? span.ToArray() : (T[])source.Clone();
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
        this T[] source, ReadOnlySpan<T> other) where T : IEquatable<T>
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
        this T[] source, ReadOnlySpan<T> other, IEqualityComparer<T> comparer)
        => source.TrimRangeStart(other, comparer).TrimRangeEnd(other, comparer);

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
        this T[] source, ReadOnlySpan<T> values) where T : IEquatable<T>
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
        this T[] source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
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
        this T[] source, ReadOnlySpan<T> values) where T : IEquatable<T>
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
        this T[] source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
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
        this T[] source, ReadOnlySpan<T> values) where T : IEquatable<T>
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
        this T[] source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
        => source.TrimStartAny(values, comparer).TrimEndAny(values, comparer);
}
/*

    // ----------------------------------------------------

#if NETSTANDARD2_0
    /// <summary>
    /// Returns the index of the first ocurrence of a value that is not any of the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static int IndexOfAnyExcept<T>(
        this T[] source, ReadOnlySpan<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.IndexOfAnyExcept(values, comparer);
    }
#endif

    /// <summary>
    /// Returns the index of the first ocurrence of a value that is not any of the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int IndexOfAnyExcept<T>(
        this T[] source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        for (int i = 0; i < source.Length; i++)
        {
            var item = source[i];
            var match = false;

            foreach (var value in values) if (comparer.Equals(item, value))
            {
                match = true;
                break;
            }
            if (!match) return i;
        }
        return -1;
    }

    // ----------------------------------------------------

#if NETSTANDARD2_0
    /// <summary>
    /// Returns the index of the last ocurrence of a value that is not any of the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static int LastIndexOfAnyExcept<T>(
        this T[] source, ReadOnlySpan<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.LastIndexOfAnyExcept(values, comparer);
    }
#endif

    /// <summary>
    /// Returns the index of the last ocurrence of a value that is not any of the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int LastIndexOfAnyExcept<T>(
        this T[] source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        for (int i = source.Length - 1; i >= 0; i--)
        {
            var item = source[i];
            var match = false;

            foreach (var value in values) if (comparer.Equals(item, value))
            {
                match = true;
                break;
            }
            if (!match) return i;
        }
        return -1;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns the indexes of the ocurrences of values that are not any of the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static List<int> IndexesOfAnyExcept<T>(
        this T[] source, ReadOnlySpan<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.IndexesOfAnyExcept(values, comparer);
    }

    /// <summary>
    /// Returns the indexes of the ocurrences of values that are not any of the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static List<int> IndexesOfAnyExcept<T>(
        this T[] source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        List<int> nums = [];
        for (int i = 0; i < source.Length; i++)
        {
            var item = source[i];
            var match = false;

            foreach (var value in values) if (comparer.Equals(item, value))
            {
                match = true;
                break;
            }
            if (!match) nums.Add(i);
        }
        return nums;
    }

    // ----------------------------------------------------

#if NETSTANDARD2_0
    /// <summary>
    /// Determines if this sequence contains any value that is not any of the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static bool ContainsAnyExcept<T>(
        this T[] source, ReadOnlySpan<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.ContainsAnyExcept(values, comparer);
    }
#endif

#if NETSTANDARD2_0
    /// <summary>
    /// Determines if this sequence contains any value that is not any of the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool ContainsAnyExcept<T>(
        this T[] source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
        => source.Length > 0
        && source.IndexOfAnyExcept(values, comparer) >= 0;
#endif

    // ----------------------------------------------------

    /// <summary>
    /// Determines if this sequence starts with any value that is not any of the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static bool StartsWithAnyExcept<T>(
        this T[] source, ReadOnlySpan<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.StartsWithAnyExcept(values, comparer);
    }

    /// <summary>
    /// Determines if this sequence starts with any value that is not any of the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool StartsWithAnyExcept<T>(
        this T[] source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
        => source.Length > 0
        && source.IndexOfAnyExcept(values, comparer) == 0;

    // ----------------------------------------------------

    /// <summary>
    /// Determines if this sequence ends with any value that is not any of the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static bool EndsWithAnyExcept<T>(
        this T[] source, ReadOnlySpan<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.EndsWithAnyExcept(values, comparer);
    }

    /// <summary>
    /// Determines if this sequence ends with any value that is not any of the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool EndsWithAnyExcept<T>(
        this T[] source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
        => source.Length > 0
        && source.LastIndexOfAnyExcept(values, comparer) == source.Length - 1;
}*/