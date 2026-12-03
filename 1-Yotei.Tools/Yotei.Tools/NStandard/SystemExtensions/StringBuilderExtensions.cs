#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
using System.Net.Security;

namespace Yotei.Tools;
#endif

// ========================================================
public static partial class StringBuilderExtensions
{
    extension(StringBuilder source)
    {
        /// <summary>
        /// Clears this instance and sets it to the given value.
        /// </summary>
        /// <param name="value"></param>
        public void operator <<=(object? value)
        {
            source.Clear();
            source.Append(value);
        }

        /// <summary>
        /// Clears this instance and sets it to the given value.
        /// </summary>
        /// <param name="value"></param>
        public void operator <<=(string value)
        {
            source.Clear();
            source.Append(value);
        }

        /// <summary>
        /// Clears this instance and sets it to the given value.
        /// </summary>
        /// <param name="value"></param>
        public void operator <<=(char value)
        {
            source.Clear();
            source.Append(value);
        }

        // ------------------------------------------------

        /// <summary>
        /// Determines if the contents of this instance are the same as the target ones.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool Equals(
            StringBuilder target, bool ignoreCase)
            => source.Equals(target, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines if the contents of this instance are the same as the target ones.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Equals(StringBuilder target, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(target);

            if (source.Length != target.Length) return false;

            for (int i = 0; i < source.Length; i++)
                if (!comparer.Equals(source[i], target[i])) return false;

            return true;
        }

        /// <summary>
        /// Determines if the contents of this instance are the same as the target ones.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Equals(
            StringBuilder target, IEqualityComparer<string> comparer)
            => source.Equals(target, char.CharEquality(comparer));

