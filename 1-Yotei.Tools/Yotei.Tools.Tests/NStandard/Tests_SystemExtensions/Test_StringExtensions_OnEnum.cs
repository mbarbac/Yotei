#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public partial class Test_StringExtensions
{
    [Fact]
    public static void Test_SequenceEqual_Range_Enum()
    {
        var source = "";
        var values = "".AsEnumerable();
        Assert.True(source.Equals(values));
        Assert.True(source.Equals(values, ignoreCase: true));
        Assert.True(source.Equals(values, char.CharEquality()));
        Assert.True(source.Equals(values, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(values, StringComparison.OrdinalIgnoreCase));

        source = "ABC";
        values = "ABC".AsEnumerable();
        Assert.True(source.Equals(values));
        Assert.True(source.Equals(values, ignoreCase: true));
        Assert.True(source.Equals(values, char.CharEquality()));
        Assert.True(source.Equals(values, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(values, StringComparison.OrdinalIgnoreCase));

        source = "abc";
        values = "ABC".AsEnumerable();
        Assert.False(source.Equals(values));
        Assert.True(source.Equals(values, ignoreCase: true));
        Assert.False(source.Equals(values, char.CharEquality()));
        Assert.True(source.Equals(values, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_SequenceCompareTo_Range_Enum()
    {
        var source = "";
        var values = "".AsEnumerable();
        Assert.IsZero(source.Compare(values));
        Assert.IsZero(source.Compare(values, ignoreCase: true));
        Assert.IsZero(source.Compare(values, char.CharComparer()));
        Assert.IsZero(source.Compare(values, StringComparer.OrdinalIgnoreCase));
        Assert.IsZero(source.Compare(values, StringComparison.OrdinalIgnoreCase));

        source = "ABC";
        values = "ABC".AsEnumerable();
        Assert.IsZero(source.Compare(values));
        Assert.IsZero(source.Compare(values, ignoreCase: true));
        Assert.IsZero(source.Compare(values, char.CharComparer()));
        Assert.IsZero(source.Compare(values, StringComparer.OrdinalIgnoreCase));
        Assert.IsZero(source.Compare(values, StringComparison.OrdinalIgnoreCase));

        source = "abc";
        values = "ABC".AsEnumerable();
        Assert.IsNegative(source.Compare(values));
        Assert.IsZero(source.Compare(values, ignoreCase: true));
        Assert.IsPositive(source.Compare(values, char.CharComparer()));
        Assert.IsZero(source.Compare(values, StringComparer.OrdinalIgnoreCase));
        Assert.IsZero(source.Compare(values, StringComparison.OrdinalIgnoreCase));

        Assert.IsNegative(source.Compare(values, ignoreCase: false));
        Assert.IsPositive(source.Compare(values, StringComparer.Ordinal));
        Assert.IsPositive(source.Compare(values, StringComparison.Ordinal));

        source = "AB";
        values = "ABC".AsEnumerable();
        Assert.IsNegative(source.Compare(values));
        Assert.IsNegative(source.Compare(values, ignoreCase: true));
        Assert.IsNegative(source.Compare(values, char.CharComparer()));
        Assert.IsNegative(source.Compare(values, StringComparer.OrdinalIgnoreCase));
        Assert.IsNegative(source.Compare(values, StringComparison.OrdinalIgnoreCase));

        source = "ABCD";
        values = "ABC".AsEnumerable();
        Assert.IsPositive(source.Compare(values));
        Assert.IsPositive(source.Compare(values, ignoreCase: true));
        Assert.IsPositive(source.Compare(values, char.CharComparer()));
        Assert.IsPositive(source.Compare(values, StringComparer.OrdinalIgnoreCase));
        Assert.IsPositive(source.Compare(values, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexOf_Range_Enum()
    {
        var source = "abc";
        var values = "XY".AsEnumerable();
        Assert.Equal(-1, source.IndexOf(values));
        Assert.Equal(-1, source.IndexOf(values, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(values, char.CharEquality()));
        Assert.Equal(-1, source.IndexOf(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOf(values, StringComparison.OrdinalIgnoreCase));

        source = "x";
        Assert.Equal(-1, source.IndexOf(values));
        Assert.Equal(-1, source.IndexOf(values, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(values, char.CharEquality()));
        Assert.Equal(-1, source.IndexOf(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOf(values, StringComparison.OrdinalIgnoreCase));

        source = "axybxyc";
        Assert.Equal(-1, source.IndexOf(values));
        Assert.Equal(1, source.IndexOf(values, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(values, char.CharEquality()));
        Assert.Equal(1, source.IndexOf(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(1, source.IndexOf(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_LastIndexOf_Range_Enum()
    {
        var source = "abc";
        var values = "XY".AsEnumerable();
        Assert.Equal(-1, source.LastIndexOf(values));
        Assert.Equal(-1, source.LastIndexOf(values, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(values, char.CharEquality()));
        Assert.Equal(-1, source.LastIndexOf(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOf(values, StringComparison.OrdinalIgnoreCase));

        source = "x";
        Assert.Equal(-1, source.LastIndexOf(values));
        Assert.Equal(-1, source.LastIndexOf(values, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(values, char.CharEquality()));
        Assert.Equal(-1, source.LastIndexOf(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOf(values, StringComparison.OrdinalIgnoreCase));

        source = "axybxyc";
        Assert.Equal(-1, source.LastIndexOf(values));
        Assert.Equal(4, source.LastIndexOf(values, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(values, char.CharEquality()));
        Assert.Equal(4, source.LastIndexOf(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(4, source.LastIndexOf(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_IndexesOf_Range_Enum()
    {
        var source = "abc";
        var values = "XY".AsEnumerable();
        Assert.SameSequence([], source.IndexesOf(values));
        Assert.SameSequence([], source.IndexesOf(values, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(values, char.CharEquality()));
        Assert.SameSequence([], source.IndexesOf(values, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([], source.IndexesOf(values, StringComparison.OrdinalIgnoreCase));

        source = "x";
        Assert.SameSequence([], source.IndexesOf(values));
        Assert.SameSequence([], source.IndexesOf(values, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(values, char.CharEquality()));
        Assert.SameSequence([], source.IndexesOf(values, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([], source.IndexesOf(values, StringComparison.OrdinalIgnoreCase));

        source = "xxxx";
        values = "XX".AsEnumerable();
        Assert.SameSequence([], source.IndexesOf(values));
        Assert.SameSequence([0, 2], source.IndexesOf(values, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(values, char.CharEquality()));
        Assert.SameSequence([0, 2], source.IndexesOf(values, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([0, 2], source.IndexesOf(values, StringComparison.OrdinalIgnoreCase));

        source = "axybxyc";
        values = "XY".AsEnumerable();
        Assert.SameSequence([], source.IndexesOf(values));
        Assert.SameSequence([1, 4], source.IndexesOf(values, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(values, char.CharEquality()));
        Assert.SameSequence([1, 4], source.IndexesOf(values, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([1, 4], source.IndexesOf(values, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Contains_Range_Enum()
    {
        var source = "abc";
        var value = "XY".AsEnumerable();
        Assert.False(source.Contains(value));
        Assert.False(source.Contains(value, ignoreCase: true));
        Assert.False(source.Contains(value, char.CharEquality()));
        Assert.False(source.Contains(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.Contains(value, StringComparison.OrdinalIgnoreCase));

        source = "axybxyc";
        Assert.False(source.Contains(value));
        Assert.True(source.Contains(value, ignoreCase: true));
        Assert.False(source.Contains(value, char.CharEquality()));
        Assert.True(source.Contains(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Contains(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_StartsWith_Range_Enum()
    {
        var source = "abc";
        var value = "XY".AsEnumerable();
        Assert.False(source.StartsWith(value));
        Assert.False(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.False(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));

        source = "xyab";
        Assert.False(source.StartsWith(value));
        Assert.True(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.True(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_EndsWith_Range_Enum()
    {
        var source = "abc";
        var value = "XY".AsEnumerable();
        Assert.False(source.EndsWith(value));
        Assert.False(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.False(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));

        source = "abx";
        Assert.False(source.EndsWith(value));
        Assert.False(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.False(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));

        source = "abxy";
        Assert.False(source.EndsWith(value));
        Assert.True(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.True(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimRangeStart_Enum()
    {
        var source = "";
        var values = "".AsEnumerable();
        Assert.Equal("", source.TrimRangeStart(values));
        Assert.Equal("", source.TrimRangeStart(values, ignoreCase: true));
        Assert.Equal("", source.TrimRangeStart(values, char.CharEquality()));
        Assert.Equal("", source.TrimRangeStart(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal("", source.TrimRangeStart(values, StringComparison.OrdinalIgnoreCase));

        values = "xy".AsEnumerable();
        source = "xyab"; Assert.Equal("ab", source.TrimRangeStart(values));

        values = "XY".AsEnumerable();
        source = "xyab"; Assert.Equal("xyab", source.TrimRangeStart(values));
        source = "xyab"; Assert.Equal("ab", source.TrimRangeStart(values, ignoreCase: true));
        source = "xyab"; Assert.Equal("xyab", source.TrimRangeStart(values, char.CharEquality()));
        source = "xyab"; Assert.Equal("ab", source.TrimRangeStart(values, StringComparer.OrdinalIgnoreCase));
        source = "xyab"; Assert.Equal("ab", source.TrimRangeStart(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_TrimRangeEnd_Enum()
    {
        var source = "";
        var values = "".AsEnumerable();
        Assert.Equal("", source.TrimRangeEnd(values));
        Assert.Equal("", source.TrimRangeEnd(values, ignoreCase: true));
        Assert.Equal("", source.TrimRangeEnd(values, char.CharEquality()));
        Assert.Equal("", source.TrimRangeEnd(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal("", source.TrimRangeEnd(values, StringComparison.OrdinalIgnoreCase));

        values = "xy".AsEnumerable();
        source = "abxy"; Assert.Equal("ab", source.TrimRangeEnd(values));

        values = "XY".AsEnumerable();
        source = "abxy"; Assert.Equal("abxy", source.TrimRangeEnd(values));
        source = "abxy"; Assert.Equal("ab", source.TrimRangeEnd(values, ignoreCase: true));
        source = "abxy"; Assert.Equal("abxy", source.TrimRangeEnd(values, char.CharEquality()));
        source = "abxy"; Assert.Equal("ab", source.TrimRangeEnd(values, StringComparer.OrdinalIgnoreCase));
        source = "abxy"; Assert.Equal("ab", source.TrimRangeEnd(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_TrimRange_Enum()
    {
        var source = "";
        var values = "".AsEnumerable();
        Assert.Equal("", source.TrimRange(values));
        Assert.Equal("", source.TrimRange(values, ignoreCase: true));
        Assert.Equal("", source.TrimRange(values, char.CharEquality()));
        Assert.Equal("", source.TrimRange(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal("", source.TrimRange(values, StringComparison.OrdinalIgnoreCase));

        values = "xy";
        source = "xyabxy"; Assert.Equal("ab", source.TrimRange(values));

        values = "XY".AsEnumerable();
        source = "xyabxy"; Assert.Equal("xyabxy", source.TrimRange(values));
        source = "xyabxy"; Assert.Equal("ab", source.TrimRange(values, ignoreCase: true));
        source = "xyabxy"; Assert.Equal("xyabxy", source.TrimRange(values, char.CharEquality()));
        source = "xyabxy"; Assert.Equal("ab", source.TrimRange(values, StringComparer.OrdinalIgnoreCase));
        source = "xyabxy"; Assert.Equal("ab", source.TrimRange(values, StringComparison.OrdinalIgnoreCase));
    }
}

// ========================================================
public partial class Test_StringExtensions
{
    /*
    [Fact]
    public static void Test_IndexOfAny_Enum()
    {
        var source = "";
        var values = "XY".AsEnumerable();
        Assert.Equal(-1, source.IndexOfAny(values));
        Assert.Equal(-1, source.IndexOfAny(values, ignoreCase: true));
        Assert.Equal(-1, source.IndexOfAny(values, char.CharEquality()));
        Assert.Equal(-1, source.IndexOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOfAny(values, StringComparison.OrdinalIgnoreCase));

        source = "axbyc";
        Assert.Equal(-1, source.IndexOfAny(values));
        Assert.Equal(1, source.IndexOfAny(values, ignoreCase: true));
        Assert.Equal(-1, source.IndexOfAny(values, char.CharEquality()));
        Assert.Equal(1, source.IndexOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(1, source.IndexOfAny(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_LastIndexOfAny_Enum()
    {
        var source = "";
        var values = "XY".AsEnumerable();
        Assert.Equal(-1, source.LastIndexOfAny(values));
        Assert.Equal(-1, source.LastIndexOfAny(values, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOfAny(values, char.CharEquality()));
        Assert.Equal(-1, source.LastIndexOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOfAny(values, StringComparison.OrdinalIgnoreCase));

        source = "axbyc";
        Assert.Equal(-1, source.LastIndexOfAny(values));
        Assert.Equal(3, source.LastIndexOfAny(values, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOfAny(values, char.CharEquality()));
        Assert.Equal(3, source.LastIndexOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(3, source.LastIndexOfAny(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_IndexesOfAny_Enum()
    {
        var source = "";
        var values = "XY".AsEnumerable();
        Assert.SameSequence([], source.IndexesOfAny(values));
        Assert.SameSequence([], source.IndexesOfAny(values, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOfAny(values, char.CharEquality()));
        Assert.SameSequence([], source.IndexesOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([], source.IndexesOfAny(values, StringComparison.OrdinalIgnoreCase));

        source = "axbyc";
        Assert.SameSequence([], source.IndexesOfAny(values));
        Assert.SameSequence([1, 3], source.IndexesOfAny(values, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOfAny(values, char.CharEquality()));
        Assert.SameSequence([1, 3], source.IndexesOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([1, 3], source.IndexesOfAny(values, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_ContainsAny_Enum()
    {
        var source = "abc";
        var value = "XY".AsEnumerable();
        Assert.False(source.ContainsAny(value));
        Assert.False(source.ContainsAny(value, ignoreCase: true));
        Assert.False(source.ContainsAny(value, char.CharEquality()));
        Assert.False(source.ContainsAny(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.ContainsAny(value, StringComparison.OrdinalIgnoreCase));

        source = "axbyc";
        Assert.False(source.ContainsAny(value));
        Assert.True(source.ContainsAny(value, ignoreCase: true));
        Assert.False(source.ContainsAny(value, char.CharEquality()));
        Assert.True(source.ContainsAny(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.ContainsAny(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_StartsWithAny_Enum()
    {
        var source = "abc";
        var value = "XY".AsEnumerable();
        Assert.False(source.StartsWithAny(value));
        Assert.False(source.StartsWithAny(value, ignoreCase: true));
        Assert.False(source.StartsWithAny(value, char.CharEquality()));
        Assert.False(source.StartsWithAny(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.StartsWithAny(value, StringComparison.OrdinalIgnoreCase));

        source = "yxab";
        Assert.False(source.StartsWithAny(value));
        Assert.True(source.StartsWithAny(value, ignoreCase: true));
        Assert.False(source.StartsWithAny(value, char.CharEquality()));
        Assert.True(source.StartsWithAny(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.StartsWithAny(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_EndsWithAny_Enum()
    {
        var source = "abc";
        var value = "XY".AsEnumerable();
        Assert.False(source.EndsWithAny(value));
        Assert.False(source.EndsWithAny(value, ignoreCase: true));
        Assert.False(source.EndsWithAny(value, char.CharEquality()));
        Assert.False(source.EndsWithAny(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWithAny(value, StringComparison.OrdinalIgnoreCase));

        source = "abyx";
        Assert.False(source.EndsWithAny(value));
        Assert.True(source.EndsWithAny(value, ignoreCase: true));
        Assert.False(source.EndsWithAny(value, char.CharEquality()));
        Assert.True(source.EndsWithAny(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.EndsWithAny(value, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimStart_Blanks()
    {
        var source = "";
        Assert.Equal("", source.TrimStart());

        source = " \n \t abc ";
        Assert.Equal("abc ", source.TrimStart());
    }

    [Fact]
    public static void Test_TrimEnd_Blanks()
    {
        var source = "";
        Assert.Equal("", source.TrimEnd());

        source = " abc \n \t ";
        Assert.Equal(" abc", source.TrimEnd());
    }

    [Fact]
    public static void Test_Trim_Blanks()
    {
        var source = "";
        Assert.Equal("", source.Trim());

        source = " \n \t abc \n \t ";
        Assert.Equal("abc", source.Trim());
    }
    */
}

// ========================================================
public partial class Test_StringExtensions
{
    /*
    [Fact]
    public static void Test_IndexOfAnyExcept_Enum()
    {
        var source = "";
        var values = "".AsEnumerable();
        Assert.Equal(-1, source.IndexOfAnyExcept(values));
        Assert.Equal(-1, source.IndexOfAnyExcept(values, ignoreCase: true));
        Assert.Equal(-1, source.IndexOfAnyExcept(values, char.CharEquality()));
        Assert.Equal(-1, source.IndexOfAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOfAnyExcept(values, StringComparison.OrdinalIgnoreCase));

        source = "xyab";
        values = "XY".AsEnumerable();
        Assert.Equal(0, source.IndexOfAnyExcept(values));
        Assert.Equal(2, source.IndexOfAnyExcept(values, ignoreCase: true));
        Assert.Equal(0, source.IndexOfAnyExcept(values, char.CharEquality()));
        Assert.Equal(2, source.IndexOfAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(2, source.IndexOfAnyExcept(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_LastIndexOfAnyExcept_Enum()
    {
        var source = "";
        var values = "".AsEnumerable();
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values));
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values, char.CharEquality()));
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values, StringComparison.OrdinalIgnoreCase));

        source = "abxy";
        values = "XY".AsEnumerable();
        Assert.Equal(3, source.LastIndexOfAnyExcept(values));
        Assert.Equal(1, source.LastIndexOfAnyExcept(values, ignoreCase: true));
        Assert.Equal(3, source.LastIndexOfAnyExcept(values, char.CharEquality()));
        Assert.Equal(1, source.LastIndexOfAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(1, source.LastIndexOfAnyExcept(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_IndexesOfAnyExcept_Enum()
    {
        var source = "";
        var values = "".AsEnumerable();
        Assert.SameSequence([], source.IndexesOfAnyExcept(values));
        Assert.SameSequence([], source.IndexesOfAnyExcept(values, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOfAnyExcept(values, char.CharEquality()));
        Assert.SameSequence([], source.IndexesOfAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([], source.IndexesOfAnyExcept(values, StringComparison.OrdinalIgnoreCase));

        source = "xayb";
        values = "XY".AsEnumerable();
        Assert.SameSequence([0, 1, 2, 3], source.IndexesOfAnyExcept(values));
        Assert.SameSequence([1, 3], source.IndexesOfAnyExcept(values, ignoreCase: true));
        Assert.SameSequence([0, 1, 2, 3], source.IndexesOfAnyExcept(values, char.CharEquality()));
        Assert.SameSequence([1, 3], source.IndexesOfAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([1, 3], source.IndexesOfAnyExcept(values, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_ContainsAnyExcept_Enum()
    {
        var source = "";
        var values = "".AsEnumerable();
        Assert.False(source.ContainsAnyExcept(values));
        Assert.False(source.ContainsAnyExcept(values, ignoreCase: true));
        Assert.False(source.ContainsAnyExcept(values, char.CharEquality()));
        Assert.False(source.ContainsAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.ContainsAnyExcept(values, StringComparison.OrdinalIgnoreCase));

        source = "xyxy";
        values = "XY".AsEnumerable();
        Assert.True(source.ContainsAnyExcept(values));
        Assert.False(source.ContainsAnyExcept(values, ignoreCase: true));
        Assert.True(source.ContainsAnyExcept(values, char.CharEquality()));
        Assert.False(source.ContainsAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.ContainsAnyExcept(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_StartsWithAnyExcept_Enum()
    {
        var source = "";
        var values = "".AsEnumerable();
        Assert.False(source.StartsWithAnyExcept(values));
        Assert.False(source.StartsWithAnyExcept(values, ignoreCase: true));
        Assert.False(source.StartsWithAnyExcept(values, char.CharEquality()));
        Assert.False(source.StartsWithAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.StartsWithAnyExcept(values, StringComparison.OrdinalIgnoreCase));

        source = "yxab";
        values = "XY".AsEnumerable();
        Assert.True(source.StartsWithAnyExcept(values));
        Assert.False(source.StartsWithAnyExcept(values, ignoreCase: true));
        Assert.True(source.StartsWithAnyExcept(values, char.CharEquality()));
        Assert.False(source.StartsWithAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.StartsWithAnyExcept(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_EndsWithAnyExcept_Enum()
    {
        var source = "";
        var values = "".AsEnumerable();
        Assert.False(source.EndsWithAnyExcept(values));
        Assert.False(source.EndsWithAnyExcept(values, ignoreCase: true));
        Assert.False(source.EndsWithAnyExcept(values, char.CharEquality()));
        Assert.False(source.EndsWithAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWithAnyExcept(values, StringComparison.OrdinalIgnoreCase));

        source = "abxy";
        values = "XY".AsEnumerable();
        Assert.True(source.EndsWithAnyExcept(values));
        Assert.False(source.EndsWithAnyExcept(values, ignoreCase: true));
        Assert.True(source.EndsWithAnyExcept(values, char.CharEquality()));
        Assert.False(source.EndsWithAnyExcept(values, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWithAnyExcept(values, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimStartAny_Enum()
    {
        var source = "";
        var values = "".AsEnumerable();
        Assert.Equal("", source.TrimStart(values));
        Assert.Equal("", source.TrimStart(values, ignoreCase: true));
        Assert.Equal("", source.TrimStart(values, char.CharEquality()));
        Assert.Equal("", source.TrimStart(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal("", source.TrimStart(values, StringComparison.OrdinalIgnoreCase));

        values = "xy".AsEnumerable();
        source = "yxab"; Assert.Equal("ab", source.TrimStart(values));

        values = "XY".AsEnumerable();
        source = "yxab"; Assert.Equal("yxab", source.TrimStart(values));
        source = "yxab"; Assert.Equal("ab", source.TrimStart(values, ignoreCase: true));
        source = "yxab"; Assert.Equal("yxab", source.TrimStart(values, char.CharEquality()));
        source = "yxab"; Assert.Equal("ab", source.TrimStart(values, StringComparer.OrdinalIgnoreCase));
        source = "yxab"; Assert.Equal("ab", source.TrimStart(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_TrimEndAny_Enum()
    {
        var source = "";
        var values = "".AsEnumerable();
        Assert.Equal("", source.TrimEnd(values));
        Assert.Equal("", source.TrimEnd(values, ignoreCase: true));
        Assert.Equal("", source.TrimEnd(values, char.CharEquality()));
        Assert.Equal("", source.TrimEnd(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal("", source.TrimEnd(values, StringComparison.OrdinalIgnoreCase));

        values = "xy".AsEnumerable();
        source = "abyx"; Assert.Equal("ab", source.TrimEnd(values));

        values = "XY".AsEnumerable();
        source = "abyx"; Assert.Equal("abyx", source.TrimEnd(values));
        source = "abyx"; Assert.Equal("ab", source.TrimEnd(values, ignoreCase: true));
        source = "abyx"; Assert.Equal("abyx", source.TrimEnd(values, char.CharEquality()));
        source = "abyx"; Assert.Equal("ab", source.TrimEnd(values, StringComparer.OrdinalIgnoreCase));
        source = "abyx"; Assert.Equal("ab", source.TrimEnd(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_TrimAny_Enum()
    {
        var source = "";
        var values = "".AsEnumerable();
        Assert.Equal("", source.Trim(values));
        Assert.Equal("", source.Trim(values, ignoreCase: true));
        Assert.Equal("", source.Trim(values, char.CharEquality()));
        Assert.Equal("", source.Trim(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal("", source.Trim(values, StringComparison.OrdinalIgnoreCase));

        values = "xy";
        source = "yxabyx"; Assert.Equal("ab", source.Trim(values));

        values = "XY".AsEnumerable();
        source = "yxabyx"; Assert.Equal("yxabyx", source.Trim(values));
        source = "yxabyx"; Assert.Equal("ab", source.Trim(values, ignoreCase: true));
        source = "yxabyx"; Assert.Equal("yxabyx", source.Trim(values, char.CharEquality()));
        source = "yxabyx"; Assert.Equal("ab", source.Trim(values, StringComparer.OrdinalIgnoreCase));
        source = "yxabyx"; Assert.Equal("ab", source.Trim(values, StringComparison.OrdinalIgnoreCase));
    }
    */
}

// ========================================================
public partial class Test_StringExtensions
{
    /*
    [Fact]
    public static void Test_AddRange_Enum()
    {
        var values = "xy".AsEnumerable();
        var source = ""; Assert.Equal("xy", source.Add(values));
        source = "ab"; Assert.Equal("abxy", source.Add(values));
    }

    [Fact]
    public static void Test_InsertRange_Enum()
    {
        var values = "xy".AsEnumerable();
        var source = ""; Assert.Equal("xy", source.Insert(0, values));
        source = "ab"; Assert.Equal("abxy", source.Insert(2, values));
    }

    [Fact]
    public static void Test_Remove_Range_Enum()
    {
        var value = "XY".AsEnumerable();
        var source = "axybxyc"; Assert.Equal("axybxyc", source.Remove(value));
        source = "axybxyc"; Assert.Equal("abxyc", source.Remove(value, ignoreCase: true));
        source = "axybxyc"; Assert.Equal("axybxyc", source.Remove(value, char.CharEquality()));
        source = "axybxyc"; Assert.Equal("abxyc", source.Remove(value, StringComparer.OrdinalIgnoreCase));
        source = "axybxyc"; Assert.Equal("abxyc", source.Remove(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_RemoveLast_Range_Enum()
    {
        var value = "XY".AsEnumerable();
        var source = "axybxyc"; Assert.Equal("axybxyc", source.RemoveLast(value));
        source = "axybxyc"; Assert.Equal("axybc", source.RemoveLast(value, ignoreCase: true));
        source = "axybxyc"; Assert.Equal("axybxyc", source.RemoveLast(value, char.CharEquality()));
        source = "axybxyc"; Assert.Equal("axybc", source.RemoveLast(value, StringComparer.OrdinalIgnoreCase));
        source = "axybxyc"; Assert.Equal("axybc", source.RemoveLast(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_RemoveAll_Range_Enum()
    {
        var value = "XY".AsEnumerable();
        var source = "axybxyc"; Assert.Equal("axybxyc", source.RemoveAll(value));
        source = "axybxyc"; Assert.Equal("abc", source.RemoveAll(value, ignoreCase: true));
        source = "axybxyc"; Assert.Equal("axybxyc", source.RemoveAll(value, char.CharEquality()));
        source = "axybxyc"; Assert.Equal("abc", source.RemoveAll(value, StringComparer.OrdinalIgnoreCase));
        source = "axybxyc"; Assert.Equal("abc", source.RemoveAll(value, StringComparison.OrdinalIgnoreCase));
    }
    */
}