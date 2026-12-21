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

    // TODO StringBuilderEx: [Fact] public static void Test_TrimRangeStart_Span() { }
    // TODO StringBuilderEx: [Fact] public static void Test_TrimRangeEnd_Span() { }
    // TODO StringBuilderEx: [Fact] public static void Test_TrimRange_Span() { }
}

// ========================================================
public partial class Test_StringExtensions
{
    // TODO StringBuilderEx: [Fact] public static void Test_IndexOfAny_Span() { }
    // TODO StringBuilderEx: [Fact] public static void Test_LastIndexOfAny_Span() { }
    // TODO StringBuilderEx: [Fact] public static void Test_IndexesOfAny_Span() { }
    // TODO StringBuilderEx: [Fact] public static void Test_ContainsAny_Span() { }
    // TODO StringBuilderEx: [Fact] public static void Test_StartsWithAny_Span() { }
    // TODO StringBuilderEx: [Fact] public static void Test_EndsWithAny_Span() { }

    // ----------------------------------------------------

    // TODO StringBuilderEx: [Fact] public static void Test_TrimStartAny_Span() { }
    // TODO StringBuilderEx: [Fact] public static void Test_TrimEndAny_Span() { }
    // TODO StringBuilderEx: [Fact] public static void Test_TrimAny_Span() { }
}

// ========================================================
public partial class Test_StringExtensions
{
    // TODO StringBuilderEx: [Fact] public static void Test_IndexOfAnyExcept_Span() { }
    // TODO StringBuilderEx: [Fact] public static void Test_LastIndexOfAnyExcept_Span() { }
    // TODO StringBuilderEx: [Fact] public static void Test_IndexesOfAnyExcept_Span() { }
    // TODO StringBuilderEx: [Fact] public static void Test_ContainsAnyExcept_Span() { }
    // TODO StringBuilderEx: [Fact] public static void Test_StartsWithAnyExcept_Span() { }
    // TODO StringBuilderEx: [Fact] public static void Test_EndsWithAnyExcept_Span() { }
}

// ========================================================
public partial class Test_StringExtensions
{
    // TODO StringBuilderEx: [Fact] public static void Test_AddRange_Span() { }
    // TODO StringBuilderEx: [Fact] public static void Test_InsertRange_Span() { }
    // TODO StringBuilderEx: [Fact] public static void Test_Remove_Range_Span() { }
    // TODO StringBuilderEx: [Fact] public static void Test_RemoveLast_Range_Span() { }
    // TODO StringBuilderEx: [Fact] public static void Test_RemoveAll_Range_Span() { }
}