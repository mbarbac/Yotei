#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static partial class SpanExtensions
{
    /// <summary>
    /// Returns a new instance that is a clone of the original one. If requested, its elements
    /// also are deep clones of the original ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="deep"></param>
    /// <returns></returns>
    public static Span<T> Clone<T>(this Span<T> source, bool deep = false)
    {
        var span = source.ToArray();
        if (deep) for (int i = 0; i < source.Length; i++) span[i] = source[i].TryClone()!;
        return span;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where all leading ocurrences of the given value have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static Span<T> TrimStart<T>(
        this Span<T> source, T value) where T : IEquatable<T>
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
    public static Span<T> TrimStart<T>(
        this Span<T> source, T value, IEqualityComparer<T> comparer)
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
    public static Span<T> TrimStart<T>(
        this Span<T> source, Predicate<T> predicate)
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
    public static Span<T> TrimEnd<T>(
        this Span<T> source, T value) where T : IEquatable<T>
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
    public static Span<T> TrimEnd<T>(
        this Span<T> source, T value, IEqualityComparer<T> comparer)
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
    public static Span<T> TrimEnd<T>(
        this Span<T> source, Predicate<T> predicate)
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
    public static Span<T> Trim<T>(
        this Span<T> source, T value) where T : IEquatable<T>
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
    public static Span<T> Trim<T>(
        this Span<T> source, T value, IEqualityComparer<T> comparer)
        => source.TrimStart(value, comparer).TrimEnd(value, comparer);

    /// <summary>
    /// Returns a new instance where all leading and trailing ocurrences of the values that match
    /// the given predicate have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static Span<T> Trim<T>(
        this Span<T> source, Predicate<T> predicate)
        => source.TrimStart(predicate).TrimEnd(predicate);

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where the given value has been added to it.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static Span<T> Add<T>(
        this Span<T> source, T value) => source.ToArray().Add(value);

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
    public static Span<T> Insert<T>(
        this Span<T> source, int index, T value) => source.ToArray().Insert(index, value);

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where the element at the given index has been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="index"></param>
    /// <returns></returns>
    public static Span<T> RemoveAt<T>(
        this Span<T> source, int index) => source.ToArray().RemoveAt(index);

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
    public static Span<T> RemoveRange<T>(
        this Span<T> source, int index, int count) => source.ToArray().RemoveRange(index, count);

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance the first ocurrence of the given element have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static Span<T> Remove<T>(
        this Span<T> source, T value) where T : IEquatable<T>
        => source.Remove(value, EqualityComparerEx.New<T>());

    /// <summary>
    /// Returns a new instance the first ocurrence of the given element have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static Span<T> Remove<T>(
        this Span<T> source, T value, IEqualityComparer<T> comparer)
        => source.ToArray().Remove(value, comparer);

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance the last ocurrence of the given element have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static Span<T> RemoveLast<T>(
        this Span<T> source, T value) where T : IEquatable<T>
        => source.RemoveLast(value, EqualityComparerEx.New<T>());

    /// <summary>
    /// Returns a new instance the last ocurrence of the given element have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static Span<T> RemoveLast<T>(
        this Span<T> source, T value, IEqualityComparer<T> comparer)
        => source.ToArray().RemoveLast(value, comparer);

    // ----------------------------------------------------

    /// <summary>
    /// Removes all occurrences of a specified value from an array.
    /// </summary>
    /// <typeparam name="T">The type of elements in the array.</typeparam>
    /// <param name="source">The source array.</param>
    /// <param name="value">The value to remove.</param>
    /// <returns>An array containing the elements that do not match the specified value.</returns>
    public static Span<T> RemoveAll<T>(
        this Span<T> source, T value) where T : IEquatable<T>
        => source.RemoveAll(value, EqualityComparerEx.New<T>());

    /// <summary>
    /// Returns a new instance where all ocurrences of the given element have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static Span<T> RemoveAll<T>(
        this Span<T> source, T value, IEqualityComparer<T> comparer)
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
    public static Span<T> Remove<T>(
        this Span<T> source, Predicate<T> predicate)
        => source.ToArray().Remove(predicate);

    /// <summary>
    /// Returns a new instance where the last element that matches the given predicate have been
    /// removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static Span<T> RemoveLast<T>(
        this Span<T> source, Predicate<T> predicate)
        => source.ToArray().RemoveLast(predicate);

    /// <summary>
    /// Returns a new instance where all elements that match the given predicate have been
    /// removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static Span<T> RemoveAll<T>(
        this Span<T> source, Predicate<T> predicate)
        => source.ToArray().RemoveAll(predicate);

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where all its elements have been cleared by setting them to
    /// the given one.
    /// <para>
    /// The standard <see cref="Span{T}.Clear"/> method returns <c>void</c> and clears the instance
    /// in-place without producing a new one. This breaks the immutability model. To preserve this
    /// standard behavior we must not use a default value, so the compiler will use this extension
    /// override only when a value is provided.
    /// </para>
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static Span<T> Clear<T>(this Span<T> source, T value) => source.ToArray().Clear(value);
}