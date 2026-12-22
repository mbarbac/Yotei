#if NETSTANDARD2_0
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
        /// <returns></returns>
        public bool Equals(ReadOnlySpan<char> values) => source.Equals(values, ignoreCase: false);

        /// <summary>
        /// Determines if this instance contains the same values as the given sequence.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool Equals(ReadOnlySpan<char> values, bool ignoreCase)
            => source.Equals(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance contains the same values as the given sequence.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Equals(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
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
        public bool Equals(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.Equals(values, char.CharEquality(comparer));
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
        public int Compare(ReadOnlySpan<char> values) => source.Compare(values, ignoreCase: false);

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
        public int Compare(ReadOnlySpan<char> values, bool ignoreCase)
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
        public int Compare(ReadOnlySpan<char> values, IComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            if (source.Length < values.Length) return -1;
            if (source.Length > values.Length) return +1;

            for (int i = 0; i < source.Length; i++)
            {
                var xvalue = source[i];
                var yvalue = values[i];
                var result = comparer.Compare(xvalue, yvalue);
                if (result != 0) return result;
            }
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
        public int Compare(ReadOnlySpan<char> values, IComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            var xcomparer = char.CharComparer(comparer);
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
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int Compare(ReadOnlySpan<char> values, StringComparison comparison)
        {
            // Using 'StringComparison' is the idiomatic way of comparing strings...
            var xsource = source;
            return xsource.CompareTo(values, comparison);
        }

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int IndexOf(ReadOnlySpan<char> values, bool ignoreCase)
            => source.IndexOf(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOf(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.IndexOf(values, char.CharEquality(comparer));
        }

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int LastIndexOf(ReadOnlySpan<char> values, bool ignoreCase)
        {
            // For whatever reasons the standard LastIndexOf renders invalid results....

            var xcomparer = char.CharEquality(ignoreCase);

            if (source.Length == 0 && values.Length == 0) return 0;
            if (source.Length == 0) return -1;
            if (values.Length == 0) return -1;
            if (values.Length > source.Length) return -1;

            for (int i = source.Length - 1; i >= 0; i--)
            {
                var match = 0;
                for (int j = 0; j < values.Length; j++)
                {
                    if ((i + j) >= source.Length) break;
                    if (xcomparer.Equals(source[i + j], values[j])) match++;
                }
                if (match == values.Length) return i;
            }
            return -1;
        }

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOf(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
        {
            // For whatever reasons the standard LastIndexOf renders invalid results....

            ArgumentNullException.ThrowIfNull(comparer);

            var xcomparer = char.CharEquality(comparer);

            if (source.Length == 0 && values.Length == 0) return 0;
            if (source.Length == 0) return -1;
            if (values.Length == 0) return -1;
            if (values.Length > source.Length) return -1;

            for (int i = source.Length - 1; i >= 0; i--)
            {
                var match = 0;
                for (int j = 0; j < values.Length; j++)
                {
                    if ((i + j) >= source.Length) break;
                    if (xcomparer.Equals(source[i + j], values[j])) match++;
                }
                if (match == values.Length) return i;
            }
            return -1;
        }

        // ------------------------------------------------

        /// <summary>
        /// Returns the indexes of the ocurrenes of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public List<int> IndexesOf(ReadOnlySpan<char> values, bool ignoreCase)
            => source.IndexesOf(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the indexes of the ocurrenes of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOf(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public List<int> IndexesOf(ReadOnlySpan<char> values, StringComparison comparison)
            => source.IndexesOf(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance contains the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool Contains(ReadOnlySpan<char> values, bool ignoreCase)
            => source.Contains(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance contains the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Contains(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.Contains(values, char.CharEquality(comparer));
        }

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance starts with the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool StartsWith(ReadOnlySpan<char> values, bool ignoreCase)
            => source.StartsWith(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance starts with the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWith(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.StartsWith(values, char.CharEquality(comparer));
        }

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance ends with the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool EndsWith(ReadOnlySpan<char> values, bool ignoreCase)
            => source.EndsWith(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance ends with the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWith(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.EndsWith(values, char.CharEquality(comparer));
        }

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string TrimRangeStart(
            ReadOnlySpan<char> values) => source.TrimRangeStart(values, false);

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string TrimRangeStart(ReadOnlySpan<char> values, bool ignoreCase)
            => source.TrimRangeStart(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimRangeStart(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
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
        public string TrimRangeStart(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public string TrimRangeStart(ReadOnlySpan<char> values, StringComparison comparison)
            => source.TrimRangeStart(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string TrimRangeEnd(
            ReadOnlySpan<char> values) => source.TrimRangeEnd(values, false);

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string TrimRangeEnd(ReadOnlySpan<char> values, bool ignoreCase)
            => source.TrimRangeEnd(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimRangeEnd(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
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
        public string TrimRangeEnd(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public string TrimRangeEnd(ReadOnlySpan<char> values, StringComparison comparison)
            => source.TrimRangeEnd(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence
        /// of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string TrimRange(
            ReadOnlySpan<char> values) => source.TrimRange(values, false);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence
        /// of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string TrimRange(ReadOnlySpan<char> values, bool ignoreCase)
            => source.TrimRange(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence
        /// of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimRange(
            ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.TrimRangeStart(values, comparer).TrimRangeEnd(values, comparer);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence
        /// of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimRange(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public string TrimRange(ReadOnlySpan<char> values, StringComparison comparison)
            => source.TrimRange(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int IndexOfAny(ReadOnlySpan<char> values, bool ignoreCase)
            => source.IndexOfAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the first ocurrence of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOfAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public int IndexOfAny(ReadOnlySpan<char> values, StringComparison comparison)
            => source.IndexOfAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the last ocurrence of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int LastIndexOfAny(ReadOnlySpan<char> values, bool ignoreCase)
            => source.LastIndexOfAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the last ocurrence of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOfAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public int LastIndexOfAny(ReadOnlySpan<char> values, StringComparison comparison)
            => source.LastIndexOfAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the indexes of the ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public List<int> IndexesOfAny(ReadOnlySpan<char> values, bool ignoreCase)
            => source.IndexesOfAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the indexes of the ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOfAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public List<int> IndexesOfAny(ReadOnlySpan<char> values, StringComparison comparison)
            => source.IndexesOfAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance contains any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool ContainsAny(ReadOnlySpan<char> values, bool ignoreCase)
            => source.ContainsAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance contains any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool ContainsAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public bool ContainsAny(ReadOnlySpan<char> values, StringComparison comparison)
            => source.ContainsAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance starts with any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool StartsWithAny(ReadOnlySpan<char> values, bool ignoreCase)
            => source.StartsWithAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance starts with any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWithAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public bool StartsWithAny(ReadOnlySpan<char> values, StringComparison comparison)
            => source.StartsWithAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance ends with any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool EndsWithAny(ReadOnlySpan<char> values, bool ignoreCase)
            => source.EndsWithAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance ends with any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWithAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public bool EndsWithAny(ReadOnlySpan<char> values, StringComparison comparison)
            => source.EndsWithAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string TrimStart(ReadOnlySpan<char> values)
            => source.TrimStart(values, ignoreCase: false);

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string TrimStart(ReadOnlySpan<char> values, bool ignoreCase)
            => source.TrimStart(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimStart(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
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
        public string TrimStart(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public string TrimStart(ReadOnlySpan<char> values, StringComparison comparison)
            => source.TrimStart(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string TrimEnd(ReadOnlySpan<char> values)
            => source.TrimEnd(values, ignoreCase: false);

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string TrimEnd(ReadOnlySpan<char> values, bool ignoreCase)
            => source.TrimEnd(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimEnd(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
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
        public string TrimEnd(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public string TrimEnd(ReadOnlySpan<char> values, StringComparison comparison)
            => source.TrimEnd(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Trim(ReadOnlySpan<char> values) => source.Trim(values, ignoreCase: false);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string Trim(ReadOnlySpan<char> values, bool ignoreCase)
            => source.Trim(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string Trim(
            ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.TrimStart(values, comparer).TrimEnd(values, comparer);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string Trim(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public string Trim(ReadOnlySpan<char> values, StringComparison comparison)
            => source.Trim(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int IndexOfAnyExcept(ReadOnlySpan<char> values, bool ignoreCase)
            => source.IndexOfAnyExcept(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the first ocurrence of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public int IndexOfAnyExcept(ReadOnlySpan<char> values, StringComparison comparison)
            => source.IndexOfAnyExcept(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the last ocurrence of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int LastIndexOfAnyExcept(ReadOnlySpan<char> values, bool ignoreCase)
            => source.LastIndexOfAnyExcept(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the last ocurrence of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public int LastIndexOfAnyExcept(ReadOnlySpan<char> values, StringComparison comparison)
            => source.LastIndexOfAnyExcept(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the indexes of all ocurrences of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public List<int> IndexesOfAnyExcept(ReadOnlySpan<char> values, bool ignoreCase)
            => source.IndexesOfAnyExcept(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the indexes of all ocurrences of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public List<int> IndexesOfAnyExcept(ReadOnlySpan<char> values, StringComparison comparison)
            => source.IndexesOfAnyExcept(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance contains any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool ContainsAnyExcept(ReadOnlySpan<char> values, bool ignoreCase)
            => source.ContainsAnyExcept(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance contains any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool ContainsAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public bool ContainsAnyExcept(ReadOnlySpan<char> values, StringComparison comparison)
            => source.ContainsAnyExcept(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance starts with any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool StartsWithAnyExcept(ReadOnlySpan<char> values, bool ignoreCase)
            => source.StartsWithAnyExcept(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance starts with any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWithAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public bool StartsWithAnyExcept(ReadOnlySpan<char> values, StringComparison comparison)
            => source.StartsWithAnyExcept(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance ends with any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool EndsWithAnyExcept(ReadOnlySpan<char> values, bool ignoreCase)
            => source.EndsWithAnyExcept(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance ends with any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWithAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public bool EndsWithAnyExcept(ReadOnlySpan<char> values, StringComparison comparison)
            => source.EndsWithAnyExcept(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns a new string where the given sequence of characters have been added to it.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Add(ReadOnlySpan<char> value)
            => source.ToBuilder().Append(value.ToString()).ToString();

        /// <summary>
        /// Returns a new string where the given sequence of characters have been inserted into
        /// it at the given index.
        /// </summary>
        /// <param name="index"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Insert(int index, ReadOnlySpan<char> value)
            => source.ToBuilder().Insert(index, value.ToString()).ToString();

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Remove(
            ReadOnlySpan<char> values) => source.Remove(values, false);

        /// <summary>
        /// Removes from this instance the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string Remove(ReadOnlySpan<char> values, bool ignoreCase)
            => source.Remove(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string Remove(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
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
        public string Remove(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public string Remove(ReadOnlySpan<char> values, StringComparison comparison)
            => source.Remove(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string RemoveLast(
            ReadOnlySpan<char> values) => source.RemoveLast(values, false);

        /// <summary>
        /// Removes from this instance the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string RemoveLast(ReadOnlySpan<char> values, bool ignoreCase)
            => source.RemoveLast(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string RemoveLast(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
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
        public string RemoveLast(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public string RemoveLast(ReadOnlySpan<char> values, StringComparison comparison)
            => source.RemoveLast(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string RemoveAll(
            ReadOnlySpan<char> values) => source.RemoveAll(values, false);

        /// <summary>
        /// Removes from this instance all ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string RemoveAll(ReadOnlySpan<char> values, bool ignoreCase)
            => source.RemoveAll(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string RemoveAll(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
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
        public string RemoveAll(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public string RemoveAll(ReadOnlySpan<char> values, StringComparison comparison)
            => source.RemoveAll(values, char.CharEquality(comparison));
    }
}