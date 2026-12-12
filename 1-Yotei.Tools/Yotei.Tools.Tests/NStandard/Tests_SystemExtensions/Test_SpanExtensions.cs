#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public partial class Test_SpanExtensions : Item_TestHelpers
{
    [Fact]
    public static void Test_IsEmpty()
    {
        var source = SpanInt(); Assert.True(source.IsEmpty);
        source = SpanInt(1, 2, 3); Assert.False(source.IsEmpty);
    }

    [Fact]
    public static void Test_Clone()
    {
        var source = SpanInt();
        var result = source.Clone();
        Assert.Equal(typeof(Span<int>), GetSpanType(result));
        Assert.SameSequence(source, result);
    }
}

// ========================================================
public partial class Test_SpanExtensions
{
    [Fact]
    public static void Test_IndexOf_Value_Int()
    {
        var source = SpanInt();
        Assert.Equal(-1, source.IndexOf(9));
        Assert.Equal(-1, source.IndexOf(9, EqualityInt()));
        Assert.Equal(-1, source.IndexOf(PredicateInt(9)));

        source = SpanInt(1, 9, 2, 3);
        Assert.Equal(1, source.IndexOf(9));
        Assert.Equal(1, source.IndexOf(9, EqualityInt()));
        Assert.Equal(1, source.IndexOf(PredicateInt(9)));
    }

