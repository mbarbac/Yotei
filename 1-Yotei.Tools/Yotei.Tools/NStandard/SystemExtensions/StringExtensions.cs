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
        /// Returns a new string builder based upon the contents of this one.
        /// </summary>
        /// <returns></returns>
        public StringBuilder ToBuilder() => new(source);

        // ------------------------------------------------

        /// <summary>
        /// Determines whether this string is equal to the other given one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool Equals(string other, bool ignoreCase)
            => source.SequenceEqual(other, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines whether this string is equal to the other given one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Equals(string other, IEqualityComparer<char> comparer)
            => source.SequenceEqual(other, comparer);

        /// <summary>
        /// Determines whether this string is equal to the other given one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Equals(string other, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return comparer.Equals(source, other);
        }
        
        // ------------------------------------------------

        /// <summary>
        /// Returns an integer that determines the relative sort order of this instance with
        /// respect to the other given one:
        /// <br/>- Less than zero: this instance preceeds the other one.
        /// <br/>- Zero: this instance appears at the same sort order as the other one.
        /// <br/>- Greater than zero: this instance follows the other one.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public int Compare(string other) => string.Compare(source, other, ignoreCase: false);

        /// <summary>
        /// Returns an integer that determines the relative sort order of this instance with
        /// respect to the other given one:
        /// <br/>- Less than zero: this instance preceeds the other one.
        /// <br/>- Zero: this instance appears at the same sort order as the other one.
        /// <br/>- Greater than zero: this instance follows the other one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int Compare(
            string other, bool ignoreCase) => string.Compare(source, other, ignoreCase);

        /// <summary>
        /// Returns an integer that determines the relative sort order of this instance with
        /// respect to the other given one:
        /// <br/>- Less than zero: this instance preceeds the other one.
        /// <br/>- Zero: this instance appears at the same sort order as the other one.
        /// <br/>- Greater than zero: this instance follows the other one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int Compare(string other, IComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(other);
            ArgumentNullException.ThrowIfNull(comparer);

            var xlen = source.Length;
            var ylen = other.Length;

            if (xlen < ylen) return -1;
            if (xlen > ylen) return +1;

            for (int i = 0; i < xlen; i++)
            {
                var xvalue = source[i];
                var yvalue = other[i];
                var result = comparer.Compare(xvalue, yvalue);
                if (result != 0) return result;
            }
            return 0;
        }

        /// <summary>
        /// Returns an integer that determines the relative sort order of this instance with
        /// respect to the other given one:
        /// <br/>- Less than zero: this instance preceeds the other one.
        /// <br/>- Zero: this instance appears at the same sort order as the other one.
        /// <br/>- Greater than zero: this instance follows the other one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int Compare(string other, IComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return comparer.Compare(source, other);
        }

        /// <summary>
        /// Returns an integer that determines the relative sort order of this instance with
        /// respect to the other given one:
        /// <br/>- Less than zero: this instance preceeds the other one.
        /// <br/>- Zero: this instance appears at the same sort order as the other one.
        /// <br/>- Greater than zero: this instance follows the other one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int Compare(string other, StringComparison comparison)
            => string.Compare(source, other, comparison);

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of the given value, or -1 if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int IndexOf(char value, bool ignoreCase)
            => source.IndexOf(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the first ocurrence of the given value, or -1 if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOf(char value, IEqualityComparer<string> comparer)
            => source.IndexOf(value, char.CharEquality(comparer));

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the last ocurrence of the given value, or -1 if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int LastIndexOf(char value, bool ignoreCase)
            => source.LastIndexOf(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the last ocurrence of the given value, or -1 if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOf(char value, IEqualityComparer<string> comparer)
            => source.LastIndexOf(value, char.CharEquality(comparer));

        /// <summary>
        /// Returns the index of the last ocurrence of the given value, or -1 if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int LastIndexOf(char value, StringComparison comparison)
            => source.LastIndexOf(value, char.CharEquality(comparison));
        
        // ------------------------------------------------

        /// <summary>
        /// Returns the indexes of the ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public List<int> IndexesOf(char value, bool ignoreCase)
            => source.IndexesOf(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the indexes of the ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOf(char value, IEqualityComparer<string> comparer)
            => source.IndexesOf(value, char.CharEquality(comparer));

        /// <summary>
        /// Returns the indexes of the ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public List<int> IndexesOf(char value, StringComparison comparison)
            => source.IndexesOf(value, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance contains the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool Contains(char value, bool ignoreCase)
            => source.Length > 0
            && source.IndexOf(value, ignoreCase) >= 0;

        /// <summary>
        /// Determines if this instance contains the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Contains(char value, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.IndexOf(value, comparer) >= 0;
        
        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance starts with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool StartsWith(char value, bool ignoreCase)
            => source.Length > 0
            && source.IndexOf(value, ignoreCase) == 0;

        /// <summary>
        /// Determines if this instance starts with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWith(char value, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.IndexOf(value, comparer) == 0;

        /// <summary>
        /// Determines if this instance starts with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        [SuppressMessage("", "CA1858")]
        public bool StartsWith(char value, StringComparison comparison)
            => source.Length > 0
            && source.IndexOf(value, char.CharEquality(comparison)) == 0;

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance ends with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool EndsWith(char value, bool ignoreCase)
            => source.Length > 0
            && source.LastIndexOf(value, ignoreCase) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWith(char value, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.LastIndexOf(value, comparer) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool EndsWith(char value, StringComparison comparison)
            => source.Length > 0
            && source.LastIndexOf(value, comparison) == source.Length - 1;

        // ------------------------------------------------

        /// <summary>
        /// Returns a new instance where all leading ocurrences of the given value have been
        /// removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string TrimStart(
            char value, bool ignoreCase)
            => source.ToBuilder().TrimStart(value, ignoreCase).ToString();

        /// <summary>
        /// Returns a new instance where all leading ocurrences of the given value have been
        /// removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimStart(
            char value, IEqualityComparer<string> comparer)
            => source.ToBuilder().TrimStart(value, comparer).ToString();

        /// <summary>
        /// Returns a new instance where all leading ocurrences of the given value have been
        /// removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison "></param>
        /// <returns></returns>
        public string TrimStart(
            char value, StringComparison comparison)
            => source.ToBuilder().TrimStart(value, comparison).ToString();
        
        // ------------------------------------------------

        /// <summary>
        /// Returns a new instance where all trailing ocurrences of the given value have been
        /// removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string TrimEnd(
            char value, bool ignoreCase)
            => source.ToBuilder().TrimEnd(value, ignoreCase).ToString();

        /// <summary>
        /// Returns a new instance where all trailing ocurrences of the given value have been
        /// removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimEnd(
            char value, IEqualityComparer<string> comparer)
            => source.ToBuilder().TrimEnd(value, comparer).ToString();

        /// <summary>
        /// Returns a new instance where all trailing ocurrences of the given value have been
        /// removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison "></param>
        /// <returns></returns>
        public string TrimEnd(
            char value, StringComparison comparison)
            => source.ToBuilder().TrimEnd(value, comparison).ToString();

        // ------------------------------------------------

        /// <summary>
        /// Returns a new instance where all leading and trailing ocurrences of the given value
        /// have been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string Trim(
            char value, bool ignoreCase)
            => source.ToBuilder().Trim(value, ignoreCase).ToString();

        /// <summary>
        /// Returns a new instance where all leading and trailing ocurrences of the given value
        /// have been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string Trim(
            char value, IEqualityComparer<string> comparer)
            => source.ToBuilder().Trim(value, comparer).ToString();

        /// <summary>
        /// Returns a new instance where all leading and trailing ocurrences of the given value
        /// have been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison "></param>
        /// <returns></returns>
        public string Trim(
            char value, StringComparison comparison)
            => source.ToBuilder().Trim(value, comparison).ToString();
    }
}