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
        /*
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

            // The easiest way is to use a temporary source string...
            var xsource = source.ToString();
            return xsource.SequenceEqual(values, comparer);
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

        /// <summary>
        /// Determines if this instance contains the same values as the given sequence.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool Equals(ReadOnlySpan<char> values, StringComparison comparison)
        {
            // Using 'StringComparison' is the idiomatic way of comparing strings...
            var xsource = source.ToString();
            return xsource.Equals(values, comparison);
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

            var xsource = source.AsEnumerable().GetEnumerator();
            var xother = values.GetEnumerator();

            while (xsource.MoveNext())
            {
                if (!xother.MoveNext()) return +1;

                var xvalue = xsource.Current;
                var yvalue = xother.Current;
                var result = comparer.Compare(xvalue, yvalue);
                if (result != 0) return result;
            }
            if (xother.MoveNext()) return -1;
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
            var xsource = source.ToString();
            return xsource.CompareTo(values, comparison);
        }

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int IndexOf(ReadOnlySpan<char> values) => source.IndexOf(values, ignoreCase: false);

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
        public int IndexOf(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            if (source.Length == 0 && values.Length == 0) return 0;
            if (source.Length == 0) return -1;
            if (values.Length == 0) return -1;
            if (values.Length > source.Length) return -1;

            for (int i = 0; i < source.Length; i++)
            {
                var match = 0;
                for (int j = 0; j < values.Length; j++)
                {
                    if ((i + j) >= source.Length) break;
                    if (comparer.Equals(source[i + j], values[j])) match++;
                }
                if (match == values.Length) return i;
            }
            return -1;
        }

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

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int IndexOf(ReadOnlySpan<char> values, StringComparison comparison)
            => source.IndexOf(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int LastIndexOf(
            ReadOnlySpan<char> values) => source.LastIndexOf(values, ignoreCase: false);

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int LastIndexOf(ReadOnlySpan<char> values, bool ignoreCase)
            => source.LastIndexOf(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOf(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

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
                    if (comparer.Equals(source[i + j], values[j])) match++;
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
            ArgumentNullException.ThrowIfNull(comparer);
            return source.LastIndexOf(values, char.CharEquality(comparer));
        }

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int LastIndexOf(ReadOnlySpan<char> values, StringComparison comparison)
            => source.LastIndexOf(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the indexes of the ocurrenes of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public List<int> IndexesOf(
            ReadOnlySpan<char> values) => source.IndexesOf(values, ignoreCase: false);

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
        public List<int> IndexesOf(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            List<int> nums = [];

            if (source.Length == 0 && values.Length == 0) return nums;
            if (source.Length == 0) return nums;
            if (values.Length == 0) return nums;
            if (values.Length > source.Length) return nums;

            for (int i = 0; i < source.Length; i++)
            {
                var match = 0;
                for (int j = 0; j < values.Length; j++)
                {
                    if ((i + j) >= source.Length) break;
                    if (comparer.Equals(source[i + j], values[j])) match++;
                }
                if (match == values.Length)
                {
                    nums.Add(i);
                    i += values.Length - 1;
                }
            }
            return nums;
        }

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
        /// <returns></returns>
        public bool Contains(ReadOnlySpan<char> values) => source.Contains(values, false);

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
        public bool Contains(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.IndexOf(values, comparer) >= 0;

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

        /// <summary>
        /// Determines if this instance contains the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool Contains(ReadOnlySpan<char> values, StringComparison comparison)
            => source.Contains(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance starts with the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool StartsWith(ReadOnlySpan<char> values) => source.StartsWith(values, false);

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
        public bool StartsWith(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.IndexOf(values, comparer) == 0;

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

        /// <summary>
        /// Determines if this instance starts with the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool StartsWith(ReadOnlySpan<char> values, StringComparison comparison)
            => source.StartsWith(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance ends with the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool EndsWith(ReadOnlySpan<char> values) => source.EndsWith(values, false);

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
        public bool EndsWith(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.LastIndexOf(values, comparer) == source.Length - values.Length;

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

        /// <summary>
        /// Determines if this instance ends with the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool EndsWith(ReadOnlySpan<char> values, StringComparison comparison)
            => source.EndsWith(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(
            ReadOnlySpan<char> values) => source.TrimStart(values, false);

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(ReadOnlySpan<char> values, bool ignoreCase)
            => source.TrimStart(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            while (source.Length > 0)
            {
                if (source.StartsWith(values, comparer)) source.Remove(0, values.Length);
                else break;
            }
            return source;
        }

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public StringBuilder TrimStart(ReadOnlySpan<char> values, StringComparison comparison)
            => source.TrimStart(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(
            ReadOnlySpan<char> values) => source.TrimEnd(values, false);

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(ReadOnlySpan<char> values, bool ignoreCase)
            => source.TrimEnd(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            while (source.Length > 0)
            {
                if (source.EndsWith(values, comparer))
                {
                    var index = source.Length - values.Length;
                    source.Remove(index, values.Length);
                }
                else break;
            }
            return source;
        }

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public StringBuilder TrimEnd(ReadOnlySpan<char> values, StringComparison comparison)
            => source.TrimEnd(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence
        /// of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder Trim(
            ReadOnlySpan<char> values) => source.Trim(values, false);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence
        /// of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder Trim(ReadOnlySpan<char> values, bool ignoreCase)
            => source.Trim(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence
        /// of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder Trim(
            ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.TrimStart(values, comparer).TrimEnd(values, comparer);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence
        /// of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder Trim(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public StringBuilder Trim(ReadOnlySpan<char> values, StringComparison comparison)
            => source.Trim(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int IndexOfAny(
            ReadOnlySpan<char> values) => source.IndexOfAny(values, ignoreCase: false);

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
        public int IndexOfAny(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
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
        /// <returns></returns>
        public int LastIndexOfAny(
            ReadOnlySpan<char> values) => source.LastIndexOfAny(values, ignoreCase: false);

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
        public int LastIndexOfAny(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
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
        /// <returns></returns>
        public List<int> IndexesOfAny(
            ReadOnlySpan<char> values) => source.IndexesOfAny(values, ignoreCase: false);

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
        public List<int> IndexesOfAny(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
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
        /// <returns></returns>
        public bool ContainsAny(ReadOnlySpan<char> values) => source.ContainsAny(values, false);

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
        public bool ContainsAny(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.IndexOfAny(values, comparer) >= 0;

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
        /// <returns></returns>
        public bool StartsWithAny(ReadOnlySpan<char> values) => source.StartsWithAny(values, false);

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
        public bool StartsWithAny(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.IndexOfAny(values, comparer) == 0;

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
        /// <returns></returns>
        public bool EndsWithAny(ReadOnlySpan<char> values) => source.EndsWithAny(values, false);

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
        public bool EndsWithAny(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.LastIndexOfAny(values, comparer) == source.Length - 1;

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
        public StringBuilder TrimStartAny(
            ReadOnlySpan<char> values) => source.TrimStartAny(values, false);

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimStartAny(ReadOnlySpan<char> values, bool ignoreCase)
            => source.TrimStartAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimStartAny(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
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
        public StringBuilder TrimStartAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public StringBuilder TrimStartAny(ReadOnlySpan<char> values, StringComparison comparison)
            => source.TrimStartAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder TrimEndAny(
            ReadOnlySpan<char> values) => source.TrimEndAny(values, false);

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimEndAny(ReadOnlySpan<char> values, bool ignoreCase)
            => source.TrimEndAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimEndAny(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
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
        public StringBuilder TrimEndAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public StringBuilder TrimEndAny(ReadOnlySpan<char> values, StringComparison comparison)
            => source.TrimEndAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder TrimAny(
            ReadOnlySpan<char> values) => source.TrimAny(values, false);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimAny(ReadOnlySpan<char> values, bool ignoreCase)
            => source.TrimAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimAny(
            ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.TrimStartAny(values, comparer).TrimEndAny(values, comparer);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public StringBuilder TrimAny(ReadOnlySpan<char> values, StringComparison comparison)
            => source.TrimAny(values, char.CharEquality(comparison));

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
        /// Removes from this instance all leading and trailing ocurrences of blank-alike
        /// characters.
        /// </summary>
        /// <returns></returns>
        public StringBuilder Trim() => source.TrimAny(string.BLANKS);

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of any value except the given ones.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int IndexOfAnyExcept(
            ReadOnlySpan<char> values) => source.IndexOfAnyExcept(values, ignoreCase: false);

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
        public int IndexOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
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
        /// <returns></returns>
        public int LastIndexOfAnyExcept(
            ReadOnlySpan<char> values) => source.LastIndexOfAnyExcept(values, ignoreCase: false);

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
        public int LastIndexOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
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
        /// <returns></returns>
        public List<int> IndexesOfAnyExcept(
            ReadOnlySpan<char> values) => source.IndexesOfAnyExcept(values, ignoreCase: false);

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
        public List<int> IndexesOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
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
        /// <returns></returns>
        public bool ContainsAnyExcept(
            ReadOnlySpan<char> values) => source.ContainsAnyExcept(values, false);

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
        public bool ContainsAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.IndexOfAnyExcept(values, comparer) >= 0;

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
        /// <returns></returns>
        public bool StartsWithAnyExcept(
            ReadOnlySpan<char> values) => source.StartsWithAnyExcept(values, false);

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
        public bool StartsWithAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.IndexOfAnyExcept(values, comparer) == 0;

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
        /// <returns></returns>
        public bool EndsWithAnyExcept(
            ReadOnlySpan<char> values) => source.EndsWithAnyExcept(values, false);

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
        public bool EndsWithAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.LastIndexOfAnyExcept(values, comparer) == source.Length - 1;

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
        /// Removes from this instance the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder Remove(
            ReadOnlySpan<char> values) => source.Remove(values, false);

        /// <summary>
        /// Removes from this instance the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder Remove(ReadOnlySpan<char> values, bool ignoreCase)
            => source.Remove(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder Remove(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
        {
            var index = source.IndexOf(values, comparer);
            if (index >= 0) source.Remove(index, values.Length);
            return source;
        }

        /// <summary>
        /// Removes from this instance the first ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder Remove(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public StringBuilder Remove(ReadOnlySpan<char> values, StringComparison comparison)
            => source.Remove(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder RemoveLast(
            ReadOnlySpan<char> values) => source.RemoveLast(values, false);

        /// <summary>
        /// Removes from this instance the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder RemoveLast(ReadOnlySpan<char> values, bool ignoreCase)
            => source.RemoveLast(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder RemoveLast(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
        {
            var index = source.LastIndexOf(values, comparer);
            if (index >= 0) source.Remove(index, values.Length);
            return source;
        }

        /// <summary>
        /// Removes from this instance the last ocurrence of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder RemoveLast(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public StringBuilder RemoveLast(ReadOnlySpan<char> values, StringComparison comparison)
            => source.RemoveLast(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder RemoveAll(
            ReadOnlySpan<char> values) => source.RemoveAll(values, false);

        /// <summary>
        /// Removes from this instance all ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder RemoveAll(ReadOnlySpan<char> values, bool ignoreCase)
            => source.RemoveAll(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder RemoveAll(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
        {
            while (source.Length > 0)
            {
                var index = source.IndexOf(values, comparer);
                if (index >= 0) source.Remove(index, values.Length);
                else break;
            }
            return source;
        }

        /// <summary>
        /// Removes from this instance all ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder RemoveAll(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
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
        public StringBuilder RemoveAll(ReadOnlySpan<char> values, StringComparison comparison)
            => source.RemoveAll(values, char.CharEquality(comparison));
         */
    }
}