    [Fact]
    public static void Test_IndexOf_Value_Item()
    {
        var source = SpanItem();
        //Assert.Equal(-1, source.IndexOf(Item(9)));
        Assert.Equal(-1, source.IndexOf(Item(9), EqualityItem()));
        Assert.Equal(-1, source.IndexOf(PredicateItem(9)));

        source = SpanItem(1, 9, 2, 3);
        Assert.Equal(1, source.IndexOf(Item(9), EqualityItem()));
        Assert.Equal(1, source.IndexOf(PredicateItem(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_LastIndexOf_Value_Int()
    {
        var source = SpanInt();
        Assert.Equal(-1, source.LastIndexOf(9));
        Assert.Equal(-1, source.LastIndexOf(9, EqualityInt()));
        Assert.Equal(-1, source.LastIndexOf(PredicateInt(9)));

        source = SpanInt(1, 2, 9, 3);
        Assert.Equal(2, source.LastIndexOf(9));
        Assert.Equal(2, source.LastIndexOf(9, EqualityInt()));
        Assert.Equal(2, source.LastIndexOf(PredicateInt(9)));
    }

    [Fact]
    public static void Test_LastIndexOf_Value_Item()
    {
        var source = SpanItem();
        //Assert.Equal(-1, source.LastIndexOf(Item(9)));
        Assert.Equal(-1, source.LastIndexOf(Item(9), EqualityItem()));
        Assert.Equal(-1, source.LastIndexOf(PredicateItem(9)));

        source = SpanItem(1, 2, 9, 3);
        Assert.Equal(2, source.LastIndexOf(Item(9), EqualityItem()));
        Assert.Equal(2, source.LastIndexOf(PredicateItem(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexesOf_Value_Int()
    {
        var source = SpanInt();
        int[] result = [];
        Assert.SameSequence(result, source.IndexesOf(9));
        Assert.SameSequence(result, source.IndexesOf(9, EqualityInt()), EqualityInt());
        Assert.SameSequence(result, source.IndexesOf(PredicateInt(9)), EqualityInt());

        source = SpanInt(1, 9, 2, 9, 3);
        result = [1, 3];
        Assert.SameSequence([1, 3], source.IndexesOf(9));
        Assert.SameSequence([1, 3], source.IndexesOf(9, EqualityInt()), EqualityInt());
        Assert.SameSequence([1, 3], source.IndexesOf(PredicateInt(9)), EqualityInt());
    }

    [Fact]
    public static void Test_IndexesOf_Value_Item()
    {
        var source = SpanItem();
        int[] result = [];
        //Assert.Equal(result, source.IndexesOf(Item(9)));
        Assert.Equal(result, source.IndexesOf(Item(9), EqualityItem()));
        Assert.Equal(result, source.IndexesOf(PredicateItem(9)));

        source = SpanItem(1, 9, 2, 9, 3);
        result = [1, 3];
        Assert.Equal(result, source.IndexesOf(Item(9), EqualityItem()));
        Assert.Equal(result, source.IndexesOf(PredicateItem(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Contains_Value_Int()
    {
        var source = SpanInt();
        Assert.False(source.Contains(9));
        Assert.False(source.Contains(9, EqualityInt()));
        Assert.False(source.Contains(PredicateInt(9)));

        source = SpanInt(1, 2);
        Assert.False(source.Contains(9));
        Assert.False(source.Contains(9, EqualityInt()));
        Assert.False(source.Contains(PredicateInt(9)));

        source = SpanInt(1, 9, 2, 3);
        Assert.True(source.Contains(9));
        Assert.True(source.Contains(9, EqualityInt()));
        Assert.True(source.Contains(PredicateInt(9)));
    }

    [Fact]
    public static void Test_Contains_Value_Item()
    {
        var source = SpanItem();
        //Assert.False(source.Contains(Item(9)));
        Assert.False(source.Contains(Item(9), EqualityItem()));
        Assert.False(source.Contains(PredicateItem(9)));

        source = SpanItem(1, 2);
        Assert.False(source.Contains(Item(9), EqualityItem()));
        Assert.False(source.Contains(PredicateItem(9)));

        source = SpanItem(1, 9, 2, 3);
        Assert.True(source.Contains(Item(9), EqualityItem()));
        Assert.True(source.Contains(PredicateItem(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_StartsWith_Value_Int()
    {
        var source = SpanInt();
        Assert.False(source.StartsWith(9));
        Assert.False(source.StartsWith(9, EqualityInt()));
        Assert.False(source.StartsWith(PredicateInt(9)));

        source = SpanInt(1, 9);
        Assert.False(source.StartsWith(9));
        Assert.False(source.StartsWith(9, EqualityInt()));
        Assert.False(source.StartsWith(PredicateInt(9)));

        source = SpanInt(9, 1);
        Assert.True(source.StartsWith(9));
        Assert.True(source.StartsWith(9, EqualityInt()));
        Assert.True(source.StartsWith(PredicateInt(9)));
    }

    [Fact]
    public static void Test_StartsWith_Value_Item()
    {
        var source = SpanItem();
        //Assert.False(source.StartsWith(Item(9)));
        Assert.False(source.StartsWith(Item(9), EqualityItem()));
        Assert.False(source.StartsWith(PredicateItem(9)));

        source = SpanItem(1, 9);
        Assert.False(source.StartsWith(Item(9), EqualityItem()));
        Assert.False(source.StartsWith(PredicateItem(9)));

        source = SpanItem(9, 1);
        Assert.True(source.StartsWith(Item(9), EqualityItem()));
        Assert.True(source.StartsWith(PredicateItem(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_EndsWith_Value_Int()
    {
        var source = SpanInt();
        Assert.False(source.EndsWith(9));
        Assert.False(source.EndsWith(9, EqualityInt()));
        Assert.False(source.EndsWith(PredicateInt(9)));

        source = SpanInt(9, 1);
        Assert.False(source.EndsWith(9));
        Assert.False(source.EndsWith(9, EqualityInt()));
        Assert.False(source.EndsWith(PredicateInt(9)));

        source = SpanInt(1, 9);
        Assert.True(source.EndsWith(9));
        Assert.True(source.EndsWith(9, EqualityInt()));
        Assert.True(source.EndsWith(PredicateInt(9)));
    }

    [Fact]
    public static void Test_EndsWith_Value_Item()
    {
        var source = SpanItem();
        //Assert.False(source.EndsWith(Item(9)));
        Assert.False(source.EndsWith(Item(9), EqualityItem()));
        Assert.False(source.EndsWith(PredicateItem(9)));

        source = SpanItem(9, 1);
        Assert.False(source.EndsWith(Item(9), EqualityItem()));
        Assert.False(source.EndsWith(PredicateItem(9)));

        source = SpanItem(1, 9);
        Assert.True(source.EndsWith(Item(9), EqualityItem()));
        Assert.True(source.EndsWith(PredicateItem(9)));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimStart_Value_Int()
    {
        var source = SpanInt();
        var result = source.TrimStart(9);
        Assert.Equal(typeof(Span<int>), GetSpanType(result));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimStart(9), EqualityInt());
        Assert.SameSequence(match, source.TrimStart(9, EqualityInt()), EqualityInt());
        Assert.SameSequence(match, source.TrimStart(PredicateInt(9)), EqualityInt());

        source = SpanInt(1, 9);
        match = ArrayInt(1, 9);
        Assert.SameSequence(match, source.TrimStart(9), EqualityInt());
        Assert.SameSequence(match, source.TrimStart(9, EqualityInt()), EqualityInt());
        Assert.SameSequence(match, source.TrimStart(PredicateInt(9)), EqualityInt());

        source = SpanInt(9, 9, 1, 2);
        match = ArrayInt(1, 2);
        Assert.SameSequence(match, source.TrimStart(9), EqualityInt());
        Assert.SameSequence(match, source.TrimStart(9, EqualityInt()), EqualityInt());
        Assert.SameSequence(match, source.TrimStart(PredicateInt(9)), EqualityInt());
    }

    [Fact]
    public static void Test_TrimStart_Value_Item()
    {
        var source = SpanItem();
        var result = source.TrimStart(Item(9), EqualityItem());
        Assert.Equal(typeof(Span<Item<int>>), GetSpanType(result));

        var match = ArrayItem();
        //Assert.SameSequence(match, source.TrimStart(Item(9)));
        Assert.SameSequence(match, source.TrimStart(Item(9), EqualityItem()), EqualityItem());
        Assert.SameSequence(match, source.TrimStart(PredicateItem(9)), EqualityItem());

        source = SpanItem(1, 9);
        match = ArrayItem(1, 9);
        Assert.SameSequence(match, source.TrimStart(Item(9), EqualityItem()), EqualityItem());
        Assert.SameSequence(match, source.TrimStart(PredicateItem(9)), EqualityItem());

        source = SpanItem(9, 9, 1, 2);
        match = ArrayItem(1, 2);
        Assert.SameSequence(match, source.TrimStart(Item(9), EqualityItem()), EqualityItem());
        Assert.SameSequence(match, source.TrimStart(PredicateItem(9)), EqualityItem());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimEnd_Value_Int()
    {
        var source = SpanInt();
        var result = source.TrimEnd(9);
        Assert.Equal(typeof(Span<int>), GetSpanType(result));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimEnd(9), EqualityInt());
        Assert.SameSequence(match, source.TrimEnd(9, EqualityInt()), EqualityInt());
        Assert.SameSequence(match, source.TrimEnd(PredicateInt(9)), EqualityInt());

        source = SpanInt(9, 1);
        match = ArrayInt(9, 1);
        Assert.SameSequence(match, source.TrimEnd(9), EqualityInt());
        Assert.SameSequence(match, source.TrimEnd(9, EqualityInt()), EqualityInt());
        Assert.SameSequence(match, source.TrimEnd(PredicateInt(9)), EqualityInt());

        source = SpanInt(1, 2, 9, 9);
        match = ArrayInt(1, 2);
        Assert.SameSequence(match, source.TrimEnd(9), EqualityInt());
        Assert.SameSequence(match, source.TrimEnd(9, EqualityInt()), EqualityInt());
        Assert.SameSequence(match, source.TrimEnd(PredicateInt(9)), EqualityInt());
    }

    [Fact]
    public static void Test_TrimEnd_Value_Item()
    {
        var source = SpanItem();
        var result = source.TrimEnd(Item(9), EqualityItem());
        Assert.Equal(typeof(Span<Item<int>>), GetSpanType(result));

        var match = ArrayItem();
        //Assert.SameSequence(match, source.TrimEnd(Item(9)));
        Assert.SameSequence(match, source.TrimEnd(Item(9), EqualityItem()), EqualityItem());
        Assert.SameSequence(match, source.TrimEnd(PredicateItem(9)), EqualityItem());

        source = SpanItem(9, 1);
        match = ArrayItem(9, 1);
        Assert.SameSequence(match, source.TrimEnd(Item(9), EqualityItem()), EqualityItem());
        Assert.SameSequence(match, source.TrimEnd(PredicateItem(9)), EqualityItem());

        source = SpanItem(1, 2, 9, 9);
        match = ArrayItem(1, 2);
        Assert.SameSequence(match, source.TrimEnd(Item(9), EqualityItem()), EqualityItem());
        Assert.SameSequence(match, source.TrimEnd(PredicateItem(9)), EqualityItem());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Trim_Value_Int()
    {
        var source = SpanInt();
        var result = source.TrimEnd(9);
        Assert.Equal(typeof(Span<int>), GetSpanType(result));

        var match = ArrayInt();
        Assert.SameSequence(match, source.Trim(9), EqualityInt());
        Assert.SameSequence(match, source.Trim(9, EqualityInt()), EqualityInt());
        Assert.SameSequence(match, source.Trim(PredicateInt(9)), EqualityInt());

        source = SpanInt(1, 9, 2);
        match = ArrayInt(1, 9, 2);
        Assert.SameSequence(match, source.Trim(9), EqualityInt());
        Assert.SameSequence(match, source.Trim(9, EqualityInt()), EqualityInt());
        Assert.SameSequence(match, source.Trim(PredicateInt(9)), EqualityInt());

        source = SpanInt(9, 9, 1, 2, 9, 9);
        match = ArrayInt(1, 2);
        Assert.SameSequence(match, source.Trim(9), EqualityInt());
        Assert.SameSequence(match, source.Trim(9, EqualityInt()), EqualityInt());
        Assert.SameSequence(match, source.Trim(PredicateInt(9)), EqualityInt());
    }

    [Fact]
    public static void Test_Trim_Value_Item()
    {
        var source = SpanItem();
        var result = source.TrimEnd(Item(9), EqualityItem());
        Assert.Equal(typeof(Span<Item<int>>), GetSpanType(result));

        var match = ArrayItem();
        //Assert.SameSequence(match, source.Trim(Item(9)));
        Assert.SameSequence(match, source.Trim(Item(9), EqualityItem()), EqualityItem());
        Assert.SameSequence(match, source.Trim(PredicateItem(9)), EqualityItem());

        source = SpanItem(1, 9, 1);
        match = ArrayItem(1, 9, 1);
        Assert.SameSequence(match, source.Trim(Item(9), EqualityItem()), EqualityItem());
        Assert.SameSequence(match, source.Trim(PredicateItem(9)), EqualityItem());

        source = SpanItem(9, 9, 1, 2, 9, 9);
        match = ArrayItem(1, 2);
        Assert.SameSequence(match, source.Trim(Item(9), EqualityItem()), EqualityItem());
        Assert.SameSequence(match, source.Trim(PredicateItem(9)), EqualityItem());
    }
}

// ========================================================
public partial class Test_SpanExtensions
{
     [Fact]
    public static void Test_Add_Value()
    {
        var source = SpanInt();
        var result = source.Add(1);
        Assert.False(result.Overlaps(source));
        Assert.Equal(1, result.Length);
        Assert.Equal(1, result[0]);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Insert_Value()
    {
        var source = SpanInt();
        var result = source.Insert(0, 1);
        Assert.False(result.Overlaps(source));
        Assert.Equal(1, result.Length);
        Assert.Equal(1, result[0]);

        source = result;
        result = source.Insert(1, 2);
        Assert.False(result.Overlaps(source));
        Assert.Equal(2, result.Length);
        Assert.Equal(1, result[0]);
        Assert.Equal(2, result[1]);

        try { source.Insert(-1, 99); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }
        try { source.Insert(3, 99); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_RemoveAt()
    {
        var result = ROSpanInt();
        var source = SpanInt();
        try { source.RemoveAt(0); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }

        source = SpanInt(1);
        result = source.RemoveAt(0);
        Assert.False(result.Overlaps(source));
        Assert.True(result.IsEmpty);

        source = SpanInt(1, 2, 3);
        result = source.RemoveAt(1);
        Assert.False(result.Overlaps(source));
        Assert.Equal(2, result.Length);
        Assert.Equal(1, result[0]);
        Assert.Equal(3, result[1]);

        try { source.RemoveAt(-1); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }
        try { source.RemoveAt(3); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_RemoveRange()
    {
        var source = SpanInt();
        var result = source.RemoveRange(0, 0);
        Assert.False(result.Overlaps(source));
        Assert.True(result.IsEmpty);

        source = SpanInt(1, 2, 3, 4);
        result = source.RemoveRange(0, 2);
        Assert.False(result.Overlaps(source));
        Assert.Equal(2, result.Length);
        Assert.Equal(3, result[0]);
        Assert.Equal(4, result[1]);

        result = source.RemoveRange(0, 4);
        Assert.False(result.Overlaps(source));
        Assert.True(result.IsEmpty);

        try { source.RemoveRange(-1, 0); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }
        try { source.RemoveRange(0, -1); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }
        try { source.RemoveRange(0, 5); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }
        try { source.RemoveRange(1, 4); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }
        try { source.RemoveRange(2, 3); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }
        try { source.RemoveRange(3, 2); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }
        try { source.RemoveRange(4, 1); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }
        try { source.RemoveRange(5, 0); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Remove_Value()
    {
        var source = SpanInt();
        var result = source.Remove(9);
        Assert.False(result.Overlaps(source));
        Assert.Equal(0, result.Length);

        source = SpanInt(1, 9, 2, 9, 3);
        result = source.Remove(9);
        Assert.False(result.Overlaps(source));
        Assert.Equal(4, result.Length);
        Assert.Equal(1, result[0]);
        Assert.Equal(2, result[1]);
        Assert.Equal(9, result[2]);
        Assert.Equal(3, result[3]);

        result = source.RemoveLast(9);
        Assert.False(result.Overlaps(source));
        Assert.Equal(4, result.Length);
        Assert.Equal(1, result[0]);
        Assert.Equal(9, result[1]);
        Assert.Equal(2, result[2]);
        Assert.Equal(3, result[3]);

        result = source.RemoveAll(9);
        Assert.False(result.Overlaps(source));
        Assert.Equal(3, result.Length);
        Assert.Equal(1, result[0]);
        Assert.Equal(2, result[1]);
        Assert.Equal(3, result[2]);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Remove_Predicate()
    {
        var source = SpanInt();
        var result = source.Remove(9);
        Assert.False(result.Overlaps(source));
        Assert.Equal(0, result.Length);

        source = SpanInt(1, 9, 2, 9, 3);
        result = source.Remove(x => x == 9);
        Assert.False(result.Overlaps(source));
        Assert.Equal(4, result.Length);
        Assert.Equal(1, result[0]);
        Assert.Equal(2, result[1]);
        Assert.Equal(9, result[2]);
        Assert.Equal(3, result[3]);

        result = source.RemoveLast(x => x == 9);
        Assert.False(result.Overlaps(source));
        Assert.Equal(4, result.Length);
        Assert.Equal(1, result[0]);
        Assert.Equal(9, result[1]);
        Assert.Equal(2, result[2]);
        Assert.Equal(3, result[3]);

        result = source.RemoveAll(x => x == 9);
        Assert.False(result.Overlaps(source));
        Assert.Equal(3, result.Length);
        Assert.Equal(1, result[0]);
        Assert.Equal(2, result[1]);
        Assert.Equal(3, result[2]);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Clear_Standard()
    {
        // Note: the standard 'Span<T>.Clear()' method clears the instance in-place without producing
        // a new instance, so breaking the immutability model. We'll accept this as it-is by exception
        // without forcing a new extension method.

        var source = SpanInt();
        source.Clear();
        Assert.True(source.IsEmpty);

        source = SpanInt(1, 2, 3);
        source.Clear();
        Assert.Equal(3, source.Length);
        Assert.Equal(0, source[0]);
        Assert.Equal(0, source[1]);
        Assert.Equal(0, source[2]);
    }

    [Fact]
    public static void Test_Clear_Custom()
    {
        var source = SpanInt();
        var result = source.Clear(default);
        Assert.False(result.Overlaps(source));
        Assert.Equal(0, result.Length);

        source = SpanInt(1, 2, 3);
        result = source.Clear(default);
        Assert.False(result.Overlaps(source));
        Assert.Equal(3, result.Length);
        Assert.Equal(0, result[0]);
        Assert.Equal(0, result[1]);
        Assert.Equal(0, result[2]);

        result = source.Clear(9);
        Assert.False(result.Overlaps(source));
        Assert.Equal(3, result.Length);
        Assert.Equal(9, result[0]);
        Assert.Equal(9, result[1]);
        Assert.Equal(9, result[2]);
    }
}