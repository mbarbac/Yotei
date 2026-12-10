#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public partial class Test_ArrayExtensions : Item_TestHelpers
{
    [Fact]
    public static void Test_IsEmpty()
    {
        var source = ArrayInt(); Assert.True(source.IsEmpty);
        source = ArrayInt(1, 2, 3); Assert.False(source.IsEmpty);
    }

    [Fact]
    public static void Test_Clone()
    {
        var source = ArrayItem();
        var result = (Item<int>[])source.Clone();
        Assert.NotSame(source, result);
        Assert.True(result.IsEmpty);

        source = ArrayItem(1, 2, 3);
        result = (Item<int>[])source.Clone();
        Assert.NotSame(source, result);
        Assert.Equal(3, result.Length);
        for (int i = 0; i < 3; i++) Assert.Same(source[i], result[i]);

        result = source.Clone(deep: true);
        Assert.NotSame(source, result);
        Assert.Equal(3, result.Length);
        for (int i = 0; i < 3; i++) Assert.NotSame(source[i], result[i]);
        for (int i = 0; i < 3; i++) Assert.Equal(source[i].Value, result[i].Value);
    }

    [Fact]
    public static void Test_TypedEnumerator()
    {
        int[] nums = [1, 2, 3];

        var iter = nums.GetEnumerator();
        var type = iter.GetType();
        Assert.False(type.IsGenericType);

        var iterex = nums.GetTypedEnumerator();
        type = iterex.GetType();
        Assert.True(type.IsGenericType);
        type = type.GetGenericArguments()[0];
        Assert.Equal(typeof(int), type);
    }
}

// ========================================================
public partial class Test_ArrayExtensions
{
    [Fact]
    public static void Test_IndexOf_Value_Int()
    {
        var source = ArrayInt();
        Assert.Equal(-1, source.IndexOf(9));
        Assert.Equal(-1, source.IndexOf(9, EqualityInt()));
        Assert.Equal(-1, source.IndexOf(PredicateInt(9)));

        source = ArrayInt(1, 9, 2, 3);
        Assert.Equal(1, source.IndexOf(9));
        Assert.Equal(1, source.IndexOf(9, EqualityInt()));
        Assert.Equal(1, source.IndexOf(PredicateInt(9)));
    }

