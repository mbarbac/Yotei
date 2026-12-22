#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public partial class Test_StringBuilderExtensions
{
    [Fact]
    public static void Test_SequenceEqual_Range_Span()
    {
        var source = new StringBuilder();
        var values = "".AsSpan();
        Assert.True(source.Equals(values));
        Assert.True(source.Equals(values, ignoreCase: true));
        Assert.True(source.Equals(values, char.CharEquality()));
        Assert.True(source.Equals(values, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(values, StringComparison.OrdinalIgnoreCase));

        source = new("ABC");
        values = "ABC".AsSpan();
        Assert.True(source.Equals(values));
        Assert.True(source.Equals(values, ignoreCase: true));
        Assert.True(source.Equals(values, char.CharEquality()));
        Assert.True(source.Equals(values, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(values, StringComparison.OrdinalIgnoreCase));

        source = new("abc");
        values = "ABC".AsSpan();
        Assert.False(source.Equals(values));
        Assert.True(source.Equals(values, ignoreCase: true));
        Assert.False(source.Equals(values, char.CharEquality()));
        Assert.True(source.Equals(values, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_SequenceCompareTo_Range_Span()
    {
        /* Note: the way string comparison behave is not just by comparing the char value, but
         * their lexical sort order. Hence way some of the results below may sound inconsistent
         * at first sight.
         */

        var source = new StringBuilder();
        var values = "".AsSpan();
        Assert.IsZero(source.Compare(values));
        Assert.IsZero(source.Compare(values, ignoreCase: true));
        Assert.IsZero(source.Compare(values, char.CharComparer()));
        Assert.IsZero(source.Compare(values, StringComparer.OrdinalIgnoreCase));
        Assert.IsZero(source.Compare(values, StringComparison.OrdinalIgnoreCase));

        source = new("ABC");
        values = "ABC".AsSpan();
        Assert.IsZero(source.Compare(values));
        Assert.IsZero(source.Compare(values, ignoreCase: true));
        Assert.IsZero(source.Compare(values, char.CharComparer()));
        Assert.IsZero(source.Compare(values, StringComparer.OrdinalIgnoreCase));
        Assert.IsZero(source.Compare(values, StringComparison.OrdinalIgnoreCase));

        source = new("abc");
        values = "ABC".AsSpan();
        Assert.IsNegative(source.Compare(values));
        Assert.IsZero(source.Compare(values, ignoreCase: true));
        Assert.IsPositive(source.Compare(values, char.CharComparer()));
        Assert.IsZero(source.Compare(values, StringComparer.OrdinalIgnoreCase));
        Assert.IsZero(source.Compare(values, StringComparison.OrdinalIgnoreCase));

        Assert.IsNegative(source.Compare(values, ignoreCase: false));
        Assert.IsPositive(source.Compare(values, StringComparer.Ordinal));
        Assert.IsPositive(source.Compare(values, StringComparison.Ordinal));

        source = new("AB");
        values = "ABC".AsSpan();
        Assert.IsNegative(source.Compare(values));
        Assert.IsNegative(source.Compare(values, ignoreCase: true));
        Assert.IsNegative(source.Compare(values, char.CharComparer()));
        Assert.IsNegative(source.Compare(values, StringComparer.OrdinalIgnoreCase));
        Assert.IsNegative(source.Compare(values, StringComparison.OrdinalIgnoreCase));

        source = new("ABCD");
        values = "ABC".AsSpan();
        Assert.IsPositive(source.Compare(values));
        Assert.IsPositive(source.Compare(values, ignoreCase: true));
        Assert.IsPositive(source.Compare(values, char.CharComparer()));
        Assert.IsPositive(source.Compare(values, StringComparer.OrdinalIgnoreCase));
        Assert.IsPositive(source.Compare(values, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexOf_Range_Span()
    {
        var source = new StringBuilder("abc");
        var values = "XY".AsSpan();
        Assert.Equal(-1, source.IndexOf(values));
        Assert.Equal(-1, source.IndexOf(values, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(values, char.CharEquality()));
        Assert.Equal(-1, source.IndexOf(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOf(values, StringComparison.OrdinalIgnoreCase));

        source = new("x");
        Assert.Equal(-1, source.IndexOf(values));
        Assert.Equal(-1, source.IndexOf(values, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(values, char.CharEquality()));
        Assert.Equal(-1, source.IndexOf(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOf(values, StringComparison.OrdinalIgnoreCase));

        source = new("axybxyc");
        Assert.Equal(-1, source.IndexOf(values));
        Assert.Equal(1, source.IndexOf(values, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(values, char.CharEquality()));
        Assert.Equal(1, source.IndexOf(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(1, source.IndexOf(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_LastIndexOf_Range_Span()
    {
        var source = new StringBuilder("abc");
        var values = "XY".AsSpan();
        Assert.Equal(-1, source.LastIndexOf(values));
        Assert.Equal(-1, source.LastIndexOf(values, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(values, char.CharEquality()));
        Assert.Equal(-1, source.LastIndexOf(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOf(values, StringComparison.OrdinalIgnoreCase));

        source = new("x");
        Assert.Equal(-1, source.LastIndexOf(values));
        Assert.Equal(-1, source.LastIndexOf(values, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(values, char.CharEquality()));
        Assert.Equal(-1, source.LastIndexOf(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOf(values, StringComparison.OrdinalIgnoreCase));

        source = new("axybxyc");
        Assert.Equal(-1, source.LastIndexOf(values));
        Assert.Equal(4, source.LastIndexOf(values, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(values, char.CharEquality()));
        Assert.Equal(4, source.LastIndexOf(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(4, source.LastIndexOf(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_IndexesOf_Range_Span()
    {
        var source = new StringBuilder("abc");
        var values = "XY".AsSpan();
        Assert.SameSequence([], source.IndexesOf(values));
        Assert.SameSequence([], source.IndexesOf(values, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(values, char.CharEquality()));
        Assert.SameSequence([], source.IndexesOf(values, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([], source.IndexesOf(values, StringComparison.OrdinalIgnoreCase));

        source = new("x");
        Assert.SameSequence([], source.IndexesOf(values));
        Assert.SameSequence([], source.IndexesOf(values, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(values, char.CharEquality()));
        Assert.SameSequence([], source.IndexesOf(values, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([], source.IndexesOf(values, StringComparison.OrdinalIgnoreCase));

        source = new("xxxx");
        values = "XX".AsSpan();
        Assert.SameSequence([], source.IndexesOf(values));
        Assert.SameSequence([0, 2], source.IndexesOf(values, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(values, char.CharEquality()));
        Assert.SameSequence([0, 2], source.IndexesOf(values, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([0, 2], source.IndexesOf(values, StringComparison.OrdinalIgnoreCase));

        source = new("axybxyc");
        values = "XY".AsSpan();
        Assert.SameSequence([], source.IndexesOf(values));
        Assert.SameSequence([1, 4], source.IndexesOf(values, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(values, char.CharEquality()));
        Assert.SameSequence([1, 4], source.IndexesOf(values, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([1, 4], source.IndexesOf(values, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Contains_Range_Span()
    {
        var source = new StringBuilder("abc");
        var value = "XY".AsSpan();
        Assert.False(source.Contains(value));
        Assert.False(source.Contains(value, ignoreCase: true));
        Assert.False(source.Contains(value, char.CharEquality()));
        Assert.False(source.Contains(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.Contains(value, StringComparison.OrdinalIgnoreCase));

        source = new("axybxyc");
        Assert.False(source.Contains(value));
        Assert.True(source.Contains(value, ignoreCase: true));
        Assert.False(source.Contains(value, char.CharEquality()));
        Assert.True(source.Contains(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Contains(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_StartsWith_Range_Span()
    {
        var source = new StringBuilder("abc");
        var value = "XY".AsSpan();
        Assert.False(source.StartsWith(value));
        Assert.False(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.False(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));

        source = new("xyab");
        Assert.False(source.StartsWith(value));
        Assert.True(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.True(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_EndsWith_Range_Span()
    {
        var source = new StringBuilder("abc");
        var value = "XY".AsSpan();
        Assert.False(source.EndsWith(value));
        Assert.False(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.False(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));

        source = new("abx");
        Assert.False(source.EndsWith(value));
        Assert.False(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.False(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));

        source = new("abxy");
        Assert.False(source.EndsWith(value));
        Assert.True(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.True(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimRangeStart_Span()
    {
        var source = new StringBuilder();
        var value = "XY".AsSpan();
        Assert.Equal("", source.TrimStart(value).ToString());
        Assert.Equal("", source.TrimStart(value, ignoreCase: true).ToString());
        Assert.Equal("", source.TrimStart(value, char.CharEquality()).ToString());
        Assert.Equal("", source.TrimStart(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.TrimStart(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = new("ab"); Assert.Equal("ab", source.TrimStart(value).ToString());
        source = new("ab"); Assert.Equal("ab", source.TrimStart(value, ignoreCase: true).ToString());
        source = new("ab"); Assert.Equal("ab", source.TrimStart(value, char.CharEquality()).ToString());
        source = new("ab"); Assert.Equal("ab", source.TrimStart(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new("ab"); Assert.Equal("ab", source.TrimStart(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = new("xyxyabc"); Assert.Equal("xyxyabc", source.TrimStart(value).ToString());
        source = new("xyxyabc"); Assert.Equal("abc", source.TrimStart(value, ignoreCase: true).ToString());
        source = new("xyxyabc"); Assert.Equal("xyxyabc", source.TrimStart(value, char.CharEquality()).ToString());
        source = new("xyxyabc"); Assert.Equal("abc", source.TrimStart(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new("xyxyabc"); Assert.Equal("abc", source.TrimStart(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_TrimRangeEnd_Span()
    {
        var source = new StringBuilder();
        var value = "XY".AsSpan();
        Assert.Equal("", source.TrimEnd(value).ToString());
        Assert.Equal("", source.TrimEnd(value, ignoreCase: true).ToString());
        Assert.Equal("", source.TrimEnd(value, char.CharEquality()).ToString());
        Assert.Equal("", source.TrimEnd(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.TrimEnd(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = new("ab"); Assert.Equal("ab", source.TrimEnd(value).ToString());
        source = new("ab"); Assert.Equal("ab", source.TrimEnd(value, ignoreCase: true).ToString());
        source = new("ab"); Assert.Equal("ab", source.TrimEnd(value, char.CharEquality()).ToString());
        source = new("ab"); Assert.Equal("ab", source.TrimEnd(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new("ab"); Assert.Equal("ab", source.TrimEnd(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = new("abcxyxy"); Assert.Equal("abc", source.TrimEnd(value, ignoreCase: true).ToString());
        source = new("abcxyxy"); Assert.Equal("abcxyxy", source.TrimEnd(value, char.CharEquality()).ToString());
        source = new("abcxyxy"); Assert.Equal("abc", source.TrimEnd(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new("abcxyxy"); Assert.Equal("abc", source.TrimEnd(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_TrimRange_Span()
    {
        var source = new StringBuilder();
        var value = "XY".AsSpan();
        Assert.Equal("", source.Trim(value).ToString());
        Assert.Equal("", source.Trim(value, ignoreCase: true).ToString());
        Assert.Equal("", source.Trim(value, char.CharEquality()).ToString());
        Assert.Equal("", source.Trim(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.Trim(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = new("ab"); Assert.Equal("ab", source.Trim(value).ToString());
        source = new("ab"); Assert.Equal("ab", source.Trim(value, ignoreCase: true).ToString());
        source = new("ab"); Assert.Equal("ab", source.Trim(value, char.CharEquality()).ToString());
        source = new("ab"); Assert.Equal("ab", source.Trim(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new("ab"); Assert.Equal("ab", source.Trim(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = new("xyxyabcxyxy"); Assert.Equal("xyxyabcxyxy", source.Trim(value).ToString());
        source = new("xyxyabcxyxy"); Assert.Equal("abc", source.Trim(value, ignoreCase: true).ToString());
        source = new("xyxyabcxyxy"); Assert.Equal("xyxyabcxyxy", source.Trim(value, char.CharEquality()).ToString());
        source = new("xyxyabcxyxy"); Assert.Equal("abc", source.Trim(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new("xyxyabcxyxy"); Assert.Equal("abc", source.Trim(value, StringComparison.OrdinalIgnoreCase).ToString());
    }
}

// ========================================================
public partial class Test_StringBuilderExtensions
{
    [Fact]
    public static void Test_IndexOfAny_Span()
    {
        var source = new StringBuilder();
        var values = "XY".AsSpan();
        Assert.Equal(-1, source.IndexOfAny(values));
        Assert.Equal(-1, source.IndexOfAny(values, ignoreCase: true));
        Assert.Equal(-1, source.IndexOfAny(values, char.CharEquality()));
        Assert.Equal(-1, source.IndexOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOfAny(values, StringComparison.OrdinalIgnoreCase));

        source = new("axbyc");
        Assert.Equal(-1, source.IndexOfAny(values));
        Assert.Equal(1, source.IndexOfAny(values, ignoreCase: true));
        Assert.Equal(-1, source.IndexOfAny(values, char.CharEquality()));
        Assert.Equal(1, source.IndexOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(1, source.IndexOfAny(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_LastIndexOfAny_Span()
    {
        var source = new StringBuilder();
        var values = "XY".AsSpan();
        Assert.Equal(-1, source.LastIndexOfAny(values));
        Assert.Equal(-1, source.LastIndexOfAny(values, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOfAny(values, char.CharEquality()));
        Assert.Equal(-1, source.LastIndexOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOfAny(values, StringComparison.OrdinalIgnoreCase));

        source = new("axbyc");
        Assert.Equal(-1, source.LastIndexOfAny(values));
        Assert.Equal(3, source.LastIndexOfAny(values, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOfAny(values, char.CharEquality()));
        Assert.Equal(3, source.LastIndexOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(3, source.LastIndexOfAny(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_IndexesOfAny_Span()
    {
        var source = new StringBuilder();
        var values = "XY".AsSpan();
        Assert.SameSequence([], source.IndexesOfAny(values));
        Assert.SameSequence([], source.IndexesOfAny(values, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOfAny(values, char.CharEquality()));
        Assert.SameSequence([], source.IndexesOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([], source.IndexesOfAny(values, StringComparison.OrdinalIgnoreCase));

        source = new("axbyc");
        Assert.SameSequence([], source.IndexesOfAny(values));
        Assert.SameSequence([1, 3], source.IndexesOfAny(values, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOfAny(values, char.CharEquality()));
        Assert.SameSequence([1, 3], source.IndexesOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([1, 3], source.IndexesOfAny(values, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_ContainsAny_Span()
    {
        var source = new StringBuilder("abc");
        var value = "XY".AsSpan();
        Assert.False(source.ContainsAny(value));
        Assert.False(source.ContainsAny(value, ignoreCase: true));
        Assert.False(source.ContainsAny(value, char.CharEquality()));
        Assert.False(source.ContainsAny(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.ContainsAny(value, StringComparison.OrdinalIgnoreCase));

        source = new("axbyc");
        Assert.False(source.ContainsAny(value));
        Assert.True(source.ContainsAny(value, ignoreCase: true));
        Assert.False(source.ContainsAny(value, char.CharEquality()));
        Assert.True(source.ContainsAny(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.ContainsAny(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_StartsWithAny_Span()
    {
        var source = new StringBuilder("abc");
        var value = "XY".AsSpan();
        Assert.False(source.StartsWithAny(value));
        Assert.False(source.StartsWithAny(value, ignoreCase: true));
        Assert.False(source.StartsWithAny(value, char.CharEquality()));
        Assert.False(source.StartsWithAny(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.StartsWithAny(value, StringComparison.OrdinalIgnoreCase));

        source = new("yxab");
        Assert.False(source.StartsWithAny(value));
        Assert.True(source.StartsWithAny(value, ignoreCase: true));
        Assert.False(source.StartsWithAny(value, char.CharEquality()));
        Assert.True(source.StartsWithAny(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.StartsWithAny(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_EndsWithAny_Span()
    {
        var source = new StringBuilder("abc");
        var value = "XY".AsSpan();
        Assert.False(source.EndsWithAny(value));
        Assert.False(source.EndsWithAny(value, ignoreCase: true));
        Assert.False(source.EndsWithAny(value, char.CharEquality()));
        Assert.False(source.EndsWithAny(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWithAny(value, StringComparison.OrdinalIgnoreCase));

        source = new("abyx");
        Assert.False(source.EndsWithAny(value));
        Assert.True(source.EndsWithAny(value, ignoreCase: true));
        Assert.False(source.EndsWithAny(value, char.CharEquality()));
        Assert.True(source.EndsWithAny(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.EndsWithAny(value, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimStartAny_Span()
    {
        var source = new StringBuilder();
        var values = "".AsSpan();
        Assert.Equal("", source.TrimStartAny(values).ToString());
        Assert.Equal("", source.TrimStartAny(values, ignoreCase: true).ToString());
        Assert.Equal("", source.TrimStartAny(values, char.CharEquality()).ToString());
        Assert.Equal("", source.TrimStartAny(values, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.TrimStartAny(values, StringComparison.OrdinalIgnoreCase).ToString());

        values = "XY";
        source = new("yxab"); Assert.Equal("yxab", source.TrimStartAny(values).ToString());
        source = new("yxab"); Assert.Equal("ab", source.TrimStartAny(values, ignoreCase: true).ToString());
        source = new("yxab"); Assert.Equal("yxab", source.TrimStartAny(values, char.CharEquality()).ToString());
        source = new("yxab"); Assert.Equal("ab", source.TrimStartAny(values, StringComparer.OrdinalIgnoreCase).ToString());
        source = new("yxab"); Assert.Equal("ab", source.TrimStartAny(values, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_TrimEndAny_Span()
    {
        var source = new StringBuilder();
        var values = "".AsSpan();
        Assert.Equal("", source.TrimEndAny(values).ToString());
        Assert.Equal("", source.TrimEndAny(values, ignoreCase: true).ToString());
        Assert.Equal("", source.TrimEndAny(values, char.CharEquality()).ToString());
        Assert.Equal("", source.TrimEndAny(values, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.TrimEndAny(values, StringComparison.OrdinalIgnoreCase).ToString());

        values = "XY";
        source = new("abyx"); Assert.Equal("abyx", source.TrimEndAny(values).ToString());
        source = new("abyx"); Assert.Equal("ab", source.TrimEndAny(values, ignoreCase: true).ToString());
        source = new("abyx"); Assert.Equal("abyx", source.TrimEndAny(values, char.CharEquality()).ToString());
        source = new("abyx"); Assert.Equal("ab", source.TrimEndAny(values, StringComparer.OrdinalIgnoreCase).ToString());
        source = new("abyx"); Assert.Equal("ab", source.TrimEndAny(values, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_TrimAny_Span()
    {
        var source = new StringBuilder();
        var values = "".AsSpan();
        Assert.Equal("", source.TrimAny(values).ToString());
        Assert.Equal("", source.TrimAny(values, ignoreCase: true).ToString());
        Assert.Equal("", source.TrimAny(values, char.CharEquality()).ToString());
        Assert.Equal("", source.TrimAny(values, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.TrimAny(values, StringComparison.OrdinalIgnoreCase).ToString());

        values = "XY";
        source = new("yxabyx"); Assert.Equal("yxabyx", source.TrimAny(values).ToString());
        source = new("yxabyx"); Assert.Equal("ab", source.TrimAny(values, ignoreCase: true).ToString());
        source = new("yxabyx"); Assert.Equal("yxabyx", source.TrimAny(values, char.CharEquality()).ToString());
        source = new("yxabyx"); Assert.Equal("ab", source.TrimAny(values, StringComparer.OrdinalIgnoreCase).ToString());
        source = new("yxabyx"); Assert.Equal("ab", source.TrimAny(values, StringComparison.OrdinalIgnoreCase).ToString());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimStart_Blanks()
    {
        var source = new StringBuilder();
        Assert.Equal("", source.TrimStart().ToString());

        source = new StringBuilder(" \n \t abc ");
        Assert.Equal("abc ", source.TrimStart().ToString());
    }

    [Fact]
    public static void Test_TrimEnd_Blanks()
    {
        var source = new StringBuilder();
        Assert.Equal("", source.TrimEnd().ToString());

        source = new StringBuilder(" abc \n \t ");
        Assert.Equal(" abc", source.TrimEnd().ToString());
    }

    [Fact]
    public static void Test_Trim_Blanks()
    {
        var source = new StringBuilder();
        Assert.Equal("", source.Trim().ToString());

        source = new StringBuilder(" \n \t abc \n \t ");
        Assert.Equal("abc", source.Trim().ToString());
    }
}

// ========================================================
public partial class Test_StringBuilderExtensions
{
    [Fact]
    public static void Test_IndexOfAnyExcept_Span()
    {
        var source = new StringBuilder();
        var values = "".AsSpan();
        Assert.Equal(-1, source.IndexOfAnyExcept(values));
        Assert.Equal(-1, source.IndexOfAnyExcept(values, ignoreCase: true));
        Assert.Equal(-1, source.IndexOfAnyExcept(values, char.CharEquality()));
        Assert.Equal(-1, source.IndexOfAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOfAnyExcept(values, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("xyab");
        values = "XY";
        Assert.Equal(0, source.IndexOfAnyExcept(values));
        Assert.Equal(2, source.IndexOfAnyExcept(values, ignoreCase: true));
        Assert.Equal(0, source.IndexOfAnyExcept(values, char.CharEquality()));
        Assert.Equal(2, source.IndexOfAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(2, source.IndexOfAnyExcept(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_LastIndexOfAnyExcept_Span()
    {
        var source = new StringBuilder();
        var values = "".AsSpan();
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values));
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values, char.CharEquality()));
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("abxy");
        values = "XY";
        Assert.Equal(3, source.LastIndexOfAnyExcept(values));
        Assert.Equal(1, source.LastIndexOfAnyExcept(values, ignoreCase: true));
        Assert.Equal(3, source.LastIndexOfAnyExcept(values, char.CharEquality()));
        Assert.Equal(1, source.LastIndexOfAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(1, source.LastIndexOfAnyExcept(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_IndexesOfAnyExcept_Span()
    {
        var source = new StringBuilder();
        var values = "".AsSpan();
        Assert.SameSequence([], source.IndexesOfAnyExcept(values));
        Assert.SameSequence([], source.IndexesOfAnyExcept(values, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOfAnyExcept(values, char.CharEquality()));
        Assert.SameSequence([], source.IndexesOfAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([], source.IndexesOfAnyExcept(values, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("xayb");
        values = "XY";
        Assert.SameSequence([0, 1, 2, 3], source.IndexesOfAnyExcept(values));
        Assert.SameSequence([1, 3], source.IndexesOfAnyExcept(values, ignoreCase: true));
        Assert.SameSequence([0, 1, 2, 3], source.IndexesOfAnyExcept(values, char.CharEquality()));
        Assert.SameSequence([1, 3], source.IndexesOfAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([1, 3], source.IndexesOfAnyExcept(values, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_ContainsAnyExcept_Span()
    {
        var source = new StringBuilder();
        var values = "".AsSpan();
        Assert.False(source.ContainsAnyExcept(values));
        Assert.False(source.ContainsAnyExcept(values, ignoreCase: true));
        Assert.False(source.ContainsAnyExcept(values, char.CharEquality()));
        Assert.False(source.ContainsAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.ContainsAnyExcept(values, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("xyxy");
        values = "XY";
        Assert.True(source.ContainsAnyExcept(values));
        Assert.False(source.ContainsAnyExcept(values, ignoreCase: true));
        Assert.True(source.ContainsAnyExcept(values, char.CharEquality()));
        Assert.False(source.ContainsAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.ContainsAnyExcept(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_StartsWithAnyExcept_Span()
    {
        var source = new StringBuilder();
        var values = "".AsSpan();
        Assert.False(source.StartsWithAnyExcept(values));
        Assert.False(source.StartsWithAnyExcept(values, ignoreCase: true));
        Assert.False(source.StartsWithAnyExcept(values, char.CharEquality()));
        Assert.False(source.StartsWithAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.StartsWithAnyExcept(values, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("yxab");
        values = "XY";
        Assert.True(source.StartsWithAnyExcept(values));
        Assert.False(source.StartsWithAnyExcept(values, ignoreCase: true));
        Assert.True(source.StartsWithAnyExcept(values, char.CharEquality()));
        Assert.False(source.StartsWithAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.StartsWithAnyExcept(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_EndsWithAnyExcept_Span()
    {
        var source = new StringBuilder();
        var values = "".AsSpan();
        Assert.False(source.EndsWithAnyExcept(values));
        Assert.False(source.EndsWithAnyExcept(values, ignoreCase: true));
        Assert.False(source.EndsWithAnyExcept(values, char.CharEquality()));
        Assert.False(source.EndsWithAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWithAnyExcept(values, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("abxy");
        values = "XY";
        Assert.True(source.EndsWithAnyExcept(values));
        Assert.False(source.EndsWithAnyExcept(values, ignoreCase: true));
        Assert.True(source.EndsWithAnyExcept(values, char.CharEquality()));
        Assert.False(source.EndsWithAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWithAnyExcept(values, StringComparison.OrdinalIgnoreCase));
    }
}

// ========================================================
public partial class Test_StringBuilderExtensions
{
    [Fact] public static void Test_AddRange_Span()
    {
        var values = "x".AsSpan();
        var source = new StringBuilder(); Assert.Equal("x", source.Append(values).ToString());
        source = new("ab"); Assert.Equal("abx", source.Append(values).ToString());
    }

    [Fact] public static void Test_InsertRange_Span()
    {
        var values = "x".AsSpan();
        var source = new StringBuilder(); Assert.Equal("x", source.Insert(0, values).ToString());
        source = new("ab"); Assert.Equal("abx", source.Insert(2, values).ToString());
    }

    [Fact] public static void Test_Remove_Range_Span()
    {
        var value = "XY".AsSpan();
        var source = new StringBuilder("axybxyc"); Assert.Equal("axybxyc", source.Remove(value).ToString());
        source = new("axybxyc"); Assert.Equal("abxyc", source.Remove(value, ignoreCase: true).ToString());
        source = new("axybxyc"); Assert.Equal("axybxyc", source.Remove(value, char.CharEquality()).ToString());
        source = new("axybxyc"); Assert.Equal("abxyc", source.Remove(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new("axybxyc"); Assert.Equal("abxyc", source.Remove(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact] public static void Test_RemoveLast_Range_Span()
    {
        var value = "XY".AsSpan();
        var source = new StringBuilder("axybxyc"); Assert.Equal("axybxyc", source.RemoveLast(value).ToString());
        source = new("axybxyc"); Assert.Equal("axybc", source.RemoveLast(value, ignoreCase: true).ToString());
        source = new("axybxyc"); Assert.Equal("axybxyc", source.RemoveLast(value, char.CharEquality()).ToString());
        source = new("axybxyc"); Assert.Equal("axybc", source.RemoveLast(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new("axybxyc"); Assert.Equal("axybc", source.RemoveLast(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact] public static void Test_RemoveAll_Range_Span()
    {
        var value = "XY".AsSpan();
        var source = new StringBuilder("axybxyc"); Assert.Equal("axybxyc", source.RemoveAll(value).ToString());
        source = new("axybxyc"); Assert.Equal("abc", source.RemoveAll(value, ignoreCase: true).ToString());
        source = new("axybxyc"); Assert.Equal("axybxyc", source.RemoveAll(value, char.CharEquality()).ToString());
        source = new("axybxyc"); Assert.Equal("abc", source.RemoveAll(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new("axybxyc"); Assert.Equal("abc", source.RemoveAll(value, StringComparison.OrdinalIgnoreCase).ToString());
    }
}