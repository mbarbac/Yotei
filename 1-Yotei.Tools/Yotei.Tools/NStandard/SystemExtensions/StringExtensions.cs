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
    }
}