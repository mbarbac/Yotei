#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static partial class ROSpanExtensions
{
    /// <summary>
    /// Returns a new instance that is a clone of the original one. If requested, its elements
    /// also are deep clones of the original ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="deep"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> Clone<T>(this ReadOnlySpan<T> source, bool deep = false)
    {
        var span = source.ToArray();
        if (deep) for (int i = 0; i < source.Length; i++) span[i] = source[i].TryClone()!;
        return span;
    }

    // ----------------------------------------------------

#if NETSTANDARD2_0
    /// <summary>
    /// Returns the index of the first ocurrence of the given value, or -1 if any.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int IndexOf<T>(this ReadOnlySpan<T> source, T value, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);
        return source.IndexOf(x => comparer.Equals(x, value));
    }
#endif

    /// <summary>
    /// Returns the index of the first value that matches the given predicate, or -1 if any.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static int IndexOf<T>(this ReadOnlySpan<T> source, Predicate<T> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        for (int i = 0; i < source.Length; i++) if (predicate(source[i])) return i;
        return -1;
    }

    // ----------------------------------------------------

#if NETSTANDARD2_0
    /// <summary>
    /// Returns the index of the last ocurrence of the given value, or -1 if any.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int LastIndexOf<T>(this ReadOnlySpan<T> source, T value, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);
        return source.LastIndexOf(x => comparer.Equals(x, value));
    }
#endif

    /// <summary>
    /// Returns the index of the last value that matches the given predicate, or -1 if any.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static int LastIndexOf<T>(this ReadOnlySpan<T> source, Predicate<T> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        for (int i = source.Length - 1; i >= 0; i--) if (predicate(source[i])) return i;
        return -1;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns the indexes of the ocurrences of the given value.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static List<int> IndexesOf<T>(this ReadOnlySpan<T> source, T value) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.IndexesOf(x => comparer.Equals(x, value));
    }

    /// <summary>
    /// Returns the indexes of the ocurrences of the given value.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static List<int> IndexesOf<T>(this ReadOnlySpan<T> source, T value, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);
        return source.IndexesOf(x => comparer.Equals(x, value));
    }

    /// <summary>
    /// Returns the indexes of the ocurrences of the given value.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static List<int> IndexesOf<T>(this ReadOnlySpan<T> source, Predicate<T> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        List<int> nums = [];
        for (int i = 0; i < source.Length; i++) if (predicate(source[i])) nums.Add(i);
        return nums;
    }

    // ----------------------------------------------------

#if NETSTANDARD2_0
    /// <summary>
    /// Determines if this instance contains the given value.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool Contains<T>(
        this ReadOnlySpan<T> source, T value, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);
        return source.Contains(x => comparer.Equals(x, value));
    }
#endif

    /// <summary>
    /// Determines if this instance contains a value that matches the given predicate.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static bool Contains<T>(
        this ReadOnlySpan<T> source, Predicate<T> predicate)
        => source.Length > 0
        && source.IndexOf(predicate) >= 0;

    // ----------------------------------------------------

    /// <summary>
    /// Determines if this instance starts with the given value.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static bool StartsWith<T>(
        this ReadOnlySpan<T> source, T value) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.StartsWith(x => comparer.Equals(x, value));
    }

#if NETSTANDARD2_0
    /// <summary>
    /// Determines if this instance starts with the given value.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool StartsWith<T>(
        this ReadOnlySpan<T> source, T value, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);
        return source.StartsWith(x => comparer.Equals(x, value));
    }
#endif

    /// <summary>
    /// Determines if this instance starts with the given value.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static bool StartsWith<T>(
        this ReadOnlySpan<T> source, Predicate<T> predicate)
        => source.Length > 0
        && source.IndexOf(predicate) == 0;

    // ----------------------------------------------------

    /// <summary>
    /// Determines if this instance ends with the given value.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static bool EndsWith<T>(
        this ReadOnlySpan<T> source, T value) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.EndsWith(x => comparer.Equals(x, value));
    }

#if NETSTANDARD2_0
    /// <summary>
    /// Determines if this instance ends with the given value.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static bool EndsWith<T>(
        this ReadOnlySpan<T> source, T value, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);
        return source.EndsWith(x => comparer.Equals(x, value));
    }
