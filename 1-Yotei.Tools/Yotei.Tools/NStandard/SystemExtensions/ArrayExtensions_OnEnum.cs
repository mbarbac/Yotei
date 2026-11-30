#if NETSTANDARD2_0
using System.Buffers;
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
    public static T[] AddRange<T>(this T[] source, IEnumerable<T> range)
    {
        ArgumentNullException.ThrowIfNull(range);

        var span = range.ToSpan(out var temp);
        try
        {
            var result = source.AddRange(span);
            return result;
        }
        finally
        {
            var clear = RuntimeHelpers.IsReferenceOrContainsReferences<T>();
            if (temp != null) ArrayPool<T>.Shared.Return(temp, clear);
        }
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
    public static T[] InsertRange<T>(this T[] source, int index, IEnumerable<T> range)
    {
        ArgumentNullException.ThrowIfNull(range);

        var span = range.ToSpan(out var temp);
        try
        {
            var result = source.InsertRange(index, span);
            return result;
        }
        finally
        {
            var clear = RuntimeHelpers.IsReferenceOrContainsReferences<T>();
            if (temp != null) ArrayPool<T>.Shared.Return(temp, clear);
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
        this T[] source, IEnumerable<T> range, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(range);

        var span = range.ToSpan(out var temp);
        try
        {
            var result = source.Remove(span, comparer);
            return result;
        }
        finally
        {
            var clear = RuntimeHelpers.IsReferenceOrContainsReferences<T>();
            if (temp != null) ArrayPool<T>.Shared.Return(temp, clear);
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
        this T[] source, IEnumerable<T> range, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(range);

        var span = range.ToSpan(out var temp);
        try
        {
            var result = source.RemoveLast(span, comparer);
            return result;
        }
        finally
        {
            var clear = RuntimeHelpers.IsReferenceOrContainsReferences<T>();
            if (temp != null) ArrayPool<T>.Shared.Return(temp, clear);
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
    public static T[] RemoveAll<T>( this T[] source, IEnumerable<T> range) where T : IEquatable<T>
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
        this T[] source, IEnumerable<T> range, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(range);

        var span = range.ToSpan(out var temp);
        try
        {
            var result = source.RemoveAll(span, comparer);
            return result;
        }
        finally
        {
            var clear = RuntimeHelpers.IsReferenceOrContainsReferences<T>();
            if (temp != null) ArrayPool<T>.Shared.Return(temp, clear);
        }
    }
}