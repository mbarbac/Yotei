#if NETSTANDARD2_0
using System.Buffers;
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static partial class StringBuilderExtensions
{
    extension(StringBuilder source)
    {
        /// <summary>
        /// Determines if this instance contains the same values as the other given one.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool SequenceEqual(IEnumerable<char> values)
            => source.SequenceEqual(values, ignoreCase: false);

        /// <summary>
        /// Determines if this instance contains the same values as the other given one.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool SequenceEqual(IEnumerable<char> values, bool ignoreCase)
            => source.SequenceEqual(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance contains the same values as the other given one.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool SequenceEqual(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            var len = source.Length;
            using var iter = values.GetEnumerator();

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

        /// <summary>
        /// Determines if this instance contains the same values as the other given one.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool SequenceEqual(IEnumerable<char> values, IEqualityComparer<string> comparer)
            => source.SequenceEqual(values, char.CharEquality(comparer));

        /// <summary>
        /// Determines if this instance contains the same values as the other given one.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool SequenceEqual(IEnumerable<char> values, StringComparison comparison)
            => source.SequenceEqual(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns an integer that determines the relative sort order of this instance with
        /// respect to the other given one:
        /// <br/>- Less than zero: this instance preceeds the other one.
        /// <br/>- Zero: this instance appears at the same sort order as the other one.
        /// <br/>- Greater than zero: this instance follows the other one.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int CompareTo(IEnumerable<char> values, bool ignoreCase)
            => source.CompareTo(values, char.CharComparer(ignoreCase));

        /// <summary>
        /// Returns an integer that determines the relative sort order of this instance with
        /// respect to the other given one:
        /// <br/>- Less than zero: this instance preceeds the other one.
        /// <br/>- Zero: this instance appears at the same sort order as the other one.
        /// <br/>- Greater than zero: this instance follows the other one.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public int CompareTo(IEnumerable<char> values)
            => source.CompareTo(values, ignoreCase: false);

        /// <summary>
        /// Returns an integer that determines the relative sort order of this instance with
        /// respect to the other given one:
        /// <br/>- Less than zero: this instance preceeds the other one.
        /// <br/>- Zero: this instance appears at the same sort order as the other one.
        /// <br/>- Greater than zero: this instance follows the other one.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int CompareTo(IEnumerable<char> values, IComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(values);
            ArgumentNullException.ThrowIfNull(comparer);

            var len = source.Length;
            using var iter = values.GetEnumerator();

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

        /// <summary>
        /// Returns an integer that determines the relative sort order of this instance with
        /// respect to the other given one:
        /// <br/>- Less than zero: this instance preceeds the other one.
        /// <br/>- Zero: this instance appears at the same sort order as the other one.
        /// <br/>- Greater than zero: this instance follows the other one.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int CompareTo(IEnumerable<char> values, IComparer<string> comparer)
            => source.CompareTo(values, char.CharComparer(comparer));

        /// <summary>
        /// Returns an integer that determines the relative sort order of this instance with
        /// respect to the other given one:
        /// <br/>- Less than zero: this instance preceeds the other one.
        /// <br/>- Zero: this instance appears at the same sort order as the other one.
        /// <br/>- Greater than zero: this instance follows the other one.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int CompareTo(IEnumerable<char> values, StringComparison comparison)
            => source.CompareTo(values, char.CharComparer(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public int IndexOf(IEnumerable<char> values)
            => source.IndexOf(values, ignoreCase: false);

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int IndexOf(IEnumerable<char> values, bool ignoreCase)
        {
            ArgumentNullException.ThrowIfNull(values);

            var span = values.ToSpan(out var array);
            try { return source.IndexOf(span, ignoreCase); }
            finally { if (array != null) ArrayPool<char>.Shared.Return(array, true); }
        }

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOf(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(values);
            ArgumentNullException.ThrowIfNull(comparer);

            var span = values.ToSpan(out var array);
            try { return source.IndexOf(span, comparer); }
            finally { if (array != null) ArrayPool<char>.Shared.Return(array, true); }
        }

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int IndexOf(IEnumerable<char> values, StringComparison comparison)
        {
            ArgumentNullException.ThrowIfNull(values);

            var span = values.ToSpan(out var array);
            try { return source.IndexOf(span, comparison); }
            finally { if (array != null) ArrayPool<char>.Shared.Return(array, true); }
        }

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public int LastIndexOf(IEnumerable<char> values)
            => source.LastIndexOf(values, ignoreCase: false);

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int LastIndexOf(IEnumerable<char> values, bool ignoreCase)
        {
            ArgumentNullException.ThrowIfNull(values);

            var span = values.ToSpan(out var array);
            try { return source.LastIndexOf(span, ignoreCase); }
            finally { if (array != null) ArrayPool<char>.Shared.Return(array, true); }
        }

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOf(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(values);
            ArgumentNullException.ThrowIfNull(comparer);

            var span = values.ToSpan(out var array);
            try { return source.LastIndexOf(span, comparer); }
            finally { if (array != null) ArrayPool<char>.Shared.Return(array, true); }
        }

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int LastIndexOf(IEnumerable<char> values, StringComparison comparison)
        {
            ArgumentNullException.ThrowIfNull(values);

            var span = values.ToSpan(out var array);
            try { return source.LastIndexOf(span, comparison); }
            finally { if (array != null) ArrayPool<char>.Shared.Return(array, true); }
        }

        // ------------------------------------------------

        /// <summary>
        /// Returns the indexes of all ocurrences of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public List<int> IndexesOf(IEnumerable<char> values)
            => source.IndexesOf(values, ignoreCase: false);

        /// <summary>
        /// Returns the indexes of all ocurrences of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public List<int> IndexesOf(IEnumerable<char> values, bool ignoreCase)
        {
            ArgumentNullException.ThrowIfNull(values);

            var span = values.ToSpan(out var array);
            try { return source.IndexesOf(span, ignoreCase); }
            finally { if (array != null) ArrayPool<char>.Shared.Return(array, true); }
        }

        /// <summary>
        /// Returns the indexes of all ocurrences of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOf(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(values);
            ArgumentNullException.ThrowIfNull(comparer);

            var span = values.ToSpan(out var array);
            try { return source.IndexesOf(span, comparer); }
            finally { if (array != null) ArrayPool<char>.Shared.Return(array, true); }
        }

        /// <summary>
        /// Returns the indexes of all ocurrences of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public List<int> IndexesOf(IEnumerable<char> values, StringComparison comparison)
        {
            ArgumentNullException.ThrowIfNull(values);

            var span = values.ToSpan(out var array);
            try { return source.IndexesOf(span, comparison); }
            finally { if (array != null) ArrayPool<char>.Shared.Return(array, true); }
        }

        /*

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance contains the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool Contains(IEnumerable<char> values)
            => source.Length > 0
            && source.IndexOf(values) >= 0;

        /// <summary>
        /// Determines if this instance contains the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool Contains(
            IEnumerable<char> values, bool ignoreCase)
            => source.Length > 0
            && source.IndexOf(values, ignoreCase) >= 0;

        /// <summary>
        /// Determines if this instance contains the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Contains(
            IEnumerable<char> values, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.IndexOf(values, comparer) >= 0;

        /// <summary>
        /// Determines if this instance contains the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool Contains(IEnumerable<char> values, StringComparison comparison)
            => source.Length > 0
            && source.IndexOf(values, comparison) >= 0;

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance starts with the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool StartsWith(IEnumerable<char> values)
            => source.Length > 0
            && source.IndexOf(values) == 0;

        /// <summary>
        /// Determines if this instance starts with the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool StartsWith(
            IEnumerable<char> values, bool ignoreCase)
            => source.Length > 0
            && source.IndexOf(values, ignoreCase) == 0;

        /// <summary>
        /// Determines if this instance starts with the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWith(
            IEnumerable<char> values, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.IndexOf(values, comparer) == 0;

        /// <summary>
        /// Determines if this instance starts with the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool StartsWith(IEnumerable<char> values, StringComparison comparison)
            => source.Length > 0
            && source.IndexOf(values, comparison) == 0;

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance ends with the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool EndsWith(IEnumerable<char> values)
            => source.Length > 0
            && source.LastIndexOf(values) == source.Length - other.Length;

        /// <summary>
        /// Determines if this instance ends with the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool EndsWith(
            IEnumerable<char> values, bool ignoreCase)
            => source.Length > 0
            && source.LastIndexOf(values, ignoreCase) == source.Length - other.Length;

        /// <summary>
        /// Determines if this instance ends with the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWith(
            IEnumerable<char> values, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.LastIndexOf(values, comparer) == source.Length - other.Length;

        /// <summary>
        /// Determines if this instance ends with the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool EndsWith(IEnumerable<char> values, StringComparison comparison)
            => source.Length > 0
            && source.LastIndexOf(values, comparison) == source.Length - other.Length;

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(
            ReadOnlySpan<char> values) => source.TrimStart(value, ignoreCase: false);

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(ReadOnlySpan<char> values, bool ignoreCase)
        {
            if (source.Length == 0 || value.Length == 0) return source;
            while (source.Length > 0)
            {
                if (source.StartsWith(value, ignoreCase)) source.Remove(0, value.Length);
                else break;
            }
            return source;
        }

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            if (source.Length == 0 || value.Length == 0) return source;
            while (source.Length > 0)
            {
                if (source.StartsWith(value, comparer)) source.Remove(0, value.Length);
                else break;
            }
            return source;
        }

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(ReadOnlySpan<char> values, StringComparison comparison)
        {
            if (source.Length == 0 || value.Length == 0) return source;
            while (source.Length > 0)
            {
                if (source.StartsWith(value, comparison)) source.Remove(0, value.Length);
                else break;
            }
            return source;
        }

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(
            ReadOnlySpan<char> values) => source.TrimEnd(value, ignoreCase: false);

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(ReadOnlySpan<char> values, bool ignoreCase)
        {
            if (source.Length == 0 || value.Length == 0) return source;
            while (source.Length > 0)
            {
                if (source.EndsWith(value, ignoreCase))
                {
                    var index = source.Length - value.Length;
                    source.Remove(index, value.Length);
                }
                else break;
            }
            return source;
        }

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            if (source.Length == 0 || value.Length == 0) return source;
            while (source.Length > 0)
            {
                if (source.EndsWith(value, comparer))
                {
                    var index = source.Length - value.Length;
                    source.Remove(index, value.Length);
                }
                else break;
            }
            return source;
        }

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(ReadOnlySpan<char> values, StringComparison comparison)
        {
            if (source.Length == 0 || value.Length == 0) return source;
            while (source.Length > 0)
            {
                if (source.EndsWith(value, comparison))
                {
                    var index = source.Length - value.Length;
                    source.Remove(index, value.Length);
                }
                else break;
            }
            return source;
        }

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder Trim(ReadOnlySpan<char> values)
            => source.TrimStart(value).TrimEnd(value);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder Trim(ReadOnlySpan<char> values, bool ignoreCase)
            => source.TrimStart(value, ignoreCase).TrimEnd(value, ignoreCase);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder Trim(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
            => source.TrimStart(value, comparer).TrimEnd(value, comparer);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder Trim(ReadOnlySpan<char> values, StringComparison comparison)
            => source.TrimStart(value, comparison).TrimEnd(value, comparison);

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public int IndexOfAny(
            ReadOnlySpan<char> values) => source.IndexOfAny(values, ignoreCase: false);

        /// <summary>
        /// Returns the index of the first ocurrence of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int IndexOfAny(ReadOnlySpan<char> values, bool ignoreCase)
        {
            var ccomparer = char.CharEquality(ignoreCase);

            for (int i = 0; i < source.Length; i++)
                for (int j = 0; j < values.Length; j++)
                    if (ccomparer.Equals(source[i], values[j])) return i;

            return -1;
        }

        /// <summary>
        /// Returns the index of the first ocurrence of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOfAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            var ccomparer = char.CharEquality(comparer);

            for (int i = 0; i < source.Length; i++)
                for (int j = 0; j < values.Length; j++)
                    if (ccomparer.Equals(source[i], values[j])) return i;

            return -1;
        }

        /// <summary>
        /// Returns the index of the first ocurrence of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int IndexOfAny(ReadOnlySpan<char> values, StringComparison comparison)
        {
            var ccomparer = char.CharEquality(comparison);

            for (int i = 0; i < source.Length; i++)
                for (int j = 0; j < values.Length; j++)
                    if (ccomparer.Equals(source[i], values[j])) return i;

            return -1;
        }

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the last ocurrence of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public int LastIndexOfAny(
            ReadOnlySpan<char> values) => source.LastIndexOfAny(values, ignoreCase: false);

        /// <summary>
        /// Returns the index of the last ocurrence of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int LastIndexOfAny(ReadOnlySpan<char> values, bool ignoreCase)
        {
            var ccomparer = char.CharEquality(ignoreCase);

            for (int i = source.Length - 1; i >= 0; i--)
                for (int j = 0; j < values.Length; j++)
                    if (ccomparer.Equals(source[i], values[j])) return i;

            return -1;
        }

        /// <summary>
        /// Returns the index of the last ocurrence of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOfAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            var ccomparer = char.CharEquality(comparer);

            for (int i = source.Length - 1; i >= 0; i--)
                for (int j = 0; j < values.Length; j++)
                    if (ccomparer.Equals(source[i], values[j])) return i;

            return -1;
        }

        /// <summary>
        /// Returns the index of the last ocurrence of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int LastIndexOfAny(ReadOnlySpan<char> values, StringComparison comparison)
        {
            var ccomparer = char.CharEquality(comparison);

            for (int i = source.Length - 1; i >= 0; i--)
                for (int j = 0; j < values.Length; j++)
                    if (ccomparer.Equals(source[i], values[j])) return i;

            return -1;
        }

        // ------------------------------------------------

        /// <summary>
        /// Returns the indexes of the ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public List<int> IndexesOfAny(
            ReadOnlySpan<char> values) => source.IndexesOfAny(values, ignoreCase: false);

        /// <summary>
        /// Returns the indexes of the ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public List<int> IndexesOfAny(ReadOnlySpan<char> values, bool ignoreCase)
        {
            var ccomparer = char.CharEquality(ignoreCase);
            var nums = new List<int>();

            for (int i = 0; i < source.Length; i++)
                for (int j = 0; j < values.Length; j++)
                    if (ccomparer.Equals(source[i], values[j])) { nums.Add(i); break; }

            return nums;
        }

        /// <summary>
        /// Returns the indexes of the ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOfAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            var ccomparer = char.CharEquality(comparer);
            var nums = new List<int>();

            for (int i = 0; i < source.Length; i++)
                for (int j = 0; j < values.Length; j++)
                    if (ccomparer.Equals(source[i], values[j])) { nums.Add(i); break; }

            return nums;
        }

        /// <summary>
        /// Returns the indexes of the ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public List<int> IndexesOfAny(ReadOnlySpan<char> values, StringComparison comparison)
        {
            var ccomparer = char.CharEquality(comparison);
            var nums = new List<int>();

            for (int i = 0; i < source.Length; i++)
                for (int j = 0; j < values.Length; j++)
                    if (ccomparer.Equals(source[i], values[j])) { nums.Add(i); break; }

            return nums;
        }

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance contains any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public bool ContainsAny(ReadOnlySpan<char> values)
            => source.Length > 0
            && source.IndexOfAny(values) >= 0;

        /// <summary>
        /// Determines if this instance contains any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool ContainsAny(ReadOnlySpan<char> values, bool ignoreCase)
            => source.Length > 0
            && source.IndexOfAny(values, ignoreCase) >= 0;

        /// <summary>
        /// Determines if this instance contains any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool ContainsAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.IndexOfAny(values, comparer) >= 0;

        /// <summary>
        /// Determines if this instance contains any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool ContainsAny(ReadOnlySpan<char> values, StringComparison comparison)
            => source.Length > 0
            && source.IndexOfAny(values, comparison) >= 0;

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance starts with any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public bool StartsWithAny(ReadOnlySpan<char> values)
            => source.Length > 0
            && source.IndexOfAny(values) == 0;

        /// <summary>
        /// Determines if this instance starts with any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool StartsWithAny(ReadOnlySpan<char> values, bool ignoreCase)
            => source.Length > 0
            && source.IndexOfAny(values, ignoreCase) == 0;

        /// <summary>
        /// Determines if this instance starts with any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWithAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.IndexOfAny(values, comparer) == 0;

        /// <summary>
        /// Determines if this instance starts with any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool StartsWithAny(ReadOnlySpan<char> values, StringComparison comparison)
            => source.Length > 0
            && source.IndexOfAny(values, comparison) == 0;

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance ends with any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public bool EndsWithAny(ReadOnlySpan<char> values)
            => source.Length > 0
            && source.LastIndexOfAny(values) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool EndsWithAny(ReadOnlySpan<char> values, bool ignoreCase)
            => source.Length > 0
            && source.LastIndexOfAny(values, ignoreCase) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWithAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.LastIndexOfAny(values, comparer) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool EndsWithAny(ReadOnlySpan<char> values, StringComparison comparison)
            => source.Length > 0
            && source.LastIndexOfAny(values, comparison) == source.Length - 1;

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading ocurrences of blank-alike characters.
        /// </summary>
        /// <returns></returns>
        public StringBuilder TrimStart() => source.TrimStartAny(string.BLANKS);

        /// <summary>
        /// Removes from this instance all trailing ocurrences of blank-alike characters.
        /// </summary>
        /// <returns></returns>
        public StringBuilder TrimEnd() => source.TrimEndAny(string.BLANKS);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of blank-alike characters.
        /// </summary>
        /// <returns></returns>
        public StringBuilder Trim() => source.TrimAny(string.BLANKS);

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public StringBuilder TrimStartAny(
            ReadOnlySpan<char> values) => source.TrimStartAny(values, ignoreCase: false);

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimStartAny(
            ReadOnlySpan<char> values, bool ignoreCase)
            => source.TrimStartAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimStartAny(
            ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            while (source.Length > 0)
            {
                var item = source[0];
                var match = false;

                foreach (var value in values) if (comparer.Equals(value, item))
                {
                    source.Remove(0, 1);
                    match = true;
                }
                if (!match) break;
            }
            return source;
        }

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimStartAny(
            ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
            => source.TrimStartAny(values, char.CharEquality(comparer));

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimStartAny(
            ReadOnlySpan<char> values, StringComparison comparison)
            => source.TrimStartAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public StringBuilder TrimEndAny(
            ReadOnlySpan<char> values) => source.TrimEndAny(values, ignoreCase: false);

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimEndAny(
            ReadOnlySpan<char> values, bool ignoreCase)
            => source.TrimEndAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimEndAny(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            while (source.Length > 0)
            {
                var item = source[^1];
                var match = false;

                foreach (var value in values) if (comparer.Equals(value, item))
                {
                    source.Length--;
                    match = true;
                }
                if (!match) break;
            }
            return source;
        }

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimEndAny(
            ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
            => source.TrimEndAny(values, char.CharEquality(comparer));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimEndAny(
            ReadOnlySpan<char> values, StringComparison comparison)
            => source.TrimEndAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public StringBuilder TrimAny(
            ReadOnlySpan<char> values) => source.TrimStartAny(values).TrimEndAny(values);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimAny(
            ReadOnlySpan<char> values, bool ignoreCase)
            => source.TrimStartAny(values, ignoreCase).TrimEndAny(values, ignoreCase);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimAny(
            ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.TrimStartAny(values, comparer).TrimEndAny(values, comparer);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimAny(
            ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
            => source.TrimStartAny(values, comparer).TrimEndAny(values, comparer);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimAny(
            ReadOnlySpan<char> values, StringComparison comparison)
            => source.TrimStartAny(values, comparison).TrimEndAny(values, comparison);

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of a value that is not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public int IndexOfAnyExcept(ReadOnlySpan<char> values)
            => source.IndexOfAnyExcept(values, ignoreCase: false);

        /// <summary>
        /// Returns the index of the first ocurrence of a value that is not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int IndexOfAnyExcept(ReadOnlySpan<char> values, bool ignoreCase)
        {
            var comparer = char.CharEquality(ignoreCase);
            return source.IndexOfAnyExcept(values, comparer);
        }

        /// <summary>
        /// Returns the index of the first ocurrence of a value that is not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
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

        /// <summary>
        /// Returns the index of the first ocurrence of a value that is not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
        {
            var xcomparer = char.CharEquality(comparer);
            return source.IndexOfAnyExcept(values, xcomparer);
        }

        /// <summary>
        /// Returns the index of the first ocurrence of a value that is not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int IndexOfAnyExcept(ReadOnlySpan<char> values, StringComparison comparison)
        {
            var comparer = char.CharEquality(comparison);
            return source.IndexOfAnyExcept(values, comparer);
        }

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the last ocurrence of a value that is not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public int LastIndexOfAnyExcept(ReadOnlySpan<char> values)
            => source.LastIndexOfAnyExcept(values, ignoreCase: false);

        /// <summary>
        /// Returns the index of the last ocurrence of a value that is not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int LastIndexOfAnyExcept(ReadOnlySpan<char> values, bool ignoreCase)
        {
            var comparer = char.CharEquality(ignoreCase);
            return source.LastIndexOfAnyExcept(values, comparer);
        }

        /// <summary>
        /// Returns the index of the last ocurrence of a value that is not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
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

        /// <summary>
        /// Returns the index of the last ocurrence of a value that is not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
        {
            var xcomparer = char.CharEquality(comparer);
            return source.LastIndexOfAnyExcept(values, xcomparer);
        }

        /// <summary>
        /// Returns the index of the last ocurrence of a value that is not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int LastIndexOfAnyExcept(ReadOnlySpan<char> values, StringComparison comparison)
        {
            var comparer = char.CharEquality(comparison);
            return source.LastIndexOfAnyExcept(values, comparer);
        }

        // ------------------------------------------------

        /// <summary>
        /// Returns the indexes of values that are not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public List<int> IndexesOfAnyExcept(ReadOnlySpan<char> values)
            => source.IndexesOfAnyExcept(values, ignoreCase: false);

        /// <summary>
        /// Returns the indexes of values that are not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public List<int> IndexesOfAnyExcept(ReadOnlySpan<char> values, bool ignoreCase)
        {
            var comparer = char.CharEquality(ignoreCase);
            return source.IndexesOfAnyExcept(values, comparer);
        }

        /// <summary>
        /// Returns the indexes of values that are not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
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

        /// <summary>
        /// Returns the indexes of values that are not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
        {
            var temp = char.CharEquality(comparer);
            return source.IndexesOfAnyExcept(values, temp);
        }

        /// <summary>
        /// Returns the indexes of values that are not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public List<int> IndexesOfAnyExcept(ReadOnlySpan<char> values, StringComparison comparison)
        {
            var temp = char.CharEquality(comparison);
            return source.IndexesOfAnyExcept(values, temp);
        }

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance contains any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public bool ContainsAnyExcept(ReadOnlySpan<char> values)
            => source.Length > 0
            && source.IndexOfAnyExcept(values) >= 0;

        /// <summary>
        /// Determines if this instance contains any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool ContainsAnyExcept(ReadOnlySpan<char> values, bool ignoreCase)
            => source.Length > 0
            && source.IndexOfAnyExcept(values, ignoreCase) >= 0;

        /// <summary>
        /// Determines if this instance contains any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool ContainsAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.IndexOfAnyExcept(values, comparer) >= 0;

        /// <summary>
        /// Determines if this instance contains any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool ContainsAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.IndexOfAnyExcept(values, comparer) >= 0;

        /// <summary>
        /// Determines if this instance contains any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool ContainsAnyExcept(ReadOnlySpan<char> values, StringComparison comparison)
            => source.Length > 0
            && source.IndexOfAnyExcept(values, comparison) >= 0;

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance starts with any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public bool StartsWithAnyExcept(ReadOnlySpan<char> values)
            => source.Length > 0
            && source.IndexOfAnyExcept(values) == 0;

        /// <summary>
        /// Determines if this instance starts with any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool StartsWithAnyExcept(ReadOnlySpan<char> values, bool ignoreCase)
            => source.Length > 0
            && source.IndexOfAnyExcept(values, ignoreCase) == 0;

        /// <summary>
        /// Determines if this instance starts with any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWithAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.IndexOfAnyExcept(values, comparer) == 0;

        /// <summary>
        /// Determines if this instance starts with any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWithAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.IndexOfAnyExcept(values, comparer) == 0;

        /// <summary>
        /// Determines if this instance starts with any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool StartsWithAnyExcept(ReadOnlySpan<char> values, StringComparison comparison)
            => source.Length > 0
            && source.IndexOfAnyExcept(values, comparison) == 0;

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance ends with any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public bool EndsWithAnyExcept(ReadOnlySpan<char> values)
            => source.Length > 0
            && source.LastIndexOfAnyExcept(values) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool EndsWithAnyExcept(ReadOnlySpan<char> values, bool ignoreCase)
            => source.Length > 0
            && source.LastIndexOfAnyExcept(values, ignoreCase) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWithAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.LastIndexOfAnyExcept(values, comparer) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWithAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.LastIndexOfAnyExcept(values, comparer) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool EndsWithAnyExcept(ReadOnlySpan<char> values, StringComparison comparison)
            => source.Length > 0
            && source.LastIndexOfAnyExcept(values, comparison) == source.Length - 1;
 */
    }
}