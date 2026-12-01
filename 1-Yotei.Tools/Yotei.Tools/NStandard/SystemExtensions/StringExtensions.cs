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
        /// Returns a new string with all the diacritic marks removed.
        /// </summary>
        /// <returns></returns>
        public string RemoveDiacritics()
        {
            source = source.Normalize(NormalizationForm.FormD);

            var sb = new StringBuilder(); foreach (var c in source)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(c);
                if (uc != UnicodeCategory.NonSpacingMark) sb.Append(c);
            }
            return sb.ToString();
        }

        // ------------------------------------------------

        /// <summary>
        /// Returns a new string builder based upon the contents of this one.
        /// </summary>
        /// <returns></returns>
        public StringBuilder ToBuilder() => new(source);
    }

    extension(string? source)
    {
        // ------------------------------------------------

        /// <summary>
        /// Returns null if this instance is null or empty, after having been trimmed, if such
        /// was requested. Otherwise returns the trimmed or the original one.
        /// </summary>
        /// <param name="trim"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string? NullWhenEmpty(bool trim)
        {
            if (source != null && trim) source = source.Trim();
            return string.IsNullOrEmpty(source) ? null : source;
        }

        /// <summary>
        /// Guarantees that the returned string is not null and not empty, after having trimmed
        /// this instance if such is requested.
        /// </summary>
        /// <param name="trim"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        /// <exception cref="EmptyException"></exception>
        public string NotNullNotEmpty(
            bool trim,
            [CallerArgumentExpression(nameof(source))] string? name = null)
        {
            ArgumentNullException.ThrowIfNull(source);

            source = source.NullWhenEmpty(trim);
            return source is null ? throw new EmptyException(name!) : source;
        }
    }
}