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
        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of the given sequence of values, or -1 if
        /// not found.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOf(StringSpan value, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            if (value.Length == 0) return 0; // Special case

            for (int i = 0; i < source.Length - 1; i++)
            {
                var item = source[i];
                int match = 0;

                for (int j = 0; j < value.Length; j++)
                {
                    if (comparer.Equals(item, value[j])) match++;
                    else break;
                }
                if (match == value.Length) return i;
            }

            return -1;
        }

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(
            StringSpan values) => source.TrimStart(values, char.CharEquality());

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(
            StringSpan values, bool ignoreCase)
            => source.TrimStart(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(StringSpan values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            while (source.Length > 0)
            {
                var match = false;
                var item = source[0];

                foreach (var value in values) if (comparer.Equals(value, item))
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
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(
            StringSpan values, IEqualityComparer<string> comparer)
            => source.TrimStart(values, char.CharEquality(comparer));

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(
            StringSpan values, StringComparison comparison)
            => source.TrimStart(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(
            StringSpan values) => source.TrimEnd(values, char.CharEquality());

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(
            StringSpan values, bool ignoreCase)
            => source.TrimEnd(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(StringSpan values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            while (source.Length > 0)
            {
                var match = false;
                var item = source[^1];

                foreach (var value in values) if (comparer.Equals(value, item))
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
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(
            StringSpan values, IEqualityComparer<string> comparer)
            => source.TrimEnd(values, char.CharEquality(comparer));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(
            StringSpan values, StringComparison comparison)
            => source.TrimEnd(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public StringBuilder Trim(
            StringSpan values) => source.TrimStart(values).TrimEnd(values);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder Trim(
            StringSpan values, bool ignoreCase)
            => source.TrimStart(values, ignoreCase).TrimEnd(values, ignoreCase);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder Trim(
            StringSpan values, IEqualityComparer<char> comparer)
            => source.TrimStart(values, comparer).TrimEnd(values, comparer);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder Trim(
            StringSpan values, IEqualityComparer<string> comparer)
            => source.TrimStart(values, comparer).TrimEnd(values, comparer);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder Trim(
            StringSpan values, StringComparison comparison)
            => source.TrimStart(values, comparison).TrimEnd(values, comparison);
    }
}