    [Fact]
    public static void Test_IndexOf_Value_Item()
    {
        var source = ArrayItem();
        //Assert.Equal(-1, source.IndexOf(Item(9)));
        Assert.Equal(-1, source.IndexOf(Item(9), EqualityItem()));
        Assert.Equal(-1, source.IndexOf(PredicateItem(9)));

        source = ArrayItem(1, 9, 2, 3);
        Assert.Equal(1, source.IndexOf(Item(9), EqualityItem()));
        Assert.Equal(1, source.IndexOf(PredicateItem(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_LastIndexOf_Value_Int()
    {
        var source = ArrayInt();
        Assert.Equal(-1, source.LastIndexOf(9));
        Assert.Equal(-1, source.LastIndexOf(9, EqualityInt()));
        Assert.Equal(-1, source.LastIndexOf(PredicateInt(9)));

        source = ArrayInt(1, 2, 9, 3);
        Assert.Equal(2, source.LastIndexOf(9));
        Assert.Equal(2, source.LastIndexOf(9, EqualityInt()));
        Assert.Equal(2, source.LastIndexOf(PredicateInt(9)));
    }

    [Fact]
    public static void Test_LastIndexOf_Value_Item()
    {
        var source = ArrayItem();
        //Assert.Equal(-1, source.LastIndexOf(Item(9)));
        Assert.Equal(-1, source.LastIndexOf(Item(9), EqualityItem()));
        Assert.Equal(-1, source.LastIndexOf(PredicateItem(9)));

        source = ArrayItem(1, 2, 9, 3);
        Assert.Equal(2, source.LastIndexOf(Item(9), EqualityItem()));
        Assert.Equal(2, source.LastIndexOf(PredicateItem(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexesOf_Value_Int()
    {
        var source = ArrayInt();
        int[] result = [];
        Assert.SameSequence(result, source.IndexesOf(9));
        Assert.SameSequence(result, source.IndexesOf(9, EqualityInt()), EqualityInt());
        Assert.SameSequence(result, source.IndexesOf(PredicateInt(9)), EqualityInt());

        source = ArrayInt(1, 9, 2, 9, 3);
        result = [1, 3];
        Assert.SameSequence([1, 3], source.IndexesOf(9));
        Assert.SameSequence([1, 3], source.IndexesOf(9, EqualityInt()), EqualityInt());
        Assert.SameSequence([1, 3], source.IndexesOf(PredicateInt(9)), EqualityInt());
    }

    [Fact]
    public static void Test_IndexesOf_Value_Item()
    {
        var source = ArrayItem();
        int[] result = [];
        //Assert.Equal(result, source.IndexesOf(Item(9)));
        Assert.Equal(result, source.IndexesOf(Item(9), EqualityItem()));
        Assert.Equal(result, source.IndexesOf(PredicateItem(9)));

        source = ArrayItem(1, 9, 2, 9, 3);
        result = [1, 3];
        Assert.Equal(result, source.IndexesOf(Item(9), EqualityItem()));
        Assert.Equal(result, source.IndexesOf(PredicateItem(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Contains_Value_Int()
    {
        var source = ArrayInt();
        Assert.False(source.Contains(9));
        Assert.False(source.Contains(9, EqualityInt()));
        Assert.False(source.Contains(PredicateInt(9)));

        source = ArrayInt(1, 2);
        Assert.False(source.Contains(9));
        Assert.False(source.Contains(9, EqualityInt()));
        Assert.False(source.Contains(PredicateInt(9)));

        source = ArrayInt(1, 9, 2, 3);
        Assert.True(source.Contains(9));
        Assert.True(source.Contains(9, EqualityInt()));
        Assert.True(source.Contains(PredicateInt(9)));
    }

    [Fact]
    public static void Test_Contains_Value_Item()
    {
        var source = ArrayItem();
        //Assert.False(source.Contains(Item(9)));
        Assert.False(source.Contains(Item(9), EqualityItem()));
        Assert.False(source.Contains(PredicateItem(9)));

        source = ArrayItem(1, 2);
        Assert.False(source.Contains(Item(9), EqualityItem()));
        Assert.False(source.Contains(PredicateItem(9)));

        source = ArrayItem(1, 9, 2, 3);
        Assert.True(source.Contains(Item(9), EqualityItem()));
        Assert.True(source.Contains(PredicateItem(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_StartsWith_Value_Int()
    {
        var source = ArrayInt();
        Assert.False(source.StartsWith(9));
        Assert.False(source.StartsWith(9, EqualityInt()));
        Assert.False(source.StartsWith(PredicateInt(9)));

        source = ArrayInt(1, 9);
        Assert.False(source.StartsWith(9));
        Assert.False(source.StartsWith(9, EqualityInt()));
        Assert.False(source.StartsWith(PredicateInt(9)));

        source = ArrayInt(9, 1);
        Assert.True(source.StartsWith(9));
        Assert.True(source.StartsWith(9, EqualityInt()));
        Assert.True(source.StartsWith(PredicateInt(9)));
    }

    [Fact]
    public static void Test_StartsWith_Value_Item()
    {
        var source = ArrayItem();
        //Assert.False(source.StartsWith(Item(9)));
        Assert.False(source.StartsWith(Item(9), EqualityItem()));
        Assert.False(source.StartsWith(PredicateItem(9)));

        source = ArrayItem(1, 9);
        Assert.False(source.StartsWith(Item(9), EqualityItem()));
        Assert.False(source.StartsWith(PredicateItem(9)));

        source = ArrayItem(9, 1);
        Assert.True(source.StartsWith(Item(9), EqualityItem()));
        Assert.True(source.StartsWith(PredicateItem(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_EndsWith_Value_Int()
    {
        var source = ArrayInt();
        Assert.False(source.EndsWith(9));
        Assert.False(source.EndsWith(9, EqualityInt()));
        Assert.False(source.EndsWith(PredicateInt(9)));

        source = ArrayInt(9, 1);
        Assert.False(source.EndsWith(9));
        Assert.False(source.EndsWith(9, EqualityInt()));
        Assert.False(source.EndsWith(PredicateInt(9)));

        source = ArrayInt(1, 9);
        Assert.True(source.EndsWith(9));
        Assert.True(source.EndsWith(9, EqualityInt()));
        Assert.True(source.EndsWith(PredicateInt(9)));
    }

    [Fact]
    public static void Test_EndsWith_Value_Item()
    {
        var source = ArrayItem();
        //Assert.False(source.EndsWith(Item(9)));
        Assert.False(source.EndsWith(Item(9), EqualityItem()));
        Assert.False(source.EndsWith(PredicateItem(9)));

        source = ArrayItem(9, 1);
        Assert.False(source.EndsWith(Item(9), EqualityItem()));
        Assert.False(source.EndsWith(PredicateItem(9)));

        source = ArrayItem(1, 9);
        Assert.True(source.EndsWith(Item(9), EqualityItem()));
        Assert.True(source.EndsWith(PredicateItem(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimStart_Value_Int()
    {
        var source = ArrayInt();
        Assert.IsType<int[]>(source.TrimStart(9));

        var match = ROSpanInt();
        Assert.SameSequence(match, source.TrimStart(9), EqualityInt());
        Assert.SameSequence(match, source.TrimStart(9, EqualityInt()), EqualityInt());
        Assert.SameSequence(match, source.TrimStart(PredicateInt(9)), EqualityInt());

        source = ArrayInt(1, 9);
        match = ArrayInt(1, 9);
        Assert.SameSequence(match, source.TrimStart(9), EqualityInt());
        Assert.SameSequence(match, source.TrimStart(9, EqualityInt()), EqualityInt());
        Assert.SameSequence(match, source.TrimStart(PredicateInt(9)), EqualityInt());

        source = ArrayInt(9, 9, 1, 2);
        match = ArrayInt(1, 2);
        Assert.SameSequence(match, source.TrimStart(9), EqualityInt());
        Assert.SameSequence(match, source.TrimStart(9, EqualityInt()), EqualityInt());
        Assert.SameSequence(match, source.TrimStart(PredicateInt(9)), EqualityInt());
    }

    [Fact]
    public static void Test_TrimStart_Value_Item()
    {
        var source = ArrayItem();
        Assert.IsType<Item<int>[]>(source.TrimStart(Item(9), EqualityItem()));

        var match = ROSpanItem();
        //Assert.SameSequence(match, source.TrimStart(Item(9)));
        Assert.SameSequence(match, source.TrimStart(Item(9), EqualityItem()), EqualityItem());
        Assert.SameSequence(match, source.TrimStart(PredicateItem(9)), EqualityItem());

        source = ArrayItem(1, 9);
        match = ArrayItem(1, 9);
        Assert.SameSequence(match, source.TrimStart(Item(9), EqualityItem()), EqualityItem());
        Assert.SameSequence(match, source.TrimStart(PredicateItem(9)), EqualityItem());

        source = ArrayItem(9, 9, 1, 2);
        match = ArrayItem(1, 2);
        Assert.SameSequence(match, source.TrimStart(Item(9), EqualityItem()), EqualityItem());
        Assert.SameSequence(match, source.TrimStart(PredicateItem(9)), EqualityItem());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimEnd_Value_Int()
    {
        var source = ArrayInt();
        Assert.IsType<int[]>(source.TrimEnd(9));

        var match = ROSpanInt();
        Assert.SameSequence(match, source.TrimEnd(9), EqualityInt());
        Assert.SameSequence(match, source.TrimEnd(9, EqualityInt()), EqualityInt());
        Assert.SameSequence(match, source.TrimEnd(PredicateInt(9)), EqualityInt());

        source = ArrayInt(9, 1);
        match = ArrayInt(9, 1);
        Assert.SameSequence(match, source.TrimEnd(9), EqualityInt());
        Assert.SameSequence(match, source.TrimEnd(9, EqualityInt()), EqualityInt());
        Assert.SameSequence(match, source.TrimEnd(PredicateInt(9)), EqualityInt());

        source = ArrayInt(1, 2, 9, 9);
        match = ArrayInt(1, 2);
        Assert.SameSequence(match, source.TrimEnd(9), EqualityInt());
        Assert.SameSequence(match, source.TrimEnd(9, EqualityInt()), EqualityInt());
        Assert.SameSequence(match, source.TrimEnd(PredicateInt(9)), EqualityInt());
    }

    [Fact]
    public static void Test_TrimEnd_Value_Item()
    {
        var source = ArrayItem();
        Assert.IsType<Item<int>[]>(source.TrimEnd(Item(9), EqualityItem()));

        var match = ROSpanItem();
        //Assert.SameSequence(match, source.TrimEnd(Item(9)));
        Assert.SameSequence(match, source.TrimEnd(Item(9), EqualityItem()), EqualityItem());
        Assert.SameSequence(match, source.TrimEnd(PredicateItem(9)), EqualityItem());

        source = ArrayItem(9, 1);
        match = ArrayItem(9, 1);
        Assert.SameSequence(match, source.TrimEnd(Item(9), EqualityItem()), EqualityItem());
        Assert.SameSequence(match, source.TrimEnd(PredicateItem(9)), EqualityItem());

        source = ArrayItem(1, 2, 9, 9);
        match = ArrayItem(1, 2);
        Assert.SameSequence(match, source.TrimEnd(Item(9), EqualityItem()), EqualityItem());
        Assert.SameSequence(match, source.TrimEnd(PredicateItem(9)), EqualityItem());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Trim_Value_Int()
    {
        var source = ArrayInt();
        Assert.IsType<int[]>(source.Trim(9));

        var match = ROSpanInt();
        Assert.SameSequence(match, source.Trim(9), EqualityInt());
        Assert.SameSequence(match, source.Trim(9, EqualityInt()), EqualityInt());
        Assert.SameSequence(match, source.Trim(PredicateInt(9)), EqualityInt());

        source = ArrayInt(1, 9, 2);
        match = ArrayInt(1, 9, 2);
        Assert.SameSequence(match, source.Trim(9), EqualityInt());
        Assert.SameSequence(match, source.Trim(9, EqualityInt()), EqualityInt());
        Assert.SameSequence(match, source.Trim(PredicateInt(9)), EqualityInt());

        source = ArrayInt(9, 9, 1, 2, 9, 9);
        match = ArrayInt(1, 2);
        Assert.SameSequence(match, source.Trim(9), EqualityInt());
        Assert.SameSequence(match, source.Trim(9, EqualityInt()), EqualityInt());
        Assert.SameSequence(match, source.Trim(PredicateInt(9)), EqualityInt());
    }

    [Fact]
    public static void Test_Trim_Value_Item()
    {
        var source = ArrayItem();
        Assert.IsType<Item<int>[]>(source.Trim(Item(9), EqualityItem()));

        var match = ROSpanItem();
        //Assert.SameSequence(match, source.Trim(Item(9)));
        Assert.SameSequence(match, source.Trim(Item(9), EqualityItem()), EqualityItem());
        Assert.SameSequence(match, source.Trim(PredicateItem(9)), EqualityItem());

        source = ArrayItem(1, 9, 1);
        match = ArrayItem(1, 9, 1);
        Assert.SameSequence(match, source.Trim(Item(9), EqualityItem()), EqualityItem());
        Assert.SameSequence(match, source.Trim(PredicateItem(9)), EqualityItem());

        source = ArrayItem(9, 9, 1, 2, 9, 9);
        match = ArrayItem(1, 2);
        Assert.SameSequence(match, source.Trim(Item(9), EqualityItem()), EqualityItem());
        Assert.SameSequence(match, source.Trim(PredicateItem(9)), EqualityItem());
    }
}

// ========================================================
public partial class Test_ArrayExtensions
{
    // TODO ArrayEx: [Fact] public static void Test_Add_Value() { }
    // TODO ArrayEx: [Fact] public static void Test_Insert_Value() { }
    // TODO ArrayEx: [Fact] public static void Test_RemoveAt() { }
    // TODO ArrayEx: [Fact] public static void Test_RemoveRange() { }
    // TODO ArrayEx: [Fact] public static void Test_Remove_Value() { }
    // TODO ArrayEx: [Fact] public static void Test_RemoveLast_Value() { }
    // TODO ArrayEx: [Fact] public static void Test_RemoveAll_Value() { }
    // TODO ArrayEx: [Fact] public static void Test_Remove_Predicate_Value() { }
    // TODO ArrayEx: [Fact] public static void Test_RemoveLast_Predicate_Value() { }
    // TODO ArrayEx: [Fact] public static void Test_RemoveAll_Predicate_Value() { }
    // TODO ArrayEx: [Fact] public static void Test_Clear() { }
}