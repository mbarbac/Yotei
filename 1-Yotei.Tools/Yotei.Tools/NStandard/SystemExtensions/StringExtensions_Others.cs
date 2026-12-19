#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static partial class StringExtensions
{
    static readonly char[] _BLANKS = [
        // Space-alike ones...
        ' ',      //(\u0020) Standard space
        '\u00A0', //Espacio de no separación (No-Break Space / &nbsp;).
        '\u1680', //Marca de espacio Ogham.
        '\u2000', //Espacio En (En Quad).
        '\u2001', //Espacio Em (Em Quad).
        '\u2002', //Espacio En (En Space).
        '\u2003', //Espacio Em (Em Space).
        '\u2004', //Espacio de un tercio de Em (Three-Per-Em Space).
        '\u2005', //Espacio de un cuarto de Em (Four-Per-Em Space).
        '\u2006', //Espacio de un sexto de Em (Six-Per-Em Space).
        '\u2007', //Espacio de figura (Figure Space).
        '\u2008', //Espacio de puntuación (Punctuation Space).
        '\u2009', //Espacio fino (Thin Space).
        '\u200A', //Espacio ultrafino (Hair Space).
        '\u202F', //Espacio estrecho de no separación (Narrow No-Break Space).
        '\u205F', //Espacio matemático medio (Medium Mathematical Space).
        '\u3000', //Espacio ideográfico (usado en escritura CJK).
        // Control-alike ones...
        '\t',     //(\u0009) Tabulación horizontal (Character Tabulation).
        '\n',     //(\u000A) Salto de línea (Line Feed).
        '\v',     //(\u000B) Tabulación vertical (Line Tabulation).
        '\f',     //(\u000C) Avance de página (Form Feed).
        '\r',     //(\u000D) Retorno de carro (Carriage Return).
        '\u0085', // Siguiente línea (Next Line / NEL).
        // Others...
        '\u2028', //Separador de linea
        '\u2029', //Separador de párrafo
        ];

    extension(string source)
    {
        // ------------------------------------------------

        /// <summary>
        /// A non-authoritative collection of blank-alike string characters.
        /// </summary>
        public static ReadOnlySpan<char> BLANKS => _BLANKS;
        
        // ------------------------------------------------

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

        // ------------------------------------------------

        /// <summary>
        /// Wraps this string with the given head and tail characters, provided it is not null
        /// and not empty, after trimming it if such was requested.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="tail"></param>
        /// <param name="trim"></param>
        /// <returns></returns>
        public string? Wrap(
            char head, char tail, bool trim)
            => source.Wrap(head, tail, trim, ignoreCase: false);

        /// <summary>
        /// Wraps this string with the given head and tail characters, provided it is not null
        /// and not empty, after trimming it if such was requested.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="tail"></param>
        /// <param name="trim"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string? Wrap(
            char head, char tail, bool trim, bool ignoreCase)
            => source.Wrap(head, tail, trim, char.CharEquality(ignoreCase));

        /// <summary>
        /// Wraps this string with the given head and tail characters, provided it is not null
        /// and not empty, after trimming it if such was requested.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="tail"></param>
        /// <param name="trim"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string? Wrap(char head, char tail, bool trim, IEqualityComparer<char> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            if (source is not null)
            {
                var span = source.AsSpan();

                if (trim) span = span.Trim();

                if (span.Length > 0 &&
                    !comparer.Equals(head, source[0]) &&
                    !comparer.Equals(tail, source[^1]))
                {
                    var temp = span.Length == source.Length ? source : span.ToString();
                    return $"{head}{temp}{tail}";
                }

                if (span.Length != source.Length) return span.ToString();
            }
            return source;
        }

        /// <summary>
        /// Wraps this string with the given head and tail characters, provided it is not null
        /// and not empty, after trimming it if such was requested.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="tail"></param>
        /// <param name="trim"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string? Wrap(
            char head, char tail, bool trim, IEqualityComparer<string> comparer)
            => source.Wrap(head, tail, trim, char.CharEquality(comparer));

        /// <summary>
        /// Wraps this string with the given head and tail characters, provided it is not null
        /// and not empty, after trimming it if such was requested.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="tail"></param>
        /// <param name="trim"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public string? Wrap(
            char head, char tail, bool trim, StringComparison comparison)
            => source.Wrap(head, tail, trim, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Wraps this string with the given character, provided it is not null and not empty,
        /// after trimming it if such was requested.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="trim"></param>
        /// <returns></returns>
        public string? Wrap(char head, bool trim) => source.Wrap(head, trim, ignoreCase: false);

        /// <summary>
        /// Wraps this string with the given character, provided it is not null and not empty,
        /// after trimming it if such was requested.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="trim"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string? Wrap(char head, bool trim, bool ignoreCase)
            => source.Wrap(head, trim, char.CharEquality(ignoreCase));

        /// <summary>
        /// Wraps this string with the given character, provided it is not null and not empty,
        /// after trimming it if such was requested.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="trim"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string? Wrap(char head, bool trim, IEqualityComparer<char> comparer)
            => source.Wrap(head, head, trim, comparer);

        /// <summary>
        /// Wraps this string with the given character, provided it is not null and not empty,
        /// after trimming it if such was requested.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="trim"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string? Wrap(
            char head, bool trim, IEqualityComparer<string> comparer)
            => source.Wrap(head, trim, char.CharEquality(comparer));

        /// <summary>
        /// Wraps this string with the given character, provided it is not null and not empty,
        /// after trimming it if such was requested.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="trim"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public string? Wrap(
            char head, bool trim, StringComparison comparison)
            => source.Wrap(head, trim, char.CharEquality(comparison));

        // ------------------------------------------------

        /// <summary>
        /// Removes from this string the given head and tail characters, provided it is not null
        /// and not empty, after trimming it if such was requested. Unless otherwise requested,
        /// trimming and removing is performed recursively.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="tail"></param>
        /// <param name="trim"></param>
        /// <param name="recursive"></param>
        /// <returns></returns>
        public string? UnWrap(
            char head, char tail, bool trim, bool recursive = true)
            => source.UnWrap(head, tail, trim, ignoreCase: false, recursive: recursive);

        /// <summary>
        /// Removes from this string the given head and tail characters, provided it is not null
        /// and not empty, after trimming it if such was requested. Unless otherwise requested,
        /// trimming and removing is performed recursively.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="tail"></param>
        /// <param name="trim"></param>
        /// <param name="ignoreCase"></param>
        /// <param name="recursive"></param>
        /// <returns></returns>
        public string? UnWrap(
            char head, char tail, bool trim, bool ignoreCase, bool recursive = true)
            => source.UnWrap(head, tail, trim, char.CharEquality(ignoreCase), recursive);

        /// <summary>
        /// Removes from this string the given head and tail characters, provided it is not null
        /// and not empty, after trimming it if such was requested. Unless otherwise requested,
        /// trimming and removing is performed recursively.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="tail"></param>
        /// <param name="trim"></param>
        /// <param name="comparer"></param>
        /// <param name="recursive"></param>
        /// <returns></returns>
        public string? UnWrap(
            char head, char tail, bool trim, IEqualityComparer<char> comparer, bool recursive = true)
        {
            ArgumentNullException.ThrowIfNull(comparer);

            if (source is not null)
            {
                var span = source.AsSpan(); while (true)
                {
                    if (trim) span = span.Trim();
                    if (span.Length < 2) break;
                    if (!comparer.Equals(head, span[0]) ||
                        !comparer.Equals(tail, span[^1])) break;

                    span = span[1..^1];
                    if (!recursive) break;
                }

                if (span.Length != source.Length) return span.ToString();
            }
            return source;
        }

        /// <summary>
        /// Removes from this string the given head and tail characters, provided it is not null
        /// and not empty, after trimming it if such was requested. Unless otherwise requested,
        /// trimming and removing is performed recursively.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="tail"></param>
        /// <param name="trim"></param>
        /// <param name="comparer"></param>
        /// <param name="recursive"></param>
        /// <returns></returns>
        public string? UnWrap(
            char head, char tail, bool trim, IEqualityComparer<string> comparer, bool recursive = true)
            => source.UnWrap(head, tail, trim, char.CharEquality(comparer), recursive);

        /// <summary>
        /// Removes from this string the given head and tail characters, provided it is not null
        /// and not empty, after trimming it if such was requested. Unless otherwise requested,
        /// trimming and removing is performed recursively.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="tail"></param>
        /// <param name="trim"></param>
        /// <param name="comparison"></param>
        /// <param name="recursive"></param>
        /// <returns></returns>
        public string? UnWrap(
            char head, char tail, bool trim, StringComparison comparison, bool recursive = true)
            => source.UnWrap(head, tail, trim, char.CharEquality(comparison), recursive);

        // ------------------------------------------------

        /// <summary>
        /// Removes from this string the given head and tail character, provided it is not null
        /// and not empty, after trimming it if such was requested. Unless otherwise requested,
        /// trimming and removing is performed recursively.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="trim"></param>
        /// <param name="recursive"></param>
        /// <returns></returns>
        public string? UnWrap(char head, bool trim, bool recursive = true)
            => source.UnWrap(head, trim, ignoreCase: false, recursive: recursive);

        /// <summary>
        /// Removes from this string the given head and tail character, provided it is not null
        /// and not empty, after trimming it if such was requested. Unless otherwise requested,
        /// trimming and removing is performed recursively.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="trim"></param>
        /// <param name="ignoreCase"></param>
        /// <param name="recursive"></param>
        /// <returns></returns>
        public string? UnWrap(
            char head, bool trim, bool ignoreCase, bool recursive = true)
            => source.UnWrap(head, trim, char.CharEquality(ignoreCase), recursive);

        /// <summary>
        /// Removes from this string the given head and tail character, provided it is not null
        /// and not empty, after trimming it if such was requested. Unless otherwise requested,
        /// trimming and removing is performed recursively.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="trim"></param>
        /// <param name="comparer"></param>
        /// <param name="recursive"></param>
        /// <returns></returns>
        public string? UnWrap(
            char head, bool trim, IEqualityComparer<char> comparer, bool recursive = true)
            => source.UnWrap(head, head, trim, comparer, recursive);

        /// <summary>
        /// Removes from this string the given head and tail character, provided it is not null
        /// and not empty, after trimming it if such was requested. Unless otherwise requested,
        /// trimming and removing is performed recursively.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="trim"></param>
        /// <param name="comparer"></param>
        /// <param name="recursive"></param>
        /// <returns></returns>
        public string? UnWrap(
            char head, bool trim, IEqualityComparer<string> comparer, bool recursive = true)
            => source.UnWrap(head, trim, char.CharEquality(comparer), recursive);

        /// <summary>
        /// Removes from this string the given head and tail character, provided it is not null
        /// and not empty, after trimming it if such was requested. Unless otherwise requested,
        /// trimming and removing is performed recursively.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="trim"></param>
        /// <param name="comparison"></param>
        /// <param name="recursive"></param>
        /// <returns></returns>
        public string? UnWrap(
            char head, bool trim, StringComparison comparison, bool recursive = true)
            => source.UnWrap(head, trim, char.CharEquality(comparison), recursive);
    }
}