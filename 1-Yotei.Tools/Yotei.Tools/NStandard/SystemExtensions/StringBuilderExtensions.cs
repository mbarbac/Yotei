#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Schema;

namespace Yotei.Tools;
#endif

// ========================================================
public static partial class StringBuilderExtensions
{
    extension(StringBuilder source)
    {
        /// <summary>
        /// Determines if this instance is an empty one.
        /// </summary>
        public bool IsEmpty => source.Length == 0;

        /// <summary>
        /// Returns a new instance that is a clone of the original one.
        /// </summary>
        /// <returns></returns>
        public StringBuilder Clone() => new(source.ToString());

        // ------------------------------------------------

        /// <summary>
        /// <inheritdoc cref="IEnumerable{T}.GetEnumerator"/>
        /// </summary>
        /// <returns></returns>
        public IEnumerator<char> GetEnumerator()
        {
            for (int i = 0; i < source.Length; i++) yield return source[i];
        }

        /// <summary>
        /// Casts this instance to an enumerable one.
        /// </summary>
        /// <returns></returns>
        public IEnumerable<char> AsEnumerable()
        {
            for (int i = 0; i < source.Length; i++) yield return source[i];
        }

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance contains the same value as the other given one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool Equals(StringBuilder other, bool ignoreCase)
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
        public bool Equals(StringBuilder other, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            if (ReferenceEquals(source, other)) return true;

            var xsource = source.AsEnumerable();
            var xother = other.AsEnumerable();
            return xsource.SequenceEqual(xother, comparer);
        }

        /// <summary>
        /// Determines if this instance contains the same value as the other given one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Equals(StringBuilder other, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            if (ReferenceEquals(source, other)) return true;

            var xcomparer = char.CharEquality(comparer);
            return source.Equals(other, xcomparer);
        }

