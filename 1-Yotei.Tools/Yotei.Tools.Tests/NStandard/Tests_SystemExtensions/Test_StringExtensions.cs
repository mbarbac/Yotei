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