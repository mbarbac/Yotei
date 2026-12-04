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
        var source = TSpan<int>(); Assert.True(source.IsEmpty);
        source = TSpan([1, 2, 3]); Assert.False(source.IsEmpty);
    }

    [Fact]
    public static void Test_Clone()
    {
        var source = TSpan<int>();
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
        var source = TSpan<int>();
        Assert.Equal(-1, source.IndexOf(9));
        Assert.Equal(-1, source.IndexOf(9, TEquality<int>()));
        Assert.Equal(-1, source.IndexOf(TPredicate(9)));

        source = TSpan([1, 9, 2, 3]);
        Assert.Equal(1, source.IndexOf(9));
        Assert.Equal(1, source.IndexOf(9, TEquality<int>()));
        Assert.Equal(1, source.IndexOf(TPredicate(9)));
    }

    [Fact]
    public static void Test_IndexOf_Value_Item()
    {
        var source = ItemSpan<int>();
        //Assert.Equal(-1, source.IndexOf(Item(9)));
        Assert.Equal(-1, source.IndexOf(Item(9), ItemEquality<int>()));
        Assert.Equal(-1, source.IndexOf(ItemPredicate(9)));

        source = ItemSpan([1, 9, 2, 3]);
        Assert.Equal(1, source.IndexOf(Item(9), ItemEquality<int>()));
        Assert.Equal(1, source.IndexOf(ItemPredicate(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_LastIndexOf_Value_Int()
    {
        var source = TSpan<int>();
        Assert.Equal(-1, source.LastIndexOf(9));
        Assert.Equal(-1, source.LastIndexOf(9, TEquality<int>()));
        Assert.Equal(-1, source.LastIndexOf(TPredicate(9)));

        source = TSpan([1, 2, 9, 3]);
        Assert.Equal(2, source.LastIndexOf(9));
        Assert.Equal(2, source.LastIndexOf(9, TEquality<int>()));
        Assert.Equal(2, source.LastIndexOf(TPredicate(9)));
    }

    [Fact]
    public static void Test_LastIndexOf_Value_Item()
    {
        var source = ItemSpan<int>();
        //Assert.Equal(-1, source.LastIndexOf(Item(9)));
        Assert.Equal(-1, source.LastIndexOf(Item(9), ItemEquality<int>()));
        Assert.Equal(-1, source.LastIndexOf(ItemPredicate(9)));

        source = ItemSpan([1, 2, 9, 3]);
        Assert.Equal(2, source.LastIndexOf(Item(9), ItemEquality<int>()));
        Assert.Equal(2, source.LastIndexOf(ItemPredicate(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexesOf_Value_Int()
    {
        var source = TSpan<int>();
        Assert.SameSequence([], source.IndexesOf(9));
        Assert.SameSequence([], source.IndexesOf(9, TEquality<int>()));
        Assert.SameSequence([], source.IndexesOf(TPredicate(9)));

        source = TSpan([1, 9, 2, 9, 3]);
        Assert.SameSequence([1, 3], source.IndexesOf(9));
        Assert.SameSequence([1, 3], source.IndexesOf(9, TEquality<int>()));
        Assert.SameSequence([1, 3], source.IndexesOf(TPredicate(9)));
    }

    [Fact]
    public static void Test_IndexesOf_Value_Item()
    {
        var source = ItemSpan<int>();
        //Assert.Equal([], source.IndexesOf(Item(9)));
        Assert.Equal([], source.IndexesOf(Item(9), ItemEquality<int>()));
        Assert.Equal([], source.IndexesOf(ItemPredicate(9)));

        source = ItemSpan([1, 9, 2, 9, 3]);
        Assert.Equal([1, 3], source.IndexesOf(Item(9), ItemEquality<int>()));
        Assert.Equal([1, 3], source.IndexesOf(ItemPredicate(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Contains_Value_Int()
    {
        var source = TSpan<int>();
        Assert.False(source.Contains(9));
        Assert.False(source.Contains(9, TEquality<int>()));
        Assert.False(source.Contains(TPredicate(9)));

        source = TSpan([1, 2]);
        Assert.False(source.Contains(9));
        Assert.False(source.Contains(9, TEquality<int>()));
        Assert.False(source.Contains(TPredicate(9)));

        source = TSpan([1, 9, 2, 3]);
        Assert.True(source.Contains(9));
        Assert.True(source.Contains(9, TEquality<int>()));
        Assert.True(source.Contains(TPredicate(9)));
    }

    [Fact]
    public static void Test_Contains_Value_Item()
    {
        var source = ItemSpan<int>();
        //Assert.False(source.Contains(Item(9)));
        Assert.False(source.Contains(Item(9), ItemEquality<int>()));
        Assert.False(source.Contains(ItemPredicate(9)));

        source = ItemSpan([1, 2]);
        Assert.False(source.Contains(Item(9), ItemEquality<int>()));
        Assert.False(source.Contains(ItemPredicate(9)));

        source = ItemSpan([1, 9, 2, 3]);
        Assert.True(source.Contains(Item(9), ItemEquality<int>()));
        Assert.True(source.Contains(ItemPredicate(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_StartsWith_Value_Int()
    {
        var source = TSpan<int>();
        Assert.False(source.StartsWith(9));
        Assert.False(source.StartsWith(9, TEquality<int>()));
        Assert.False(source.StartsWith(TPredicate(9)));

        source = TSpan([1, 9]);
        Assert.False(source.StartsWith(9));
        Assert.False(source.StartsWith(9, TEquality<int>()));
        Assert.False(source.StartsWith(TPredicate(9)));

        source = TSpan([9, 1]);
        Assert.True(source.StartsWith(9));
        Assert.True(source.StartsWith(9, TEquality<int>()));
        Assert.True(source.StartsWith(TPredicate(9)));
    }

    [Fact]
    public static void Test_StartsWith_Value_Item()
    {
        var source = ItemSpan<int>();
        //Assert.False(source.StartsWith(Item(9)));
        Assert.False(source.StartsWith(Item(9), ItemEquality<int>()));
        Assert.False(source.StartsWith(TPredicate(Item(9))));

        source = ItemSpan([1, 9]);
        Assert.False(source.StartsWith(Item(9), ItemEquality<int>()));
        Assert.False(source.StartsWith(TPredicate(Item(9))));

        source = ItemSpan([9, 1]);
        Assert.True(source.StartsWith(Item(9), ItemEquality<int>()));
        Assert.True(source.StartsWith(ItemPredicate(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_EndsWith_Value_Int()
    {
        var source = TSpan<int>();
        Assert.False(source.EndsWith(9));
        Assert.False(source.EndsWith(9, TEquality<int>()));
        Assert.False(source.EndsWith(TPredicate(9)));

        source = TSpan([9, 1]);
        Assert.False(source.EndsWith(9));
        Assert.False(source.EndsWith(9, TEquality<int>()));
        Assert.False(source.EndsWith(TPredicate(9)));

        source = TSpan([1, 9]);
        Assert.True(source.EndsWith(9));
        Assert.True(source.EndsWith(9, TEquality<int>()));
        Assert.True(source.EndsWith(TPredicate(9)));
    }

    [Fact]
    public static void Test_EndsWith_Value_Item()
    {
        var source = ItemSpan<int>();
        //Assert.False(source.EndsWith(Item(9)));
        Assert.False(source.EndsWith(Item(9), ItemEquality<int>()));
        Assert.False(source.EndsWith(TPredicate(Item(9))));

        source = ItemSpan([9, 1]);
        Assert.False(source.EndsWith(Item(9), ItemEquality<int>()));
        Assert.False(source.EndsWith(TPredicate(Item(9))));

        source = ItemSpan([1, 9]);
        Assert.True(source.EndsWith(Item(9), ItemEquality<int>()));
        Assert.True(source.EndsWith(ItemPredicate(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimStart_Value_Int()
    {
        var source = TSpan<int>();
        Assert.SameSequence([], source.TrimStart(9));
        Assert.SameSequence([], source.TrimStart(9, TEquality<int>()));
        Assert.SameSequence([], source.TrimStart(TPredicate(9)));

        source = TSpan<int>([1, 9]);
        Assert.SameSequence([1, 9], source.TrimStart(9));
        Assert.SameSequence([1, 9], source.TrimStart(9, TEquality<int>()));
        Assert.SameSequence([1, 9], source.TrimStart(TPredicate(9)));

        source = TSpan<int>([9, 9, 1, 2]);
        Assert.SameSequence([1, 2], source.TrimStart(9));
        Assert.SameSequence([1, 2], source.TrimStart(9, TEquality<int>()));
        Assert.SameSequence([1, 2], source.TrimStart(TPredicate(9)));
    }

    [Fact]
    public static void Test_TrimStart_Value_Item()
    {
        var source = ItemSpan<int>();

        corregir la lógica de testeo!!!

        //Assert.SameSequence([], source.TrimStart(Item(9)));
        //Assert.SameSequence(ItemArray<int>([]), source.TrimStart(Item(9), ItemEquality<int>()));
        //Assert.SameSequence(ItemArray<int>([]), source.TrimStart(ItemPredicate(9)));

        //source = ItemSpan<int>([1, 9]);
        //Assert.SameSequence(ItemArray<int>([1, 9]), source.TrimStart(Item(9), ItemEquality<int>()));
        //Assert.SameSequence(ItemArray<int>([1, 9]), source.TrimStart(ItemPredicate(9)));

        //source = ItemSpan<int>([9, 9, 1, 2]);
        //Assert.SameSequence(ItemArray<int>([1, 2]), source.TrimStart(Item(9), ItemEquality<int>()));
        Assert.SameSequence(ItemArray<int>([1, 2]), source.TrimStart(ItemPredicate(9)));
    }

    // ----------------------------------------------------

    // TODO ROSpanEx:  [Fact] public static void Test_TrimEnd_Value() { }
    // TODO ROSpanEx:  [Fact] public static void Test_Trim_Value() { }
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