        /// <summary>
        /// Determines if the contents of this instance are the same as the target ones.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool Equals(
            StringBuilder target, StringComparison comparison)
            => source.Equals(target, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this builder is an empty one.
        /// </summary>
        public bool IsEmpty => source.Length == 0;

        /// <summary>
        /// Returns a new instance that is a clone of this one.
        /// </summary>
        /// <returns></returns>
        public StringBuilder Clone() => new(source.ToString());

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of the given value, or -1 if not found.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int IndexOf(char value) => source.IndexOf(value, false);

        /// <summary>
        /// Returns the index of the first ocurrence of the given value, or -1 if not found.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int IndexOf(
            char value, bool ignoreCase)
            => source.IndexOf(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the first ocurrence of the given value, or -1 if not found.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOf(char value, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            for (int i = 0; i < source.Length; i++)
                if (comparer.Equals(value, source[i])) return i;

            return -1;
        }

        /// <summary>
        /// Returns the index of the first ocurrence of the given value, or -1 if not found.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOf(
            char value, IEqualityComparer<string> comparer)
            => source.IndexOf(value, char.CharEquality(comparer));

        /// <summary>
        /// Returns the index of the first ocurrence of the given value, or -1 if not found.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int IndexOf(
            char value, StringComparison comparison)
            => source.IndexOf(value, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the last ocurrence of the given value, or -1 if not found.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int LastIndexOf(char value) => source.LastIndexOf(value, false);

        /// <summary>
        /// Returns the index of the last ocurrence of the given value, or -1 if not found.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int LastIndexOf(
            char value, bool ignoreCase)
            => source.LastIndexOf(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the last ocurrence of the given value, or -1 if not found.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOf(char value, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            for (int i = source.Length - 1; i >= 0; i--)
                if (comparer.Equals(value, source[i])) return i;

            return -1;
        }

        /// <summary>
        /// Returns the index of the last ocurrence of the given value, or -1 if not found.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOf(
            char value, IEqualityComparer<string> comparer)
            => source.LastIndexOf(value, char.CharEquality(comparer));

        /// <summary>
        /// Returns the index of the last ocurrence of the given value, or -1 if not found.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int LastIndexOf(
            char value, StringComparison comparison)
            => source.LastIndexOf(value, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Returns the indexes of the ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public List<int> IndexesOf(char value) => source.IndexesOf(value, false);

        /// <summary>
        /// Returns the indexes of the ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public List<int> IndexesOf(
            char value, bool ignoreCase)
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

            List<int> nums = [];
            for (int i = 0; i < source.Length; i++)
                if (comparer.Equals(value, source[i])) nums.Add(i);

            return nums;
        }

        /// <summary>
        /// Returns the indexes of the ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOf(
            char value, IEqualityComparer<string> comparer)
            => source.IndexesOf(value, char.CharEquality(comparer));

        /// <summary>
        /// Returns the indexes of the ocurrences of the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public List<int> IndexesOf(
            char value, StringComparison comparison)
            => source.IndexesOf(value, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance contains the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool Contains(char value)
            => source.Length > 0
            && source.IndexOf(value) >= 0;

        /// <summary>
        /// Determines if this instance contains the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool Contains(
            char value, bool ignoreCase)
            => source.Length > 0
            && source.IndexOf(value, ignoreCase) >= 0;

        /// <summary>
        /// Determines if this instance contains the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Contains(
            char value, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.IndexOf(value, comparer) >= 0;

        /// <summary>
        /// Determines if this instance contains the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Contains(
            char value, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.IndexOf(value, comparer) >= 0;

        /// <summary>
        /// Determines if this instance contains the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool Contains(
            char value, StringComparison comparison)
            => source.Length > 0
            && source.IndexOf(value, comparison) >= 0;

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance starts with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool StartsWith(char value)
            => source.Length > 0
            && source.IndexOf(value) == 0;

        /// <summary>
        /// Determines if this instance starts with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool StartsWith(char value, bool ignoreCase)
            => source.Length > 0
            && source.IndexOf(value, ignoreCase) == 0;

        /// <summary>
        /// Determines if this instance starts with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWith(char value, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.IndexOf(value, comparer) == 0;

        /// <summary>
        /// Determines if this instance starts with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWith(char value, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.IndexOf(value, comparer) == 0;

        /// <summary>
        /// Determines if this instance starts with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool StartsWith(char value, StringComparison comparison)
            => source.Length > 0
            && source.IndexOf(value, comparison) == 0;

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance ends with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool EndsWith(char value)
            => source.Length > 0
            && source.IndexOf(value) == source.Length -1;

        /// <summary>
        /// Determines if this instance ends with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool EndsWith(char value, bool ignoreCase)
            => source.Length > 0
            && source.IndexOf(value, ignoreCase) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWith(char value, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.IndexOf(value, comparer) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWith(char value, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.IndexOf(value, comparer) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with the given value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool EndsWith(char value, StringComparison comparison)
            => source.Length > 0
            && source.IndexOf(value, comparison) == source.Length - 1;

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading ocurrences of blank-alike characters.
        /// </summary>
        /// <returns></returns>
        public StringBuilder TrimStart() => source.TrimStart(string.BLANKS);

        /// <summary>
        /// Removes from this instance all trailing ocurrences of blank-alike characters.
        /// </summary>
        /// <returns></returns>
        public StringBuilder TrimEnd() => source.TrimEnd(string.BLANKS);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of blank-alike characters.
        /// </summary>
        /// <returns></returns>
        public StringBuilder Trim() => source.Trim(string.BLANKS);

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given value.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(
            char value) => source.TrimStart(value, char.CharEquality());

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given value.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(
            char value, bool ignoreCase)
            => source.TrimStart(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given value.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(char value, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            while (source.Length > 0)
            {
                var item = source[0];
                if (comparer.Equals(value, item)) source.Remove(0, 1);
                else break;
            }
            return source;
        }

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given value.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(
            char value, IEqualityComparer<string> comparer)
            => source.TrimStart(value, char.CharEquality(comparer));

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given value.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(
            char value, StringComparison comparison)
            => source.TrimStart(value, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given value.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(
            char value) => source.TrimEnd(value, char.CharEquality());

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given value.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(
            char value, bool ignoreCase)
            => source.TrimEnd(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given value.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(char value, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            while (source.Length > 0)
            {
                var item = source[^1];
                if (comparer.Equals(value, item)) source.Length--;
                else break;
            }
            return source;
        }

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given value.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(
            char value, IEqualityComparer<string> comparer)
            => source.TrimEnd(value, char.CharEquality(comparer));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given value.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(
            char value, StringComparison comparison)
            => source.TrimEnd(value, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given value.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public StringBuilder Trim(
            char value) => source.TrimStart(value).TrimEnd(value);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given value.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder Trim(
            char value, bool ignoreCase)
            => source.TrimStart(value, ignoreCase).TrimEnd(value, ignoreCase);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given value.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder Trim(
            char value, IEqualityComparer<char> comparer)
            => source.TrimStart(value, comparer).TrimEnd(value, comparer);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given value.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder Trim(
            char value, IEqualityComparer<string> comparer)
            => source.TrimStart(value, comparer).TrimEnd(value, comparer);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given value.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder Trim(
            char value, StringComparison comparison)
            => source.TrimStart(value, comparison).TrimEnd(value, comparison);

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance the character at the given position.
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public StringBuilder RemoveAt(int index) => source.Remove(index, 1);

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance the first ocurrence of the given value, if any.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder Remove(char value) => source.Remove(value, char.CharEquality());

        /// <summary>
        /// Removes from this instance the first ocurrence of the given value, if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder Remove(
            char value, bool ignoreCase)
            => source.Remove(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance the first ocurrence of the given value, if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder Remove(char value, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            var index = source.IndexOf(value, comparer);
            if (index >= 0) source.Remove(index, 1);
            return source;
        }

        /// <summary>
        /// Removes from this instance the first ocurrence of the given value, if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder Remove(
            char value, IEqualityComparer<string> comparer)
            => source.Remove(value, char.CharEquality(comparer));

        /// <summary>
        /// Removes from this instance the first ocurrence of the given value, if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder Remove(
            char value, StringComparison comparison)
            => source.Remove(value, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance the last ocurrence of the given value, if any.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder RemoveLast(char value) => source.RemoveLast(value, char.CharEquality());

        /// <summary>
        /// Removes from this instance the last ocurrence of the given value, if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder RemoveLast(
            char value, bool ignoreCase)
            => source.RemoveLast(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance the last ocurrence of the given value, if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder RemoveLast(char value, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            var index = source.LastIndexOf(value, comparer);
            if (index >= 0) source.Remove(index, 1);
            return source;
        }

        /// <summary>
        /// Removes from this instance the last ocurrence of the given value, if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder RemoveLast(
            char value, IEqualityComparer<string> comparer)
            => source.RemoveLast(value, char.CharEquality(comparer));

        /// <summary>
        /// Removes from this instance the last ocurrence of the given value, if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder RemoveLast(
            char value, StringComparison comparison)
            => source.RemoveLast(value, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all ocurrences of the given value, if any.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder RemoveAll(char value) => source.RemoveAll(value, char.CharEquality());

        /// <summary>
        /// Removes from this instance all ocurrences of the given value, if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder RemoveAll(
            char value, bool ignoreCase)
            => source.RemoveAll(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all ocurrences of the given value, if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder RemoveAll(char value, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            while (true)
            {
                var index = source.IndexOf(value, comparer);
                if (index >= 0) source.Remove(index, 1);
                else break;
            }
            return source;
        }

        /// <summary>
        /// Removes from this instance all ocurrences of the given value, if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder RemoveAll(
            char value, IEqualityComparer<string> comparer)
            => source.RemoveAll(value, char.CharEquality(comparer));

        /// <summary>
        /// Removes from this instance all ocurrences of the given value, if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder RemoveAll(
            char value, StringComparison comparison)
            => source.RemoveAll(value, char.CharEquality(comparison));
    }
}