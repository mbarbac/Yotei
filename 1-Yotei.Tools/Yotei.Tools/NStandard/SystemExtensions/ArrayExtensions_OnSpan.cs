#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static partial class ArrayExtension
{
    /// <summary>
    /// Returns a new array where the values of the given range have been added to it.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static T[] AddRange<T>(this T[] source, ReadOnlySpan<T> range)
    {
        var result = new T[source.Length + range.Length];
        source.CopyTo(result, 0);
        for (int i = 0; i < range.Length; i++) result[source.Length + i] = range[i];
        return result;
    }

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
    public static T[] InsertRange<T>(this T[] source, int index, ReadOnlySpan<T> range)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(index, source.Length);

        var result = new T[source.Length + range.Length];
        Array.Copy(source, result, index);
        for (int i = 0; i < range.Length; i++) result[index + i] = range[i];

        var dest = index + range.Length;
        var len = source.Length - index;
        Array.Copy(source, index, result, dest, len);
        
        return result;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Removes the first ocurrence of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static T[] Remove<T>(this T[] source, ReadOnlySpan<T> range) where T : IEquatable<T>
    {
        var comparer = EqualityComparerEx.New<T>();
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
        this T[] source, ReadOnlySpan<T> range, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        var index = source.IndexOf(range, comparer);
        return index >= 0 ? source.RemoveRange(index, range.Length) : (T[])source.Clone();
    }

    // ----------------------------------------------------

    /// <summary>
    /// Removes the last ocurrence of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static T[] RemoveLast<T>(this T[] source, ReadOnlySpan<T> range) where T : IEquatable<T>
    {
        var comparer = EqualityComparerEx.New<T>();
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
        this T[] source, ReadOnlySpan<T> range, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        var index = source.LastIndexOf(range, comparer);
        return index >= 0 ? source.RemoveRange(index, range.Length) : (T[])source.Clone();
    }

    // ----------------------------------------------------

    /// <summary>
    /// Removes all ocurrences of the given range of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public static T[] RemoveAll<T>(this T[] source, ReadOnlySpan<T> range) where T : IEquatable<T>
    {
        var comparer = EqualityComparerEx.New<T>();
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
        this T[] source, ReadOnlySpan<T> range, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        var span = source.AsSpan(); while (true)
        {
            var index = span.IndexOf(range, comparer);
            if (index >= 0) span = RemoveRange(span, index, range.Length);
            else break;
        }
        return span.ToArray();

        // Removes a range of values from the given span...
        static Span<T> RemoveRange(Span<T> span, int index, int len)
        {
            var result = new T[span.Length - len];

            var i = 0;
            for (; i < index; i++) result[i] = span[i];

            var n = i + len;
            for (; n < span.Length; n++) result[i++] = span[n];
            return result;
        }
    }
}