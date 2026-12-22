#if NETSTANDARD2_0
using System.Buffers;
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static partial class StringExtensions
{
    extension(string source)
    {
        /// <summary>
        /// Determines if this instance contains the same values as the given sequence.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool Equals(IEnumerable<char> values, bool ignoreCase)
            => source.Equals(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance contains the same values as the given sequence.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Equals(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.SequenceEqual(values, comparer);
        }

        /// <summary>
        /// Determines if this instance contains the same values as the given sequence.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Equals(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.Equals(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Determines if this instance contains the same values as the given sequence.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool Equals(IEnumerable<char> values, StringComparison comparison)
        {
            return source.Equals(values, char.CharEquality(comparison));
        }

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
        public int Compare(IEnumerable<char> values) => source.Compare(values, ignoreCase: false);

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
        public int Compare(IEnumerable<char> values, bool ignoreCase)
        {
            var xcomparer = char.CharComparer(ignoreCase);
            return source.Compare(values, xcomparer);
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
        public int Compare(IEnumerable<char> values, IComparer<char> comparer)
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
        public int Compare(IEnumerable<char> values, IComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.Compare(values, char.CharComparer(comparer));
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
        public int Compare(IEnumerable<char> values, StringComparison comparison)
        {
            return source.Compare(values, char.CharComparer(comparison));
        }

        // ------------------------------------------------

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
        {
            return source.IndexOf(values, char.CharEquality(comparison));
        }

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int LastIndexOf(IEnumerable<char> values, bool ignoreCase)
        {
            var span = values.ToSpan(out var array);
            try { return source.LastIndexOf(span, ignoreCase); }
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
            var span = values.ToSpan(out var array);
            try { return source.LastIndexOf(span, comparer); }
            finally { if (array != null) ArrayPool<char>.Shared.Return(array, true); }
        }

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int LastIndexOf(IEnumerable<char> values, StringComparison comparison)
        {
            // For whatever reasons the standard method returns invalid values in modern C#,
            // although the correct ones in NetStandard 2.0...

            var comparer = char.CharEquality(comparison);
            var span = values.ToSpan(out var array);
            try
            {
                if (source.Length == 0 && span.Length == 0) return 0;
                if (source.Length == 0) return -1;
                if (span.Length == 0) return -1;
                if (span.Length > source.Length) return -1;

                for (int i = source.Length - 1; i >= 0; i--)
                {
                    var match = 0;
                    for (int j = 0; j < span.Length; j++)
                    {
                        if ((i + j) >= source.Length) break;
                        if (comparer.Equals(source[i + j], span[j])) match++;
                    }
                    if (match == span.Length) return i;
                }
                return -1;
            }
            finally { if (array != null) ArrayPool<char>.Shared.Return(array, true); }
        }

        // ------------------------------------------------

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
        {
            return source.Contains(values, char.CharEquality(comparison));
        }

        // ------------------------------------------------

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
        {
            return source.StartsWith(values, char.CharEquality(comparison));
        }

        // ------------------------------------------------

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
        {
            return source.EndsWith(values, char.CharEquality(comparison));
        }

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string TrimRangeStart(
            IEnumerable<char> values) => source.TrimRangeStart(values, false);

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string TrimRangeStart(IEnumerable<char> values, bool ignoreCase)
            => source.TrimRangeStart(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimRangeStart(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.ToBuilder().TrimStart(values, comparer).ToString();
        }

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimRangeStart(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.TrimRangeStart(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public string TrimRangeStart(IEnumerable<char> values, StringComparison comparison)
            => source.TrimRangeStart(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string TrimRangeEnd(
            IEnumerable<char> values) => source.TrimRangeEnd(values, false);

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string TrimRangeEnd(IEnumerable<char> values, bool ignoreCase)
            => source.TrimRangeEnd(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimRangeEnd(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.ToBuilder().TrimEnd(values, comparer).ToString();
        }

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimRangeEnd(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.TrimRangeEnd(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public string TrimRangeEnd(IEnumerable<char> values, StringComparison comparison)
            => source.TrimRangeEnd(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence
        /// of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string TrimRange(
            IEnumerable<char> values) => source.TrimRange(values, false);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence
        /// of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string TrimRange(IEnumerable<char> values, bool ignoreCase)
            => source.TrimRange(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence
        /// of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimRange(
            IEnumerable<char> values, IEqualityComparer<char> comparer)
            => source.TrimRangeStart(values, comparer).TrimRangeEnd(values, comparer);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence
        /// of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimRange(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.TrimRange(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence
        /// of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public string TrimRange(IEnumerable<char> values, StringComparison comparison)
            => source.TrimRange(values, char.CharEquality(comparison));

        /*

        // ------------------------------------------------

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
        public string TrimStart(IEnumerable<char> values)
            => source.TrimStart(values, ignoreCase: false);

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string TrimStart(IEnumerable<char> values, bool ignoreCase)
            => source.TrimStart(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimStart(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.ToBuilder().TrimStartAny(values, comparer).ToString();
        }

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimStart(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.TrimStart(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public string TrimStart(IEnumerable<char> values, StringComparison comparison)
            => source.TrimStart(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string TrimEnd(IEnumerable<char> values)
            => source.TrimEnd(values, ignoreCase: false);

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string TrimEnd(IEnumerable<char> values, bool ignoreCase)
            => source.TrimEnd(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimEnd(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.ToBuilder().TrimEndAny(values, comparer).ToString();
        }

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimEnd(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.TrimEnd(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public string TrimEnd(IEnumerable<char> values, StringComparison comparison)
            => source.TrimEnd(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Trim(IEnumerable<char> values) => source.Trim(values, ignoreCase: false);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string Trim(IEnumerable<char> values, bool ignoreCase)
            => source.Trim(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string Trim(
            IEnumerable<char> values, IEqualityComparer<char> comparer)
            => source.TrimStart(values, comparer).TrimEnd(values, comparer);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string Trim(IEnumerable<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.Trim(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public string Trim(IEnumerable<char> values, StringComparison comparison)
            => source.Trim(values, char.CharEquality(comparison));

        // ------------------------------------------------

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
        /// Returns a new string where the given sequence of characters have been added to it.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Add(IEnumerable<char> value)
            => source.ToBuilder().Append(value.ToString()).ToString();

        /// <summary>
        /// Returns a new string where the given sequence of characters have been inserted into
        /// it at the given index.
        /// </summary>
        /// <param name="index"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Insert(int index, IEnumerable<char> value)
            => source.ToBuilder().Insert(index, value.ToString()).ToString();

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Remove(
            IEnumerable<char> values) => source.Remove(values, false);

        /// <summary>
        /// Removes from this instance the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string Remove(IEnumerable<char> values, bool ignoreCase)
            => source.Remove(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string Remove(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.ToBuilder().Remove(values, comparer).ToString();
        }

        /// <summary>
        /// Removes from this instance the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string Remove(IEnumerable<char> values, IEqualityComparer<string> comparer)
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
        public string Remove(IEnumerable<char> values, StringComparison comparison)
            => source.Remove(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string RemoveLast(
            IEnumerable<char> values) => source.RemoveLast(values, false);

        /// <summary>
        /// Removes from this instance the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string RemoveLast(IEnumerable<char> values, bool ignoreCase)
            => source.RemoveLast(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string RemoveLast(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.ToBuilder().RemoveLast(values, comparer).ToString();
        }

        /// <summary>
        /// Removes from this instance the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string RemoveLast(IEnumerable<char> values, IEqualityComparer<string> comparer)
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
        public string RemoveLast(IEnumerable<char> values, StringComparison comparison)
            => source.RemoveLast(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string RemoveAll(
            IEnumerable<char> values) => source.RemoveAll(values, false);

        /// <summary>
        /// Removes from this instance all ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string RemoveAll(IEnumerable<char> values, bool ignoreCase)
            => source.RemoveAll(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string RemoveAll(IEnumerable<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.ToBuilder().RemoveAll(values, comparer).ToString();
        }

        /// <summary>
        /// Removes from this instance all ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string RemoveAll(IEnumerable<char> values, IEqualityComparer<string> comparer)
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
        public string RemoveAll(IEnumerable<char> values, StringComparison comparison)
            => source.RemoveAll(values, char.CharEquality(comparison));
        */
    }
}