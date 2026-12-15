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
        var other = "".AsSpan();
        Assert.True(source.Equals(other));
        Assert.True(source.Equals(other, ignoreCase: true));
        Assert.True(source.Equals(other, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(other, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("abc");
        other = "ABC".AsSpan();
        Assert.False(source.Equals(other));
        Assert.False(source.Equals(other, ignoreCase: false));
        Assert.False(source.Equals(other, StringComparer.Ordinal));
        Assert.False(source.Equals(other, StringComparison.Ordinal));

        Assert.False(source.Equals(other));
        Assert.True(source.Equals(other, ignoreCase: true));
        Assert.True(source.Equals(other, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(other, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_SequenceCompareTo_Range_Span()
    {
        var source = new StringBuilder();
        var other = "".AsSpan();
        Assert.IsZero(source.Compare(other));
        Assert.IsZero(source.Compare(other, ignoreCase: true));
        Assert.IsZero(source.Compare(other, StringComparer.OrdinalIgnoreCase));
        Assert.IsZero(source.Compare(other, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("abc");
        other = "ABC".AsSpan();
        Assert.IsNegative(source.Compare(other));
        Assert.IsNegative(source.Compare(other, ignoreCase: false));
        Assert.IsPositive(source.Compare(other, StringComparer.Ordinal));
        Assert.IsPositive(source.Compare(other, StringComparison.Ordinal));

        Assert.IsZero(source.Compare(other, ignoreCase: true));
        Assert.IsZero(source.Compare(other, StringComparer.OrdinalIgnoreCase));
        Assert.IsZero(source.Compare(other, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexOf_Range_Span()
    {
        var source = new StringBuilder();
        var other = "".AsSpan();
        Assert.Equal(0, source.IndexOf(other));
        Assert.Equal(0, source.IndexOf(other, ignoreCase: true));
        Assert.Equal(0, source.IndexOf(other, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(0, source.IndexOf(other, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("abxycdxyef");
        other = "XY".AsSpan();
        Assert.Equal(-1, source.IndexOf(other));
        Assert.Equal(-1, source.IndexOf(other, ignoreCase: false));
        Assert.Equal(-1, source.IndexOf(other, StringComparer.Ordinal));
        Assert.Equal(-1, source.IndexOf(other, StringComparison.Ordinal));

        Assert.Equal(2, source.IndexOf(other, ignoreCase: true));
        Assert.Equal(2, source.IndexOf(other, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(2, source.IndexOf(other, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_LastIndexOf_Range_Span()
    {
        var source = new StringBuilder();
        var other = "".AsSpan();
        Assert.Equal(0, source.LastIndexOf(other));
        Assert.Equal(0, source.LastIndexOf(other, ignoreCase: true));
        Assert.Equal(0, source.LastIndexOf(other, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(0, source.LastIndexOf(other, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("abxycdxyef");
        other = "XY".AsSpan();
        Assert.Equal(-1, source.LastIndexOf(other));
        Assert.Equal(-1, source.LastIndexOf(other, ignoreCase: false));
        Assert.Equal(-1, source.LastIndexOf(other, StringComparer.Ordinal));
        Assert.Equal(-1, source.LastIndexOf(other, StringComparison.Ordinal));

        Assert.Equal(6, source.LastIndexOf(other, ignoreCase: true));
        Assert.Equal(6, source.LastIndexOf(other, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(6, source.LastIndexOf(other, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_IndexesOf_Range_Span()
    {
        var source = new StringBuilder();
        var other = "".AsSpan();
        Assert.SameSequence([], source.IndexesOf(other));
        Assert.SameSequence([], source.IndexesOf(other, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(other, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([], source.IndexesOf(other, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("abxycdxyef");
        other = "XY".AsSpan();
        Assert.SameSequence([], source.IndexesOf(other));
        Assert.SameSequence([], source.IndexesOf(other, ignoreCase: false));
        Assert.SameSequence([], source.IndexesOf(other, StringComparer.Ordinal));
        Assert.SameSequence([], source.IndexesOf(other, StringComparison.Ordinal));

        Assert.SameSequence([2, 6], source.IndexesOf(other, ignoreCase: true));
        Assert.SameSequence([2, 6], source.IndexesOf(other, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([2, 6], source.IndexesOf(other, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_Contains_Range_Span()
    {
        var source = new StringBuilder();
        var other = "".AsSpan();
        Assert.False(source.Contains(other));
        Assert.False(source.Contains(other, ignoreCase: true));
        Assert.False(source.Contains(other, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.Contains(other, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("abxycdxyef");
        other = "XY".AsSpan();
        Assert.False(source.Contains(other));
        Assert.False(source.Contains(other, ignoreCase: false));
        Assert.False(source.Contains(other, StringComparer.Ordinal));
        Assert.False(source.Contains(other, StringComparison.Ordinal));

        Assert.True(source.Contains(other, ignoreCase: true));
        Assert.True(source.Contains(other, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Contains(other, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_StartsWith_Range_Span()
    {
        var source = new StringBuilder();
        var other = "".AsSpan();
        Assert.False(source.StartsWith(other));
        Assert.False(source.StartsWith(other, ignoreCase: true));
        Assert.False(source.StartsWith(other, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.StartsWith(other, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("xyab");
        other = "XY".AsSpan();
        Assert.False(source.StartsWith(other));
        Assert.False(source.StartsWith(other, ignoreCase: false));
        Assert.False(source.StartsWith(other, StringComparer.Ordinal));
        Assert.False(source.StartsWith(other, StringComparison.Ordinal));

        Assert.True(source.StartsWith(other, ignoreCase: true));
        Assert.True(source.StartsWith(other, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.StartsWith(other, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_EndsWith_Range_Span()
    {
        var source = new StringBuilder();
        var other = "".AsSpan();
        Assert.False(source.EndsWith(other));
        Assert.False(source.EndsWith(other, ignoreCase: true));
        Assert.False(source.EndsWith(other, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWith(other, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("abxy");
        other = "XY".AsSpan();
        Assert.False(source.EndsWith(other));
        Assert.False(source.EndsWith(other, ignoreCase: false));
        Assert.False(source.EndsWith(other, StringComparer.Ordinal));
        Assert.False(source.EndsWith(other, StringComparison.Ordinal));

        Assert.True(source.EndsWith(other, ignoreCase: true));
        Assert.True(source.EndsWith(other, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.EndsWith(other, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimRangeStart_Span()
    {
        var source = new StringBuilder();
        var other = "".AsSpan();
        Assert.Equal("", source.TrimStart(other).ToString());
        Assert.Equal("", source.TrimStart(other, ignoreCase: true).ToString());
        Assert.Equal("", source.TrimStart(other, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.TrimStart(other, StringComparison.OrdinalIgnoreCase).ToString());

        other = "XY";

        source = new StringBuilder("xyxyab");
        Assert.Equal("xyxyab", source.TrimStart(other).ToString());

        source = new StringBuilder("xyxyab");
        Assert.Equal("ab", source.TrimStart(other, ignoreCase: true).ToString());

        source = new StringBuilder("xyxyab");
        Assert.Equal("ab", source.TrimStart(other, StringComparer.OrdinalIgnoreCase).ToString());

        source = new StringBuilder("xyxyab");
        Assert.Equal("ab", source.TrimStart(other, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_TrimRangeEnd_Span()
    {
        var source = new StringBuilder();
        var other = "".AsSpan();
        Assert.Equal("", source.TrimEnd(other).ToString());
        Assert.Equal("", source.TrimEnd(other, ignoreCase: true).ToString());
        Assert.Equal("", source.TrimEnd(other, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.TrimEnd(other, StringComparison.OrdinalIgnoreCase).ToString());

        other = "XY";

        source = new StringBuilder("abxyxy");
        Assert.Equal("abxyxy", source.TrimEnd(other).ToString());

        source = new StringBuilder("abxyxy");
        Assert.Equal("ab", source.TrimEnd(other, ignoreCase: true).ToString());

        source = new StringBuilder("abxyxy");
        Assert.Equal("ab", source.TrimEnd(other, StringComparer.OrdinalIgnoreCase).ToString());

        source = new StringBuilder("abxyxy");
        Assert.Equal("ab", source.TrimEnd(other, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_TrimRange_Span()
    {
        var source = new StringBuilder();
        var other = "".AsSpan();
        Assert.Equal("", source.Trim(other).ToString());
        Assert.Equal("", source.Trim(other, ignoreCase: true).ToString());
        Assert.Equal("", source.Trim(other, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.Trim(other, StringComparison.OrdinalIgnoreCase).ToString());

        other = "XY";

        source = new StringBuilder("xyxyabxyxy");
        Assert.Equal("xyxyabxyxy", source.Trim(other).ToString());

        source = new StringBuilder("xyxyabxyxy");
        Assert.Equal("ab", source.Trim(other, ignoreCase: true).ToString());

        source = new StringBuilder("xyxyabxyxy");
        Assert.Equal("ab", source.Trim(other, StringComparer.OrdinalIgnoreCase).ToString());

        source = new StringBuilder("xyxyabxyxy");
        Assert.Equal("ab", source.Trim(other, StringComparison.OrdinalIgnoreCase).ToString());
    }
}

// ========================================================
public partial class Test_StringBuilderExtensions
{
    [Fact]
    public static void Test_IndexOfAny_Span()
    {
        var source = new StringBuilder();
        var values = "".AsSpan();
        Assert.Equal(-1, source.IndexOfAny(values));
        Assert.Equal(-1, source.IndexOfAny(values, ignoreCase: true));
        Assert.Equal(-1, source.IndexOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOfAny(values, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("axbxc");
        values = "ZYX".AsSpan();
        Assert.Equal(-1, source.IndexOfAny(values));
        Assert.Equal(1, source.IndexOfAny(values, ignoreCase: true));
        Assert.Equal(1, source.IndexOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(1, source.IndexOfAny(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_LastIndexOfAny_Span()
    {
        var source = new StringBuilder();
        var values = "".AsSpan();
        Assert.Equal(-1, source.LastIndexOfAny(values));
        Assert.Equal(-1, source.LastIndexOfAny(values, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOfAny(values, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("axbxc");
        values = "ZYX".AsSpan();
        Assert.Equal(-1, source.LastIndexOfAny(values));
        Assert.Equal(3, source.LastIndexOfAny(values, ignoreCase: true));
        Assert.Equal(3, source.LastIndexOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(3, source.LastIndexOfAny(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_IndexesOfAny_Span()
    {
        var source = new StringBuilder();
        var values = "".AsSpan();
        Assert.SameSequence([], source.IndexesOfAny(values));
        Assert.SameSequence([], source.IndexesOfAny(values, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([], source.IndexesOfAny(values, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("axbxc");
        values = "ZYX".AsSpan();
        Assert.SameSequence([], source.IndexesOfAny(values));
        Assert.SameSequence([1, 3], source.IndexesOfAny(values, ignoreCase: true));
        Assert.SameSequence([1, 3], source.IndexesOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([1, 3], source.IndexesOfAny(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_ContainsAny_Span()
    {
        var source = new StringBuilder();
        var values = "".AsSpan();
        Assert.False(source.ContainsAny(values));
        Assert.False(source.ContainsAny(values, ignoreCase: true));
        Assert.False(source.ContainsAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.ContainsAny(values, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("axbxc");
        values = "ZYX".AsSpan();
        Assert.False(source.ContainsAny(values));
        Assert.True(source.ContainsAny(values, ignoreCase: true));
        Assert.True(source.ContainsAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.ContainsAny(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_StartsWithAny_Span()
    {
        var source = new StringBuilder();
        var values = "".AsSpan();
        Assert.False(source.StartsWithAny(values));
        Assert.False(source.StartsWithAny(values, ignoreCase: true));
        Assert.False(source.StartsWithAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.StartsWithAny(values, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("xab");
        values = "ZYX".AsSpan();
        Assert.False(source.StartsWithAny(values));
        Assert.True(source.StartsWithAny(values, ignoreCase: true));
        Assert.True(source.StartsWithAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.StartsWithAny(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_EndsWithAny_Span()
    {
        var source = new StringBuilder();
        var values = "".AsSpan();
        Assert.False(source.EndsWithAny(values));
        Assert.False(source.EndsWithAny(values, ignoreCase: true));
        Assert.False(source.EndsWithAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWithAny(values, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("abx");
        values = "ZYX".AsSpan();
        Assert.False(source.EndsWithAny(values));
        Assert.True(source.EndsWithAny(values, ignoreCase: true));
        Assert.True(source.EndsWithAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.EndsWithAny(values, StringComparison.OrdinalIgnoreCase));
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
        source = new StringBuilder("xyab");
        Assert.Equal("xyab", source.TrimStartAny(values).ToString());

        source = new StringBuilder("xyab");
        Assert.Equal("ab", source.TrimStartAny(values, ignoreCase: true).ToString());

        source = new StringBuilder("xyab");
        Assert.Equal("xyab", source.TrimStartAny(values, char.CharEquality()).ToString());

        source = new StringBuilder("xyab");
        Assert.Equal("ab", source.TrimStartAny(values, StringComparer.OrdinalIgnoreCase).ToString());

        source = new StringBuilder("xyab");
        Assert.Equal("ab", source.TrimStartAny(values, StringComparison.OrdinalIgnoreCase).ToString());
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
        source = new StringBuilder("abxy");
        Assert.Equal("abxy", source.TrimEndAny(values).ToString());

        source = new StringBuilder("abxy");
        Assert.Equal("ab", source.TrimEndAny(values, ignoreCase: true).ToString());

        source = new StringBuilder("abxy");
        Assert.Equal("abxy", source.TrimEndAny(values, char.CharEquality()).ToString());

        source = new StringBuilder("abxy");
        Assert.Equal("ab", source.TrimEndAny(values, StringComparer.OrdinalIgnoreCase).ToString());

        source = new StringBuilder("abxy");
        Assert.Equal("ab", source.TrimEndAny(values, StringComparison.OrdinalIgnoreCase).ToString());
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
        source = new StringBuilder("xyabxy");
        Assert.Equal("xyabxy", source.TrimAny(values).ToString());

        source = new StringBuilder("xyabxy");
        Assert.Equal("ab", source.TrimAny(values, ignoreCase: true).ToString());

        source = new StringBuilder("xyabxy");
        Assert.Equal("xyabxy", source.TrimAny(values, char.CharEquality()).ToString());

        source = new StringBuilder("xyabxy");
        Assert.Equal("ab", source.TrimAny(values, StringComparer.OrdinalIgnoreCase).ToString());

        source = new StringBuilder("xyabxy");
        Assert.Equal("ab", source.TrimAny(values, StringComparison.OrdinalIgnoreCase).ToString());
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
    /*
    TODO StringBuilderEx: [Fact] public static void Test_AddRange_Span()
    {
        var source = new StringBuilder();
        var values = ROSpanInt();
        var result = source.AddRange(values);
        Assert.NotSame(source, result);
        Assert.True(result.IsEmpty);

        source = new StringBuilder(1, 2);
        values = ArrayInt(3, 4);
        result = source.AddRange(values);
        Assert.NotSame(source, result);
        Assert.True(result is [1, 2, 3, 4]);
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_InsertRange_Span()
    {
        var source = new StringBuilder();
        var values = ROSpanInt();
        var result = source.InsertRange(0, values);
        Assert.NotSame(source, result);
        Assert.True(result.IsEmpty);

        source = new StringBuilder(1, 2);
        values = ArrayInt(3, 4);
        result = source.InsertRange(0, values);
        Assert.NotSame(source, result);
        Assert.True(result is [3, 4, 1, 2]);

        result = source.InsertRange(1, values);
        Assert.NotSame(source, result);
        Assert.True(result is [1, 3, 4, 2]);

        result = source.InsertRange(2, values);
        Assert.NotSame(source, result);
        Assert.True(result is [1, 2, 3, 4]);
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_Remove_Range_Span()
    {
        var source = new StringBuilder();
        var values = ROSpanInt();
        var result = source.Remove(values);
        Assert.NotSame(source, result);
        Assert.True(result.IsEmpty);

        source = new StringBuilder([1, 8, 9, 2, 3, 8, 9, 4]);
        values = ROSpanInt(8, 9);

        result = source.Remove(values);
        Assert.NotSame(source, result);
        Assert.True(result is [1, 2, 3, 8, 9, 4]);

        result = source.RemoveLast(values);
        Assert.NotSame(source, result);
        Assert.True(result is [1, 8, 9, 2, 3, 4]);

        result = source.RemoveAll(values);
        Assert.NotSame(source, result);
        Assert.True(result is [1, 2, 3, 4]);
    }
     */
}