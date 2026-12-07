#if NETSTANDARD2_0
using System.Buffers;
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static partial class ROSpanExtensions
{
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
        this ReadOnlySpan<T> source, IEnumerable<T> other) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.SequenceEqual(other, comparer);
    }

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
        this ReadOnlySpan<T> source, IEnumerable<T> other, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(other);
        ArgumentNullException.ThrowIfNull(comparer);

        var len = source.Length;
        using var iter = other.GetEnumerator();

        for (int i = 0; i < len; i++)
        {
            if (!iter.MoveNext()) return false;

            var xvalue = source[i];
            var yvalue = iter.Current;
            var same = comparer.Equals(xvalue, yvalue);
            if (!same) return false;
        }
        if (iter.MoveNext()) return false;
        return true;
    }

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
        this ReadOnlySpan<T> source, IEnumerable<T> other) where T : IComparable<T>
    {
        var comparer = Comparer<T>.Default;
        return source.SequenceCompareTo(other, comparer);
    }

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
        this ReadOnlySpan<T> source, IEnumerable<T> other, IComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(other);
        ArgumentNullException.ThrowIfNull(comparer);

        var len = source.Length;
        using var iter = other.GetEnumerator();

        for (int i = 0; i < len; i++)
        {
            if (!iter.MoveNext()) return +1;

            var xvalue = source[i];
            var yvalue = iter.Current;
            var result = comparer.Compare(xvalue, yvalue);
            if (result != 0) return result;
        }
        if (iter.MoveNext()) return -1;
        return 0;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns the index of the first ocurrence of the other sequence, or -1 if not found.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int IndexOf<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> other) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.IndexOf(other, comparer);
    }

    /// <summary>
    /// Returns the index of the first ocurrence of the other sequence, or -1 if not found.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="other"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static int IndexOf<T>(
        this ReadOnlySpan<T> source, IEnumerable<T> other, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(other);
        ArgumentNullException.ThrowIfNull(comparer);

        var span = other.ToSpan(out var array);
        try
        {
            return source.IndexOf(span, comparer);
        }
        finally
        {
            var clear = typeof(T).IsReferenceOrContainsReferences;
            if (array != null) ArrayPool<T>.Shared.Return(array, clear);
        }
    }
}