#endif

    /// <summary>
    /// Determines if this instance ends with the given value.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static bool EndsWith<T>(
        this ReadOnlySpan<T> source, Predicate<T> predicate)
        => source.Length > 0
        && source.LastIndexOf(predicate) == source.Length - 1;

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where all leading ocurrences of the given value have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> TrimStart<T>(
        this ReadOnlySpan<T> source, T value) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.TrimStart(x => comparer.Equals(x, value));
    }

    /// <summary>
    /// Returns a new instance where all leading ocurrences of the given value have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> TrimStart<T>(
        this ReadOnlySpan<T> source, T value, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);
        return source.TrimStart(x => comparer.Equals(x, value));
    }

    /// <summary>
    /// Returns a new instance where all leading ocurrences of the values that match the given
    /// predicate have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> TrimStart<T>(
        this ReadOnlySpan<T> source, Predicate<T> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        var done = false; while (source.Length > 0)
        {
            if (predicate(source[0])) { done = true; source = source[1..]; }
            else break;
        }
        return done ? source : source.Clone();
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where all trailing ocurrences of the given value have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> TrimEnd<T>(
        this ReadOnlySpan<T> source, T value) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.TrimEnd(x => comparer.Equals(x, value));
    }

    /// <summary>
    /// Returns a new instance where all trailing ocurrences of the given value have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> TrimEnd<T>(
        this ReadOnlySpan<T> source, T value, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);
        return source.TrimEnd(x => comparer.Equals(x, value));
    }

    /// <summary>
    /// Returns a new instance where all trailing ocurrences of the values that match the given
    /// predicate have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> TrimEnd<T>(
        this ReadOnlySpan<T> source, Predicate<T> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        var done = false; while (source.Length > 0)
        {
            if (predicate(source[^1])) { done = true; source = source[..^1]; }
            else break;
        }
        return done ? source : source.Clone();
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where all leading and trailing ocurrences of the given value have
    /// been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> Trim<T>(
        this ReadOnlySpan<T> source, T value) where T : IEquatable<T>
        => source.TrimStart(value).TrimEnd(value);

    /// <summary>
    /// Returns a new instance where all leading and trailing ocurrences of the given value have
    /// been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> Trim<T>(
        this ReadOnlySpan<T> source, T value, IEqualityComparer<T> comparer)
        => source.TrimStart(value, comparer).TrimEnd(value, comparer);

    /// <summary>
    /// Returns a new instance where all leading and trailing ocurrences of the values that match
    /// the given predicate have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> Trim<T>(
        this ReadOnlySpan<T> source, Predicate<T> predicate)
        => source.TrimStart(predicate).TrimEnd(predicate);

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where the given value has been added to it.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> Add<T>(
        this ReadOnlySpan<T> source, T value) => source.ToArray().Add(value);

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where the given value has been inserted into it, at the given
    /// index.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="index"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> Insert<T>(
        this ReadOnlySpan<T> source, int index, T value) => source.ToArray().Insert(index, value);

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where the element at the given index has been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="index"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> RemoveAt<T>(
        this ReadOnlySpan<T> source, int index) => source.ToArray().RemoveAt(index);

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where the given number of elements, starting at the given index,
    /// have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="index"></param>
    /// <param name="count"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> RemoveRange<T>(
        this ReadOnlySpan<T> source, int index, int count) => source.ToArray().RemoveRange(index, count);

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance the first ocurrence of the given element have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> Remove<T>(
        this ReadOnlySpan<T> source, T value) where T : IEquatable<T>
        => source.Remove(value, EqualityComparerEx.New<T>());

    /// <summary>
    /// Returns a new instance the first ocurrence of the given element have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> Remove<T>(
        this ReadOnlySpan<T> source, T value, IEqualityComparer<T> comparer)
        => source.ToArray().Remove(value, comparer);

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance the last ocurrence of the given element have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> RemoveLast<T>(
        this ReadOnlySpan<T> source, T value) where T : IEquatable<T>
        => source.RemoveLast(value, EqualityComparerEx.New<T>());

    /// <summary>
    /// Returns a new instance the last ocurrence of the given element have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> RemoveLast<T>(
        this ReadOnlySpan<T> source, T value, IEqualityComparer<T> comparer)
        => source.ToArray().RemoveLast(value, comparer);

    // ----------------------------------------------------

    /// <summary>
    /// Removes all occurrences of a specified value from an array.
    /// </summary>
    /// <typeparam name="T">The type of elements in the array.</typeparam>
    /// <param name="source">The source array.</param>
    /// <param name="value">The value to remove.</param>
    /// <returns>An array containing the elements that do not match the specified value.</returns>
    public static ReadOnlySpan<T> RemoveAll<T>(
        this ReadOnlySpan<T> source, T value) where T : IEquatable<T>
        => source.RemoveAll(value, EqualityComparerEx.New<T>());

    /// <summary>
    /// Returns a new instance where all ocurrences of the given element have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> RemoveAll<T>(
        this ReadOnlySpan<T> source, T value, IEqualityComparer<T> comparer)
        => source.ToArray().RemoveAll(value, comparer);

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where the first element that matches the given predicate has been
    /// removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> Remove<T>(
        this ReadOnlySpan<T> source, Predicate<T> predicate)
        => source.ToArray().Remove(predicate);

    /// <summary>
    /// Returns a new instance where the last element that matches the given predicate have been
    /// removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> RemoveLast<T>(
        this ReadOnlySpan<T> source, Predicate<T> predicate)
        => source.ToArray().RemoveLast(predicate);

    /// <summary>
    /// Returns a new instance where all elements that match the given predicate have been
    /// removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> RemoveAll<T>(
        this ReadOnlySpan<T> source, Predicate<T> predicate)
        => source.ToArray().RemoveAll(predicate);

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where all its elements have been cleared by setting them to
    /// the given one.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> Clear<T>(
        this ReadOnlySpan<T> source, T value = default!)
        => source.ToArray().Clear(value);
}