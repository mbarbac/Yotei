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
        /// <returns></returns>
        public bool SequenceEquals(
            ReadOnlySpan<char> other) => source.SequenceEqual(other, ignoreCase: false);

        /// <summary>
        /// Determines if this instance contains the same value as the other given one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool SequenceEqual(ReadOnlySpan<char> other, bool ignoreCase)
            => source.ToString().Equals(other.ToString(), ignoreCase);

        /// <summary>
        /// Determines if this instance contains the same value as the other given one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool SequenceEqual(ReadOnlySpan<char> other, IEqualityComparer<string> comparer)
            => source.ToString().Equals(other.ToString(), comparer);

        /// <summary>
        /// Determines if this instance contains the same value as the other given one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool SequenceEqual(ReadOnlySpan<char> other, StringComparison comparison)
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
        public int CompareTo(ReadOnlySpan<char> other)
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
        public int CompareTo(ReadOnlySpan<char> other, bool ignoreCase)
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
        public int CompareTo(ReadOnlySpan<char> other, IComparer<string> comparer)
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
        public int CompareTo(ReadOnlySpan<char> other, StringComparison comparison)
            => source.ToString().Compare(other.ToString(), comparison);

        // ------------------------------------------------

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

#if USE_STRING_ALLOCATIONS
            var max = source.Length - other.Length;
            var target = other.ToString();

            for (int i = 0; i <= max; i++)
            {
                var temp = source.ToString(i, other.Length);
                if (temp.SequenceEquals(target, ignoreCase)) return i;
            }
            return -1;
#else
            var ccomparer = char.CharEquality(ignoreCase);
            for (int i = 0; i < source.Length; i++)
            {
                int match = 0; for (int j = 0; j < other.Length; j++)
                {
                    if ((i + j) < source.Length &&
                        ccomparer.Equals(source[i + j], other[j])) match++;
                }
                if (match == other.Length) return i;
            }
            return -1;
#endif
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

#if USE_STRING_ALLOCATIONS
            var max = source.Length - other.Length;
            var target = other.ToString();

            for (int i = 0; i <= max; i++)
            {
                var temp = source.ToString(i, other.Length);
                if (comparer.SequenceEquals(temp, target)) return i;
            }
            return -1;
#else
            var ccomparer = char.CharEquality(comparer);
            for (int i = 0; i < source.Length; i++)
            {
                int match = 0; for (int j = 0; j < other.Length; j++)
                {
                    if ((i + j) < source.Length &&
                        ccomparer.Equals(source[i + j], other[j])) match++;
                }
                if (match == other.Length) return i;
            }
            return -1;
#endif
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

#if USE_STRING_ALLOCATIONS
            var max = source.Length - other.Length;
            var target = other.ToString();

            for (int i = 0; i <= max; i++)
            {
                var temp = source.ToString(i, other.Length);
                if (temp.SequenceEquals(target, comparison)) return i;
            }
            return -1;
#else
            var ccomparer = char.CharEquality(comparison);
            for (int i = 0; i < source.Length; i++)
            {
                int match = 0; for (int j = 0; j < other.Length; j++)
                {
                    if ((i + j) < source.Length &&
                        ccomparer.Equals(source[i + j], other[j])) match++;
                }
                if (match == other.Length) return i;
            }
            return -1;
#endif
        }

        // ------------------------------------------------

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

#if USE_STRING_ALLOCATIONS
            var max = source.Length - other.Length;
            var target = other.ToString();
            
            for (int i = max; i >= 0; i--)
            {
                var temp = source.ToString(i, other.Length);
                if (temp.SequenceEquals(target, ignoreCase)) return i;
            }
            return -1;
#else
            var ccomparer = char.CharEquality(ignoreCase);
            for (int i = source.Length - 1; i >= 0; i--)
            {
                int match = 0; for (int j = 0; j < other.Length; j++)
                {
                    if ((i + j) < source.Length &&
                        ccomparer.Equals(source[i + j], other[j])) match++;
                }
                if (match == other.Length) return i;
            }
            return -1;
#endif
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

