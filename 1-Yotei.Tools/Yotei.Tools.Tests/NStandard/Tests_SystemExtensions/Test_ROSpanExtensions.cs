#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public partial class Test_ROSpanExtensions : Item_TestHelpers
{
    [Fact]
    public static void Test_IsEmpty()
    {
        var source = IntSpan(); Assert.True(source.IsEmpty);
        source = IntSpan(1, 2, 3); Assert.False(source.IsEmpty);
    }

    [Fact]
    public static void Test_Clone()
    {
        var source = IntSpan();
        var target = source.Clone();
        Assert.SameSequence(source, target);
    }
}

// ========================================================
public partial class Test_ROSpanExtensions
{
    [Fact]
    public static void Test_IndexOf_Value_Int()
    {
        var source = IntSpan();
        Assert.Equal(-1, source.IndexOf(9));
        Assert.Equal(-1, source.IndexOf(9, IntEquality()));
        Assert.Equal(-1, source.IndexOf(IntPredicate(9)));

        source = IntSpan(1, 9, 2, 3);
        Assert.Equal(1, source.IndexOf(9));
        Assert.Equal(1, source.IndexOf(9, IntEquality()));
        Assert.Equal(1, source.IndexOf(IntPredicate(9)));
    }

    [Fact]
    public static void Test_IndexOf_Value_Item()
    {
        var source = ItemSpan();
        //Assert.Equal(-1, source.IndexOf(Item(9)));
        Assert.Equal(-1, source.IndexOf(Item(9), ItemEquality()));
        Assert.Equal(-1, source.IndexOf(ItemPredicate(9)));

        source = ItemSpan(1, 9, 2, 3);
        Assert.Equal(1, source.IndexOf(Item(9), ItemEquality()));
        Assert.Equal(1, source.IndexOf(ItemPredicate(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_LastIndexOf_Value_Int()
    {
        var source = IntSpan();
        Assert.Equal(-1, source.LastIndexOf(9));
        Assert.Equal(-1, source.LastIndexOf(9, IntEquality()));
        Assert.Equal(-1, source.LastIndexOf(IntPredicate(9)));

        source = IntSpan(1, 2, 9, 3);
        Assert.Equal(2, source.LastIndexOf(9));
        Assert.Equal(2, source.LastIndexOf(9, IntEquality()));
        Assert.Equal(2, source.LastIndexOf(IntPredicate(9)));
    }

    [Fact]
    public static void Test_LastIndexOf_Value_Item()
    {
        var source = ItemSpan();
        //Assert.Equal(-1, source.LastIndexOf(Item(9)));
        Assert.Equal(-1, source.LastIndexOf(Item(9), ItemEquality()));
        Assert.Equal(-1, source.LastIndexOf(ItemPredicate(9)));

        source = ItemSpan(1, 2, 9, 3);
        Assert.Equal(2, source.LastIndexOf(Item(9), ItemEquality()));
        Assert.Equal(2, source.LastIndexOf(ItemPredicate(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexesOf_Value_Int()
    {
        var source = IntSpan();
        int[] result = [];
        Assert.SameSequence(result, source.IndexesOf(9));
        Assert.SameSequence(result, source.IndexesOf(9, IntEquality()), IntEquality());
        Assert.SameSequence(result, source.IndexesOf(IntPredicate(9)), IntEquality());

        source = IntSpan(1, 9, 2, 9, 3);
        result = [1, 3];
        Assert.SameSequence([1, 3], source.IndexesOf(9));
        Assert.SameSequence([1, 3], source.IndexesOf(9, IntEquality()), IntEquality());
        Assert.SameSequence([1, 3], source.IndexesOf(IntPredicate(9)), IntEquality());
    }

    [Fact]
    public static void Test_IndexesOf_Value_Item()
    {
        var source = ItemSpan();
        int[] result = [];
        //Assert.Equal(result, source.IndexesOf(Item(9)));
        Assert.Equal(result, source.IndexesOf(Item(9), ItemEquality()));
        Assert.Equal(result, source.IndexesOf(ItemPredicate(9)));

        source = ItemSpan(1, 9, 2, 9, 3);
        result = [1, 3];
        Assert.Equal(result, source.IndexesOf(Item(9), ItemEquality()));
        Assert.Equal(result, source.IndexesOf(ItemPredicate(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Contains_Value_Int()
    {
        var source = IntSpan();
        Assert.False(source.Contains(9));
        Assert.False(source.Contains(9, IntEquality()));
        Assert.False(source.Contains(IntPredicate(9)));

        source = IntSpan(1, 2);
        Assert.False(source.Contains(9));
        Assert.False(source.Contains(9, IntEquality()));
        Assert.False(source.Contains(IntPredicate(9)));

        source = IntSpan(1, 9, 2, 3);
        Assert.True(source.Contains(9));
        Assert.True(source.Contains(9, IntEquality()));
        Assert.True(source.Contains(IntPredicate(9)));
    }

    [Fact]
    public static void Test_Contains_Value_Item()
    {
        var source = ItemSpan();
        //Assert.False(source.Contains(Item(9)));
        Assert.False(source.Contains(Item(9), ItemEquality()));
        Assert.False(source.Contains(ItemPredicate(9)));

        source = ItemSpan(1, 2);
        Assert.False(source.Contains(Item(9), ItemEquality()));
        Assert.False(source.Contains(ItemPredicate(9)));

        source = ItemSpan(1, 9, 2, 3);
        Assert.True(source.Contains(Item(9), ItemEquality()));
        Assert.True(source.Contains(ItemPredicate(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_StartsWith_Value_Int()
    {
        var source = IntSpan();
        Assert.False(source.StartsWith(9));
        Assert.False(source.StartsWith(9, IntEquality()));
        Assert.False(source.StartsWith(IntPredicate(9)));

        source = IntSpan(1, 9);
        Assert.False(source.StartsWith(9));
        Assert.False(source.StartsWith(9, IntEquality()));
        Assert.False(source.StartsWith(IntPredicate(9)));

        source = IntSpan(9, 1);
        Assert.True(source.StartsWith(9));
        Assert.True(source.StartsWith(9, IntEquality()));
        Assert.True(source.StartsWith(IntPredicate(9)));
    }

    [Fact]
    public static void Test_StartsWith_Value_Item()
    {
        var source = ItemSpan();
        //Assert.False(source.StartsWith(Item(9)));
        Assert.False(source.StartsWith(Item(9), ItemEquality()));
        Assert.False(source.StartsWith(ItemPredicate(9)));

        source = ItemSpan(1, 9);
        Assert.False(source.StartsWith(Item(9), ItemEquality()));
        Assert.False(source.StartsWith(ItemPredicate(9)));

        source = ItemSpan(9, 1);
        Assert.True(source.StartsWith(Item(9), ItemEquality()));
        Assert.True(source.StartsWith(ItemPredicate(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_EndsWith_Value_Int()
    {
        var source = IntSpan();
        Assert.False(source.EndsWith(9));
        Assert.False(source.EndsWith(9, IntEquality()));
        Assert.False(source.EndsWith(IntPredicate(9)));

        source = IntSpan(9, 1);
        Assert.False(source.EndsWith(9));
        Assert.False(source.EndsWith(9, IntEquality()));
        Assert.False(source.EndsWith(IntPredicate(9)));

        source = IntSpan(1, 9);
        Assert.True(source.EndsWith(9));
        Assert.True(source.EndsWith(9, IntEquality()));
        Assert.True(source.EndsWith(IntPredicate(9)));
    }

    [Fact]
    public static void Test_EndsWith_Value_Item()
    {
        var source = ItemSpan();
        //Assert.False(source.EndsWith(Item(9)));
        Assert.False(source.EndsWith(Item(9), ItemEquality()));
        Assert.False(source.EndsWith(ItemPredicate(9)));

        source = ItemSpan(9, 1);
        Assert.False(source.EndsWith(Item(9), ItemEquality()));
        Assert.False(source.EndsWith(ItemPredicate(9)));

        source = ItemSpan(1, 9);
        Assert.True(source.EndsWith(Item(9), ItemEquality()));
        Assert.True(source.EndsWith(ItemPredicate(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimStart_Value_Int()
    {
        var source = IntSpan();
        var result = IntSpan();
        Assert.SameSequence(result, source.TrimStart(9), IntEquality());
        Assert.SameSequence(result, source.TrimStart(9, IntEquality()), IntEquality());
        Assert.SameSequence(result, source.TrimStart(IntPredicate(9)), IntEquality());

        source = IntSpan(1, 9);
        result = IntArray(1, 9);
        Assert.SameSequence(result, source.TrimStart(9), IntEquality());
        Assert.SameSequence(result, source.TrimStart(9, IntEquality()), IntEquality());
        Assert.SameSequence(result, source.TrimStart(IntPredicate(9)), IntEquality());

        source = IntSpan(9, 9, 1, 2);
        result = IntArray(1, 2);
        Assert.SameSequence(result, source.TrimStart(9), IntEquality());
        Assert.SameSequence(result, source.TrimStart(9, IntEquality()), IntEquality());
        Assert.SameSequence(result, source.TrimStart(IntPredicate(9)), IntEquality());
    }

    [Fact]
    public static void Test_TrimStart_Value_Item()
    {
        var source = ItemSpan();
        var result = ItemSpan();
        //Assert.SameSequence(result, source.TrimStart(Item(9)));
        Assert.SameSequence(result, source.TrimStart(Item(9), ItemEquality()), ItemEquality());
        Assert.SameSequence(result, source.TrimStart(ItemPredicate(9)), ItemEquality());

        source = ItemSpan(1, 9);
        result = ItemArray(1, 9);
        Assert.SameSequence(result, source.TrimStart(Item(9), ItemEquality()), ItemEquality());
        Assert.SameSequence(result, source.TrimStart(ItemPredicate(9)), ItemEquality());

        source = ItemSpan(9, 9, 1, 2);
        result = ItemArray(1, 2);
        Assert.SameSequence(result, source.TrimStart(Item(9), ItemEquality()), ItemEquality());
        Assert.SameSequence(result, source.TrimStart(ItemPredicate(9)), ItemEquality());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimEnd_Value_Int()
    {
        var source = IntSpan();
        var result = IntSpan();
        Assert.SameSequence(result, source.TrimEnd(9), IntEquality());
        Assert.SameSequence(result, source.TrimEnd(9, IntEquality()), IntEquality());
        Assert.SameSequence(result, source.TrimEnd(IntPredicate(9)), IntEquality());

        source = IntSpan(9, 1);
        result = IntArray(9, 1);
        Assert.SameSequence(result, source.TrimEnd(9), IntEquality());
        Assert.SameSequence(result, source.TrimEnd(9, IntEquality()), IntEquality());
        Assert.SameSequence(result, source.TrimEnd(IntPredicate(9)), IntEquality());

        source = IntSpan(1, 2, 9, 9);
        result = IntArray(1, 2);
        Assert.SameSequence(result, source.TrimEnd(9), IntEquality());
        Assert.SameSequence(result, source.TrimEnd(9, IntEquality()), IntEquality());
        Assert.SameSequence(result, source.TrimEnd(IntPredicate(9)), IntEquality());
    }

    [Fact]
    public static void Test_TrimEnd_Value_Item()
    {
        var source = ItemSpan();
        var result = ItemSpan();
        //Assert.SameSequence(result, source.TrimEnd(Item(9)));
        Assert.SameSequence(result, source.TrimEnd(Item(9), ItemEquality()), ItemEquality());
        Assert.SameSequence(result, source.TrimEnd(ItemPredicate(9)), ItemEquality());

        source = ItemSpan(9, 1);
        result = ItemArray(9, 1);
        Assert.SameSequence(result, source.TrimEnd(Item(9), ItemEquality()), ItemEquality());
        Assert.SameSequence(result, source.TrimEnd(ItemPredicate(9)), ItemEquality());

        source = ItemSpan(1, 2, 9, 9);
        result = ItemArray(1, 2);
        Assert.SameSequence(result, source.TrimEnd(Item(9), ItemEquality()), ItemEquality());
        Assert.SameSequence(result, source.TrimEnd(ItemPredicate(9)), ItemEquality());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Trim_Value_Int()
    {
        var source = IntSpan();
        var result = IntSpan();
        Assert.SameSequence(result, source.Trim(9), IntEquality());
        Assert.SameSequence(result, source.Trim(9, IntEquality()), IntEquality());
        Assert.SameSequence(result, source.Trim(IntPredicate(9)), IntEquality());

        source = IntSpan(1, 9, 2);
        result = IntArray(1, 9, 2);
        Assert.SameSequence(result, source.Trim(9), IntEquality());
        Assert.SameSequence(result, source.Trim(9, IntEquality()), IntEquality());
        Assert.SameSequence(result, source.Trim(IntPredicate(9)), IntEquality());

        source = IntSpan(9, 9, 1, 2, 9, 9);
        result = IntArray(1, 2);
        Assert.SameSequence(result, source.Trim(9), IntEquality());
        Assert.SameSequence(result, source.Trim(9, IntEquality()), IntEquality());
        Assert.SameSequence(result, source.Trim(IntPredicate(9)), IntEquality());
    }

    [Fact]
    public static void Test_Trim_Value_Item()
    {
        var source = ItemSpan();
        var result = ItemSpan();
        //Assert.SameSequence(result, source.Trim(Item(9)));
        Assert.SameSequence(result, source.Trim(Item(9), ItemEquality()), ItemEquality());
        Assert.SameSequence(result, source.Trim(ItemPredicate(9)), ItemEquality());

        source = ItemSpan(1, 9, 1);
        result = ItemArray(1, 9, 1);
        Assert.SameSequence(result, source.Trim(Item(9), ItemEquality()), ItemEquality());
        Assert.SameSequence(result, source.Trim(ItemPredicate(9)), ItemEquality());

        source = ItemSpan(9, 9, 1, 2, 9, 9);
        result = ItemArray(1, 2);
        Assert.SameSequence(result, source.Trim(Item(9), ItemEquality()), ItemEquality());
        Assert.SameSequence(result, source.Trim(ItemPredicate(9)), ItemEquality());
    }
}

// ========================================================
public partial class Test_ROSpanExtensions
{
    // TODO ROSpanEx:  [Fact] public static void Test_Add_Value() { }
    // TODO ROSpanEx:  [Fact] public static void Test_Insert_Value() { }
    // TODO ROSpanEx:  [Fact] public static void Test_RemoveAt() { }
    // TODO ROSpanEx:  [Fact] public static void Test_RemoveRange() { }
    // TODO ROSpanEx:  [Fact] public static void Test_Remove_Value() { }
    // TODO ROSpanEx:  [Fact] public static void Test_RemoveLast_Value() { }
    // TODO ROSpanEx:  [Fact] public static void Test_RemoveAll_Value() { }
    // TODO ROSpanEx:  [Fact] public static void Test_Remove_Predicate_Value() { }
    // TODO ROSpanEx:  [Fact] public static void Test_RemoveLast_Predicate_Value() { }
    // TODO ROSpanEx:  [Fact] public static void Test_RemoveAll_Predicate_Value() { }
    // TODO ROSpanEx:  [Fact] public static void Test_Clear() { }
}