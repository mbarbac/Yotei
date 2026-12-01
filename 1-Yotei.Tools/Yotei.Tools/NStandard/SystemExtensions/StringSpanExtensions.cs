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
        /// Returns a new builder based upon the contents of this instance.
        /// </summary>
        /// <returns></returns>
        public StringBuilder ToBuilder() => new(source.ToString());

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of the given value, or -1 if not found.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int IndexOf(char value, bool ignoreCase)
            => source.IndexOf(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the first ocurrence of the given value, or -1 if not found.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOf(char value, IEqualityComparer<string> comparer)
            => source.IndexOf(value, char.CharEquality(comparer));

        /// <summary>
        /// Returns the index of the first ocurrence of the given value, or -1 if not found.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int IndexOf(char value, StringComparison comparison)
            => source.IndexOf(value, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the last ocurrence of the given value, or -1 if not found.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int LastIndexOf(char value, bool ignoreCase)
            => source.LastIndexOf(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the last ocurrence of the given value, or -1 if not found.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOf(char value, IEqualityComparer<string> comparer)
            => source.LastIndexOf(value, char.CharEquality(comparer));

        /// <summary>
        /// Returns the index of the last ocurrence of the given value, or -1 if not found.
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
        public List<int> IndexesOf(char value, IComparer<char> comparer)
            => source.IndexesOf(value, comparer);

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
            => source.Contains(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance contains the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Contains(char value, IEqualityComparer<string> comparer)
            => source.Contains(value, char.CharEquality(comparer));

        /// <summary>
        /// Determines if this instance contains the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool Contains(char value, StringComparison comparison)
            => source.Contains(value, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance starts with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool StartsWith(char value, bool ignoreCase)
            => source.StartsWith(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance starts with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWith(char value, IEqualityComparer<string> comparer)
            => source.StartsWith(value, char.CharEquality(comparer));

        /// <summary>
        /// Determines if this instance starts with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool StartsWith(char value, StringComparison comparison)
            => source.StartsWith(value, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance ends with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool EndsWith(char value, bool ignoreCase)
            => source.EndsWith(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if this instance ends with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWith(char value, IEqualityComparer<string> comparer)
            => source.EndsWith(value, char.CharEquality(comparer));

        /// <summary>
        /// Determines if this instance ends with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool EndsWith(char value, StringComparison comparison)
            => source.EndsWith(value, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes all leading blank-alike characters from the span.
        /// </summary>
        /// <returns></returns>
        public StringSpan TrimStart() => source.ToBuilder().TrimStart().ToString();

        /// <summary>
        /// Removes all trailing blank-alike characters from the span.
        /// </summary>
        /// <returns></returns>
        public StringSpan TrimEnd() => source.ToBuilder().TrimEnd().ToString();

        /// <summary>
        /// Removes all leading and trailing blank-alike characters from the span.
        /// </summary>
        /// <returns></returns>
        public StringSpan Trim() => source.ToBuilder().Trim().ToString();

        // ------------------------------------------------

        /// <summary>
        /// Returns a new instance where all leading ocurrences of the given value have been
        /// removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringSpan TrimStart(
            char value, bool ignoreCase)
            => source.TrimStart(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns a new instance where all leading ocurrences of the given value have been
        /// removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringSpan TrimStart(
            char value, IEqualityComparer<string> comparer)
            => source.TrimStart(value, char.CharEquality(comparer));

        /// <summary>
        /// Returns a new instance where all leading ocurrences of the given value have been
        /// removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringSpan TrimStart(
            char value, StringComparison comparison)
            => source.TrimStart(value, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns a new instance where all trailing ocurrences of the given value have been
        /// removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringSpan TrimEnd(
            char value, bool ignoreCase)
            => source.TrimEnd(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns a new instance where all trailing ocurrences of the given value have been
        /// removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringSpan TrimEnd(
            char value, IEqualityComparer<string> comparer)
            => source.TrimEnd(value, char.CharEquality(comparer));

        /// <summary>
        /// Returns a new instance where all trailing ocurrences of the given value have been
        /// removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringSpan TrimEnd(
            char value, StringComparison comparison)
            => source.TrimEnd(value, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns a new instance where all leading and trailing ocurrences of the given value
        /// have been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringSpan Trim(
            char value, bool ignoreCase)
            => source.Trim(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns a new instance where all leading and trailing ocurrences of the given value
        /// have been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringSpan Trim(
            char value, IEqualityComparer<string> comparer)
            => source.Trim(value, char.CharEquality(comparer));

        /// <summary>
        /// Returns a new instance where all leading and trailing ocurrences of the given value
        /// have been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringSpan Trim(
            char value, StringComparison comparison)
            => source.Trim(value, char.CharEquality(comparison));
    }
}