#if USE_STRING_ALLOCATIONS
            var max = source.Length - other.Length;
            var target = other.ToString();

            for (int i = max; i >= 0; i--)
            {
                var temp = source.ToString(i, other.Length);
                if (comparer.SequenceEquals(temp, target)) return i;
            }
            return -1;
#else
            var ccomparer = char.CharEquality(comparer);
            for (int i = source.Length - 1; i >= 0; i--)
            {
                int match = 0; for (int j = 0; j < other.Length; j++)
                {
                    if ((i + j) < source.Length &&
                        ccomparer.Equals(source[i + j], other[j])) match++;
                }
                if (match == other.Length) return i;
            }
            return -1;
#endif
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

#if USE_STRING_ALLOCATIONS
            var max = source.Length - other.Length;
            var target = other.ToString();

            for (int i = max; i >= 0; i--)
            {
                var temp = source.ToString(i, other.Length);
                if (temp.SequenceEquals(target, comparison)) return i;
            }
            return -1;
#else
            var ccomparer = char.CharEquality(comparison);
            for (int i = source.Length - 1; i >= 0; i--)
            {
                int match = 0; for (int j = 0; j < other.Length; j++)
                {
                    if ((i + j) < source.Length &&
                        ccomparer.Equals(source[i + j], other[j])) match++;
                }
                if (match == other.Length) return i;
            }
            return -1;
#endif
        }

        // ------------------------------------------------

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

#if USE_STRING_ALLOCATIONS
            var max = source.Length - other.Length;
            var target = other.ToString();
            var nums = new List<int>();

            for (int i = 0; i <= max; i++)
            {
                var temp = source.ToString(i, other.Length);
                if (temp.SequenceEquals(target, ignoreCase))
                {
                    nums.Add(i);
                    i += other.Length - 1;
                }
            }
            return nums;
#else
            var ccomparer = char.CharEquality(ignoreCase);
            var nums = new List<int>();

            for (int i = 0; i < source.Length; i++)
            {
                int match = 0; for (int j = 0; j < other.Length; j++)
                {
                    if ((i + j) < source.Length &&
                        ccomparer.Equals(source[i + j], other[j])) match++;
                }
                if (match == other.Length) nums.Add(i);
            }
            return nums;
#endif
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

#if USE_STRING_ALLOCATIONS
            var max = source.Length - other.Length;
            var target = other.ToString();
            var nums = new List<int>();

            for (int i = 0; i <= max; i++)
            {
                var temp = source.ToString(i, other.Length);
                if (comparer.SequenceEquals(temp, target))
                {
                    nums.Add(i);
                    i += other.Length - 1;
                }
            }
            return nums;
#else
            var ccomparer = char.CharEquality(comparer);
            var nums = new List<int>();

            for (int i = 0; i < source.Length; i++)
            {
                int match = 0; for (int j = 0; j < other.Length; j++)
                {
                    if ((i + j) < source.Length &&
                        ccomparer.Equals(source[i + j], other[j])) match++;
                }
                if (match == other.Length) nums.Add(i);
            }
            return nums;
#endif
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

#if USE_STRING_ALLOCATIONS
            var max = source.Length - other.Length;
            var target = other.ToString();
            var nums = new List<int>();

            for (int i = 0; i <= max; i++)
            {
                var temp = source.ToString(i, other.Length);
                if (temp.SequenceEquals(target, comparison))
                {
                    nums.Add(i);
                    i += other.Length - 1;
                }
            }
            return nums;
#else
            var ccomparer = char.CharEquality(comparison);
            var nums = new List<int>();

            for (int i = 0; i < source.Length; i++)
            {
                int match = 0; for (int j = 0; j < other.Length; j++)
                {
                    if ((i + j) < source.Length &&
                        ccomparer.Equals(source[i + j], other[j])) match++;
                }
                if (match == other.Length) nums.Add(i);
            }
            return nums;
