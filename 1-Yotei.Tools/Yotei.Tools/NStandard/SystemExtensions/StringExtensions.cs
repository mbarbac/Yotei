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
        /// Determines if this instance contains the same value as the other given one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool Equals(string other, bool ignoreCase)
        {
            if (ReferenceEquals(source, other)) return true;

            var xcomparer = char.CharEquality(ignoreCase);
            return source.Equals(other, xcomparer);
        }

        /// <summary>
        /// Determines if this instance contains the same value as the other given one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Equals(string other, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            if (ReferenceEquals(source, other)) return true;
            if (source is null && other is null) return true;
            if (source is null) return false;
            if (other is null) return false;

            return source.SequenceEqual(other.AsEnumerable(), comparer);
        }

        /// <summary>
        /// Determines if this instance contains the same value as the other given one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Equals(string other, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            if (ReferenceEquals(source, other)) return true;

            var xcomparer = char.CharEquality(comparer);
            return source.Equals(other, xcomparer);
        }
    }

    extension(string)
    {
        // ------------------------------------------------

        /// <summary>
        /// Returns an integer that determines the relative sort order of the source instance with
        /// respect to the other given one:
        /// <br/>- Less than zero: this instance preceeds the other one.
        /// <br/>- Zero: this instance appears at the same sort order as the other one.
        /// <br/>- Greater than zero: this instance follows the other one.
        /// </summary>
        /// <param name="source"></param>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public static int Compare(string source, string other, IComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            
            if (source is null && other is null) return 0;
            if (source is null) return -1;
            if (other is null) return +1;
            
            if (ReferenceEquals(source, other)) return 0;
            if (source.Length < other.Length) return -1;
            if (source.Length > other.Length) return +1;

            for (int i = 0; i < source.Length; i++)
            {
                var xvalue = source[i];
                var yvalue = other[i];
                var result = comparer.Compare(xvalue, yvalue);
                if (result != 0) return result;
            }
            return 0;
        }

        /// <summary>
        /// Compares two strings using the specified comparer.
        /// </summary>
        /// <param name="source">The string to compare.</param>
        /// <param name="other">The string to compare against.</param>
        /// <param name="comparer">The comparer used to compare the strings.</param>
        /// <returns>A negative value if source is less than other, zero if they are equal, or a positive value if source is
        /// greater than other.</returns>
        public static int Compare(string source, string other, IComparer<string> comparer)
            => string.Compare(source, other, char.CharComparer(comparer.ThrowWhenNull()));
    }

    extension(string source)
    {
        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int IndexOf(char value, bool ignoreCase)
            => source.IndexOf(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the first ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOf(char value, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.IndexOf(value, char.CharEquality(comparer));
        }

        /// <summary>
        /// Returns the index of the first element that matches the given predicate.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public int IndexOf(Predicate<char> predicate)
        {
            ArgumentNullException.ThrowIfNull(predicate);

            for (int i = 0; i < source.Length; i++) if (predicate(source[i])) return i;
            return -1;
        }

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the last ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int LastIndexOf(char value, bool ignoreCase)
            => source.LastIndexOf(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the last ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOf(char value, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.LastIndexOf(value, char.CharEquality(comparer));
        }

        /// <summary>
        /// Returns the index of the last ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int LastIndexOf(char value, StringComparison comparison)
            => source.LastIndexOf(value, char.CharEquality(comparison));

        /// <summary>
        /// Returns the index of the last element that matches the given predicate.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public int LastIndexOf(Predicate<char> predicate)
        {
            ArgumentNullException.ThrowIfNull(predicate);

            for (int i = source.Length - 1; i >= 0; i--) if (predicate(source[i])) return i;
            return -1;
        }
        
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
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.IndexesOf(value, char.CharEquality(comparer));
        }

        /// <summary>
        /// Returns the indexes of the ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public List<int> IndexesOf(char value, StringComparison comparison)
            => source.IndexesOf(value, char.CharEquality(comparison));

        /// <summary>
        /// Returns the index of the first element that matches the given predicate.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public List<int> IndexesOf(Predicate<char> predicate)
        {
            ArgumentNullException.ThrowIfNull(predicate);

            List<int> nums = [];
            for (int i = 0; i < source.Length; i++) if (predicate(source[i])) nums.Add(i);
            return nums;
        }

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
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.Contains(value, char.CharEquality(comparer));
        }

        /// <summary>
        /// Determines if this instance contains a value that matches the given predicate.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public bool Contains(Predicate<char> predicate)
            => source.Length > 0
            && source.IndexOf(predicate) >= 0;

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
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.StartsWith(value, char.CharEquality(comparer));
        }

        /// <summary>
        /// Determines if this instance starts with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool StartsWith(char value, StringComparison comparison)
            => source.StartsWith(value, char.CharEquality(comparison));

        /// <summary>
        /// Determines if this instance starts with a value that matches the given predicate.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public bool StartsWith(Predicate<char> predicate)
            => source.Length > 0
            && source.IndexOf(predicate) == 0;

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
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.EndsWith(value, char.CharEquality(comparer));
        }

        /// <summary>
        /// Determines if this instance ends with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool EndsWith(char value, StringComparison comparison)
            => source.EndsWith(value, char.CharEquality(comparison));

        /// <summary>
        /// Determines if this instance ends with a value that matches the given predicate.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public bool EndsWith(Predicate<char> predicate)
            => source.Length > 0
            && source.IndexOf(predicate) == source.Length - 1;

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string TrimStart(char value, bool ignoreCase)
            => source.TrimStart(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimStart(char value, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.TrimStart(x => comparer.Equals(x, value));
        }

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimStart(char value, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.TrimStart(value, char.CharEquality(comparer));
        }

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public string TrimStart(char value, StringComparison comparison)
            => source.TrimStart(value, char.CharEquality(comparison));

        /// <summary>
        /// Removes from this instance all leading ocurrences of values that match the given
        /// predicate.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public string TrimStart(Predicate<char> predicate)
        {
            ArgumentNullException.ThrowIfNull(predicate);
            return source.ToBuilder().TrimStart(predicate).ToString();
        }

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string TrimEnd(char value, bool ignoreCase)
            => source.TrimEnd(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimEnd(char value, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.TrimEnd(x => comparer.Equals(x, value));
        }

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimEnd(char value, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.TrimEnd(value, char.CharEquality(comparer));
        }

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public string TrimEnd(char value, StringComparison comparison)
            => source.TrimEnd(value, char.CharEquality(comparison));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of values that match the given
        /// predicate.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public string TrimEnd(Predicate<char> predicate)
        {
            ArgumentNullException.ThrowIfNull(predicate);
            return source.ToBuilder().TrimEnd(predicate).ToString();
        }

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string Trim(char value, bool ignoreCase)
            => source.Trim(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string Trim(char value, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.Trim(x => comparer.Equals(x, value));
        }

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string Trim(char value, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.Trim(value, char.CharEquality(comparer));
        }

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public string Trim(char value, StringComparison comparison)
            => source.Trim(value, char.CharEquality(comparison));

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of values that match
        /// the given predicate.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public string Trim(Predicate<char> predicate)
        {
            ArgumentNullException.ThrowIfNull(predicate);
            return source.ToBuilder().Trim(predicate).ToString();
        }

        // ------------------------------------------------

        /// <summary>
        /// Returns a new string with the specified value appended.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Add(byte value) => source.ToBuilder().Append(value).ToString();

        /// <summary>
        /// Returns a new string with the specified value appended.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Add(sbyte value) => source.ToBuilder().Append(value).ToString();

        /// <summary>
        /// Returns a new string with the specified value appended.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Add(bool value) => source.ToBuilder().Append(value).ToString();

        /// <summary>
        /// Returns a new string with the specified value appended.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Add(char value) => source.ToBuilder().Append(value).ToString();

        /// <summary>
        /// Returns a new string with the specified value appended the given number of times.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public string Add(char value, int count) => source.ToBuilder().Append(value, count).ToString();

        /// <summary>
        /// Returns a new string with the specified value appended.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Add(char[] value) => source.ToBuilder().Append(value).ToString();

        /// <summary>
        /// Returns a new string with the specified value appended.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Add(short value) => source.ToBuilder().Append(value).ToString();

        /// <summary>
        /// Returns a new string with the specified value appended.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Add(ushort value) => source.ToBuilder().Append(value).ToString();

        /// <summary>
        /// Returns a new string with the specified value appended.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Add(int value) => source.ToBuilder().Append(value).ToString();

        /// <summary>
        /// Returns a new string with the specified value appended.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Add(uint value) => source.ToBuilder().Append(value).ToString();

        /// <summary>
        /// Returns a new string with the specified value appended.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Add(long value) => source.ToBuilder().Append(value).ToString();

        /// <summary>
        /// Returns a new string with the specified value appended.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Add(ulong value) => source.ToBuilder().Append(value).ToString();

        /// <summary>
        /// Returns a new string with the specified value appended.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Add(decimal value) => source.ToBuilder().Append(value).ToString();

        /// <summary>
        /// Returns a new string with the specified value appended.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Add(float value) => source.ToBuilder().Append(value).ToString();

        /// <summary>
        /// Returns a new string with the specified value appended.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Add(double value) => source.ToBuilder().Append(value).ToString();

        /// <summary>
        /// Returns a new string with the specified value appended.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Add(string value) => value is null || value.Length == 0 
            ? source
            : source.ToBuilder().Append(value).ToString();

        /// <summary>
        /// Returns a new string with the specified value appended.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="index"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public string Add(string value, int index, int count)
            => value is null || value.Length == 0
            ? source
            : source.ToBuilder().Append(value, index, count).ToString();

        /// <summary>
        /// Returns a new string with the specified value appended.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Add(object value) => source.ToBuilder().Append(value).ToString();

        // ------------------------------------------------

        /// <summary>
        /// Returns a new string with the specified value inserted at the given index.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Insert(
            int index, byte value) => source.ToBuilder().Insert(index, value).ToString();

        /// <summary>
        /// Returns a new string with the specified value inserted at the given index.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Insert(
            int index, sbyte value) => source.ToBuilder().Insert(index, value).ToString();

        /// <summary>
        /// Returns a new string with the specified value inserted at the given index.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Insert(
            int index, bool value) => source.ToBuilder().Insert(index, value).ToString();

        /// <summary>
        /// Returns a new string with the specified value inserted at the given index.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Insert(
            int index, char value) => source.ToBuilder().Insert(index, value).ToString();

        /// <summary>
        /// Returns a new string with the specified value inserted at the given index.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Insert(
            int index, char[] value) => source.ToBuilder().Insert(index, value).ToString();

        /// <summary>
        /// Returns a new string with the specified value inserted at the given index.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Insert(
            int index, short value) => source.ToBuilder().Insert(index, value).ToString();

        /// <summary>
        /// Returns a new string with the specified value inserted at the given index.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Insert(
            int index, ushort value) => source.ToBuilder().Insert(index, value).ToString();

        /// <summary>
        /// Returns a new string with the specified value inserted at the given index.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Insert(
            int index, int value) => source.ToBuilder().Insert(index, value).ToString();

        /// <summary>
        /// Returns a new string with the specified value inserted at the given index.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Insert(
            int index, uint value) => source.ToBuilder().Insert(index, value).ToString();

        /// <summary>
        /// Returns a new string with the specified value inserted at the given index.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Insert(
            int index, long value) => source.ToBuilder().Insert(index, value).ToString();

        /// <summary>
        /// Returns a new string with the specified value inserted at the given index.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Insert(
            int index, ulong value) => source.ToBuilder().Insert(index, value).ToString();

        /// <summary>
        /// Returns a new string with the specified value inserted at the given index.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Insert(
            int index, decimal value) => source.ToBuilder().Insert(index, value).ToString();

        /// <summary>
        /// Returns a new string with the specified value inserted at the given index.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Insert(
            int index, float value) => source.ToBuilder().Insert(index, value).ToString();

        /// <summary>
        /// Returns a new string with the specified value inserted at the given index.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Insert(
            int index, double value) => source.ToBuilder().Insert(index, value).ToString();

        /// <summary>
        /// Returns a new string with the specified value inserted at the given index.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Insert(int index, string value) => value is null || value.Length == 0
            ? source
            : source.ToBuilder().Insert(index, value).ToString();

        /// <summary>
        /// Returns a new string with the specified value inserted at the given index.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Insert(
            int index, object value) => source.ToBuilder().Insert(index, value).ToString();

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance the first ocurrence of the given value.
        /// <para>
        /// The name of this method should have been just 'Remove' but the overload resolution
        /// rules make the compiler to choose the 'Remove(int)' overload, since 'char' implicitly
        /// converts to 'int'. Hence the name.
        /// </para>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string RemoveFirst(char value) => source.Remove(value, ignoreCase: false);

        /// <summary>
        /// Removes from this instance the first ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string Remove(char value, bool ignoreCase)
            => source.Remove(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance the first ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string Remove(char value, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.Remove(x => comparer.Equals(x, value));
        }

        /// <summary>
        /// Removes from this instance the first ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string Remove(char value, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.Remove(value, char.CharEquality(comparer));
        }

        /// <summary>
        /// Removes from this instance the first ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public string Remove(char value, StringComparison comparison)
            => source.Remove(value, char.CharEquality(comparison));

        /// <summary>
        /// Removes from this instance the first ocurrence of a value that matches the given
        /// predicate.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public string Remove(Predicate<char> predicate)
        {
            ArgumentNullException.ThrowIfNull(predicate);

            var index = source.IndexOf(predicate);
            if (index >= 0) source = source.Remove(index, 1);
            return source;
        }

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance the last ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string RemoveLast(char value) => source.RemoveLast(value, ignoreCase: false);

        /// <summary>
        /// RemoveLasts from this instance the last ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string RemoveLast(char value, bool ignoreCase)
            => source.RemoveLast(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// RemoveLasts from this instance the last ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string RemoveLast(char value, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.RemoveLast(x => comparer.Equals(x, value));
        }

        /// <summary>
        /// RemoveLasts from this instance the last ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string RemoveLast(char value, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.RemoveLast(value, char.CharEquality(comparer));
        }

        /// <summary>
        /// RemoveLasts from this instance the last ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public string RemoveLast(char value, StringComparison comparison)
            => source.RemoveLast(value, char.CharEquality(comparison));

        /// <summary>
        /// RemoveLasts from this instance the last ocurrence of a value that matches the given
        /// predicate.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public string RemoveLast(Predicate<char> predicate)
        {
            ArgumentNullException.ThrowIfNull(predicate);

            var index = source.LastIndexOf(predicate);
            if (index >= 0) source = source.Remove(index, 1);
            return source;
        }

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all ocurrenes of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string RemoveAll(char value) => source.RemoveAll(value, ignoreCase: false);

        /// <summary>
        /// RemoveAlls from this instance all ocurrenes of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string RemoveAll(char value, bool ignoreCase)
            => source.RemoveAll(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// RemoveAlls from this instance all ocurrenes of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string RemoveAll(char value, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.RemoveAll(x => comparer.Equals(x, value));
        }

        /// <summary>
        /// RemoveAlls from this instance all ocurrenes of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string RemoveAll(char value, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.RemoveAll(value, char.CharEquality(comparer));
        }

        /// <summary>
        /// RemoveAlls from this instance all ocurrenes of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public string RemoveAll(char value, StringComparison comparison)
            => source.RemoveAll(value, char.CharEquality(comparison));

        /// <summary>
        /// RemoveAlls from this instance all ocurrenes of values that match the given predicate.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public string RemoveAll(Predicate<char> predicate)
        {
            ArgumentNullException.ThrowIfNull(predicate);
            return source.ToBuilder().RemoveAll(predicate).ToString();
        }
    }
}