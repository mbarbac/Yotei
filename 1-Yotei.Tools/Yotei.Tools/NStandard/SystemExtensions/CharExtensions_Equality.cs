using System.Net.NetworkInformation;
using StringSpan = System.ReadOnlySpan<char>;

#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

public static class CharHelpers
{
    
}

// ========================================================
public static partial class CharExtensions
{
    // Caching strings for performance reasons.
    [SuppressMessage("", "IDE0305")]
    static readonly string[] AsciiStrings = Enumerable.Range(0, 128)
        .Select(x => ((char)x).ToString())
        .ToArray();

    // ----------------------------------------------------

    extension(char source)
    {
        /// <summary>
        /// Determines the equality of this char with the target given one.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool Equals(
            char target, bool ignoreCase)
            => CharEquality(ignoreCase).Equals(source, target);

        /// <summary>
        /// Determines the equality of this char with the target given one.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Equals(
            char target, IEqualityComparer<char> comparer)
            => comparer.ThrowWhenNull().Equals(source, target);

        /// <summary>
        /// Determines the equality of this char with the target given one.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Equals(
            char target, IEqualityComparer<string> comparer)
            => CharEquality(comparer).Equals(source, target);

        /// <summary>
        /// Determines the equality of this char with the target given one.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool Equals(
            char target, StringComparison comparison)
            => CharEquality(comparison).Equals(source, target);
    }

    // ----------------------------------------------------
    extension(char)
    {
        /// <summary>
        /// Returns a new char equality comparer.
        /// </summary>
        /// <returns></returns>
        public static IEqualityComparer<char> CharEquality() => EqualityComparer<char>.Default;

        /// <summary>
        /// Returns a new char equality comparer.
        /// </summary>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public static IEqualityComparer<char> CharEquality(
            bool ignoreCase)
            => new EqualityByIgnoreCase(ignoreCase);

        /// <summary>
        /// Returns a new char equality comparer.
        /// </summary>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public static IEqualityComparer<char> CharEquality(
            IEqualityComparer<string> comparer)
            => new EqualityByStringComparer(comparer.ThrowWhenNull());

        /// <summary>
        /// Returns a new char equality comparer.
        /// </summary>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public static IEqualityComparer<char> CharEquality(
            StringComparison comparison)
            => new EqualityByStringComparison(comparison);
    }

    // ----------------------------------------------------

    /// <summary>
    /// Compares chars using the given ignore case mode.
    /// </summary>
    readonly struct EqualityByIgnoreCase(bool ignoreCase) : IEqualityComparer<char>
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(char x, char y)
        {
            return ignoreCase
                ? char.ToLowerInvariant(x) == char.ToLowerInvariant(y)
                : x == y;
        }

        public int GetHashCode(char obj) => ignoreCase
            ? char.ToLowerInvariant(obj).GetHashCode()
            : obj.GetHashCode();
    }

    // ----------------------------------------------------

    /// <summary>
    /// Compares chars using the rules of the given string comparer.
    /// </summary>
    readonly struct EqualityByStringComparer(IEqualityComparer<string> comparer) : IEqualityComparer<char>
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SuppressMessage("", "IDE0079")]
        [SuppressMessage("", "IDE0302")]
        public bool Equals(char x, char y)
        {
#if NETSTANDARD2_0
            var xs = x < 128 ? AsciiStrings[x] : x.ToString();
            var ys = y < 128 ? AsciiStrings[y] : y.ToString();
            return comparer.Equals(xs, ys);
#else
            Span<char> xs = stackalloc char[1]; xs[0] = x;
            Span<char> ys = stackalloc char[1]; ys[0] = y;
            return comparer.Equals(new string(xs), new string(ys));
#endif
        }
        public int GetHashCode(char obj) => comparer.GetHashCode(obj.ToString());
    }

    // ----------------------------------------------------

    /// <summary>
    /// Compares chars using the rules of the given string comparison mode.
    /// </summary>
    /// <param name="comparison"></param>
    readonly struct EqualityByStringComparison(StringComparison comparison) : IEqualityComparer<char>
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SuppressMessage("", "IDE0079")]
        [SuppressMessage("", "IDE0302")]
        public bool Equals(char x, char y)
        {
#if NETSTANDARD2_0
            var xs = x < 128 ? AsciiStrings[x] : x.ToString();
            var ys = y < 128 ? AsciiStrings[y] : y.ToString();
            return string.Compare(xs, ys, comparison) == 0;
#else
            Span<char> xs = stackalloc char[] { x };
            Span<char> ys = stackalloc char[] { y };
            return xs.CompareTo(ys, comparison) == 0;
#endif
        }

        public int GetHashCode(char obj) => comparison is
            StringComparison.CurrentCultureIgnoreCase or
            StringComparison.InvariantCultureIgnoreCase or
            StringComparison.OrdinalIgnoreCase
            ? char.ToLower(obj).GetHashCode()
            : obj.GetHashCode();
    }
}