#endif
        }

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance contains the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool Contains(ReadOnlySpan<char> other)
            => source.Length > 0
            && source.IndexOf(other) >= 0;

        /// <summary>
        /// Determines if this instance contains the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool Contains(
            ReadOnlySpan<char> other, bool ignoreCase)
            => source.Length > 0
            && source.IndexOf(other, ignoreCase) >= 0;

        /// <summary>
        /// Determines if this instance contains the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Contains(
            ReadOnlySpan<char> other, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.IndexOf(other, comparer) >= 0;

        /// <summary>
        /// Determines if this instance contains the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool Contains(ReadOnlySpan<char> other, StringComparison comparison)
            => source.Length > 0
            && source.IndexOf(other, comparison) >= 0;

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance starts with the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool StartsWith(ReadOnlySpan<char> other)
            => source.Length > 0
            && source.IndexOf(other) == 0;

        /// <summary>
        /// Determines if this instance starts with the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool StartsWith(
            ReadOnlySpan<char> other, bool ignoreCase)
            => source.Length > 0
            && source.IndexOf(other, ignoreCase) == 0;

        /// <summary>
        /// Determines if this instance starts with the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWith(
            ReadOnlySpan<char> other, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.IndexOf(other, comparer) == 0;

        /// <summary>
        /// Determines if this instance starts with the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool StartsWith(ReadOnlySpan<char> other, StringComparison comparison)
            => source.Length > 0
            && source.IndexOf(other, comparison) == 0;

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance ends with the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool EndsWith(ReadOnlySpan<char> other)
            => source.Length > 0
            && source.LastIndexOf(other) == source.Length - other.Length;

        /// <summary>
        /// Determines if this instance ends with the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool EndsWith(
            ReadOnlySpan<char> other, bool ignoreCase)
            => source.Length > 0
            && source.LastIndexOf(other, ignoreCase) == source.Length - other.Length;

        /// <summary>
        /// Determines if this instance ends with the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWith(
            ReadOnlySpan<char> other, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.LastIndexOf(other, comparer) == source.Length - other.Length;

        /// <summary>
        /// Determines if this instance ends with the given sequence.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool EndsWith(ReadOnlySpan<char> other, StringComparison comparison)
            => source.Length > 0
            && source.LastIndexOf(other, comparison) == source.Length - other.Length;

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(
            ReadOnlySpan<char> value) => source.TrimStart(value, ignoreCase: false);

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(ReadOnlySpan<char> value, bool ignoreCase)
        {
            if (source.Length == 0 || value.Length == 0) return source;
            while (source.Length > 0)
            {
                if (source.StartsWith(value, ignoreCase)) source.Remove(0, value.Length);
                else break;
            }
            return source;
        }

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(ReadOnlySpan<char> value, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            if (source.Length == 0 || value.Length == 0) return source;
            while (source.Length > 0)
            {
                if (source.StartsWith(value, comparer)) source.Remove(0, value.Length);
                else break;
            }
            return source;
        }

        /// <summary>
        /// Removes from this instance all leading ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimStart(ReadOnlySpan<char> value, StringComparison comparison)
        {
            if (source.Length == 0 || value.Length == 0) return source;
            while (source.Length > 0)
            {
                if (source.StartsWith(value, comparison)) source.Remove(0, value.Length);
                else break;
            }
            return source;
        }

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(
            ReadOnlySpan<char> value) => source.TrimEnd(value, ignoreCase: false);

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(ReadOnlySpan<char> value, bool ignoreCase)
        {
            if (source.Length == 0 || value.Length == 0) return source;
            while (source.Length > 0)
            {
                if (source.EndsWith(value, ignoreCase))
                {
                    var index = source.Length - value.Length;
                    source.Remove(index, value.Length);
                }
                else break;
            }
            return source;
        }

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(ReadOnlySpan<char> value, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            if (source.Length == 0 || value.Length == 0) return source;
            while (source.Length > 0)
            {
                if (source.EndsWith(value, comparer))
                {
                    var index = source.Length - value.Length;
                    source.Remove(index, value.Length);
                }
                else break;
            }
            return source;
        }

        /// <summary>
        /// Removes from this instance all trailing ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimEnd(ReadOnlySpan<char> value, StringComparison comparison)
        {
            if (source.Length == 0 || value.Length == 0) return source;
            while (source.Length > 0)
            {
                if (source.EndsWith(value, comparison))
                {
                    var index = source.Length - value.Length;
                    source.Remove(index, value.Length);
                }
                else break;
            }
            return source;
        }

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public StringBuilder Trim(ReadOnlySpan<char> value)
            => source.TrimStart(value).TrimEnd(value);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder Trim(ReadOnlySpan<char> value, bool ignoreCase)
            => source.TrimStart(value, ignoreCase).TrimEnd(value, ignoreCase);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder Trim(ReadOnlySpan<char> value, IEqualityComparer<string> comparer)
            => source.TrimStart(value, comparer).TrimEnd(value, comparer);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of the given sequence.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder Trim(ReadOnlySpan<char> value, StringComparison comparison)
            => source.TrimStart(value, comparison).TrimEnd(value, comparison);

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public int IndexOfAny(
            ReadOnlySpan<char> values) => source.IndexOfAny(values, ignoreCase: false);

        /// <summary>
        /// Returns the index of the first ocurrence of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int IndexOfAny(ReadOnlySpan<char> values, bool ignoreCase)
        {
            var ccomparer = char.CharEquality(ignoreCase);

            for (int i = 0; i < source.Length; i++)
                for (int j = 0; j < values.Length; j++)
                    if (ccomparer.Equals(source[i], values[j])) return i;

            return -1;
        }

        /// <summary>
        /// Returns the index of the first ocurrence of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOfAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            var ccomparer = char.CharEquality(comparer);

            for (int i = 0; i < source.Length; i++)
                for (int j = 0; j < values.Length; j++)
                    if (ccomparer.Equals(source[i], values[j])) return i;

            return -1;
        }

        /// <summary>
        /// Returns the index of the first ocurrence of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int IndexOfAny(ReadOnlySpan<char> values, StringComparison comparison)
        {
            var ccomparer = char.CharEquality(comparison);

            for (int i = 0; i < source.Length; i++)
                for (int j = 0; j < values.Length; j++)
                    if (ccomparer.Equals(source[i], values[j])) return i;

            return -1;
        }

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the last ocurrence of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public int LastIndexOfAny(
            ReadOnlySpan<char> values) => source.LastIndexOfAny(values, ignoreCase: false);

        /// <summary>
        /// Returns the index of the last ocurrence of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int LastIndexOfAny(ReadOnlySpan<char> values, bool ignoreCase)
        {
            var ccomparer = char.CharEquality(ignoreCase);

            for (int i = source.Length - 1; i >= 0; i--)
                for (int j = 0; j < values.Length; j++)
                    if (ccomparer.Equals(source[i], values[j])) return i;

            return -1;
        }

        /// <summary>
        /// Returns the index of the last ocurrence of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOfAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            var ccomparer = char.CharEquality(comparer);

            for (int i = source.Length - 1; i >= 0; i--)
                for (int j = 0; j < values.Length; j++)
                    if (ccomparer.Equals(source[i], values[j])) return i;

            return -1;
        }

        /// <summary>
        /// Returns the index of the last ocurrence of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int LastIndexOfAny(ReadOnlySpan<char> values, StringComparison comparison)
        {
            var ccomparer = char.CharEquality(comparison);

            for (int i = source.Length - 1; i >= 0; i--)
                for (int j = 0; j < values.Length; j++)
                    if (ccomparer.Equals(source[i], values[j])) return i;

            return -1;
        }

        // ------------------------------------------------

        /// <summary>
        /// Returns the indexes of the ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public List<int> IndexesOfAny(
            ReadOnlySpan<char> values) => source.IndexesOfAny(values, ignoreCase: false);

        /// <summary>
        /// Returns the indexes of the ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public List<int> IndexesOfAny(ReadOnlySpan<char> values, bool ignoreCase)
        {
            var ccomparer = char.CharEquality(ignoreCase);
            var nums = new List<int>();

            for (int i = 0; i < source.Length; i++)
                for (int j = 0; j < values.Length; j++)
                    if (ccomparer.Equals(source[i], values[j])) { nums.Add(i); break; }

            return nums;
        }

        /// <summary>
        /// Returns the indexes of the ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOfAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            var ccomparer = char.CharEquality(comparer);
            var nums = new List<int>();

            for (int i = 0; i < source.Length; i++)
                for (int j = 0; j < values.Length; j++)
                    if (ccomparer.Equals(source[i], values[j])) { nums.Add(i); break; }

            return nums;
        }

        /// <summary>
        /// Returns the indexes of the ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public List<int> IndexesOfAny(ReadOnlySpan<char> values, StringComparison comparison)
        {
            var ccomparer = char.CharEquality(comparison);
            var nums = new List<int>();

            for (int i = 0; i < source.Length; i++)
                for (int j = 0; j < values.Length; j++)
                    if (ccomparer.Equals(source[i], values[j])) { nums.Add(i); break; }

            return nums;
        }

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance contains any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public bool ContainsAny(ReadOnlySpan<char> values)
            => source.Length > 0
            && source.IndexOfAny(values) >= 0;

        /// <summary>
        /// Determines if this instance contains any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool ContainsAny(ReadOnlySpan<char> values, bool ignoreCase)
            => source.Length > 0
            && source.IndexOfAny(values, ignoreCase) >= 0;

        /// <summary>
        /// Determines if this instance contains any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool ContainsAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.IndexOfAny(values, comparer) >= 0;

        /// <summary>
        /// Determines if this instance contains any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool ContainsAny(ReadOnlySpan<char> values, StringComparison comparison)
            => source.Length > 0
            && source.IndexOfAny(values, comparison) >= 0;

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance starts with any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public bool StartsWithAny(ReadOnlySpan<char> values)
            => source.Length > 0
            && source.IndexOfAny(values) == 0;

        /// <summary>
        /// Determines if this instance starts with any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool StartsWithAny(ReadOnlySpan<char> values, bool ignoreCase)
            => source.Length > 0
            && source.IndexOfAny(values, ignoreCase) == 0;

        /// <summary>
        /// Determines if this instance starts with any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWithAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.IndexOfAny(values, comparer) == 0;

        /// <summary>
        /// Determines if this instance starts with any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool StartsWithAny(ReadOnlySpan<char> values, StringComparison comparison)
            => source.Length > 0
            && source.IndexOfAny(values, comparison) == 0;

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance ends with any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public bool EndsWithAny(ReadOnlySpan<char> values)
            => source.Length > 0
            && source.LastIndexOfAny(values) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool EndsWithAny(ReadOnlySpan<char> values, bool ignoreCase)
            => source.Length > 0
            && source.LastIndexOfAny(values, ignoreCase) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWithAny(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.LastIndexOfAny(values, comparer) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool EndsWithAny(ReadOnlySpan<char> values, StringComparison comparison)
            => source.Length > 0
            && source.LastIndexOfAny(values, comparison) == source.Length - 1;

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading ocurrences of blank-alike characters.
        /// </summary>
        /// <returns></returns>
        public StringBuilder TrimStart() => source.TrimStartAny(string.BLANKS);

        /// <summary>
        /// Removes from this instance all trailing ocurrences of blank-alike characters.
        /// </summary>
        /// <returns></returns>
        public StringBuilder TrimEnd() => source.TrimEndAny(string.BLANKS);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of blank-alike characters.
        /// </summary>
        /// <returns></returns>
        public StringBuilder Trim() => source.TrimAny(string.BLANKS);

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public StringBuilder TrimStartAny(
            ReadOnlySpan<char> values) => source.TrimStartAny(values, ignoreCase: false);

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimStartAny(
            ReadOnlySpan<char> values, bool ignoreCase)
            => source.TrimStartAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimStartAny(
            ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            while (source.Length > 0)
            {
                var item = source[0];
                var match = false;

                foreach (var value in values) if (comparer.Equals(value, item))
                {
                    source.Remove(0, 1);
                    match = true;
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
        public StringBuilder TrimStartAny(
            ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
            => source.TrimStartAny(values, char.CharEquality(comparer));

        /// <summary>
        /// Removes from this instance all leading ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimStartAny(
            ReadOnlySpan<char> values, StringComparison comparison)
            => source.TrimStartAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public StringBuilder TrimEndAny(
            ReadOnlySpan<char> values) => source.TrimEndAny(values, ignoreCase: false);

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimEndAny(
            ReadOnlySpan<char> values, bool ignoreCase)
            => source.TrimEndAny(values, char.CharEquality(ignoreCase));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimEndAny(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            while (source.Length > 0)
            {
                var item = source[^1];
                var match = false;

                foreach (var value in values) if (comparer.Equals(value, item))
                {
                    source.Length--;
                    match = true;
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
        public StringBuilder TrimEndAny(
            ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
            => source.TrimEndAny(values, char.CharEquality(comparer));

        /// <summary>
        /// Removes from this instance all trailing ocurrences of any of the given values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimEndAny(
            ReadOnlySpan<char> values, StringComparison comparison)
            => source.TrimEndAny(values, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public StringBuilder TrimAny(
            ReadOnlySpan<char> values) => source.TrimStartAny(values).TrimEndAny(values);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public StringBuilder TrimAny(
            ReadOnlySpan<char> values, bool ignoreCase)
            => source.TrimStartAny(values, ignoreCase).TrimEndAny(values, ignoreCase);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimAny(
            ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.TrimStartAny(values, comparer).TrimEndAny(values, comparer);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public StringBuilder TrimAny(
            ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
            => source.TrimStartAny(values, comparer).TrimEndAny(values, comparer);

        /// <summary>
        /// Removes from this instance all leading and trailing ocurrences of any of the given
        /// values.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public StringBuilder TrimAny(
            ReadOnlySpan<char> values, StringComparison comparison)
            => source.TrimStartAny(values, comparison).TrimEndAny(values, comparison);

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of a value that is not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public int IndexOfAnyExcept(ReadOnlySpan<char> values)
            => source.IndexOfAnyExcept(values, ignoreCase: false);

        /// <summary>
        /// Returns the index of the first ocurrence of a value that is not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int IndexOfAnyExcept(ReadOnlySpan<char> values, bool ignoreCase)
        {
            var comparer = char.CharEquality(ignoreCase);
            return source.IndexOfAnyExcept(values, comparer);
        }

        /// <summary>
        /// Returns the index of the first ocurrence of a value that is not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            for (int i = 0; i < source.Length; i++)
            {
                var item = source[i];
                var match = false;

                foreach (var value in values) if (comparer.Equals(item, value))
                {
                    match = true;
                    break;
                }
                if (!match) return i;
            }
            return -1;
        }

        /// <summary>
        /// Returns the index of the first ocurrence of a value that is not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
        {
            var xcomparer = char.CharEquality(comparer);
            return source.IndexOfAnyExcept(values, xcomparer);
        }

        /// <summary>
        /// Returns the index of the first ocurrence of a value that is not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int IndexOfAnyExcept(ReadOnlySpan<char> values, StringComparison comparison)
        {
            var comparer = char.CharEquality(comparison);
            return source.IndexOfAnyExcept(values, comparer);
        }

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the last ocurrence of a value that is not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public int LastIndexOfAnyExcept(ReadOnlySpan<char> values)
            => source.LastIndexOfAnyExcept(values, ignoreCase: false);

        /// <summary>
        /// Returns the index of the last ocurrence of a value that is not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int LastIndexOfAnyExcept(ReadOnlySpan<char> values, bool ignoreCase)
        {
            var comparer = char.CharEquality(ignoreCase);
            return source.LastIndexOfAnyExcept(values, comparer);
        }

        /// <summary>
        /// Returns the index of the last ocurrence of a value that is not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            for (int i = source.Length - 1; i >= 0; i--)
            {
                var item = source[i];
                var match = false;

                foreach (var value in values) if (comparer.Equals(item, value))
                {
                    match = true;
                    break;
                }
                if (!match) return i;
            }
            return -1;
        }

        /// <summary>
        /// Returns the index of the last ocurrence of a value that is not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
        {
            var xcomparer = char.CharEquality(comparer);
            return source.LastIndexOfAnyExcept(values, xcomparer);
        }

        /// <summary>
        /// Returns the index of the last ocurrence of a value that is not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public int LastIndexOfAnyExcept(ReadOnlySpan<char> values, StringComparison comparison)
        {
            var comparer = char.CharEquality(comparison);
            return source.LastIndexOfAnyExcept(values, comparer);
        }

        // ------------------------------------------------

        /// <summary>
        /// Returns the indexes of values that are not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public List<int> IndexesOfAnyExcept(ReadOnlySpan<char> values)
            => source.IndexesOfAnyExcept(values, ignoreCase: false);

        /// <summary>
        /// Returns the indexes of values that are not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public List<int> IndexesOfAnyExcept(ReadOnlySpan<char> values, bool ignoreCase)
        {
            var comparer = char.CharEquality(ignoreCase);
            return source.IndexesOfAnyExcept(values, comparer);
        }

        /// <summary>
        /// Returns the indexes of values that are not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            List<int> nums = [];
            for (int i = 0; i < source.Length; i++)
            {
                var item = source[i];
                var match = false;

                foreach (var value in values) if (comparer.Equals(item, value))
                {
                    match = true;
                    break;
                }
                if (!match) nums.Add(i);
            }
            return nums;
        }

        /// <summary>
        /// Returns the indexes of values that are not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public List<int> IndexesOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
        {
            var temp = char.CharEquality(comparer);
            return source.IndexesOfAnyExcept(values, temp);
        }

        /// <summary>
        /// Returns the indexes of values that are not any of the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public List<int> IndexesOfAnyExcept(ReadOnlySpan<char> values, StringComparison comparison)
        {
            var temp = char.CharEquality(comparison);
            return source.IndexesOfAnyExcept(values, temp);
        }

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance contains any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public bool ContainsAnyExcept(ReadOnlySpan<char> values)
            => source.Length > 0
            && source.IndexOfAnyExcept(values) >= 0;

        /// <summary>
        /// Determines if this instance contains any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool ContainsAnyExcept(ReadOnlySpan<char> values, bool ignoreCase)
            => source.Length > 0
            && source.IndexOfAnyExcept(values, ignoreCase) >= 0;

        /// <summary>
        /// Determines if this instance contains any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool ContainsAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.IndexOfAnyExcept(values, comparer) >= 0;

        /// <summary>
        /// Determines if this instance contains any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool ContainsAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.IndexOfAnyExcept(values, comparer) >= 0;

        /// <summary>
        /// Determines if this instance contains any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool ContainsAnyExcept(ReadOnlySpan<char> values, StringComparison comparison)
            => source.Length > 0
            && source.IndexOfAnyExcept(values, comparison) >= 0;

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance starts with any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public bool StartsWithAnyExcept(ReadOnlySpan<char> values)
            => source.Length > 0
            && source.IndexOfAnyExcept(values) == 0;

        /// <summary>
        /// Determines if this instance starts with any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool StartsWithAnyExcept(ReadOnlySpan<char> values, bool ignoreCase)
            => source.Length > 0
            && source.IndexOfAnyExcept(values, ignoreCase) == 0;

        /// <summary>
        /// Determines if this instance starts with any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWithAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.IndexOfAnyExcept(values, comparer) == 0;

        /// <summary>
        /// Determines if this instance starts with any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool StartsWithAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.IndexOfAnyExcept(values, comparer) == 0;

        /// <summary>
        /// Determines if this instance starts with any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool StartsWithAnyExcept(ReadOnlySpan<char> values, StringComparison comparison)
            => source.Length > 0
            && source.IndexOfAnyExcept(values, comparison) == 0;

        // ------------------------------------------------

        /// <summary>
        /// Determines if this instance ends with any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public bool EndsWithAnyExcept(ReadOnlySpan<char> values)
            => source.Length > 0
            && source.LastIndexOfAnyExcept(values) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool EndsWithAnyExcept(ReadOnlySpan<char> values, bool ignoreCase)
            => source.Length > 0
            && source.LastIndexOfAnyExcept(values, ignoreCase) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWithAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char> comparer)
            => source.Length > 0
            && source.LastIndexOfAnyExcept(values, comparer) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool EndsWithAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<string> comparer)
            => source.Length > 0
            && source.LastIndexOfAnyExcept(values, comparer) == source.Length - 1;

        /// <summary>
        /// Determines if this instance ends with any value except the given ones.
        /// </summary>
        /// <param name="values"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool EndsWithAnyExcept(ReadOnlySpan<char> values, StringComparison comparison)
            => source.Length > 0
            && source.LastIndexOfAnyExcept(values, comparison) == source.Length - 1;
    }
}