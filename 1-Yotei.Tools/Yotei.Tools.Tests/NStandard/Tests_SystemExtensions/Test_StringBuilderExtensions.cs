#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public partial class Test_StringBuilderExtensions
{
    [Fact]
    public static void Test_IsEmpty()
    {
        var source = new StringBuilder(); Assert.True(source.IsEmpty);
        source = new StringBuilder("abc"); Assert.False(source.IsEmpty);
    }

    [Fact]
    public static void Test_Clone()
    {
        var source = new StringBuilder();
        var result = source.Clone();
        Assert.NotSame(source, result);
        Assert.True(result.IsEmpty);

        source = new StringBuilder("xxx");
        result = source.Clone();
        Assert.NotSame(source, result);
        Assert.Equal("xxx", result.ToString());
    }

    [Fact]
    public static void Test_Enumerate()
    {
        var source = new StringBuilder();
        var num = 0;
        foreach (var c in source) num++; Assert.Equal(0, num);
        Assert.False(source.AsEnumerable().Any());

        source = new StringBuilder("abc");
        num = 0;
        foreach (var c in source) num++; Assert.Equal(3, num);
    }

    [Fact]
    public static void Test_AsEnumerable()
    {
        var source = new StringBuilder();
        Assert.False(source.AsEnumerable().Any());

        source = new StringBuilder("abc");
        Assert.True(source.AsEnumerable().Any());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Equals()
    {
        var source = new StringBuilder();
        var other = new StringBuilder();
        Assert.True(source.Equals(other));
        Assert.True(source.Equals(other, ignoreCase: true));
        Assert.True(source.Equals(other, char.CharEquality()));
        Assert.True(source.Equals(other, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(other, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("ABC");
        other = new StringBuilder("ABC");
        Assert.True(source.Equals(other));
        Assert.True(source.Equals(other, ignoreCase: true));
        Assert.True(source.Equals(other, char.CharEquality()));
        Assert.True(source.Equals(other, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(other, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("abc");
        other = new StringBuilder("ABC");
        Assert.False(source.Equals(other));
        Assert.True(source.Equals(other, ignoreCase: true));
        Assert.False(source.Equals(other, char.CharEquality()));
        Assert.True(source.Equals(other, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(other, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_Compare()
    {
        /* Note: the way string comparison behave is not just by comparing the char value, but
         * their lexical sort order. Hence way some of the results below may sound inconsistent
         * at first sight.
         */

        var source = new StringBuilder();
        var other = new StringBuilder();
        Assert.IsZero(source.Compare(other));
        Assert.IsZero(source.Compare(other, ignoreCase: true));
        Assert.IsZero(source.Compare(other, char.CharComparer()));
        Assert.IsZero(source.Compare(other, StringComparer.OrdinalIgnoreCase));
        Assert.IsZero(source.Compare(other, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("ABC");
        other = new StringBuilder("ABC");
        Assert.IsZero(source.Compare(other));
        Assert.IsZero(source.Compare(other, ignoreCase: true));
        Assert.IsZero(source.Compare(other, char.CharComparer()));
        Assert.IsZero(source.Compare(other, StringComparer.OrdinalIgnoreCase));
        Assert.IsZero(source.Compare(other, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("abc");
        other = new StringBuilder("ABC");
        Assert.IsNegative(source.Compare(other));
        Assert.IsZero(source.Compare(other, ignoreCase: true));
        Assert.IsPositive(source.Compare(other, char.CharComparer()));
        Assert.IsZero(source.Compare(other, StringComparer.OrdinalIgnoreCase));
        Assert.IsZero(source.Compare(other, StringComparison.OrdinalIgnoreCase));

        Assert.IsNegative(source.Compare(other, ignoreCase: false));
        Assert.IsPositive(source.Compare(other, StringComparer.Ordinal));
        Assert.IsPositive(source.Compare(other, StringComparison.Ordinal));

        source = new StringBuilder("AB");
        other = new StringBuilder("ABC");
        Assert.IsNegative(source.Compare(other));
        Assert.IsNegative(source.Compare(other, ignoreCase: true));
        Assert.IsNegative(source.Compare(other, char.CharComparer()));
        Assert.IsNegative(source.Compare(other, StringComparer.OrdinalIgnoreCase));
        Assert.IsNegative(source.Compare(other, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("ABCD");
        other = new StringBuilder("ABC");
        Assert.IsPositive(source.Compare(other));
        Assert.IsPositive(source.Compare(other, ignoreCase: true));
        Assert.IsPositive(source.Compare(other, char.CharComparer()));
        Assert.IsPositive(source.Compare(other, StringComparer.OrdinalIgnoreCase));
        Assert.IsPositive(source.Compare(other, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexOf_Value()
    {
        var source = new StringBuilder("abc");
        var value = 'X';
        Assert.Equal(-1, source.IndexOf(value));
        Assert.Equal(-1, source.IndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(value, char.CharEquality()));
        Assert.Equal(-1, source.IndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOf(value, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("axbxc");
        value = 'X';
        Assert.Equal(-1, source.IndexOf(value));
        Assert.Equal(1, source.IndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(value, char.CharEquality()));
        Assert.Equal(1, source.IndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(1, source.IndexOf(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_LastIndexOf_Value()
    {
        var source = new StringBuilder("abc");
        var value = 'X';
        Assert.Equal(-1, source.LastIndexOf(value));
        Assert.Equal(-1, source.LastIndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(value, char.CharEquality()));
        Assert.Equal(-1, source.LastIndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOf(value, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("axbxc");
        value = 'X';
        Assert.Equal(-1, source.LastIndexOf(value));
        Assert.Equal(3, source.LastIndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(value, char.CharEquality()));
        Assert.Equal(3, source.LastIndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(3, source.LastIndexOf(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_IndexesOf_Value()
    {
        var source = new StringBuilder("abc");
        var value = 'X';
        Assert.SameSequence([], source.IndexesOf(value));
        Assert.SameSequence([], source.IndexesOf(value, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(value, char.CharEquality()));
        Assert.SameSequence([], source.IndexesOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([], source.IndexesOf(value, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("axbxc");
        value = 'X';
        Assert.SameSequence([], source.IndexesOf(value));
        Assert.SameSequence([1, 3], source.IndexesOf(value, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(value, char.CharEquality()));
        Assert.SameSequence([1, 3], source.IndexesOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([1, 3], source.IndexesOf(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_Contains_Value()
    {
        var source = new StringBuilder("abc");
        var value = 'X';
        Assert.False(source.Contains(value));
        Assert.False(source.Contains(value, ignoreCase: true));
        Assert.False(source.Contains(value, char.CharEquality()));
        Assert.False(source.Contains(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.Contains(value, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("axbxc");
        value = 'X';
        Assert.False(source.Contains(value));
        Assert.True(source.Contains(value, ignoreCase: true));
        Assert.False(source.Contains(value, char.CharEquality()));
        Assert.True(source.Contains(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Contains(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_StartsWith_Value()
    {
        var source = new StringBuilder("abc");
        var value = 'X';
        Assert.False(source.StartsWith(value));
        Assert.False(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.False(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("xab");
        value = 'X';
        Assert.False(source.StartsWith(value));
        Assert.True(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.True(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_EndsWith_Value()
    {
        var source = new StringBuilder("abc");
        var value = 'X';
        Assert.False(source.EndsWith(value));
        Assert.False(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.False(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("abx");
        value = 'X';
        Assert.False(source.EndsWith(value));
        Assert.True(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.True(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimStart_Value()
    {
        var source = new StringBuilder();
        var value = 'X';
        Assert.Equal("", source.TrimStart(value).ToString());
        Assert.Equal("", source.TrimStart(value, ignoreCase: true).ToString());
        Assert.Equal("", source.TrimStart(value, char.CharEquality()).ToString());
        Assert.Equal("", source.TrimStart(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.TrimStart(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = new StringBuilder("ab"); Assert.Equal("ab", source.TrimStart(value).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.TrimStart(value, ignoreCase: true).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.TrimStart(value, char.CharEquality()).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.TrimStart(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.TrimStart(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = new StringBuilder("xxabc"); Assert.Equal("xxabc", source.TrimStart(value).ToString());
        source = new StringBuilder("xxabc"); Assert.Equal("abc", source.TrimStart(value, ignoreCase: true).ToString());
        source = new StringBuilder("xxabc"); Assert.Equal("xxabc", source.TrimStart(value, char.CharEquality()).ToString());
        source = new StringBuilder("xxabc"); Assert.Equal("abc", source.TrimStart(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new StringBuilder("xxabc"); Assert.Equal("abc", source.TrimStart(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_TrimEnd_Value()
    {
        var source = new StringBuilder();
        var value = 'X';
        Assert.Equal("", source.TrimEnd(value).ToString());
        Assert.Equal("", source.TrimEnd(value, ignoreCase: true).ToString());
        Assert.Equal("", source.TrimEnd(value, char.CharEquality()).ToString());
        Assert.Equal("", source.TrimEnd(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.TrimEnd(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = new StringBuilder("ab"); Assert.Equal("ab", source.TrimEnd(value).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.TrimEnd(value, ignoreCase: true).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.TrimEnd(value, char.CharEquality()).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.TrimEnd(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.TrimEnd(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = new StringBuilder("abcxx"); Assert.Equal("abcxx", source.TrimEnd(value).ToString());
        source = new StringBuilder("abcxx"); Assert.Equal("abc", source.TrimEnd(value, ignoreCase: true).ToString());
        source = new StringBuilder("abcxx"); Assert.Equal("abcxx", source.TrimEnd(value, char.CharEquality()).ToString());
        source = new StringBuilder("abcxx"); Assert.Equal("abc", source.TrimEnd(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new StringBuilder("abcxx"); Assert.Equal("abc", source.TrimEnd(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_Trim_Value()
    {
        var source = new StringBuilder();
        var value = 'X';
        Assert.Equal("", source.Trim(value).ToString());
        Assert.Equal("", source.Trim(value, ignoreCase: true).ToString());
        Assert.Equal("", source.Trim(value, char.CharEquality()).ToString());
        Assert.Equal("", source.Trim(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.Trim(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = new StringBuilder("ab"); Assert.Equal("ab", source.Trim(value).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.Trim(value, ignoreCase: true).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.Trim(value, char.CharEquality()).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.Trim(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.Trim(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = new StringBuilder("xxabcxx"); Assert.Equal("xxabcxx", source.Trim(value).ToString());
        source = new StringBuilder("xxabcxx"); Assert.Equal("abc", source.Trim(value, ignoreCase: true).ToString());
        source = new StringBuilder("xxabcxx"); Assert.Equal("xxabcxx", source.Trim(value, char.CharEquality()).ToString());
        source = new StringBuilder("xxabcxx"); Assert.Equal("abc", source.Trim(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new StringBuilder("xxabcxx"); Assert.Equal("abc", source.Trim(value, StringComparison.OrdinalIgnoreCase).ToString());
    }
}

// ========================================================
public partial class Test_StringExtensions
{
    [Fact]
    public static void Test_Remove_Value()
    {
        static StringBuilder GetSource() => new("axbxc");
        var value = 'X';
        
        var source = GetSource(); Assert.Equal("axbxc", source.Remove(value).ToString());
        source = GetSource(); Assert.Equal("abxc", source.Remove(value, ignoreCase: true).ToString());
        source = GetSource(); Assert.Equal("axbxc", source.Remove(value, char.CharEquality()).ToString());
        source = GetSource(); Assert.Equal("abxc", source.Remove(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = GetSource(); Assert.Equal("abxc", source.Remove(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_RemoveLast_Value()
    {
        static StringBuilder GetSource() => new("axbxc");
        var value = 'X';

        var source = GetSource(); Assert.Equal("axbxc", source.RemoveLast(value).ToString());
        source = GetSource(); Assert.Equal("axbc", source.RemoveLast(value, ignoreCase: true).ToString());
        source = GetSource(); Assert.Equal("axbxc", source.RemoveLast(value, char.CharEquality()).ToString());
        source = GetSource(); Assert.Equal("axbc", source.RemoveLast(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = GetSource(); Assert.Equal("axbc", source.RemoveLast(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_RemoveAll_Value()
    {
        static StringBuilder GetSource() => new("axbxc");
        var value = 'X';

        var source = GetSource(); Assert.Equal("axbxc", source.RemoveAll(value).ToString());
        source = GetSource(); Assert.Equal("abc", source.RemoveAll(value, ignoreCase: true).ToString());
        source = GetSource(); Assert.Equal("axbxc", source.RemoveAll(value, char.CharEquality()).ToString());
        source = GetSource(); Assert.Equal("abc", source.RemoveAll(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = GetSource(); Assert.Equal("abc", source.RemoveAll(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Clear()
    {
        var source = new StringBuilder();
        source.Clear();
        Assert.True(source.IsEmpty);

        source = new StringBuilder("abc");
        source.Clear();
        Assert.True(source.IsEmpty);
    }
}