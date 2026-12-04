#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public partial class Test_ROSpanExtensions : Item_TestHelpers
{
    public static void Test_IsEmpty()
    {
        var source = TSpan<int>(); Assert.True(source.IsEmpty);
        source = TSpan([1, 2, 3]); Assert.False(source.IsEmpty);
    }

    public static void Test_Clone()
    {
        var source = TSpan<int>();
        var target = source.Clone();
    }
}

// ========================================================
public partial class Test_ROSpanExtensions
{

    // ----------------------------------------------------

    // TODO ROSpanEx:  public static void Test_IndexOf_Value() { }
    // TODO ROSpanEx:  public static void Test_LastIndexOf_Value() { }
    // TODO ROSpanEx:  public static void Test_IndexesOf_Value() { }
    // TODO ROSpanEx:  public static void Test_Contains_Value() { }
    // TODO ROSpanEx:  public static void Test_StartsWith_Value() { }
    // TODO ROSpanEx:  public static void Test_EndsWith_Value() { }    
    // TODO ROSpanEx:  public static void Test_TrimStart_Value() { }
    // TODO ROSpanEx:  public static void Test_TrimEnd_Value() { }
    // TODO ROSpanEx:  public static void Test_Trim_Value() { }
}

// ========================================================
public partial class Test_ROSpanExtensions
{
    // TODO ROSpanEx:  public static void Test_Add_Value() { }
    // TODO ROSpanEx:  public static void Test_Insert_Value() { }
    // TODO ROSpanEx:  public static void Test_RemoveAt() { }
    // TODO ROSpanEx:  public static void Test_RemoveRange() { }
    // TODO ROSpanEx:  public static void Test_Remove_Value() { }
    // TODO ROSpanEx:  public static void Test_RemoveLast_Value() { }
    // TODO ROSpanEx:  public static void Test_RemoveAll_Value() { }
    // TODO ROSpanEx:  public static void Test_Remove_Predicate_Value() { }
    // TODO ROSpanEx:  public static void Test_RemoveLast_Predicate_Value() { }
    // TODO ROSpanEx:  public static void Test_RemoveAll_Predicate_Value() { }
    // TODO ROSpanEx:  public static void Test_Clear() { }
}