#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public partial class Test_StringExtensions : Item_TestHelpers
{
    [Fact]
    public static void Test_RemoveDiacritics()
    {
        string value, temp;

        value = "é"; temp = value.RemoveDiacritics(); Assert.Equal("e", temp);
        value = "É"; temp = value.RemoveDiacritics(); Assert.Equal("E", temp);
        value = "ñ"; temp = value.RemoveDiacritics(); Assert.Equal("n", temp);
        value = "Ñ"; temp = value.RemoveDiacritics(); Assert.Equal("N", temp);
        value = "ç"; temp = value.RemoveDiacritics(); Assert.Equal("c", temp);
        value = "Ç"; temp = value.RemoveDiacritics(); Assert.Equal("C", temp);
        value = "ü"; temp = value.RemoveDiacritics(); Assert.Equal("u", temp);
        value = "Ü"; temp = value.RemoveDiacritics(); Assert.Equal("U", temp);
        value = "ô"; temp = value.RemoveDiacritics(); Assert.Equal("o", temp);
        value = "Ô"; temp = value.RemoveDiacritics(); Assert.Equal("O", temp);
        value = "à"; temp = value.RemoveDiacritics(); Assert.Equal("a", temp);
        value = "À"; temp = value.RemoveDiacritics(); Assert.Equal("A", temp);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_NullWhenEmpty_With_Trim()
    {
        string? source = null;
        string? result = source.NullWhenEmpty(true);
        Assert.Null(result);

        source = "";
        result = source.NullWhenEmpty(true);
        Assert.Null(result);

        source = " ";
        result = source.NullWhenEmpty(true);
        Assert.Null(result);
    }

    [Fact]
    public static void Test_NullWhenEmpty_No_Trim()
    {
        string? source = null;
        string? result = source.NullWhenEmpty(false);
        Assert.Null(result);

        source = "";
        result = source.NullWhenEmpty(false);
        Assert.Null(result);

        source = " ";
        result = source.NullWhenEmpty(false); // spaces not removed!
        Assert.NotNull(result);
        Assert.Equal(" ", result);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_NotNullNotEmpty_With_Trim()
    {
        string? source = null;
        try { source.NotNullNotEmpty(true); Assert.Fail(""); }
        catch (ArgumentNullException) { }

        source = string.Empty;
        try { source.NotNullNotEmpty(true); Assert.Fail(""); }
        catch (EmptyException) { }

        source = " ";
        try { source.NotNullNotEmpty(true); Assert.Fail(""); }
        catch (EmptyException) { }
    }

    [Fact]
    public static void Test_NotNullNotEmpty_No_Trim()
    {
        string? source = null;
        try { source.NotNullNotEmpty(false); Assert.Fail(""); }
        catch (ArgumentNullException) { }

        source = string.Empty;
        try { source.NotNullNotEmpty(false); Assert.Fail(""); }
        catch (EmptyException) { }

        source = " ";
        Assert.Equal(" ", source.NotNullNotEmpty(false));
    }
}

// ========================================================
public partial class Test_StringExtensions
{
    [Fact]
    public static void Test_IsEmpty()
    {
        var source = ""; Assert.True(source.IsEmpty);
        source = "abc"; Assert.False(source.IsEmpty);
    }

    // ----------------------------------------------------

    [SuppressMessage("", "IDE0079")]
    [SuppressMessage("", "xUnit2010")]
    [Fact]
    public static void Test_Equals()
    {
        var source = "";
        var target = "";
        Assert.True(source.Equals(target));
        Assert.True(source.Equals(target, ignoreCase: false));
        Assert.True(source.Equals(target, StringComparer.Ordinal));
        Assert.True(source.Equals(target, StringComparison.Ordinal));

        source = "ABC";
        target = "ABC";
        Assert.True(source.Equals(target));
        Assert.True(source.Equals(target, ignoreCase: false));
        Assert.True(source.Equals(target, StringComparer.Ordinal));
        Assert.True(source.Equals(target, StringComparison.Ordinal));

        source = "abc";
        target = "ABC";
        Assert.False(source.Equals(target));
        Assert.False(source.Equals(target, ignoreCase: false));
        Assert.False(source.Equals(target, StringComparer.Ordinal));
        Assert.False(source.Equals(target, StringComparison.Ordinal));

        Assert.True(source.Equals(target, ignoreCase: true));
        Assert.True(source.Equals(target, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(target, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_Compare()
    {
        // Comparing strings follow two criteria: the char value oriented one, and the lexical
        // oriented one, which is the one given by StringComparison-alike elements.

        var source = "";
        var target = "";
        Assert.IsZero(source.CompareTo(target));

        source = "ABC";
        target = "ABC";
        Assert.IsZero(source.Compare(target));
        Assert.IsZero(source.Compare(target, ignoreCase: false));
        Assert.IsZero(source.Compare(target, StringComparison.Ordinal));
        Assert.IsZero(source.CompareTo(target, StringComparer.Ordinal));

        source = "abc";
        target = "ABC";
        Assert.IsNegative(source.Compare(target));
        Assert.IsNegative(source.Compare(target, ignoreCase: false));
        Assert.IsPositive(source.Compare(target, StringComparison.Ordinal));
        Assert.IsPositive(source.CompareTo(target, StringComparer.Ordinal));

        Assert.IsZero(source.Compare(target, ignoreCase: true));
        Assert.IsZero(source.Compare(target, StringComparison.OrdinalIgnoreCase));
        Assert.IsZero(source.CompareTo(target, StringComparer.OrdinalIgnoreCase));

        Assert.IsNegative(string.Compare(source, target));
        Assert.IsNegative(string.Compare(source, target, ignoreCase: false));
        Assert.IsPositive(string.Compare(source, target, StringComparison.Ordinal));
        Assert.IsPositive(string.Compare(source, target, StringComparer.Ordinal));

        Assert.IsZero(string.Compare(source, target, ignoreCase: true));
        Assert.IsZero(string.Compare(source, target, StringComparison.OrdinalIgnoreCase));
        Assert.IsZero(string.Compare(source, target, StringComparer.OrdinalIgnoreCase));
    }
}

// ========================================================
public partial class Test_StringExtensions
{
    [Fact]
    public static void Test_IndexOf_Value()
    {
        var source = "abc";
        var value = 'X';
        Assert.Equal(-1, source.IndexOf(value));
        Assert.Equal(-1, source.IndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(value, char.CharEquality()));
        Assert.Equal(-1, source.IndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOf(value, StringComparison.OrdinalIgnoreCase));

        source = "axbxc";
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
        var source = "abc";
        var value = 'X';
        Assert.Equal(-1, source.LastIndexOf(value));
        Assert.Equal(-1, source.LastIndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(value, char.CharEquality()));
        Assert.Equal(-1, source.LastIndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOf(value, StringComparison.OrdinalIgnoreCase));

        source = "axbxc";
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
        var source = "abc";
        var value = 'X';
        Assert.SameSequence([], source.IndexesOf(value));
        Assert.SameSequence([], source.IndexesOf(value, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(value, char.CharEquality()));
        Assert.SameSequence([], source.IndexesOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([], source.IndexesOf(value, StringComparison.OrdinalIgnoreCase));

        source = "axbxc";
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
        var source = "abc";
        var value = 'X';
        Assert.False(source.Contains(value));
        Assert.False(source.Contains(value, ignoreCase: true));
        Assert.False(source.Contains(value, char.CharEquality()));
        Assert.False(source.Contains(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.Contains(value, StringComparison.OrdinalIgnoreCase));

        source = "axbxc";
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
        var source = "abc";
        var value = 'X';
        Assert.False(source.StartsWith(value));
        Assert.False(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.False(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));

        source = "xab";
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
        var source = "abc";
        var value = 'X';
        Assert.False(source.EndsWith(value));
        Assert.False(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.False(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));

        source = "abx";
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
        var source = "";
        var value = 'X';
        Assert.Equal("", source.TrimStart(value).ToString());
        Assert.Equal("", source.TrimStart(value, ignoreCase: true).ToString());
        Assert.Equal("", source.TrimStart(value, char.CharEquality()).ToString());
        Assert.Equal("", source.TrimStart(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.TrimStart(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = "ab";
        Assert.Equal("ab", source.TrimStart(value).ToString());
        Assert.Equal("ab", source.TrimStart(value, ignoreCase: true).ToString());
        Assert.Equal("ab", source.TrimStart(value, char.CharEquality()).ToString());
        Assert.Equal("ab", source.TrimStart(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("ab", source.TrimStart(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = "xxabc";
        Assert.Equal("xxabc", source.TrimStart(value).ToString());
        Assert.Equal("abc", source.TrimStart(value, ignoreCase: true).ToString());
        Assert.Equal("xxabc", source.TrimStart(value, char.CharEquality()).ToString());
        Assert.Equal("abc", source.TrimStart(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("abc", source.TrimStart(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_TrimEnd_Value()
    {
        var source = "";
        var value = 'X';
        Assert.Equal("", source.TrimEnd(value).ToString());
        Assert.Equal("", source.TrimEnd(value, ignoreCase: true).ToString());
        Assert.Equal("", source.TrimEnd(value, char.CharEquality()).ToString());
        Assert.Equal("", source.TrimEnd(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.TrimEnd(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = "ab";
        Assert.Equal("ab", source.TrimEnd(value).ToString());
        Assert.Equal("ab", source.TrimEnd(value, ignoreCase: true).ToString());
        Assert.Equal("ab", source.TrimEnd(value, char.CharEquality()).ToString());
        Assert.Equal("ab", source.TrimEnd(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("ab", source.TrimEnd(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = "abcxx";
        Assert.Equal("abcxx", source.TrimEnd(value).ToString());
        Assert.Equal("abc", source.TrimEnd(value, ignoreCase: true).ToString());
        Assert.Equal("abcxx", source.TrimEnd(value, char.CharEquality()).ToString());
        Assert.Equal("abc", source.TrimEnd(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("abc", source.TrimEnd(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_Trim_Value()
    {
        var source = "";
        var value = 'X';
        Assert.Equal("", source.Trim(value).ToString());
        Assert.Equal("", source.Trim(value, ignoreCase: true).ToString());
        Assert.Equal("", source.Trim(value, char.CharEquality()).ToString());
        Assert.Equal("", source.Trim(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.Trim(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = "ab";
        Assert.Equal("ab", source.Trim(value).ToString());
        Assert.Equal("ab", source.Trim(value, ignoreCase: true).ToString());
        Assert.Equal("ab", source.Trim(value, char.CharEquality()).ToString());
        Assert.Equal("ab", source.Trim(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("ab", source.Trim(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = "xxabcxx";
        Assert.Equal("xxabcxx", source.Trim(value).ToString());
        Assert.Equal("abc", source.Trim(value, ignoreCase: true).ToString());
        Assert.Equal("xxabcxx", source.Trim(value, char.CharEquality()).ToString());
        Assert.Equal("abc", source.Trim(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("abc", source.Trim(value, StringComparison.OrdinalIgnoreCase).ToString());
    }
}

// ========================================================
public partial class Test_StringExtensions
{
    [Fact]
    public static void Test_Add_Value()
    {
        var source = "";
        var value = 'x';
        Assert.Equal("x", source.Add(value));
    }

    [Fact]
    public static void Test_Insert_Value()
    {
        var source = "";
        var value = 'x';
        Assert.Equal("x", source.Insert(0, value));

        source = "abc";
        Assert.Equal("abcx", source.Insert(3, value));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_RemoveAt()
    {
        var source = "abc";
        Assert.Equal("ac", source.Remove(1, 1));
    }

    [Fact]
    public static void Test_RemoveRange()
    {
        var source = "abcd";
        Assert.Equal("ad", source.Remove(1, 2));
    }

    [SuppressMessage("", "IDE0057")]
    [Fact]
    public static void Test_Remove_From()
    {
        var source = "abcd";
        Assert.Equal("a", source.Remove(1));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_RemoveFirst_Value()
    {
        var source = "axbxc";
        var value = 'X';
        Assert.Equal("axbxc", source.RemoveFirst(value));
        Assert.Equal("abxc", source.RemoveFirst(value, ignoreCase: true));
        Assert.Equal("axbxc", source.RemoveFirst(value, char.CharEquality()));
        Assert.Equal("abxc", source.RemoveFirst(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal("abxc", source.RemoveFirst(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_RemoveLast_Value()
    {
        var source = "axbxc";
        var value = 'X';
        Assert.Equal("axbxc", source.RemoveLast(value));
        Assert.Equal("axbc", source.RemoveLast(value, ignoreCase: true));
        Assert.Equal("axbxc", source.RemoveLast(value, char.CharEquality()));
        Assert.Equal("axbc", source.RemoveLast(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal("axbc", source.RemoveLast(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_RemoveAll_Value()
    {
        var source = "axbxc";
        var value = 'X';
        Assert.Equal("axbxc", source.RemoveAll(value));
        Assert.Equal("abc", source.RemoveAll(value, ignoreCase: true));
        Assert.Equal("axbxc", source.RemoveAll(value, char.CharEquality()));
        Assert.Equal("abc", source.RemoveAll(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal("abc", source.RemoveAll(value, StringComparison.OrdinalIgnoreCase));
    }
}