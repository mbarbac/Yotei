#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static partial class ROSpanExtensions
{
#if NETSTANDARD2_0
    /// <summary>
    /// Determines whether this sequence is equal to the other given one by comparing their
    /// elements.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool SequenceEqual<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> other, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        var xlen = source.Length;
        var ylen = other.Length;
        if (xlen != ylen) return false;

        for (int i = 0; i < xlen; i++)
        {
            var xvalue = source[i];
            var yvalue = other[i];
            var same = comparer.Equals(xvalue, yvalue);
            if (!same) return false;
        }
        return true;
    }
#endif

    // ----------------------------------------------------

    /// <summary>
    /// Return an integer that determines the relative order of this sequence with respect to the
    /// other given one:
    /// <br/>- Less than 0: this sequence preceeds the other one.
    /// <br/>- Equal to 0: this sequence appears at the same position as the other one.
    /// <br/>- Greater than 0: this sequence follows the other one.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int SequenceCompareTo<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> other, IComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        var xlen = source.Length;
        var ylen = other.Length;

        if (xlen < ylen) return -1;
        if (xlen > ylen) return +1;

        for (int i = 0; i < xlen; i++)
        {
            var xvalue = source[i];
            var yvalue = other[i];
            var result = comparer.Compare(xvalue, yvalue);
            if (result != 0) return result;
        }
        return 0;
    }

    // ----------------------------------------------------

#if NETSTANDARD2_0
    /// <summary>
    /// Returns the index of the first ocurrence of the other sequence, or -1 if not found.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int IndexOf<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> other, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        if (source.Length == 0 && other.Length == 0) return 0; // Standard behavior!
        if (source.Length == 0) return -1;
        if (other.Length == 0) return -1;
        if (other.Length > source.Length) return -1;

        for (int i = 0; i < source.Length; i++)
        {
            var match = 0; for (int k = 0; k < other.Length; k++)
            {
                var j = i + k; if (j >= source.Length) break;
                var x = source[j];
                var y = other[k];
                if (comparer.Equals(x, y)) match++; else break;
            }
            if (match == other.Length) return i;
        }
        return -1;
    }
#endif

    // ----------------------------------------------------

#if NETSTANDARD2_0
    /// <summary>
    /// Returns the index of the last ocurrence of the other sequence, or -1 if not found.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int LastIndexOf<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> other, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        if (source.Length == 0 && other.Length == 0) return 0; // Standard behavior!
        if (source.Length == 0) return -1;
        if (other.Length == 0) return -1;
        if (other.Length > source.Length) return -1;

        for (int i = source.Length - 1; i >= 0; i--)
        {
            var match = 0; for (int k = 0; k < other.Length; k++)
            {
                var j = i + k; if (j >= source.Length) break;
                var x = source[j];
                var y = other[k];
                if (comparer.Equals(x, y)) match++; else break;
            }
            if (match == other.Length) return i;
        }
        return -1;
    }
#endif

    // ----------------------------------------------------

    /// <summary>
    /// Returns the indexes of the ocurrences of the other sequence.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static List<int> IndexesOf<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> other) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.IndexesOf(other, comparer);
    }

    /// <summary>
    /// Returns the indexes of the ocurrences of the other sequence.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static List<int> IndexesOf<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> other, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        if (source.Length == 0 && other.Length == 0) return []; // Standard behavior!
        if (source.Length == 0) return [];
        if (other.Length == 0) return [];
        if (other.Length > source.Length) return [];

        List<int> nums = []; for (int i = 0; i < source.Length; i++)
        {
            var match = 0; for (int k = 0; k < other.Length; k++)
            {
                var j = i + k; if (j >= source.Length) break;
                var x = source[j];
                var y = other[k];
                if (comparer.Equals(x, y)) match++; else break;
            }
            if (match == other.Length)
            {
                nums.Add(i);
                i += other.Length - 1;
            }
        }
        return nums;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Determines if this sequence contains the other given one.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <returns></returns>
    public static bool Contains<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> other) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.Contains(other, comparer);
    }

    /// <summary>
    /// Determines if this sequence contains the other given one.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool Contains<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> other, IEqualityComparer<T> comparer)
        => source.Length > 0
        && other.Length > 0
        && source.IndexOf(other, comparer) >= 0;

    // ----------------------------------------------------

#if NETSTANDARD2_0
    /// <summary>
    /// Determines if this sequence starts with the other given one.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool StartsWith<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> other, IEqualityComparer<T> comparer)
        => source.IndexOf(other, comparer) == 0;
#endif

    // ----------------------------------------------------

#if NETSTANDARD2_0
    /// <summary>
    /// Determines if this sequence ends with the other given one.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool EndsWith<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> other, IEqualityComparer<T> comparer)
        => source.IndexOf(other, comparer) == source.Length - other.Length;
