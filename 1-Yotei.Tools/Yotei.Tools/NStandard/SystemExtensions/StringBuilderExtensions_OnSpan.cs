using StringSpan = System.ReadOnlySpan<char>;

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
        /// Determines if the contents of this instance are the same as the target ones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool Equals(
            StringSpan value, bool ignoreCase)
            => source.Equals(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if the contents of this instance are the same as the target ones.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Equals(StringSpan range, IEqualityComparer<char> comparer)
        {
            if (source.Length != range.Length) return false;

            for (int i = 0; i < source.Length; i++)
                if (!comparer.Equals(source[i], range[i])) return false;

            return true;
        }

        /// <summary>
        /// Determines if the contents of this instance are the same as the target ones.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Equals(
            StringSpan range, IEqualityComparer<string> comparer)
            => source.Equals(range, char.CharEquality(comparer));

        /// <summary>
        /// Determines if the contents of this instance are the same as the target ones.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool Equals(
            StringSpan range, StringComparison comparison)
            => source.Equals(range, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence of values, or -1 if
        /// not found.
        /// </summary>
        /// <param name="range"></param>
        /// <returns></returns>
        public int IndexOf(StringSpan range) => source.IndexOf(range, char.CharEquality());

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence of values, or -1 if
        /// not found.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int IndexOf(
            StringSpan range, bool ignoreCase)
            => source.IndexOf(range, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence of values, or -1 if
        /// not found.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOf(StringSpan range, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            if (range.Length == 0) return 0; // Special case

            for (int i = 0; i < source.Length - 1; i++)
            {
                int match = 0;
                for (int j = 0; j < range.Length; j++)
                {
                    if ((i + j) < source.Length && 
                        comparer.Equals(source[i + j], range[j])) match++;

                    else break;
                }
                if (match == range.Length) return i;
            }

            return -1;
        }

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence of values, or -1 if
        /// not found.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOf(
            StringSpan range, IEqualityComparer<string> comparer)
            => source.IndexOf(range, char.CharEquality(comparer));

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence of values, or -1 if
        /// not found.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int IndexOf(
            StringSpan range, StringComparison comparison)
            => source.IndexOf(range, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence of values, or -1 if
        /// not found.
        /// </summary>
        /// <param name="range"></param>
        /// <returns></returns>
        public int LastIndexOf(StringSpan range) => source.LastIndexOf(range, char.CharEquality());

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence of values, or -1 if
        /// not found.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int LastIndexOf(
            StringSpan range, bool ignoreCase)
            => source.LastIndexOf(range, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence of values, or -1 if
        /// not found.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOf(StringSpan range, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            if (range.Length == 0) return 0; // Special case

            for (int i = source.Length - 1; i >= 0; i--)
            {
                int match = 0;
                for (int j = 0; j < range.Length; j++)
                {
                    if ((i + j) <source.Length &&
                        comparer.Equals(source[i + j], range[j])) match++;

                    else break;
                }
                if (match == range.Length) return i;
            }

            return -1;
        }

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence of values, or -1 if
        /// not found.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOf(
            StringSpan range, IEqualityComparer<string> comparer)
            => source.LastIndexOf(range, char.CharEquality(comparer));

        /// <summary>
        /// Returns the index of the last ocurrence of the given sequence of values, or -1 if
        /// not found.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int LastIndexOf(
            StringSpan range, StringComparison comparison)
            => source.LastIndexOf(range, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the indexes of the ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="range"></param>
        /// <returns></returns>
        public List<int> IndexesOf(StringSpan range) => source.IndexesOf(range, char.CharEquality());

        /// <summary>
        /// Returns the indexes of the ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public List<int> IndexesOf(
            StringSpan range, bool ignoreCase)
            => source.IndexesOf(range, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the indexes of the ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOf(StringSpan range, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            List<int> nums = [];
            for (int i = 0; i < source.Length - 1; i++)
            {
                int match = 0;
                for (int j = 0; j < range.Length; j++)
                {
                    if ((i + j) < source.Length &&
                        comparer.Equals(source[i + j], range[j])) match++;

                    else break;
                }
                if (match == range.Length)
                {
                    nums.Add(i);
                    i += range.Length - 1;
                }
            }
            return nums;
        }

        /// <summary>
        /// Returns the indexes of the ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOf(
            StringSpan range, IEqualityComparer<string> comparer)
            => source.IndexesOf(range, char.CharEquality(comparer));

        /// <summary>
        /// Returns the indexes of the ocurrences of the given sequence of values.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public List<int> IndexesOf(
            StringSpan range, StringComparison comparison)
            => source.IndexesOf(range, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this builder contains the given sequence of values.
        /// </summary>
        /// <param name="range"></param>
        /// <returns></returns>
        public bool Contains(StringSpan range)
            => source.Length > 0
            && range.Length > 0
            && source.IndexOf(range) >= 0;

        /// <summary>
        /// Determines if this builder contains the given sequence of values.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool Contains(
            StringSpan range, bool ignoreCase)
            => source.Length > 0
            && range.Length > 0
            && source.IndexOf(range, ignoreCase) >= 0;

        /// <summary>
        /// Determines if this builder contains the given sequence of values.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Contains(
            StringSpan range, IEqualityComparer<char> comparer)
            => source.Length > 0
            && range.Length > 0
            && source.IndexOf(range, comparer) >= 0;

        /// <summary>
        /// Determines if this builder contains the given sequence of values.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Contains(
            StringSpan range, IEqualityComparer<string> comparer)
            => source.Length > 0
            && range.Length > 0
            && source.IndexOf(range, comparer) >= 0;

        /// <summary>
        /// Determines if this builder contains the given sequence of values.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool Contains(
            StringSpan range, StringComparison comparison)
            => source.Length > 0
            && range.Length > 0
            && source.IndexOf(range, comparison) >= 0;

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="range"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(
            StringSpan range) => source.TrimStart(range, char.CharEquality());

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(
            StringSpan range, bool ignoreCase)
            => source.TrimStart(range, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(StringSpan range, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            while (source.Length > 0)
            {
                var match = false;
                var item = source[0];

                foreach (var value in range) if (comparer.Equals(value, item))
                {
                    source.Remove(0, 1);
                    match = true;
                    break;
                }
                if (!match) break;

            }
            return source;
        }

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(
            StringSpan range, IEqualityComparer<string> comparer)
            => source.TrimStart(range, char.CharEquality(comparer));

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(
            StringSpan range, StringComparison comparison)
            => source.TrimStart(range, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="range"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(
            StringSpan range) => source.TrimEnd(range, char.CharEquality());

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(
            StringSpan range, bool ignoreCase)
            => source.TrimEnd(range, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(StringSpan range, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            while (source.Length > 0)
            {
                var match = false;
                var item = source[^1];

                foreach (var value in range) if (comparer.Equals(value, item))
                {
                    source.Length--;
                    match = true;
                    break;
                }
                if (!match) break;

            }
            return source;
        }

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(
            StringSpan range, IEqualityComparer<string> comparer)
            => source.TrimEnd(range, char.CharEquality(comparer));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(
            StringSpan range, StringComparison comparison)
            => source.TrimEnd(range, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="range"></param>
        /// <returns></returns>
        public StringBuilder Trim(
            StringSpan range) => source.TrimStart(range).TrimEnd(range);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder Trim(
            StringSpan range, bool ignoreCase)
            => source.TrimStart(range, ignoreCase).TrimEnd(range, ignoreCase);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder Trim(
            StringSpan range, IEqualityComparer<char> comparer)
            => source.TrimStart(range, comparer).TrimEnd(range, comparer);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder Trim(
            StringSpan range, IEqualityComparer<string> comparer)
            => source.TrimStart(range, comparer).TrimEnd(range, comparer);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder Trim(
            StringSpan range, StringComparison comparison)
            => source.TrimStart(range, comparison).TrimEnd(range, comparison);
    }
}