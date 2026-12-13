#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static partial class StringExtensions
{
    extension(string)
    {
        /// <summary>
        /// A non-authoritative collection of blank-alike string characters.
        /// </summary>
        public static ReadOnlySpan<char> BLANKS => _BLANKS;

        // ------------------------------------------------

        /// <summary>
        /// Returns an integer that determines the relative order of this instance with respect
        /// to the other given one:
        /// <br/>- Less than zero: this instance preceeds the other one.
        /// <br/>- Zero: this instance appears at the same position as the other one.
        /// <br/>- Greater than zero: this instance follows the other one.
        /// </summary>
        /// <param name="source"></param>
        /// <param name="target"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public static int Compare(string source, string target, IComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(target);
            ArgumentNullException.ThrowIfNull(comparer);

            return comparer.Compare(source, target);
        }
    }

    // ----------------------------------------------------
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

    extension(string source)
    {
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

        // ------------------------------------------------

        /// <summary>
        /// Returns a new string builder based upon the contents of this one.
        /// </summary>
        /// <returns></returns>
        public StringBuilder ToBuilder() => new(source);

        // ------------------------------------------------

        /// <summary>
        /// Determines whether this string is equal to the other given one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public bool Equals(string other, bool ignoreCase)
            => source.SequenceEqual(other, char.CharEquality(ignoreCase));

        /// <summary>
        /// Determines whether this string is equal to the other given one.
        /// </summary>
        /// <param name="other"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public bool Equals(string other, IEqualityComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return comparer.Equals(source, other);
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
        /// <returns></returns>
        public int Compare(string other) => string.Compare(source, other, ignoreCase: false);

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
        public int Compare(
            string other, bool ignoreCase) => string.Compare(source, other, ignoreCase);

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
        public int Compare(
            string other, StringComparison comparison) => string.Compare(source, other, comparison);

        // ------------------------------------------------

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
        public int CompareTo(string other, IComparer<string> comparer)
        {
            ArgumentNullException.ThrowIfNull(comparer);
            return comparer.Compare(source, other);
        }

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the first ocurrence of the given value, or -1 if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int IndexOf(char value, bool ignoreCase)
            => source.IndexOf(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the first ocurrence of the given value, or -1 if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int IndexOf(char value, IEqualityComparer<string> comparer)
            => source.IndexOf(value, char.CharEquality(comparer));

        // ------------------------------------------------

        /// <summary>
        /// Returns the index of the last ocurrence of the given value, or -1 if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public int LastIndexOf(char value, bool ignoreCase)
            => source.LastIndexOf(value, char.CharEquality(ignoreCase));

        /// <summary>
        /// Returns the index of the last ocurrence of the given value, or -1 if any.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int LastIndexOf(char value, IEqualityComparer<string> comparer)
            => source.LastIndexOf(value, char.CharEquality(comparer));

        /// <summary>
        /// Returns the index of the last ocurrence of the given value, or -1 if any.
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
        /// Returns a new instance where all leading ocurrences of the given value have been
        /// removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string TrimStart(
            char value, bool ignoreCase)
            => source.ToBuilder().TrimStart(value, ignoreCase).ToString();

        /// <summary>
        /// Returns a new instance where all leading ocurrences of the given value have been
        /// removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimStart(
            char value, IEqualityComparer<string> comparer)
            => source.ToBuilder().TrimStart(value, comparer).ToString();

        /// <summary>
        /// Returns a new instance where all leading ocurrences of the given value have been
        /// removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison "></param>
        /// <returns></returns>
        public string TrimStart(
            char value, StringComparison comparison)
            => source.ToBuilder().TrimStart(value, comparison).ToString();

        // ------------------------------------------------

        /// <summary>
        /// Returns a new instance where all trailing ocurrences of the given value have been
        /// removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string TrimEnd(
            char value, bool ignoreCase)
            => source.ToBuilder().TrimEnd(value, ignoreCase).ToString();

        /// <summary>
        /// Returns a new instance where all trailing ocurrences of the given value have been
        /// removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string TrimEnd(
            char value, IEqualityComparer<string> comparer)
            => source.ToBuilder().TrimEnd(value, comparer).ToString();

        /// <summary>
        /// Returns a new instance where all trailing ocurrences of the given value have been
        /// removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison "></param>
        /// <returns></returns>
        public string TrimEnd(
            char value, StringComparison comparison)
            => source.ToBuilder().TrimEnd(value, comparison).ToString();

        // ------------------------------------------------

        /// <summary>
        /// Returns a new instance where all leading and trailing ocurrences of the given value
        /// have been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string Trim(
            char value, bool ignoreCase)
            => source.ToBuilder().Trim(value, ignoreCase).ToString();

        /// <summary>
        /// Returns a new instance where all leading and trailing ocurrences of the given value
        /// have been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string Trim(
            char value, IEqualityComparer<string> comparer)
            => source.ToBuilder().Trim(value, comparer).ToString();

        /// <summary>
        /// Returns a new instance where all leading and trailing ocurrences of the given value
        /// have been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison "></param>
        /// <returns></returns>
        public string Trim(
            char value, StringComparison comparison)
            => source.ToBuilder().Trim(value, comparison).ToString();

        // ------------------------------------------------

        /// <summary>
        /// Returns a new instance where the given value has been added to its end.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Add(char value) => source.ToBuilder().Append(value).ToString();

        /// <summary>
        /// Returns a new instance where the given value has been inserted into it at the given
        /// index.
        /// </summary>
        /// <param name="index"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Insert(int index, char value)
            => source.ToBuilder().Insert(index, value).ToString();

        // ------------------------------------------------

        /// <summary>
        /// Returns a new instance where the first ocurrence of the given value has been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string RemoveFirst(
            char value) => source.ToBuilder().Remove(value).ToString();

        /// <summary>
        /// Returns a new instance where the first ocurrence of the given value has been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string RemoveFirst(
            char value, bool ignoreCase)
            => source.ToBuilder().Remove(value, ignoreCase).ToString();

        /// <summary>
        /// Returns a new instance where the first ocurrence of the given value has been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string RemoveFirst(
            char value, IEqualityComparer<char> comparer)
            => source.ToBuilder().Remove(value, comparer).ToString();

        /// <summary>
        /// Returns a new instance where the first ocurrence of the given value has been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string RemoveFirst(
            char value, IEqualityComparer<string> comparer)
            => source.ToBuilder().Remove(value, comparer).ToString();

        /// <summary>
        /// Returns a new instance where the first ocurrence of the given value has been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public string RemoveFirst(
            char value, StringComparison comparison)
            => source.ToBuilder().Remove(value, comparison).ToString();

        // ------------------------------------------------

        /// <summary>
        /// Returns a new instance where the last ocurrece of the given value has been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string RemoveLast(
            char value) => source.ToBuilder().RemoveLast(value).ToString();

        /// <summary>
        /// Returns a new instance where the last ocurrece of the given value has been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string RemoveLast(
            char value, bool ignoreCase)
            => source.ToBuilder().RemoveLast(value, ignoreCase).ToString();

        /// <summary>
        /// Returns a new instance where the last ocurrece of the given value has been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string RemoveLast(
            char value, IEqualityComparer<char> comparer)
            => source.ToBuilder().RemoveLast(value, comparer).ToString();

        /// <summary>
        /// Returns a new instance where the last ocurrece of the given value has been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string RemoveLast(
            char value, IEqualityComparer<string> comparer)
            => source.ToBuilder().RemoveLast(value, comparer).ToString();

        /// <summary>
        /// Returns a new instance where the last ocurrece of the given value has been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public string RemoveLast(
            char value, StringComparison comparison)
            => source.ToBuilder().RemoveLast(value, comparison).ToString();

        // ------------------------------------------------

        /// <summary>
        /// Returns a new instance where all ocurrences of the given value have been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string RemoveAll(
            char value) => source.ToBuilder().RemoveAll(value).ToString();

        /// <summary>
        /// Returns a new instance where all ocurrences of the given value have been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public string RemoveAll(
            char value, bool ignoreCase)
            => source.ToBuilder().RemoveAll(value, ignoreCase).ToString();

        /// <summary>
        /// Returns a new instance where all ocurrences of the given value have been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string RemoveAll(
            char value, IEqualityComparer<char> comparer)
            => source.ToBuilder().RemoveAll(value, comparer).ToString();

        /// <summary>
        /// Returns a new instance where all ocurrences of the given value have been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public string RemoveAll(
            char value, IEqualityComparer<string> comparer)
            => source.ToBuilder().RemoveAll(value, comparer).ToString();

        /// <summary>
        /// Returns a new instance where all ocurrences of the given value have been removed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public string RemoveAll(
            char value, StringComparison comparison)
            => source.ToBuilder().RemoveAll(value, comparison).ToString();
    }
}