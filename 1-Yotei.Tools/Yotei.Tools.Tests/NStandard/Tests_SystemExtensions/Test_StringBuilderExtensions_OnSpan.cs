#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public static partial class Test_StringBuilderExtensions
{
    [Fact]
    public static void Test_Equals_String()
    {
        var source = new StringBuilder();
        var target = "";
        Assert.True(source.Equals(target));
        Assert.True(source.Equals(target, ignoreCase: true));
        Assert.True(source.Equals(target, char.CharEquality()));
        Assert.True(source.Equals(target, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(target, StringComparison.OrdinalIgnoreCase));

        source = new("abc");
        target = "ABC";
        Assert.False(source.Equals(target));
        Assert.True(source.Equals(target, ignoreCase: true));
        Assert.False(source.Equals(target, char.CharEquality()));
        Assert.True(source.Equals(target, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(target, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexOf_String()
    {
        var value = "xy";
        var source = new StringBuilder();
        Assert.Equal(-1, source.IndexOf(value));
        Assert.Equal(-1, source.IndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(value, char.CharEquality()));
        Assert.Equal(-1, source.IndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOf(value, StringComparison.OrdinalIgnoreCase));

        source = new("-XY-xy-");
        Assert.Equal(4, source.IndexOf(value));
        Assert.Equal(1, source.IndexOf(value, ignoreCase: true));
        Assert.Equal(4, source.IndexOf(value, char.CharEquality()));
        Assert.Equal(1, source.IndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(1, source.IndexOf(value, StringComparison.OrdinalIgnoreCase));

        source = new("xab");
        Assert.Equal(-1, source.IndexOf(value));
        Assert.Equal(-1, source.IndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(value, char.CharEquality()));
        Assert.Equal(-1, source.IndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOf(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_LastIndexOf_String()
    {
        var value = "xy";
        var source = new StringBuilder();
        Assert.Equal(-1, source.LastIndexOf(value));
        Assert.Equal(-1, source.LastIndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(value, char.CharEquality()));
        Assert.Equal(-1, source.LastIndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOf(value, StringComparison.OrdinalIgnoreCase));

        source = new("-xy-XY-");
        Assert.Equal(1, source.LastIndexOf(value));
        Assert.Equal(4, source.LastIndexOf(value, ignoreCase: true));
        Assert.Equal(1, source.LastIndexOf(value, char.CharEquality()));
        Assert.Equal(4, source.LastIndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(4, source.LastIndexOf(value, StringComparison.OrdinalIgnoreCase));

        source = new("abx");
        Assert.Equal(-1, source.LastIndexOf(value));
        Assert.Equal(-1, source.LastIndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(value, char.CharEquality()));
        Assert.Equal(-1, source.LastIndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOf(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_IndexesOf_String()
    {
        List<int> result;
        var value = "xy";
        var source = new StringBuilder();
        result = source.IndexesOf(value); Assert.Empty(result);
        result = source.IndexesOf(value, ignoreCase: true); Assert.Empty(result);
        result = source.IndexesOf(value, char.CharEquality()); Assert.Empty(result);
        result = source.IndexesOf(value, StringComparer.OrdinalIgnoreCase); Assert.Empty(result);
        result = source.IndexesOf(value, StringComparison.OrdinalIgnoreCase); Assert.Empty(result);

        source = new("-xy-XY-");
        result = source.IndexesOf(value); Assert.True(result is [1]);
        result = source.IndexesOf(value, ignoreCase: true); Assert.True(result is [1, 4]);
        result = source.IndexesOf(value, char.CharEquality()); Assert.True(result is [1]);
        result = source.IndexesOf(value, StringComparer.OrdinalIgnoreCase); Assert.True(result is [1, 4]);
        result = source.IndexesOf(value, StringComparison.OrdinalIgnoreCase); Assert.True(result is [1, 4]);
    }

    [Fact]
    public static void Test_Contains_String()
    {
        var value = "xy";
        var source = new StringBuilder();
        Assert.False(source.Contains(value));
        Assert.False(source.Contains(value, ignoreCase: true));
        Assert.False(source.Contains(value, char.CharEquality()));
        Assert.False(source.Contains(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.Contains(value, StringComparison.OrdinalIgnoreCase));

        source = new("---");
        Assert.False(source.Contains(value));
        Assert.False(source.Contains(value, ignoreCase: true));
        Assert.False(source.Contains(value, char.CharEquality()));
        Assert.False(source.Contains(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.Contains(value, StringComparison.OrdinalIgnoreCase));

        source = new("-XY-");
        Assert.False(source.Contains(value));
        Assert.True(source.Contains(value, ignoreCase: true));
        Assert.False(source.Contains(value, char.CharEquality()));
        Assert.True(source.Contains(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Contains(value, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_StartsWith_String()
    {
        var value = "xy";
        var source = new StringBuilder();
        Assert.False(source.StartsWith(value));
        Assert.False(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.False(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));

        source = new("abc");
        Assert.False(source.StartsWith(value));
        Assert.False(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.False(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));

        source = new("XY--");
        Assert.False(source.StartsWith(value));
        Assert.True(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.True(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));

        source = new("xab");
        Assert.False(source.StartsWith(value));
        Assert.False(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.False(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_EndsWith_String()
    {
        var value = "xy";
        var source = new StringBuilder();
        Assert.False(source.EndsWith(value));
        Assert.False(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.False(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));

        source = new("abc");
        Assert.False(source.EndsWith(value));
        Assert.False(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.False(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));

        source = new("--XY");
        Assert.False(source.EndsWith(value));
        Assert.True(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.True(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));

        source = new("abx");
        Assert.False(source.EndsWith(value));
        Assert.False(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.False(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    /* public static void Test_IndexOfAny_String() */
    /* public static void Test_LastIndexOfAny_String() */
    /* public static void Test_IndexesOfAny_String() */

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimStart_String()
    {
        var source = new StringBuilder("xyabc");
        var values = new char[] { '1', '2' };
        var target = source.TrimStart(values); Assert.Equal("xyabc", target.ToString());

        values = ['X', 'Y'];
        target = source.TrimStart(values, char.CharEquality()); Assert.Equal("xyabc", target.ToString());
        target = source.TrimStart(values, ignoreCase: true); Assert.Equal("abc", target.ToString());
        target = source.TrimStart(values, StringComparer.OrdinalIgnoreCase); Assert.Equal("abc", target.ToString());
        target = source.TrimStart(values, StringComparison.OrdinalIgnoreCase); Assert.Equal("abc", target.ToString());
    }

    [Fact]
    public static void Test_TrimEnd_String()
    {
        var source = new StringBuilder("abcxy");
        var values = new char[] { '1', '2' };
        var target = source.TrimEnd(values); Assert.Equal("abcxy", target.ToString());

        values = ['X', 'Y'];
        target = source.TrimEnd(values, char.CharEquality()); Assert.Equal("abcxy", target.ToString());
        target = source.TrimEnd(values, ignoreCase: true); Assert.Equal("abc", target.ToString());
        target = source.TrimEnd(values, StringComparer.OrdinalIgnoreCase); Assert.Equal("abc", target.ToString());
        target = source.TrimEnd(values, StringComparison.OrdinalIgnoreCase); Assert.Equal("abc", target.ToString());
    }

    [Fact]
    public static void Test_Trim_String()
    {
        var source = new StringBuilder("xyabcxy");
        var values = new char[] { '1', '2' };
        var target = source.Trim(values); Assert.Equal("xyabcxy", target.ToString());

        values = ['X', 'Y'];
        target = source.Trim(values, char.CharEquality()); Assert.Equal("xyabcxy", target.ToString());
        target = source.Trim(values, ignoreCase: true); Assert.Equal("abc", target.ToString());
        target = source.Trim(values, StringComparer.OrdinalIgnoreCase); Assert.Equal("abc", target.ToString());
        target = source.Trim(values, StringComparison.OrdinalIgnoreCase); Assert.Equal("abc", target.ToString());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimStart_Blanks_String()
    {
        var source = new StringBuilder();
        var target = source.TrimStart(); Assert.Empty(target.ToString());

        source = new("  abc  ");
        target = source.TrimStart(); Assert.Equal("abc  ", target.ToString());

        source = new(" \n \r \t \v \f abc  ");
        target = source.TrimStart(); Assert.Equal("abc  ", target.ToString());
    }

    [Fact]
    public static void Test_TrimEnd_Blanks_String()
    {
        var source = new StringBuilder();
        var target = source.TrimEnd(); Assert.Empty(target.ToString());

        source = new("  abc  ");
        target = source.TrimEnd(); Assert.Equal("  abc", target.ToString());

        source = new("  abc \n \r \t \v \f ");
        target = source.TrimEnd(); Assert.Equal("  abc", target.ToString());
    }

    [Fact]
    public static void Test_Trim_Blanks_String()
    {
        var source = new StringBuilder();
        var target = source.Trim(); Assert.Empty(target.ToString());

        source = new("  abc  ");
        target = source.Trim(); Assert.Equal("abc", target.ToString());

        source = new(" \n \r \t \v \f abc \n \r \t \v \f ");
        target = source.Trim(); Assert.Equal("abc", target.ToString());
    }
}