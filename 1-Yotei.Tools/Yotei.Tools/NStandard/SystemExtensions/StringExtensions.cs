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

    extension(string)
    {
        /// <summary>
        /// A non-authoritative collection of blank-alike string characters.
        /// </summary>
        public static ReadOnlySpan<char> BLANKS => _BLANKS;
    }


    // ----------------------------------------------------

    /// <summary>
    /// A collection of string blank-alike characters.
    /// </summary>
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
}