#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public static partial class Test_StringBuilderExtensions
{
    [Fact]
    public static void Test_Equals()
    {
        var source = new StringBuilder();
        var target = new StringBuilder();
        Assert.True(source.Equals(target));
        Assert.True(source.Equals(target, ignoreCase: true));
        Assert.True(source.Equals(target, char.CharEquality()));
        Assert.True(source.Equals(target, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(target, StringComparison.OrdinalIgnoreCase));

        source = new("abc");
        target = new("ABC");
        Assert.False(source.Equals(target));
        Assert.True(source.Equals(target, ignoreCase: true));
        Assert.False(source.Equals(target, char.CharEquality()));
        Assert.True(source.Equals(target, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(target, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexOf_Char()
    {
        var value = 'x';
        var source = new StringBuilder();
        Assert.Equal(-1, source.IndexOf(value));
        Assert.Equal(-1, source.IndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(value, char.CharEquality()));
        Assert.Equal(-1, source.IndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOf(value, StringComparison.OrdinalIgnoreCase));

        source = new("---");
        Assert.Equal(-1, source.IndexOf(value));
        Assert.Equal(-1, source.IndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(value, char.CharEquality()));
        Assert.Equal(-1, source.IndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOf(value, StringComparison.OrdinalIgnoreCase));

        source = new("X-x");
        Assert.Equal(2, source.IndexOf(value));
        Assert.Equal(0, source.IndexOf(value, ignoreCase: true));
        Assert.Equal(2, source.IndexOf(value, char.CharEquality()));
        Assert.Equal(0, source.IndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(0, source.IndexOf(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_LastIndexOf_Char()
    {
        var value = 'x';
        var source = new StringBuilder();
        Assert.Equal(-1, source.LastIndexOf(value));
        Assert.Equal(-1, source.LastIndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(value, char.CharEquality()));
        Assert.Equal(-1, source.LastIndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOf(value, StringComparison.OrdinalIgnoreCase));

        source = new("---");
        Assert.Equal(-1, source.LastIndexOf(value));
        Assert.Equal(-1, source.LastIndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(value, char.CharEquality()));
        Assert.Equal(-1, source.LastIndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOf(value, StringComparison.OrdinalIgnoreCase));

        source = new("x-X");
        Assert.Equal(0, source.LastIndexOf(value));
        Assert.Equal(2, source.LastIndexOf(value, ignoreCase: true));
        Assert.Equal(0, source.LastIndexOf(value, char.CharEquality()));
        Assert.Equal(2, source.LastIndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(2, source.LastIndexOf(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_IndexesOf_Char()
    {
        List<int> result;
        var value = 'x';
        var source = new StringBuilder();
        result = source.IndexesOf(value); Assert.Empty(result);
        result = source.IndexesOf(value, ignoreCase: true); Assert.Empty(result);
        result = source.IndexesOf(value, char.CharEquality()); Assert.Empty(result);
        result = source.IndexesOf(value, StringComparer.OrdinalIgnoreCase); Assert.Empty(result);
        result = source.IndexesOf(value, StringComparison.OrdinalIgnoreCase); Assert.Empty(result);

        source = new("-x-X-");
        result = source.IndexesOf(value); Assert.True(result is [1]);
        result = source.IndexesOf(value, ignoreCase: true); Assert.True(result is [1, 3]);
        result = source.IndexesOf(value, char.CharEquality()); Assert.True(result is [1]);
        result = source.IndexesOf(value, StringComparer.OrdinalIgnoreCase); Assert.True(result is [1, 3]);
        result = source.IndexesOf(value, StringComparison.OrdinalIgnoreCase); Assert.True(result is [1, 3]);
    }

    [Fact]
    public static void Test_Contains_Char()
    {
        var value = 'x';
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

        source = new("-X-");
        Assert.False(source.Contains(value));
        Assert.True(source.Contains(value, ignoreCase: true));
        Assert.False(source.Contains(value, char.CharEquality()));
        Assert.True(source.Contains(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Contains(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_StartsWith_Char()
    {
        var value = 'x';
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

        source = new("X--");
        Assert.False(source.StartsWith(value));
        Assert.True(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.True(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_EndsWith_Char()
    {
        var value = 'x';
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

        source = new("--X");
        Assert.False(source.EndsWith(value));
        Assert.True(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.True(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexOfAny_Char()
    {
        char[] values = ['x', 'y', 'z'];
        var source = new StringBuilder();
        Assert.Equal(-1, source.IndexOfAny(values));
        Assert.Equal(-1, source.IndexOfAny(values, ignoreCase: true));
        Assert.Equal(-1, source.IndexOfAny(values, char.CharEquality()));
        Assert.Equal(-1, source.IndexOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOfAny(values, StringComparison.OrdinalIgnoreCase));

        source = new("abc");
        Assert.Equal(-1, source.IndexOfAny(values));
        Assert.Equal(-1, source.IndexOfAny(values, ignoreCase: true));
        Assert.Equal(-1, source.IndexOfAny(values, char.CharEquality()));
        Assert.Equal(-1, source.IndexOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOfAny(values, StringComparison.OrdinalIgnoreCase));

        source = new("-Z-x-");
        Assert.Equal(3, source.IndexOfAny(values));
        Assert.Equal(1, source.IndexOfAny(values, ignoreCase: true));
        Assert.Equal(3, source.IndexOfAny(values, char.CharEquality()));
        Assert.Equal(1, source.IndexOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(1, source.IndexOfAny(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_LastIndexOfAny_Char()
    {
        char[] values = ['x', 'y', 'z'];
        var source = new StringBuilder();
        Assert.Equal(-1, source.LastIndexOfAny(values));
        Assert.Equal(-1, source.LastIndexOfAny(values, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOfAny(values, char.CharEquality()));
        Assert.Equal(-1, source.LastIndexOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOfAny(values, StringComparison.OrdinalIgnoreCase));

        source = new("abc");
        Assert.Equal(-1, source.LastIndexOfAny(values));
        Assert.Equal(-1, source.LastIndexOfAny(values, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOfAny(values, char.CharEquality()));
        Assert.Equal(-1, source.LastIndexOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOfAny(values, StringComparison.OrdinalIgnoreCase));

        source = new("-x-Y-");
        Assert.Equal(1, source.LastIndexOfAny(values));
        Assert.Equal(3, source.LastIndexOfAny(values, ignoreCase: true));
        Assert.Equal(1, source.LastIndexOfAny(values, char.CharEquality()));
        Assert.Equal(3, source.LastIndexOfAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(3, source.LastIndexOfAny(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_ContainsAny_Char()
    {
        char[] values = ['x', 'y', 'z'];
        var source = new StringBuilder();
        Assert.False(source.ContainsAny(values));
        Assert.False(source.ContainsAny(values, ignoreCase: true));
        Assert.False(source.ContainsAny(values, char.CharEquality()));
        Assert.False(source.ContainsAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.ContainsAny(values, StringComparison.OrdinalIgnoreCase));

        source = new("abc");
        Assert.False(source.ContainsAny(values));
        Assert.False(source.ContainsAny(values, ignoreCase: true));
        Assert.False(source.ContainsAny(values, char.CharEquality()));
        Assert.False(source.ContainsAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.ContainsAny(values, StringComparison.OrdinalIgnoreCase));

        source = new("-Y-");
        Assert.False(source.ContainsAny(values));
        Assert.True(source.ContainsAny(values, ignoreCase: true));
        Assert.False(source.ContainsAny(values, char.CharEquality()));
        Assert.True(source.ContainsAny(values, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.ContainsAny(values, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimStart_Char()
    {
        StringBuilder source;
        StringBuilder target;

        source = new("xabc");
        target = source.TrimStart('X'); Assert.Equal("xabc", target.ToString());
        target = source.TrimStart('X', char.CharEquality()); Assert.Equal("xabc", target.ToString());

        source = new("xxxabc");
        target = source.TrimStart('x'); Assert.Equal("abc", target.ToString());
        target = source.TrimStart('X', ignoreCase: true); Assert.Equal("abc", target.ToString());
        target = source.TrimStart('X', StringComparer.OrdinalIgnoreCase); Assert.Equal("abc", target.ToString());
        target = source.TrimStart('X', StringComparison.OrdinalIgnoreCase); Assert.Equal("abc", target.ToString());
    }

    [Fact]
    public static void Test_TrimEnd_Char()
    {
        StringBuilder source;
        StringBuilder target;

        source = new("abcx");
        target = source.TrimEnd('X'); Assert.Equal("abcx", target.ToString());
        target = source.TrimEnd('X', char.CharEquality()); Assert.Equal("abcx", target.ToString());

        source = new("abcxxx");
        target = source.TrimEnd('x'); Assert.Equal("abc", target.ToString());
        target = source.TrimEnd('X', ignoreCase: true); Assert.Equal("abc", target.ToString());
        target = source.TrimEnd('X', StringComparer.OrdinalIgnoreCase); Assert.Equal("abc", target.ToString());
        target = source.TrimEnd('X', StringComparison.OrdinalIgnoreCase); Assert.Equal("abc", target.ToString());
    }

    [Fact]
    public static void Test_Trim_Char()
    {
        StringBuilder source;
        StringBuilder target;

        source = new("xabcx");
        target = source.Trim('X'); Assert.Equal("xabcx", target.ToString());
        target = source.Trim('X', char.CharEquality()); Assert.Equal("xabcx", target.ToString());

        source = new("xxxabcxxx");
        target = source.Trim('x'); Assert.Equal("abc", target.ToString());
        target = source.Trim('X', ignoreCase: true); Assert.Equal("abc", target.ToString());
        target = source.Trim('X', StringComparer.OrdinalIgnoreCase); Assert.Equal("abc", target.ToString());
        target = source.Trim('X', StringComparison.OrdinalIgnoreCase); Assert.Equal("abc", target.ToString());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Remove_Char()
    {
        var source = new StringBuilder();
        var target = source.Remove('x'); Assert.Empty(target.ToString());

        source = new("-x-x-"); target = source.Remove('X'); Assert.Equal("-x-x-", target.ToString());
        source = new("-x-x-"); target = source.Remove('X', ignoreCase: true); Assert.Equal("--x-", target.ToString());
        source = new("-x-x-"); target = source.Remove('X', char.CharEquality()); Assert.Equal("-x-x-", target.ToString());
        source = new("-x-x-"); target = source.Remove('X', StringComparer.OrdinalIgnoreCase); Assert.Equal("--x-", target.ToString());
        source = new("-x-x-"); target = source.Remove('X', StringComparison.OrdinalIgnoreCase); Assert.Equal("--x-", target.ToString());
    }

    [Fact]
    public static void Test_RemoveLast_Char()
    {
        var source = new StringBuilder();
        var target = source.RemoveLast('x'); Assert.Empty(target.ToString());

        source = new("-x-x-"); target = source.RemoveLast('X'); Assert.Equal("-x-x-", target.ToString());
        source = new("-x-x-"); target = source.RemoveLast('X', ignoreCase: true); Assert.Equal("-x--", target.ToString());
        source = new("-x-x-"); target = source.RemoveLast('X', char.CharEquality()); Assert.Equal("-x-x-", target.ToString());
        source = new("-x-x-"); target = source.RemoveLast('X', StringComparer.OrdinalIgnoreCase); Assert.Equal("-x--", target.ToString());
        source = new("-x-x-"); target = source.RemoveLast('X', StringComparison.OrdinalIgnoreCase); Assert.Equal("-x--", target.ToString());
    }

    [Fact]
    public static void Test_RemoveAll_Char()
    {
        var source = new StringBuilder();
        var target = source.RemoveAll('x'); Assert.Empty(target.ToString());

        source = new("-x-x-"); target = source.RemoveAll('X'); Assert.Equal("-x-x-", target.ToString());
        source = new("-x-x-"); target = source.RemoveAll('X', ignoreCase: true); Assert.Equal("---", target.ToString());
        source = new("-x-x-"); target = source.RemoveAll('X', char.CharEquality()); Assert.Equal("-x-x-", target.ToString());
        source = new("-x-x-"); target = source.RemoveAll('X', StringComparer.OrdinalIgnoreCase); Assert.Equal("---", target.ToString());
        source = new("-x-x-"); target = source.RemoveAll('X', StringComparison.OrdinalIgnoreCase); Assert.Equal("---", target.ToString());
    }
}