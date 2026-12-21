#if NETSTANDARD2_0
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
            && source.IndexOf(values, comparer) == source.Length - values.Length;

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
    }
}