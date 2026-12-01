using StringSpan = System.ReadOnlySpan<char>;

#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static partial class StringSpanExtensions
{
    extension(StringSpan source)
    {
        /// <summary>
        /// Determines if this instance has the same contents as the given sequence.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool SequenceEqual(
            StringSpan values, bool ignoreCase)
            => source.SequenceEqual(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance has the same contents as the given sequence.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool SequenceEqual(
            StringSpan values, IEqualityComparer<string> comparer)
            => source.SequenceEqual(values, char.CharEquality(comparer));

        /// <summary>
        /// Determines if this instance has the same contents as the given sequence.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool SequenceEqual(
            StringSpan values, StringComparison comparison)
            => source.SequenceEqual(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines the relative sort order of this instance with respect to the target one.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int SequenceCompareTo(
            StringSpan values, bool ignoreCase)
            => source.SequenceCompareTo(values, char.CharComparer(ignoreCase));

        /// <summary>
        /// Determines the relative sort order of this instance with respect to the target one.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int SequenceCompareTo(StringSpan values, IComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            var xlen = source.Length;
            var ylen = values.Length;

            if (xlen < ylen) return -1;
            if (xlen > ylen) return +1;

            for (int i = 0; i < xlen; i++)
            {
                var xvalue = source[i];
                var yvalue = values[i];
                var result = comparer.Compare(xvalue, yvalue);
                if (result != 0) return result < 0 ? -1 : +1;
            }
            return 0;
        }

        /// <summary>
        /// Determines the relative sort order of this instance with respect to the target one.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int SequenceCompareTo(
            StringSpan values, IComparer<string> comparer)
            => source.SequenceCompareTo(values, char.CharComparer(comparer));

        /// <summary>
        /// Determines the relative sort order of this instance with respect to the target one.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int SequenceCompareTo(
            StringSpan values, StringComparison comparison)
            => source.SequenceCompareTo(values, char.CharComparer(comparison));
    }
}