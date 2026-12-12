#if NETSTANDARD2_0
using System.Buffers;
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static partial class ArrayExtensions
{
    extension<T>(T[] source)
    {
        /// <summary>
        /// Gets a value indicating whether the array is empty.
        /// </summary>
        public bool IsEmpty => source.Length == 0;

        /// <summary>
        /// Obtains a typed enumerator for the contents of the array.
        /// </summary>
        /// <returns></returns>
        public IEnumerator<T> GetTypedEnumerator() => ((IEnumerable<T>)source).GetEnumerator();

        /// <summary>
        /// Returns a new instance that is a clone of the original one. If requested, its elements
        /// also are deep clones of the original ones.
        /// </summary>
        /// <param name="deep"></param>
        /// <returns></returns>
        public T[] Clone(bool deep = false)
        {
            if (deep) // Deep cloning requested...
            {
                var len = source.Length;
                var result = new T[len];

                for (int i = 0; i < len; i++) result[i] = source[i].TryClone()!;
                return result;
            }
            else // Standard case...
            {
                return (T[])source.Clone();
            }
        }

        /// <summary>
        /// Returns a new instance adjusting its length to the requested one adding or removing
        /// elements at its start.
        /// </summary>
        /// <param name="len"></param>
        /// <param name="pad"></param>
        /// <returns></returns>
        public T[] ResizeStart(int len, T pad = default!)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(len);

            if (len == 0) return [];
            if (len < source.Length) return source.AsSpan(source.Length - len).ToArray();

            var target = new T[len];
            target.AsSpan().Fill(pad);
            Array.Copy(source, 0, target, len - source.Length, source.Length);
            return target;
        }

        /// <summary>
        /// Returns a new instance adjusting its length to the requested one adding or removing
        /// elements at its end.
        /// </summary>
        /// <param name="len"></param>
        /// <param name="pad"></param>
        /// <returns></returns>
        public T[] ResizeEnd(int len, T pad = default!)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(len);

            if (len == 0) return [];
            if (len < source.Length) return source.AsSpan(0, len).ToArray();

            var target = new T[len];
            target.AsSpan().Fill(pad);
            Array.Copy(source, 0, target, 0, source.Length);
            return target;
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where all leading ocurrences of the given value have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static T[] TrimStart<T>(this T[] source, T value) where T : IEquatable<T>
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
    public static T[] TrimStart<T>(
        this T[] source, T value, IEqualityComparer<T> comparer)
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
    public static T[] TrimStart<T>(this T[] source, Predicate<T> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        var span = source.AsSpan();
        var done = false;

        while (span.Length > 0)
        {
            if (predicate(span[0])) { done = true; span = span[1..]; }
            else break;
        }
        return done ? span.ToArray() : (T[])source.Clone();
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where all trailing ocurrences of the given value have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static T[] TrimEnd<T>(
        this T[] source, T value) where T : IEquatable<T>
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
    public static T[] TrimEnd<T>(
        this T[] source, T value, IEqualityComparer<T> comparer)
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
    public static T[] TrimEnd<T>(
        this T[] source, Predicate<T> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        var span = source.AsSpan();
        var done = false;
        
        while (span.Length > 0)
        {
            if (predicate(span[^1])) { done = true; span = span[..^1]; }
            else break;
        }
        return done ? span.ToArray() : (T[])source.Clone();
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
    public static T[] Trim<T>(
        this T[] source, T value) where T : IEquatable<T>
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
    public static T[] Trim<T>(
        this T[] source, T value, IEqualityComparer<T> comparer)
        => source.TrimStart(value, comparer).TrimEnd(value, comparer);

    /// <summary>
    /// Returns a new instance where all leading and trailing ocurrences of the values that match
    /// the given predicate have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static T[] Trim<T>(
        this T[] source, Predicate<T> predicate)
        => source.TrimStart(predicate).TrimEnd(predicate);

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where the given value has been added at its end.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static T[] Add<T>(this T[] source, T value)
    {
        var result = new T[source.Length + 1];
        Array.Copy(source, result, source.Length);
        result[source.Length] = value;
        return result;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where the given value has been inserted into it at the given index.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="index"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static T[] Insert<T>(this T[] source, int index, T value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(index, source.Length);

        var result = new T[source.Length + 1];
        Array.Copy(source, result, index);
        result[index] = value;
        Array.Copy(source, index, result, index + 1, source.Length - index);
        return result;
    }
    
    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where the element at the given index has been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="index"></param>
    /// <returns></returns>
    public static T[] RemoveAt<T>(this T[] source, int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, source.Length);

        if (source.Length == 1) return [];

        var result = new T[source.Length - 1];
        Array.Copy(source, result, index);
        Array.Copy(source, index + 1, result, index, source.Length - index - 1);
        return result;
    }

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
    public static T[] RemoveRange<T>(this T[] source, int index, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        // Special case 'RemoveRange(0,0)' when source is empty...
        if (index == 0 && count == 0) return (T[])source.Clone();

        ArgumentOutOfRangeException.ThrowIfGreaterThan(index, source.Length);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((index + count), source.Length);

        if (count == 0) return (T[])source.Clone();
        if (index == 0 && count == source.Length) return [];

        var result = new T[source.Length - count];
        Array.Copy(source, result, index);
        Array.Copy(source, index + count, result, index, source.Length - index - count);
        return result;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where the first ocurrence of the given value has been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static T[] Remove<T>(this T[] source, T value) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.Remove(value, comparer);
    }

    /// <summary>
    /// Returns a new instance where the first ocurrence of the given value has been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static T[] Remove<T>(this T[] source, T value, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        var index = source.IndexOf(value, comparer);
        if (index < 0) return (T[])source.Clone();

        T[] result = new T[source.Length - 1];
        Array.Copy(source, 0, result, 0, index);
        Array.Copy(source, index + 1, result, index, source.Length - index - 1);
        return result;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where the last ocurrence of the given value has been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static T[] RemoveLast<T>(this T[] source, T value) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.RemoveLast(value, comparer);
    }

    /// <summary>
    /// Returns a new instance where the last ocurrence of the given value has been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static T[] RemoveLast<T>(this T[] source, T value, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        var index = source.LastIndexOf(value, comparer);
        if (index < 0) return (T[])source.Clone();

        T[] result = new T[source.Length - 1];
        Array.Copy(source, 0, result, 0, index);
        Array.Copy(source, index + 1, result, index, source.Length - index - 1);
        return result;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where all ocurrences of the given value has been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static T[] RemoveAll<T>(this T[] source, T value) where T : IEquatable<T>
    {
        var comparer = EqualityComparer<T>.Default;
        return source.RemoveAll(value, comparer);
    }

    /// <summary>
    /// Returns a new instance where all ocurrences of the given value has been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <param name="comparer"></param>
    /// <returns></returns>
    public static T[] RemoveAll<T>(this T[] source, T value, IEqualityComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);
        return source.RemoveAll(x => comparer.Equals(x, value));
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where the last ocurrence of an element that matches the given
    /// predicate has been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static T[] Remove<T>(this T[] source, Predicate<T> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        var index = source.Length == 0 ? -1 : source.IndexOf(predicate);
        return index >= 0 ? source.RemoveAt(index) : (T[])source.Clone();
    }

    /// <summary>
    /// Returns a new instance where the last ocurrence of an element that matches the given
    /// predicate has been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static T[] RemoveLast<T>(this T[] source, Predicate<T> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        var index = source.Length == 0 ? -1 : source.LastIndexOf(predicate);
        return index >= 0 ? source.RemoveAt(index) : (T[])source.Clone();
    }

    /// <summary>
    /// Returns a new instance where all ocurrences of elements that match the given predicate
    /// have been removed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static T[] RemoveAll<T>(this T[] source, Predicate<T> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        if (source.Length == 0) return (T[])source.Clone();

        var count = 0;
        var array = ArrayPool<T>.Shared.Rent(source.Length);
        try
        {
            // Keeping suitable elements only...
            for (int i = 0; i < source.Length; i++)
            {
                var item = source[i];
                if (!predicate(item)) array[count++] = item;
            }

            // Nothing to remove...
            if (count == source.Length) return (T[])source.Clone();
            if (count == 0) return [];

            // Allocating once...
            var result = new T[count]; Array.Copy(array, result, count);
            return result;
        }
        finally
        {
            var clear = typeof(T).IsReferenceOrContainsReferences;
            ArrayPool<T>.Shared.Return(array, clear);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Returns a new instance where all its elements have been cleared by setting them to
    /// the default or given one.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static T[] Clear<T>(this T[] source, T value = default!)
    {
        var len = source.Length;
        var result = new T[len]; for (int i = 0; i < len; i++) result[i] = value;
        return result;
    }
}