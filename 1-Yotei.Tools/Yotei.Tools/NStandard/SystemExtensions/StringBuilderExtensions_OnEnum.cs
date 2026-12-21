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
        /// Determines if this instance contains the same values as the given sequence.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public bool SequenceEqual(
            IEnumerable<char> values) => source.SequenceEqual(values, ignoreCase: false);

        /// <summary>
        /// Determines if this instance contains the same values as the given sequence.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool SequenceEqual(IEnumerable<char> values, bool ignoreCase)
            => source.SequenceEqual(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance contains the same values as the given sequence.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool SequenceEqual(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(values);
            ArgumentNullException.ThrowIfNull(comparer);

            var xsource = source.AsEnumerable();
            return xsource.SequenceEqual(values, comparer);
        }

        /// <summary>
        /// Determines if this instance contains the same values as the given sequence.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool SequenceEqual(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.SequenceEqual(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Determines if this instance contains the same values as the given sequence.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool SequenceEqual(IEnumerable<char> values, StringComparison comparison)
            => source.SequenceEqual(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns an integer that determines the relative sort order of this instance with
        /// respect to the other given sequence:
        /// <br/>- Less than zero: this instance preceeds the other one.
        /// <br/>- Zero: this instance appears at the same sort order as the other one.
        /// <br/>- Greater than zero: this instance follows the other one.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int SequenceCompareTo(IEnumerable<char> values) => source.SequenceCompareTo(values, ignoreCase: false);

        /// <summary>
        /// Returns an integer that determines the relative sort order of this instance with
        /// respect to the other given sequence:
        /// <br/>- Less than zero: this instance preceeds the other one.
        /// <br/>- Zero: this instance appears at the same sort order as the other one.
        /// <br/>- Greater than zero: this instance follows the other one.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int SequenceCompareTo(IEnumerable<char> values, bool ignoreCase)
        {
            var xcomparer = char.CharComparer(ignoreCase);
            return source.SequenceCompareTo(values, xcomparer);
        }

        /// <summary>
        /// Returns an integer that determines the relative sort order of this instance with
        /// respect to the other given sequence:
        /// <br/>- Less than zero: this instance preceeds the other one.
        /// <br/>- Zero: this instance appears at the same sort order as the other one.
        /// <br/>- Greater than zero: this instance follows the other one.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int SequenceCompareTo(IEnumerable<char> values, IComparer<char> comparer)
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
        /// respect to the other given sequence:
        /// <br/>- Less than zero: this instance preceeds the other one.
        /// <br/>- Zero: this instance appears at the same sort order as the other one.
        /// <br/>- Greater than zero: this instance follows the other one.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int SequenceCompareTo(IEnumerable<char> values, IComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            var xcomparer = char.CharComparer(comparer);
            return source.SequenceCompareTo(values, xcomparer);
        }

        /// <summary>
        /// Returns an integer that determines the relative sort order of this instance with
        /// respect to the other given sequence:
        /// <br/>- Less than zero: this instance preceeds the other one.
        /// <br/>- Zero: this instance appears at the same sort order as the other one.
        /// <br/>- Greater than zero: this instance follows the other one.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int SequenceCompareTo(IEnumerable<char> values, StringComparison comparison)
            => source.SequenceCompareTo(values, char.CharComparer(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int IndexOf(IEnumerable<char> values) => source.IndexOf(values, ignoreCase: false);

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int IndexOf(IEnumerable<char> values, bool ignoreCase)
            => source.IndexOf(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOf(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(values);
            ArgumentNullException.ThrowIfNull(comparer);

            var span = values.ToSpan(out var array);
            try { return source.IndexOf(span, comparer); }
            finally { if (array != null) ArrayPool<char>.Shared.Return(array, true); }
        }

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOf(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.IndexOf(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int IndexOf(IEnumerable<char> values, StringComparison comparison)
            => source.IndexOf(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int LastIndexOf(
            IEnumerable<char> values) => source.LastIndexOf(values, ignoreCase: false);

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int LastIndexOf(IEnumerable<char> values, bool ignoreCase)
            => source.LastIndexOf(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOf(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(values);
            ArgumentNullException.ThrowIfNull(comparer);

            var span = values.ToSpan(out var array);
            try { return source.LastIndexOf(span, comparer); }
            finally { if (array != null) ArrayPool<char>.Shared.Return(array, true); }
        }

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOf(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.LastIndexOf(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int LastIndexOf(IEnumerable<char> values, StringComparison comparison)
            => source.LastIndexOf(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the indexes of the ocurrenes of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public List<int> IndexesOf(
            IEnumerable<char> values) => source.IndexesOf(values, ignoreCase: false);

        /// <summary>
        /// Returns the indexes of the ocurrenes of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public List<int> IndexesOf(IEnumerable<char> values, bool ignoreCase)
            => source.IndexesOf(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the indexes of the ocurrenes of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOf(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(values);
            ArgumentNullException.ThrowIfNull(comparer);

            var span = values.ToSpan(out var array);
            try { return source.IndexesOf(span, comparer); }
            finally { if (array != null) ArrayPool<char>.Shared.Return(array, true); }
        }

        /// <summary>
        /// Returns the indexes of the ocurrenes of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOf(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.IndexesOf(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Returns the indexes of the ocurrenes of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public List<int> IndexesOf(IEnumerable<char> values, StringComparison comparison)
            => source.IndexesOf(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance contains the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool Contains(IEnumerable<char> values) => source.Contains(values, false);

        /// <summary>
        /// Determines if this instance contains the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool Contains(IEnumerable<char> values, bool ignoreCase)
            => source.Contains(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance contains the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Contains(IEnumerable<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.IndexOf(values, comparer) >= 0;

        /// <summary>
        /// Determines if this instance contains the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Contains(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.Contains(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Determines if this instance contains the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool Contains(IEnumerable<char> values, StringComparison comparison)
            => source.Contains(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance starts with the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool StartsWith(IEnumerable<char> values) => source.StartsWith(values, false);

        /// <summary>
        /// Determines if this instance starts with the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool StartsWith(IEnumerable<char> values, bool ignoreCase)
            => source.StartsWith(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance starts with the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWith(IEnumerable<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.IndexOf(values, comparer) == 0;

        /// <summary>
        /// Determines if this instance starts with the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWith(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.StartsWith(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Determines if this instance starts with the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool StartsWith(IEnumerable<char> values, StringComparison comparison)
            => source.StartsWith(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance ends with the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool EndsWith(IEnumerable<char> values) => source.EndsWith(values, false);

        /// <summary>
        /// Determines if this instance ends with the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool EndsWith(IEnumerable<char> values, bool ignoreCase)
            => source.EndsWith(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance ends with the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWith(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(values);
            ArgumentNullException.ThrowIfNull(comparer);

            var span = values.ToSpan(out var array);
            try { return source.EndsWith(span, comparer); }
            finally { if (array != null) ArrayPool<char>.Shared.Return(array, true); }
        }

        /// <summary>
        /// Determines if this instance ends with the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWith(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.EndsWith(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Determines if this instance ends with the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool EndsWith(IEnumerable<char> values, StringComparison comparison)
            => source.EndsWith(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(
            IEnumerable<char> values) => source.TrimStart(values, false);

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(IEnumerable<char> values, bool ignoreCase)
            => source.TrimStart(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(values);
            ArgumentNullException.ThrowIfNull(comparer);

            var span = values.ToSpan(out var array);
            try { return source.TrimStart(span, comparer); }
            finally { if (array != null) ArrayPool<char>.Shared.Return(array, true); }
        }

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.TrimStart(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(IEnumerable<char> values, StringComparison comparison)
            => source.TrimStart(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(
            IEnumerable<char> values) => source.TrimEnd(values, false);

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(IEnumerable<char> values, bool ignoreCase)
            => source.TrimEnd(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(values);
            ArgumentNullException.ThrowIfNull(comparer);

            var span = values.ToSpan(out var array);
            try { return source.TrimEnd(span, comparer); }
            finally { if (array != null) ArrayPool<char>.Shared.Return(array, true); }
        }

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.TrimEnd(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(IEnumerable<char> values, StringComparison comparison)
            => source.TrimEnd(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence
        /// of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder Trim(
            IEnumerable<char> values) => source.Trim(values, false);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence
        /// of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder Trim(IEnumerable<char> values, bool ignoreCase)
            => source.Trim(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence
        /// of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder Trim(
            IEnumerable<char> values, IEqualityComparer<char> comparer)
            => source.TrimStart(values, comparer).TrimEnd(values, comparer);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence
        /// of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder Trim(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.Trim(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence
        /// of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder Trim(IEnumerable<char> values, StringComparison comparison)
            => source.Trim(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int IndexOfAny(
            IEnumerable<char> values) => source.IndexOfAny(values, ignoreCase: false);

        /// <summary>
        /// Returns the index of the first ocurrence of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int IndexOfAny(IEnumerable<char> values, bool ignoreCase)
            => source.IndexOfAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the first ocurrence of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOfAny(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            for (int i = 0; i < source.Length; i++)
                foreach (var value in values)
                    if (comparer.Equals(source[i], value)) return i;

            return -1;
        }

        /// <summary>
        /// Returns the index of the first ocurrence of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOfAny(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.IndexOfAny(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Returns the index of the first ocurrence of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int IndexOfAny(IEnumerable<char> values, StringComparison comparison)
            => source.IndexOfAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the last ocurrence of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int LastIndexOfAny(
            IEnumerable<char> values) => source.LastIndexOfAny(values, ignoreCase: false);

        /// <summary>
        /// Returns the index of the last ocurrence of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int LastIndexOfAny(IEnumerable<char> values, bool ignoreCase)
            => source.LastIndexOfAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the last ocurrence of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOfAny(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            for (int i = source.Length - 1; i >= 0; i--)
                foreach (var value in values)
                    if (comparer.Equals(source[i], value)) return i;

            return -1;
        }

        /// <summary>
        /// Returns the index of the last ocurrence of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOfAny(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.LastIndexOfAny(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Returns the index of the last ocurrence of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int LastIndexOfAny(IEnumerable<char> values, StringComparison comparison)
            => source.LastIndexOfAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the indexes of the ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public List<int> IndexesOfAny(
            IEnumerable<char> values) => source.IndexesOfAny(values, ignoreCase: false);

        /// <summary>
        /// Returns the indexes of the ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public List<int> IndexesOfAny(IEnumerable<char> values, bool ignoreCase)
            => source.IndexesOfAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the indexes of the ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOfAny(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            List<int> nums = [];

            for (int i = 0; i < source.Length; i++)
                foreach (var value in values)
                    if (comparer.Equals(source[i], value)) nums.Add(i);

            return nums;
        }

        /// <summary>
        /// Returns the indexes of the ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOfAny(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.IndexesOfAny(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Returns the indexes of the ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public List<int> IndexesOfAny(IEnumerable<char> values, StringComparison comparison)
            => source.IndexesOfAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance contains any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool ContainsAny(IEnumerable<char> values) => source.ContainsAny(values, false);

        /// <summary>
        /// Determines if this instance contains any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool ContainsAny(IEnumerable<char> values, bool ignoreCase)
            => source.ContainsAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance contains any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool ContainsAny(IEnumerable<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.IndexOfAny(values, comparer) >= 0;

        /// <summary>
        /// Determines if this instance contains any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool ContainsAny(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.ContainsAny(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Determines if this instance contains any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool ContainsAny(IEnumerable<char> values, StringComparison comparison)
            => source.ContainsAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance starts with any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool StartsWithAny(IEnumerable<char> values) => source.StartsWithAny(values, false);

        /// <summary>
        /// Determines if this instance starts with any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool StartsWithAny(IEnumerable<char> values, bool ignoreCase)
            => source.StartsWithAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance starts with any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWithAny(IEnumerable<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.IndexOfAny(values, comparer) == 0;

        /// <summary>
        /// Determines if this instance starts with any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWithAny(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.StartsWithAny(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Determines if this instance starts with any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool StartsWithAny(IEnumerable<char> values, StringComparison comparison)
            => source.StartsWithAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance ends with any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool EndsWithAny(IEnumerable<char> values) => source.EndsWithAny(values, false);

        /// <summary>
        /// Determines if this instance ends with any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool EndsWithAny(IEnumerable<char> values, bool ignoreCase)
            => source.EndsWithAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance ends with any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWithAny(IEnumerable<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.LastIndexOfAny(values, comparer) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWithAny(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.EndsWithAny(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Determines if this instance ends with any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool EndsWithAny(IEnumerable<char> values, StringComparison comparison)
            => source.EndsWithAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder TrimStartAny(
            IEnumerable<char> values) => source.TrimStartAny(values, false);

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimStartAny(IEnumerable<char> values, bool ignoreCase)
            => source.TrimStartAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimStartAny(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            while (source.Length > 0)
            {
                var match = false;
                foreach (var value in values)
                {
                    if (source.Length == 0) break;
                    if (comparer.Equals(value, source[0]))
                    {
                        source.Remove(0, 1);
                        match = true;
                    }
                }
                if (!match) break;
            }
            return source;
        }

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimStartAny(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.TrimStartAny(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimStartAny(IEnumerable<char> values, StringComparison comparison)
            => source.TrimStartAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder TrimEndAny(
            IEnumerable<char> values) => source.TrimEndAny(values, false);

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimEndAny(IEnumerable<char> values, bool ignoreCase)
            => source.TrimEndAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimEndAny(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            while (source.Length > 0)
            {
                var match = false;
                foreach (var value in values)
                {
                    if (source.Length == 0) break;
                    if (comparer.Equals(value, source[^1]))
                    {
                        source.Length--;
                        match = true;
                    }
                }
                if (!match) break;
            }
            return source;
        }

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimEndAny(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.TrimEndAny(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimEndAny(IEnumerable<char> values, StringComparison comparison)
            => source.TrimEndAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder TrimAny(
            IEnumerable<char> values) => source.TrimAny(values, false);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimAny(IEnumerable<char> values, bool ignoreCase)
            => source.TrimAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimAny(
            IEnumerable<char> values, IEqualityComparer<char> comparer)
            => source.TrimStartAny(values, comparer).TrimEndAny(values, comparer);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimAny(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.TrimAny(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimAny(IEnumerable<char> values, StringComparison comparison)
            => source.TrimAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int IndexOfAnyExcept(
            IEnumerable<char> values) => source.IndexOfAnyExcept(values, ignoreCase: false);

        /// <summary>
        /// Returns the index of the first ocurrence of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int IndexOfAnyExcept(IEnumerable<char> values, bool ignoreCase)
            => source.IndexOfAnyExcept(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the first ocurrence of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOfAnyExcept(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            for (int i = 0; i < source.Length; i++)
            {
                var match = false;

                foreach (var value in values) if (comparer.Equals(source[i], value))
                {
                    match = true;
                    break;
                }
                if (!match) return i;
            }

            return -1;
        }

        /// <summary>
        /// Returns the index of the first ocurrence of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOfAnyExcept(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.IndexOfAnyExcept(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Returns the index of the first ocurrence of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int IndexOfAnyExcept(IEnumerable<char> values, StringComparison comparison)
            => source.IndexOfAnyExcept(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the last ocurrence of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int LastIndexOfAnyExcept(
            IEnumerable<char> values) => source.LastIndexOfAnyExcept(values, ignoreCase: false);

        /// <summary>
        /// Returns the index of the last ocurrence of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int LastIndexOfAnyExcept(IEnumerable<char> values, bool ignoreCase)
            => source.LastIndexOfAnyExcept(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the last ocurrence of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOfAnyExcept(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            for (int i = source.Length - 1; i >= 0; i--)
            {
                var match = false;

                foreach (var value in values) if (comparer.Equals(source[i], value))
                {
                    match = true;
                    break;
                }
                if (!match) return i;
            }

            return -1;
        }

        /// <summary>
        /// Returns the index of the last ocurrence of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOfAnyExcept(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.LastIndexOfAnyExcept(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Returns the index of the last ocurrence of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int LastIndexOfAnyExcept(IEnumerable<char> values, StringComparison comparison)
            => source.LastIndexOfAnyExcept(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the indexes of all ocurrences of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public List<int> IndexesOfAnyExcept(
            IEnumerable<char> values) => source.IndexesOfAnyExcept(values, ignoreCase: false);

        /// <summary>
        /// Returns the indexes of all ocurrences of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public List<int> IndexesOfAnyExcept(IEnumerable<char> values, bool ignoreCase)
            => source.IndexesOfAnyExcept(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the indexes of all ocurrences of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOfAnyExcept(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            List<int> nums = [];
            for (int i = 0; i < source.Length; i++)
            {
                var match = false;

                foreach (var value in values) if (comparer.Equals(source[i], value))
                {
                    match = true;
                    break;
                }
                if (!match) nums.Add(i);
            }

            return nums;
        }

        /// <summary>
        /// Returns the indexes of all ocurrences of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOfAnyExcept(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.IndexesOfAnyExcept(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Returns the indexes of all ocurrences of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public List<int> IndexesOfAnyExcept(IEnumerable<char> values, StringComparison comparison)
            => source.IndexesOfAnyExcept(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance contains any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool ContainsAnyExcept(
            IEnumerable<char> values) => source.ContainsAnyExcept(values, false);

        /// <summary>
        /// Determines if this instance contains any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool ContainsAnyExcept(IEnumerable<char> values, bool ignoreCase)
            => source.ContainsAnyExcept(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance contains any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool ContainsAnyExcept(IEnumerable<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.IndexOfAnyExcept(values, comparer) >= 0;

        /// <summary>
        /// Determines if this instance contains any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool ContainsAnyExcept(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.ContainsAnyExcept(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Determines if this instance contains any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool ContainsAnyExcept(IEnumerable<char> values, StringComparison comparison)
            => source.ContainsAnyExcept(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance starts with any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool StartsWithAnyExcept(
            IEnumerable<char> values) => source.StartsWithAnyExcept(values, false);

        /// <summary>
        /// Determines if this instance starts with any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool StartsWithAnyExcept(IEnumerable<char> values, bool ignoreCase)
            => source.StartsWithAnyExcept(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance starts with any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWithAnyExcept(IEnumerable<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.IndexOfAnyExcept(values, comparer) == 0;

        /// <summary>
        /// Determines if this instance starts with any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWithAnyExcept(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.StartsWithAnyExcept(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Determines if this instance starts with any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool StartsWithAnyExcept(IEnumerable<char> values, StringComparison comparison)
            => source.StartsWithAnyExcept(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance ends with any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool EndsWithAnyExcept(
            IEnumerable<char> values) => source.EndsWithAnyExcept(values, false);

        /// <summary>
        /// Determines if this instance ends with any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool EndsWithAnyExcept(IEnumerable<char> values, bool ignoreCase)
            => source.EndsWithAnyExcept(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance ends with any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWithAnyExcept(IEnumerable<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.LastIndexOfAnyExcept(values, comparer) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWithAnyExcept(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.EndsWithAnyExcept(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Determines if this instance ends with any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool EndsWithAnyExcept(IEnumerable<char> values, StringComparison comparison)
            => source.EndsWithAnyExcept(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder Remove(
            IEnumerable<char> values) => source.Remove(values, false);

        /// <summary>
        /// Removes from this instance the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder Remove(IEnumerable<char> values, bool ignoreCase)
            => source.Remove(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder Remove(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(values);
            ArgumentNullException.ThrowIfNull(comparer);

            var span = values.ToSpan(out var array);
            try { return source.Remove(span, comparer); }
            finally { if (array != null) ArrayPool<char>.Shared.Return(array, true); }
        }

        /// <summary>
        /// Removes from this instance the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder Remove(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.Remove(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Removes from this instance the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder Remove(IEnumerable<char> values, StringComparison comparison)
            => source.Remove(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder RemoveLast(
            IEnumerable<char> values) => source.RemoveLast(values, false);

        /// <summary>
        /// Removes from this instance the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder RemoveLast(IEnumerable<char> values, bool ignoreCase)
            => source.RemoveLast(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder RemoveLast(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(values);
            ArgumentNullException.ThrowIfNull(comparer);

            var span = values.ToSpan(out var array);
            try { return source.RemoveLast(span, comparer); }
            finally { if (array != null) ArrayPool<char>.Shared.Return(array, true); }
        }

        /// <summary>
        /// Removes from this instance the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder RemoveLast(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.RemoveLast(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Removes from this instance the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder RemoveLast(IEnumerable<char> values, StringComparison comparison)
            => source.RemoveLast(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder RemoveAll(
            IEnumerable<char> values) => source.RemoveAll(values, false);

        /// <summary>
        /// Removes from this instance all ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder RemoveAll(IEnumerable<char> values, bool ignoreCase)
            => source.RemoveAll(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder RemoveAll(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(values);
            ArgumentNullException.ThrowIfNull(comparer);

            var span = values.ToSpan(out var array);
            try { return source.RemoveAll(span, comparer); }
            finally { if (array != null) ArrayPool<char>.Shared.Return(array, true); }
        }

        /// <summary>
        /// Removes from this instance all ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder RemoveAll(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.RemoveAll(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Removes from this instance all ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder RemoveAll(IEnumerable<char> values, StringComparison comparison)
            => source.RemoveAll(values, char.CharEquality(comparison));
    }
}