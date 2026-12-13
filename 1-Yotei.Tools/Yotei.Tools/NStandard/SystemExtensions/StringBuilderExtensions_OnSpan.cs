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
        /// Determines if this instance contains the same value as the other given one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool Equals(ReadOnlySpan<char> other, bool ignoreCase)
            => source.ToString().Equals(other.ToString(), ignoreCase);

        /// <summary>
        /// Determines if this instance contains the same value as the other given one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Equals(ReadOnlySpan<char> other, StringComparer comparer)
            => source.ToString().Equals(other.ToString(), comparer);

        /// <summary>
        /// Determines if this instance contains the same value as the other given one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool Equals(ReadOnlySpan<char> other, StringComparison comparison)
            => source.ToString().Equals(other.ToString(), comparison);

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
        public int Compare(ReadOnlySpan<char> other)
            => source.ToString().Compare(other.ToString());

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
        public int Compare(ReadOnlySpan<char> other, bool ignoreCase)
            => source.ToString().Compare(other.ToString(), ignoreCase);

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
        public int Compare(ReadOnlySpan<char> other, IComparer<string> comparer)
            => comparer.Compare(source.ToString(), other.ToString());

        /// <summary>
        /// Returns an integer that determines the relative sort order of this instance with
        /// respect to the other given one:
        /// <br/>- Less than zero: this instance preceeds the other one.
        /// <br/>- Zero: this instance appears at the same sort order as the other one.
        /// <br/>- Greater than zero: this instance follows the other one.lk
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int Compare(ReadOnlySpan<char> other, StringComparison comparison)
            => source.ToString().Compare(other.ToString(), comparison);

        // ------------------------------------------------

        // LOW: StringBuilder.IndexOf(...) allocates a lot, but the following are the simplest
        // ways of obtaining that index when the target is a span.

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public int IndexOf(ReadOnlySpan<char> other)
            => source.IndexOf(other, ignoreCase: false);

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int IndexOf(ReadOnlySpan<char> other, bool ignoreCase)
        {
            if (source.Length == 0 && other.Length == 0) return 0;
            if (source.Length == 0) return -1;
            if (other.Length == 0) return -1;
            if (other.Length > source.Length) return -1;

            var max = source.Length - other.Length;
            var target = other.ToString();

            for (int i = 0; i <= max; i++)
            {
                var temp = source.ToString(i, other.Length);
                if (temp.Equals(target, ignoreCase)) return i;
            }
            return -1;
        }

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOf(ReadOnlySpan<char> other, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            if (source.Length == 0 && other.Length == 0) return 0;
            if (source.Length == 0) return -1;
            if (other.Length == 0) return -1;
            if (other.Length > source.Length) return -1;

            var max = source.Length - other.Length;
            var target = other.ToString();

            for (int i = 0; i <= max; i++)
            {
                var temp = source.ToString(i, other.Length);
                if (comparer.Equals(temp, target)) return i;
            }
            return -1;
        }

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int IndexOf(ReadOnlySpan<char> other, StringComparison comparison)
        {
            if (source.Length == 0 && other.Length == 0) return 0;
            if (source.Length == 0) return -1;
            if (other.Length == 0) return -1;
            if (other.Length > source.Length) return -1;

            var max = source.Length - other.Length;
            var target = other.ToString();

            for (int i = 0; i <= max; i++)
            {
                var temp = source.ToString(i, other.Length);
                if (temp.Equals(target, comparison)) return i;
            }
            return -1;
        }

        // ------------------------------------------------

        // LOW: StringBuilder.LastIndexOf(...) allocates a lot, but the following are the simplest
        // ways of obtaining that index when the target is a span.

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public int LastIndexOf(ReadOnlySpan<char> other)
            => source.LastIndexOf(other, ignoreCase: false);

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int LastIndexOf(ReadOnlySpan<char> other, bool ignoreCase)
        {
            if (source.Length == 0 && other.Length == 0) return 0;
            if (source.Length == 0) return -1;
            if (other.Length == 0) return -1;
            if (other.Length > source.Length) return -1;

            var max = source.Length - other.Length;
            var target = other.ToString();
            
            for (int i = max; i >= 0; i--)
            {
                var temp = source.ToString(i, other.Length);
                if (temp.Equals(target, ignoreCase)) return i;
            }
            return -1;
        }

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOf(ReadOnlySpan<char> other, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            if (source.Length == 0 && other.Length == 0) return 0;
            if (source.Length == 0) return -1;
            if (other.Length == 0) return -1;
            if (other.Length > source.Length) return -1;

            var max = source.Length - other.Length;
            var target = other.ToString();

            for (int i = max; i >= 0; i--)
            {
                var temp = source.ToString(i, other.Length);
                if (comparer.Equals(temp, target)) return i;
            }
            return -1;
        }

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int LastIndexOf(ReadOnlySpan<char> other, StringComparison comparison)
        {
            if (source.Length == 0 && other.Length == 0) return 0;
            if (source.Length == 0) return -1;
            if (other.Length == 0) return -1;
            if (other.Length > source.Length) return -1;

            var max = source.Length - other.Length;
            var target = other.ToString();

            for (int i = max; i >= 0; i--)
            {
                var temp = source.ToString(i, other.Length);
                if (temp.Equals(target, comparison)) return i;
            }
            return -1;
        }

        // ------------------------------------------------

        // LOW: StringBuilder.IndexesOf(...) allocates a lot, but the following are the simplest
        // ways of obtaining that index when the target is a span.

        /// <summary>
        /// Returns the indexes of all ocurrences of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public List<int> IndexesOf(ReadOnlySpan<char> other)
            => source.IndexesOf(other, ignoreCase: false);

        /// <summary>
        /// Returns the indexes of all ocurrences of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public List<int> IndexesOf(ReadOnlySpan<char> other, bool ignoreCase)
        {
            if (source.Length == 0 && other.Length == 0) return [];
            if (source.Length == 0) return [];
            if (other.Length == 0) return [];
            if (other.Length > source.Length) return [];

            var max = source.Length - other.Length;
            var target = other.ToString();
            var nums = new List<int>();

            for (int i = 0; i <= max; i++)
            {
                var temp = source.ToString(i, other.Length);
                if (temp.Equals(target, ignoreCase))
                {
                    nums.Add(i);
                    i += other.Length - 1;
                }
            }
            return nums;
        }

        /// <summary>
        /// Returns the indexes of all ocurrences of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOf(ReadOnlySpan<char> other, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            if (source.Length == 0 && other.Length == 0) return [];
            if (source.Length == 0) return [];
            if (other.Length == 0) return [];
            if (other.Length > source.Length) return [];

            var max = source.Length - other.Length;
            var target = other.ToString();
            var nums = new List<int>();

            for (int i = 0; i <= max; i++)
            {
                var temp = source.ToString(i, other.Length);
                if (comparer.Equals(temp, target))
                {
                    nums.Add(i);
                    i += other.Length - 1;
                }
            }
            return nums;
        }

        /// <summary>
        /// Returns the indexes of all ocurrences of the given sequence in this instance, or
        /// -1 if not found.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public List<int> IndexesOf(ReadOnlySpan<char> other, StringComparison comparison)
        {
            if (source.Length == 0 && other.Length == 0) return [];
            if (source.Length == 0) return [];
            if (other.Length == 0) return [];
            if (other.Length > source.Length) return [];

            var max = source.Length - other.Length;
            var target = other.ToString();
            var nums = new List<int>();

            for (int i = 0; i <= max; i++)
            {
                var temp = source.ToString(i, other.Length);
                if (temp.Equals(target, comparison))
                {
                    nums.Add(i);
                    i += other.Length - 1;
                }
            }
            return nums;
        }
    }
}