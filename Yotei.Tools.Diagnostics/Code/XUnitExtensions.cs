using Xunit.Sdk;
using StringSpan = System.ReadOnlySpan<char>;

#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static class XUnitExtensions
{
    extension(Assert)
    {
        /// <summary>
        /// Throws an exception if the specified value is not zero.
        /// </summary>
        /// <param name="value"></param>
        public static void IsZero(int value)
            => ArgumentOutOfRangeException.ThrowIfNotEqual(value, 0);

        /// <summary>
        /// Throws an exception if the specified value is not positive.
        /// </summary>
        /// <param name="value"></param>
        public static void IsPositive(int value)
            => ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(value, 0);

        /// <summary>
        /// Throws an exception if the specified value is not positive or zero..
        /// </summary>
        /// <param name="value"></param>
        public static void IsPositiveOrCero(int value)
            => ArgumentOutOfRangeException.ThrowIfLessThan(value, 0);

        /// <summary>
        /// Throws an exception if the specified value is not negative.
        /// </summary>
        /// <param name="value"></param>
        public static void IsNegative(int value)
            => ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(value, 0);

        /// <summary>
        /// Throws an exception if the specified value is not negative or zero.
        /// </summary>
        /// <param name="value"></param>
        public static void IsNegativeOrCero(int value)
            => ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 0);

        // ------------------------------------------------

        /// <summary>
        /// Throws an exception if the given sequences have not the same contents.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="expected"></param>
        /// <param name="value"></param>
        public static void SameSequence<T>(
            ReadOnlySpan<T> expected, ReadOnlySpan<T> value) where T : IEquatable<T>
        {
            var comparer = EqualityComparer<T>.Default;
            SameSequence(expected, value, comparer);
        }

        /// <summary>
        /// Determines whether two sequences contain the same elements.
        /// </summary>
        /// <typeparam name="T">The type of elements in the sequences.</typeparam>
        /// <param name="expected">The sequence expected to match.</param>
        /// <param name="range">The sequence to compare with the expected sequence.</param>
        /// <param name="comparer">The comparer used to compare elements.</param>
        /// <exception cref="ArgumentException">Thrown when the sequences do not contain the same elements.</exception>
        public static void SameSequence<T>(
            ReadOnlySpan<T> expected, ReadOnlySpan<T> range, IEqualityComparer<T> comparer)
        {
            var same = expected.Length == range.Length;
            if (same) for (int i = 0; i < expected.Length; i++)
            {
                if (!comparer.Equals(expected[i], range[i]))
                {
                    same = false;
                    break;
                }
            }

            if (!same) throw new ArgumentException("Sequences have not the same contents.");
        }

        // ------------------------------------------------

        /// <summary>
        /// Throws an exception if the given sequences have not the same contents.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="expected"></param>
        /// <param name="value"></param>
        public static void SameSequence<T>(
            IEnumerable<T> expected, IEnumerable<T> value) where T : IEquatable<T>
        {
            var comparer = EqualityComparer<T>.Default;
            SameSequence(expected, value, comparer);
        }

        /// <summary>
        /// Determines whether two sequences contain the same elements.
        /// </summary>
        /// <typeparam name="T">The type of elements in the sequences.</typeparam>
        /// <param name="expected">The sequence expected to match.</param>
        /// <param name="range">The sequence to compare with the expected sequence.</param>
        /// <param name="comparer">The comparer used to compare elements.</param>
        /// <exception cref="ArgumentException">Thrown when the sequences do not contain the same elements.</exception>
        public static void SameSequence<T>(
            IEnumerable<T> expected, IEnumerable<T> range, IEqualityComparer<T> comparer)
        {
            var same = expected.SequenceEqual(range, comparer);
            if (!same) throw new ArgumentException("Sequences have not the same contents.");
        }
    }
}