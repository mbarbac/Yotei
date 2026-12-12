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
    // TODO StringEx:  [Fact] public static void Test_IsEmpty() { }
    // TODO StringEx:  [Fact] public static void Test_Clone() { }
    // TODO StringEx:  [Fact] public static void Test_Enumerator() { }
    // TODO StringEx:  [Fact] public static void Test_Indexer() { }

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
        var source = "";
        var target = "";
        Assert.IsZero(source.CompareTo(target));

        source = "ABC";
        target = "ABC";
        Assert.IsZero(source.CompareTo(target));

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
    // TODO StringEx:  [Fact] public static void Test_IndexOf_Value() { }
    // TODO StringEx:  [Fact] public static void Test_LastIndexOf_Value() { }
    // TODO StringEx:  [Fact] public static void Test_IndexesOf_Value() { }
    // TODO StringEx:  [Fact] public static void Test_Contains_Value() { }
    // TODO StringEx:  [Fact] public static void Test_StartsWith_Value() { }
    // TODO StringEx:  [Fact] public static void Test_EndsWith_Value() { }    
    // TODO StringEx:  [Fact] public static void Test_TrimStart_Value() { }
    // TODO StringEx:  [Fact] public static void Test_TrimEnd_Value() { }
    // TODO StringEx:  [Fact] public static void Test_Trim_Value() { }
}

// ========================================================
public partial class Test_StringExtensions
{
    // TODO StringEx:  [Fact] public static void Test_Add_Value() { }
    // TODO StringEx:  [Fact] public static void Test_Insert_Value() { }
    // TODO StringEx:  [Fact] public static void Test_RemoveAt() { }
    // TODO StringEx:  [Fact] public static void Test_RemoveRange() { }
    // TODO StringEx:  [Fact] public static void Test_Remove_Value() { }
    // TODO StringEx:  [Fact] public static void Test_RemoveLast_Value() { }
    // TODO StringEx:  [Fact] public static void Test_RemoveAll_Value() { }
    // TODO StringEx:  [Fact] public static void Test_Remove_Predicate_Value() { }
    // TODO StringEx:  [Fact] public static void Test_RemoveLast_Predicate_Value() { }
    // TODO StringEx:  [Fact] public static void Test_RemoveAll_Predicate_Value() { }
    // TODO StringEx:  [Fact] public static void Test_Clear() { }
}