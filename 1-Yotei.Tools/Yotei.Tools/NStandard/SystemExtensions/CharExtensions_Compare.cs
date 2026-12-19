using StringSpan = System.ReadOnlySpan<char>;

#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static partial class CharExtensions
{
    extension(char source)
    {
        /// <summary>
        /// Determines the relative order of this char with respect to the target one:
        /// <br/>- Less than zero: this char preceeds the target.
        /// <br/>- Zero: this char appears at the same order as target.
        /// <br/>- Greater than zero: this char follows the target.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int CompareTo(
            char target, bool ignoreCase)
            => char.CharComparer(ignoreCase).Compare(source, target);

        /// <summary>
        /// Determines the relative order of this char with respect to the target one:
        /// <br/>- Less than zero: this char preceeds the target.
        /// <br/>- Zero: this char appears at the same order as target.
        /// <br/>- Greater than zero: this char follows the target.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int CompareTo(
            char target, IComparer<char> comparer)
            => comparer.ThrowWhenNull().Compare(source, target);

        /// <summary>
        /// Determines the relative order of this char with respect to the target one:
        /// <br/>- Less than zero: this char preceeds the target.
        /// <br/>- Zero: this char appears at the same order as target.
        /// <br/>- Greater than zero: this char follows the target.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int CompareTo(
            char target, IComparer<string> comparer)
            => char.CharComparer(comparer).Compare(source, target);

        /// <summary>
        /// Determines the relative order of this char with respect to the target one:
        /// <br/>- Less than zero: this char preceeds the target.
        /// <br/>- Zero: this char appears at the same order as target.
        /// <br/>- Greater than zero: this char follows the target.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int CompareTo(
            char target, StringComparison comparison)
            => char.CharComparer(comparison).Compare(source, target);
    }

    // ----------------------------------------------------
    extension(char)
    {
        /// <summary>
        /// Returns a new char comparer.
        /// </summary>
        /// <returns></returns>
        public static IComparer<char> CharComparer() => new ValueSimpleComparer();

        /// <summary>
        /// Returns a new char comparer.
        /// </summary>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public static IComparer<char> CharComparer(
            bool ignoreCase)
            => new ValueComparerByIgnoreCase(ignoreCase);

        /// <summary>
        /// Returns a new char comparer.
        /// </summary>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public static IComparer<char> CharComparer(
            IComparer<string> comparer)
            => new ValueComparerByStringComparer(comparer.ThrowWhenNull());

        /// <summary>
        /// Returns a new char comparer.
        /// </summary>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public static IComparer<char> CharComparer(
            StringComparison comparison)
            => new ValueComparerByStringComparison(comparison);
    }

    // ----------------------------------------------------

    /// <summary>
    /// Compares two chars using their standard comparison.
    /// </summary>
    readonly struct ValueSimpleComparer : IComparer<char>
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Compare(char x, char y) => x.CompareTo(y);
    }

    // ----------------------------------------------------

    /// <summary>
    /// Compares two chars using the given comparison mode.
    /// </summary>
    readonly struct ValueComparerByIgnoreCase(bool IgnoreCase) : IComparer<char>
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Compare(char x, char y)
        {
            //string xs = new([x]);
            //string ys = new([y]);

            var xs = x < 128 ? AsciiStrings[x] : x.ToString();
            var ys = y < 128 ? AsciiStrings[y] : y.ToString();
            return string.Compare(xs, ys, IgnoreCase);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Compares two chars using the given string comparer.
    /// </summary>
    readonly struct ValueComparerByStringComparer(IComparer<string> Comparer) : IComparer<char>
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Compare(char x, char y)
        {
            //string xs = new([x]);
            //string ys = new([y]);

            var xs = x < 128 ? AsciiStrings[x] : x.ToString();
            var ys = y < 128 ? AsciiStrings[y] : y.ToString();
            return Comparer.Compare(xs, ys);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Compares two chars using the given string comparison.
    /// </summary>
    readonly struct ValueComparerByStringComparison(StringComparison Comparison) : IComparer<char>
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SuppressMessage("", "IDE0302")]
        public int Compare(char x, char y)
        {
            StringSpan xs = stackalloc char[] { x };
            StringSpan ys = stackalloc char[] { y };
            return xs.CompareTo(ys, Comparison);
        }
    }
}