#endif

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where all leading ocurrences of the given one have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> TrimRangeStart<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> other) where T : IEquatable<T>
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
    public static ReadOnlySpan<T> TrimRangeStart<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> other, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        var done = false; while (source.Length > 0)
        {
            var index = source.IndexOf(other, comparer);
            if (index == 0) { done = true; source = source[other.Length..]; }
            else break;
        }
        return done ? source : source.Clone();
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where all trailing ocurrences of the given one have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> TrimRangeEnd<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> other) where T : IEquatable<T>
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
    public static ReadOnlySpan<T> TrimRangeEnd<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> other, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        var done = false; while (source.Length > 0)
        {
            var index = source.LastIndexOf(other, comparer);
            if (index == source.Length - other.Length)
            {
                done = true;
                source = source[..other.Length];
            }
            else break;
        }
        return done ? source : source.Clone();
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
    public static ReadOnlySpan<T> TrimRange<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> other) where T : IEquatable<T>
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
    public static ReadOnlySpan<T> TrimRange<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> other, IEqualityComparer<T> comparer)
        => source.TrimRangeStart(other, comparer).TrimRangeEnd(other, comparer);

    // ----------------------------------------------------

#if NETSTANDARD2_0
    /// <summary>
    /// Returns the index of the first ocurrence of any of the given values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int IndexOfAny<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        for (int i = 0; i < source.Length; i++)
        {
            var item = source[i];
            foreach (var value in values) if (comparer.Equals(item, value)) return i;
        }
        return -1;
    }
#endif

    // ----------------------------------------------------

#if NETSTANDARD2_0
    /// <summary>
    /// Returns the index of the last ocurrence of any of the given values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int LastIndexOfAny<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        for (int i = source.Length - 1; i >= 0; i--)
        {
            var item = source[i];
            foreach (var value in values) if (comparer.Equals(item, value)) return i;
        }
        return -1;
    }
#endif

    // ----------------------------------------------------

    /// <summary>
    /// Returns the indexes of the ocurrences of any of the given values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static List<int> IndexesOfAny<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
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
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        List<int> nums = []; for (int i = 0; i < source.Length; i++)
        {
            var item = source[i];
            foreach (var value in values) if (comparer.Equals(item, value))
            {
                nums.Add(i);
                break;
            }
        }
        return nums;
    }

    // ----------------------------------------------------

#if NETSTANDARD2_0
    /// <summary>
    /// Determines if this sequence contains any of the given values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static bool ContainsAny<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.ContainsAny(values, comparer);
    }
#endif

#if NETSTANDARD2_0
    /// <summary>
    /// Determines if this sequence contains any of the given values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool ContainsAny<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
        => source.Length > 0
        && values.Length > 0
        && source.IndexOfAny(values, comparer) >= 0;
#endif

    // ----------------------------------------------------

    /// <summary>
    /// Determines if this sequence starts with any of the given values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static bool StartsWithAny<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.StartsWithAny(values, comparer);
    }

    /// <summary>
    /// Determines if this sequence starts with any of the given values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool StartsWithAny<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
        => source.Length > 0
        && source.IndexOfAny(values, comparer) == 0;

    // ----------------------------------------------------

    /// <summary>
    /// Determines if this sequence ends with any of the given values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static bool EndsWithAny<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.EndsWithAny(values, comparer);
    }

    /// <summary>
    /// Determines if this sequence ends with any of the given values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool EndsWithAny<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
        => source.Length > 0
        && source.LastIndexOfAny(values, comparer) == source.Length - 1;

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where all leading ocurrences of the any of the given values have
    /// been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> TrimStartAny<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values) where T : IEquatable<T>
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
    public static ReadOnlySpan<T> TrimStartAny<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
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
    public static ReadOnlySpan<T> TrimEndAny<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values) where T : IEquatable<T>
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
    public static ReadOnlySpan<T> TrimEndAny<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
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
    public static ReadOnlySpan<T> TrimAny<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values) where T : IEquatable<T>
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
    public static ReadOnlySpan<T> TrimAny<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
        => source.TrimStartAny(values, comparer).TrimEndAny(values, comparer);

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
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.IndexOfAnyExcept(values, comparer);
    }
#endif

    // ----------------------------------------------------

    /// <summary>
    /// Returns the index of the first ocurrence of a value that is not any of the given ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="values"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int IndexOfAnyExcept<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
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
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values) where T : IEquatable<T>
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
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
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
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values) where T : IEquatable<T>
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
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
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
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values) where T : IEquatable<T>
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
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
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
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values) where T : IEquatable<T>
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
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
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
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values) where T : IEquatable<T>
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
        this ReadOnlySpan<T> source, ReadOnlySpan<T> values, IEqualityComparer<T> comparer)
        => source.Length > 0
        && source.LastIndexOfAnyExcept(values, comparer) == source.Length - 1;

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new array where the values of the given range have been added to it.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> AddRange<T>(
        this ReadOnlySpan<T> source, ReadOnlySpan<T> range) => source.ToArray().AddRange(range);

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
        this ReadOnlySpan<T> source, int index, ReadOnlySpan<T> range)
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
        this ReadOnlySpan<T> source, ReadOnlySpan<T> range) where T : IEquatable<T>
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
        this ReadOnlySpan<T> source, ReadOnlySpan<T> range, IEqualityComparer<T> comparer)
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
        this ReadOnlySpan<T> source, ReadOnlySpan<T> range) where T : IEquatable<T>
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
        this ReadOnlySpan<T> source, ReadOnlySpan<T> range, IEqualityComparer<T> comparer)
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
        this ReadOnlySpan<T> source, ReadOnlySpan<T> range) where T : IEquatable<T>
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
        this ReadOnlySpan<T> source, ReadOnlySpan<T> range, IEqualityComparer<T> comparer)
        => source.ToArray().RemoveAll(range, comparer);
}