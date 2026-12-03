#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public static partial class Test_StringBuilderExtensions
{
    [Fact]
    public static void Test_IsEmpty()
    {
        var source = new StringBuilder(); Assert.True(source.IsEmpty);
        source.Append("abc"); Assert.False(source.IsEmpty);

        source.Clear();
        Assert.True(source.Capacity > 0);
        Assert.True(source.IsEmpty);
    }

    [Fact]
    public static void Test_Clone()
    {
        var source = new StringBuilder();
        var result = source.Clone(); Assert.True(result.IsEmpty);

        source <<= "abc";
        result = source.Clone(); Assert.Equal("abc", result.ToString());
    }

    // ----------------------------------------------------

    [SuppressMessage("", "IDE0079")]
    [SuppressMessage("", "CA1834")]
    [Fact]
    public static void Test_Equals()
    {
        var source = new StringBuilder();
        var target = new StringBuilder();
        Assert.True(source.Equals(target)); // specific overriden
        Assert.False(((object)source).Equals(target)); // base overriden
        Assert.False(source == target); // operator not overriden

        source = new StringBuilder(100);
        target = new StringBuilder(1000);
        Assert.True(source.Equals(target));
        Assert.False(source == target);

        source.Append("abc");
        target.Append("ab");
        Assert.False(source.Equals(target));
        Assert.False(source == target);

        target.Append("c");
        Assert.True(source.Equals(target));
        Assert.False(source == target);
    }

    [Fact]
    public static void Test_Equals_Custom()
    {
        var source = new StringBuilder();
        var target = new StringBuilder();
        Assert.True(source.Equals(target));
        Assert.True(source.Equals(target, ignoreCase: true));
        Assert.True(source.Equals(target, char.CharEquality()));
        Assert.True(source.Equals(target, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(target, StringComparison.OrdinalIgnoreCase));

        source <<= "abc";
        target <<= "ABC";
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
        var source = new StringBuilder();
        var value = 'x';
        Assert.Equal(-1, source.IndexOf(value));
        Assert.Equal(-1, source.IndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(value, char.CharEquality()));
        Assert.Equal(-1, source.IndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOf(value, StringComparison.OrdinalIgnoreCase));

        source <<= "abXc";
        Assert.Equal(-1, source.IndexOf(value));
        Assert.Equal(2, source.IndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(value, char.CharEquality()));
        Assert.Equal(2, source.IndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(2, source.IndexOf(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_LastIndexOf_Char()
    {
        var source = new StringBuilder();
        var value = 'x';
        Assert.Equal(-1, source.LastIndexOf(value));
        Assert.Equal(-1, source.LastIndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(value, char.CharEquality()));
        Assert.Equal(-1, source.LastIndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOf(value, StringComparison.OrdinalIgnoreCase));

        source <<= "abXc";
        Assert.Equal(-1, source.LastIndexOf(value));
        Assert.Equal(2, source.LastIndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(value, char.CharEquality()));
        Assert.Equal(2, source.LastIndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(2, source.LastIndexOf(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_IndexesOf_Char()
    {
        var source = new StringBuilder();
        var value = 'x';
        Assert.SameSequence([], source.IndexesOf(value));
        Assert.SameSequence([], source.IndexesOf(value, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(value, char.CharEquality()));
        Assert.SameSequence([], source.IndexesOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([], source.IndexesOf(value, StringComparison.OrdinalIgnoreCase));

        source <<= "aXbXc";
        Assert.SameSequence([], source.IndexesOf(value));
        Assert.SameSequence([1, 3], source.IndexesOf(value, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(value, char.CharEquality()));
        Assert.SameSequence([1, 3], source.IndexesOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([1, 3], source.IndexesOf(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_Contains_Char()
    {
        var source = new StringBuilder();
        var value = 'x';
        Assert.False(source.Contains(value));
        Assert.False(source.Contains(value, ignoreCase: true));
        Assert.False(source.Contains(value, char.CharEquality()));
        Assert.False(source.Contains(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.Contains(value, StringComparison.OrdinalIgnoreCase));

        source <<= "abXc";
        Assert.False(source.Contains(value));
        Assert.True(source.Contains(value, ignoreCase: true));
        Assert.False(source.Contains(value, char.CharEquality()));
        Assert.True(source.Contains(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Contains(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_StartsWith_Char()
    {
        var source = new StringBuilder();
        var value = 'x';
        Assert.False(source.StartsWith(value));
        Assert.False(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.False(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));

        source <<= "Xab";
        Assert.False(source.StartsWith(value));
        Assert.True(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.True(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_EndsWith_Char()
    {
        var source = new StringBuilder();
        var value = 'x';
        Assert.False(source.EndsWith(value));
        Assert.False(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.False(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));

        source <<= "abX";
        Assert.False(source.EndsWith(value));
        Assert.True(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.True(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Trim_Alike_Default()
    {
        var source = new StringBuilder();
        Assert.Equal("", source.TrimStart().ToString());
        Assert.Equal("", source.TrimEnd().ToString());
        Assert.Equal("", source.Trim().ToString());

        source <<= " ab "; Assert.Equal("ab ", source.TrimStart().ToString());
        source <<= " ab "; Assert.Equal(" ab", source.TrimEnd().ToString());
        source <<= " ab "; Assert.Equal("ab", source.Trim().ToString());
    }

    [Fact]
    public static void Test_TrimStart_Char()
    {
        var source = new StringBuilder();
        var value = 'x';
        source <<= ""; Assert.Equal("", source.TrimStart(value).ToString());
        source <<= ""; Assert.Equal("", source.TrimStart(value, ignoreCase: true).ToString());
        source <<= ""; Assert.Equal("", source.TrimStart(value, char.CharEquality()).ToString());
        source <<= ""; Assert.Equal("", source.TrimStart(value, StringComparer.OrdinalIgnoreCase).ToString());
        source <<= ""; Assert.Equal("", source.TrimStart(value, StringComparison.OrdinalIgnoreCase).ToString());

        source <<= "xXab"; Assert.Equal("Xab", source.TrimStart(value).ToString());
        source <<= "xXab"; Assert.Equal("ab", source.TrimStart(value, ignoreCase: true).ToString());
        source <<= "xXab"; Assert.Equal("Xab", source.TrimStart(value, char.CharEquality()).ToString());
        source <<= "xXab"; Assert.Equal("ab", source.TrimStart(value, StringComparer.OrdinalIgnoreCase).ToString());
        source <<= "xXab"; Assert.Equal("ab", source.TrimStart(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_TrimEnd_Char()
    {
        var source = new StringBuilder();
        var value = 'x';
        source <<= ""; Assert.Equal("", source.TrimEnd(value).ToString());
        source <<= ""; Assert.Equal("", source.TrimEnd(value, ignoreCase: true).ToString());
        source <<= ""; Assert.Equal("", source.TrimEnd(value, char.CharEquality()).ToString());
        source <<= ""; Assert.Equal("", source.TrimEnd(value, StringComparer.OrdinalIgnoreCase).ToString());
        source <<= ""; Assert.Equal("", source.TrimEnd(value, StringComparison.OrdinalIgnoreCase).ToString());

        source <<= "abXx"; Assert.Equal("abX", source.TrimEnd(value).ToString());
        source <<= "abXx"; Assert.Equal("ab", source.TrimEnd(value, ignoreCase: true).ToString());
        source <<= "abXx"; Assert.Equal("abX", source.TrimEnd(value, char.CharEquality()).ToString());
        source <<= "abXx"; Assert.Equal("ab", source.TrimEnd(value, StringComparer.OrdinalIgnoreCase).ToString());
        source <<= "abXx"; Assert.Equal("ab", source.TrimEnd(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_Trim_Char()
    {
        var source = new StringBuilder();
        var value = 'x';
        source <<= ""; Assert.Equal("", source.Trim(value).ToString());
        source <<= ""; Assert.Equal("", source.Trim(value, ignoreCase: true).ToString());
        source <<= ""; Assert.Equal("", source.Trim(value, char.CharEquality()).ToString());
        source <<= ""; Assert.Equal("", source.Trim(value, StringComparer.OrdinalIgnoreCase).ToString());
        source <<= ""; Assert.Equal("", source.Trim(value, StringComparison.OrdinalIgnoreCase).ToString());

        source <<= "xXabXx"; Assert.Equal("XabX", source.Trim(value).ToString());
        source <<= "xXabXx"; Assert.Equal("ab", source.Trim(value, ignoreCase: true).ToString());
        source <<= "xXabXx"; Assert.Equal("XabX", source.Trim(value, char.CharEquality()).ToString());
        source <<= "xXabXx"; Assert.Equal("ab", source.Trim(value, StringComparer.OrdinalIgnoreCase).ToString());
        source <<= "xXabXx"; Assert.Equal("ab", source.Trim(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    // ----------------------------------------------------

    // [Fact] public static void Test_Add() ==> source.Append(...);

    // ----------------------------------------------------

    // [Fact] public static void Test_Insert() ==> source.Insert(...);

    // ----------------------------------------------------

    // [Fact] public static void Test_RemoveAt() ==> source.Remove(index, count);

    // ----------------------------------------------------

    [Fact]
    public static void Test_Remove_Char()
    {
        var source = new StringBuilder();
        var value = 'x';
        source <<= "aXbxc"; Assert.Equal("aXbc", source.Remove(value).ToString());
        source <<= "aXbxc"; Assert.Equal("abxc", source.Remove(value, ignoreCase: true).ToString());
        source <<= "aXbxc"; Assert.Equal("aXbc", source.Remove(value, char.CharEquality()).ToString());
        source <<= "aXbxc"; Assert.Equal("abxc", source.Remove(value, StringComparer.OrdinalIgnoreCase).ToString());
        source <<= "aXbxc"; Assert.Equal("abxc", source.Remove(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_RemoveLast_Char()
    {
        var source = new StringBuilder();
        var value = 'x';
        source <<= "axbXc"; Assert.Equal("abXc", source.RemoveLast(value).ToString());
        source <<= "axbXc"; Assert.Equal("axbc", source.RemoveLast(value, ignoreCase: true).ToString());
        source <<= "axbXc"; Assert.Equal("abXc", source.RemoveLast(value, char.CharEquality()).ToString());
        source <<= "axbXc"; Assert.Equal("axbc", source.RemoveLast(value, StringComparer.OrdinalIgnoreCase).ToString());
        source <<= "axbXc"; Assert.Equal("axbc", source.RemoveLast(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_RemoveAll_Char()
    {
        var source = new StringBuilder();
        var value = 'x';
        source <<= "axXbXxc"; Assert.Equal("aXbXc", source.RemoveAll(value).ToString());
        source <<= "axXbXxc"; Assert.Equal("abc", source.RemoveAll(value, ignoreCase: true).ToString());
        source <<= "axXbXxc"; Assert.Equal("aXbXc", source.RemoveAll(value, char.CharEquality()).ToString());
        source <<= "axXbXxc"; Assert.Equal("abc", source.RemoveAll(value, StringComparer.OrdinalIgnoreCase).ToString());
        source <<= "axXbXxc"; Assert.Equal("abc", source.RemoveAll(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    // ----------------------------------------------------

    // [Fact] public static void Test_Clear() ==> source.Clear();
}