        /// <summary>
        /// Determines if this instance contains the same value as the other given one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool Equals(StringBuilder other, StringComparison comparison)
        {
            // Using 'StringComparison' is the idiomatic way of comparing strings...

            if (ReferenceEquals(source, other)) return true;

            var xsource = source.ToString();
            var xother = other.ToString();
            return xsource.Equals(xother, comparison);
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
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int Compare(StringBuilder other) => source.Compare(other, ignoreCase: false);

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
        public int Compare(StringBuilder other, bool ignoreCase)
        {
            if (ReferenceEquals(source, other)) return 0;

            var xcomparer = char.CharComparer(ignoreCase);
            return source.Compare(other, xcomparer);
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
        public int Compare(StringBuilder other, IComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            if (ReferenceEquals(source, other)) return 0;

            using var xsource = source.AsEnumerable().GetEnumerator();
            using var xother = other.AsEnumerable().GetEnumerator();

            while (xsource.MoveNext())
            {
                if (!xother.MoveNext()) return +1;

                var xvalue = xsource.Current;
                var yvalue = xother.Current;
                var result = comparer.Compare(xvalue, yvalue);
                if (result != 0) return result;
            }
            if (xother.MoveNext()) return -1;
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
        public int Compare(StringBuilder other, IComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            if (ReferenceEquals(source, other)) return 0;

            var xcomparer = char.CharComparer(comparer);
            return source.Compare(other, xcomparer);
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
        public int Compare(StringBuilder other, StringComparison comparison)
        {
            if (ReferenceEquals(source, other)) return 0;

            // Using 'StringComparison' is the idiomatic way of comparing strings...

            var xsource = source.ToString();
            var xother = other.ToString();
            return xsource.CompareTo(xother, comparison);
        }

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int IndexOf(char value) => source.IndexOf(value, ignoreCase: false);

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
        public int IndexOf(char value, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.IndexOf(x => comparer.Equals(x, value));
        }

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
        /// Returns the index of the first ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int IndexOf(char value, StringComparison comparison)
            => source.IndexOf(value, char.CharEquality(comparison));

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
        /// <returns></returns>
        public int LastIndexOf(char value) => source.LastIndexOf(value, ignoreCase: false);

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
        public int LastIndexOf(char value, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.LastIndexOf(x => comparer.Equals(x, value));
        }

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
        /// Returns the index of the first element that matches the given predicate.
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
        /// <returns></returns>
        public List<int> IndexesOf(char value) => source.IndexesOf(value, ignoreCase: false);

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
        public List<int> IndexesOf(char value, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.IndexesOf(x => comparer.Equals(x, value));
        }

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
        /// <returns></returns>
        public bool Contains(char value) => source.Contains(value, false);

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
        public bool Contains(char value, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.Contains(x => comparer.Equals(x, value));
        }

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
        /// Determines if this instance contains the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool Contains(char value, StringComparison comparison)
            => source.Contains(value, char.CharEquality(comparison));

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
        /// <returns></returns>
        public bool StartsWith(char value) => source.StartsWith(value, false);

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
        public bool StartsWith(char value, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.StartsWith(x => comparer.Equals(x, value));
        }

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
        /// <returns></returns>
        public bool EndsWith(char value) => source.EndsWith(value, false);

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
        public bool EndsWith(char value, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return source.EndsWith(x => comparer.Equals(x, value));
        }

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
        /// <returns></returns>
        public StringBuilder TrimStart(char value) => source.TrimStart(value, false);

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(char value, bool ignoreCase)
            => source.TrimStart(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(char value, IEqualityComparer<char> comparer)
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
        public StringBuilder TrimStart(char value, IEqualityComparer<string> comparer)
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
        public StringBuilder TrimStart(char value, StringComparison comparison)
            => source.TrimStart(value, char.CharEquality(comparison));

        /// <summary>
        /// Removes from this instance all leading ocurrences of values that match the given
        /// predicate.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(Predicate<char> predicate)
        {
            ArgumentNullException.ThrowIfNull(predicate);

            while (source.Length > 0)
            {
                if (predicate(source[0])) source.Remove(0, 1);
                else break;
            }
            return source;
        }

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(char value) => source.TrimEnd(value, false);

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(char value, bool ignoreCase)
            => source.TrimEnd(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(char value, IEqualityComparer<char> comparer)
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
        public StringBuilder TrimEnd(char value, IEqualityComparer<string> comparer)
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
        public StringBuilder TrimEnd(char value, StringComparison comparison)
            => source.TrimEnd(value, char.CharEquality(comparison));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of values that match the given
        /// predicate.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(Predicate<char> predicate)
        {
            ArgumentNullException.ThrowIfNull(predicate);

            while (source.Length > 0)
            {
                if (predicate(source[^1])) source.Length--;
                else break;
            }
            return source;
        }

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder Trim(char value) => source.Trim(value, false);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder Trim(char value, bool ignoreCase)
            => source.Trim(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder Trim(char value, IEqualityComparer<char> comparer)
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
        public StringBuilder Trim(char value, IEqualityComparer<string> comparer)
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
        public StringBuilder Trim(char value, StringComparison comparison)
            => source.Trim(value, char.CharEquality(comparison));

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of values that match
        /// the given predicate.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public StringBuilder Trim(Predicate<char> predicate)
        {
            ArgumentNullException.ThrowIfNull(predicate);
            return source.TrimStart(predicate).TrimEnd(predicate);
        }

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance the first ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder Remove(char value) => source.Remove(value, ignoreCase: false);

        /// <summary>
        /// Removes from this instance the first ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder Remove(char value, bool ignoreCase)
            => source.Remove(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance the first ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder Remove(char value, IEqualityComparer<char> comparer)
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
        public StringBuilder Remove(char value, IEqualityComparer<string> comparer)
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
        public StringBuilder Remove(char value, StringComparison comparison)
            => source.Remove(value, char.CharEquality(comparison));

        /// <summary>
        /// Removes from this instance the first ocurrence of a value that matches the given
        /// predicate.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public StringBuilder Remove(Predicate<char> predicate)
        {
            ArgumentNullException.ThrowIfNull(predicate);

            var index = source.IndexOf(predicate);
            if (index >= 0) source.Remove(index, 1);
            return source;
        }

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance the last ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder RemoveLast(char value) => source.RemoveLast(value, ignoreCase: false);

        /// <summary>
        /// RemoveLasts from this instance the last ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder RemoveLast(char value, bool ignoreCase)
            => source.RemoveLast(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// RemoveLasts from this instance the last ocurrence of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder RemoveLast(char value, IEqualityComparer<char> comparer)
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
        public StringBuilder RemoveLast(char value, IEqualityComparer<string> comparer)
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
        public StringBuilder RemoveLast(char value, StringComparison comparison)
            => source.RemoveLast(value, char.CharEquality(comparison));

        /// <summary>
        /// RemoveLasts from this instance the last ocurrence of a value that matches the given
        /// predicate.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public StringBuilder RemoveLast(Predicate<char> predicate)
        {
            ArgumentNullException.ThrowIfNull(predicate);

            var index = source.LastIndexOf(predicate);
            if (index >= 0) source.Remove(index, 1);
            return source;
        }

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all ocurrenes of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder RemoveAll(char value) => source.RemoveAll(value, ignoreCase: false);

        /// <summary>
        /// RemoveAlls from this instance all ocurrenes of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder RemoveAll(char value, bool ignoreCase)
            => source.RemoveAll(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// RemoveAlls from this instance all ocurrenes of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder RemoveAll(char value, IEqualityComparer<char> comparer)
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
        public StringBuilder RemoveAll(char value, IEqualityComparer<string> comparer)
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
        public StringBuilder RemoveAll(char value, StringComparison comparison)
            => source.RemoveAll(value, char.CharEquality(comparison));

        /// <summary>
        /// RemoveAlls from this instance all ocurrenes of values that match the given predicate.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public StringBuilder RemoveAll(Predicate<char> predicate)
        {
            ArgumentNullException.ThrowIfNull(predicate);

            while (source.Length > 0)
            {
                var index = source.IndexOf(predicate);
                if (index >= 0) source.Remove(index, 1);
                else break;
            }
            return source;
        }
    }
}