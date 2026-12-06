#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public partial class Test_ROSpanExtensions
{
    [Fact]
    public static void Test_SequenceEqual_Range_Span_Int()
    {
        var source = IntSpan();
        var other = IntSpan();
        Assert.True(source.SequenceEqual(other));
        Assert.True(source.SequenceEqual(other, IntEquality()));

        source = IntSpan(1, 2);
        other = IntSpan(1, 3);
        Assert.False(source.SequenceEqual(other));
        Assert.False(source.SequenceEqual(other, IntEquality()));

        source = IntSpan(1, 2);
        other = IntSpan(1, 2);
        Assert.True(source.SequenceEqual(other));
        Assert.True(source.SequenceEqual(other, IntEquality()));
    }

    [Fact]
    public static void Test_SequenceEqual_Range_Span_Item()
    {
        var source = ItemSpan();
        var other = ItemSpan();
        //Assert.True(source.SequenceEqual(target));
        Assert.True(source.SequenceEqual(other, ItemEquality()));

        source = ItemSpan(1, 2);
        other = ItemSpan(1, 3);
        Assert.False(source.SequenceEqual(other, ItemEquality()));

        source = ItemSpan(1, 2);
        other = ItemSpan(1, 2);
        Assert.True(source.SequenceEqual(other, ItemEquality()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_SequenceCompareTo_Range_Span_Int()
    {
        var source = IntSpan();
        var other = IntSpan();
        Assert.IsZero(source.SequenceCompareTo(other));
        Assert.IsZero(source.SequenceCompareTo(other, IntComparer()));

        source = IntSpan(1, 2, 3);
        other = IntSpan(1, 2, 3);
        Assert.IsZero(source.SequenceCompareTo(other));
        Assert.IsZero(source.SequenceCompareTo(other, IntComparer()));

        source = IntSpan(1, 2);
        other = IntSpan(1, 2, 3);
        Assert.IsNegative(source.SequenceCompareTo(other));
        Assert.IsNegative(source.SequenceCompareTo(other, IntComparer()));

        source = IntSpan(1, 2, 3);
        other = IntSpan(1, 2);
        Assert.IsPositive(source.SequenceCompareTo(other));
        Assert.IsPositive(source.SequenceCompareTo(other, IntComparer()));

        source = IntSpan(1, 2, 3);
        other = IntSpan(1, 2, 4);
        Assert.IsNegative(source.SequenceCompareTo(other));
        Assert.IsNegative(source.SequenceCompareTo(other, IntComparer()));

        source = IntSpan(1, 2, 4);
        other = IntSpan(1, 2, 3);
        Assert.IsPositive(source.SequenceCompareTo(other));
        Assert.IsPositive(source.SequenceCompareTo(other, IntComparer()));
    }

    [Fact]
    public static void Test_CompareTo_Range_Span_Item()
    {
        var source = ItemSpan();
        var other = ItemSpan();
        //Assert.IsZero(source.SequenceCompareTo(other));
        Assert.IsZero(source.SequenceCompareTo(other, ItemComparer()));

        source = ItemSpan(1, 2, 3);
        other = ItemSpan(1, 2, 3);
        Assert.IsZero(source.SequenceCompareTo(other, ItemComparer()));

        source = ItemSpan(1, 2);
        other = ItemSpan(1, 2, 3);
        Assert.IsNegative(source.SequenceCompareTo(other, ItemComparer()));

        source = ItemSpan(1, 2, 3);
        other = ItemSpan(1, 2);
        Assert.IsPositive(source.SequenceCompareTo(other, ItemComparer()));

        source = ItemSpan(1, 2, 3);
        other = ItemSpan(1, 2, 4);
        Assert.IsNegative(source.SequenceCompareTo(other, ItemComparer()));

        source = ItemSpan(1, 2, 4);
        other = ItemSpan(1, 2, 3);
        Assert.IsPositive(source.SequenceCompareTo(other, ItemComparer()));
    }

    // ----------------------------------------------------
    [Fact]
    public static void Test_IndexOf_Range_Span_Int()
    {
        var source = IntSpan();
        var other = IntSpan();
        Assert.Equal(0, source.IndexOf(other));
        Assert.Equal(0, source.IndexOf(other, IntEquality()));

        source = IntSpan(1, 2, 3, 4);
        other = IntSpan(4, 5);
        Assert.Equal(-1, source.IndexOf(other));
        Assert.Equal(-1, source.IndexOf(other, IntEquality()));

        source = IntSpan(1, 2, 3, 4);
        other = IntSpan(2, 3);
        Assert.Equal(1, source.IndexOf(other));
        Assert.Equal(1, source.IndexOf(other, IntEquality()));
    }

    [Fact]
    public static void Test_IndexOf_Range_Span_Item()
    {
        var source = ItemSpan();
        var other = ItemSpan();
        //Assert.Equal(0, source.IndexOf(other));
        Assert.Equal(0, source.IndexOf(other, ItemEquality()));

        source = ItemSpan(1, 2, 3, 4);
        other = ItemSpan(4, 5);
        Assert.Equal(-1, source.IndexOf(other, ItemEquality()));

        source = ItemSpan(1, 2, 3, 4);
        other = ItemSpan(2, 3);
        Assert.Equal(1, source.IndexOf(other, ItemEquality()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_LastIndexOf_Range_Span_Int()
    {
        var source = IntSpan();
        var other = IntSpan();
        Assert.Equal(0, source.LastIndexOf(other));
        Assert.Equal(0, source.LastIndexOf(other, IntEquality()));

        source = IntSpan(1, 2, 3, 4);
        other = IntSpan(4, 5);
        Assert.Equal(-1, source.LastIndexOf(other));
        Assert.Equal(-1, source.LastIndexOf(other, IntEquality()));

        source = IntSpan(1, 2, 3, 4, 5);
        other = IntSpan(3, 4);
        Assert.Equal(2, source.LastIndexOf(other));
        Assert.Equal(2, source.LastIndexOf(other, IntEquality()));
    }

    [Fact]
    public static void Test_LastIndexOf_Range_Span_Item()
    {
        var source = ItemSpan();
        var other = ItemSpan();
        //Assert.Equal(0, source.LastIndexOf(other));
        Assert.Equal(0, source.LastIndexOf(other, ItemEquality()));

        source = ItemSpan(1, 2, 3, 4);
        other = ItemSpan(4, 5);
        Assert.Equal(-1, source.LastIndexOf(other, ItemEquality()));

        source = ItemSpan(1, 2, 3, 4, 5);
        other = ItemSpan(3, 4);
        Assert.Equal(2, source.LastIndexOf(other, ItemEquality()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexesOf_Range_Span_Int()
    {
        var source = IntSpan();
        var other = IntSpan();
        int[] result = [];
        Assert.SameSequence(result, source.IndexesOf(other));
        Assert.SameSequence(result, source.IndexesOf(other, IntEquality()));

        source = IntSpan(1, 2);
        other = IntSpan(9, 9);
        result = [];
        Assert.SameSequence(result, source.IndexesOf(other));
        Assert.SameSequence(result, source.IndexesOf(other, IntEquality()));

        source = IntSpan(1, 9, 9, 9, 9, 9, 2);
        other = IntSpan(9, 9);
        result = [1, 3];
        Assert.SameSequence(result, source.IndexesOf(other));
        Assert.SameSequence(result, source.IndexesOf(other, IntEquality()));
    }

    [Fact]
    public static void Test_IndexesOf_Range_Span_Item()
    {
        var source = ItemSpan();
        var other = ItemSpan();
        int[] result = [];
        //Assert.SameSequence(result, source.IndexesOf(other));
        Assert.SameSequence(result, source.IndexesOf(other, ItemEquality()));

        source = ItemSpan(1, 2);
        other = ItemSpan(9, 9);
        result = [];
        Assert.SameSequence(result, source.IndexesOf(other, ItemEquality()));

        source = ItemSpan(1, 9, 9, 9, 9, 9, 2);
        other = ItemSpan(9, 9);
        result = [1, 3];
        Assert.SameSequence(result, source.IndexesOf(other, ItemEquality()));
    }

    // ----------------------------------------------------
    [Fact]
    public static void Test_Contains_Range_Span_Int()
    {
        var source = IntSpan();
        var other = IntSpan();
        Assert.False(source.Contains(other));
        Assert.False(source.Contains(other, IntEquality()));

        source = IntSpan(1, 2, 3);
        other = IntSpan(4, 5);
        Assert.False(source.Contains(other));
        Assert.False(source.Contains(other, IntEquality()));

        source = IntSpan(1, 2, 3, 4);
        other = IntSpan(2, 3);
        Assert.True(source.Contains(other));
        Assert.True(source.Contains(other, IntEquality()));
    }

    [Fact]
    public static void Test_Contains_Range_Span_Item()
    {
        var source = ItemSpan();
        var other = ItemSpan();
        //Assert.False(source.Contains(other));
        Assert.False(source.Contains(other, ItemEquality()));

        source = ItemSpan(1, 2, 3);
        other = ItemSpan(4, 5);
        Assert.False(source.Contains(other, ItemEquality()));

        source = ItemSpan(1, 2, 3, 4);
        other = ItemSpan(2, 3);
        Assert.True(source.Contains(other, ItemEquality()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_StartsWith_Range_Span_Int()
    {
        var source = IntSpan();
        var other = IntSpan();
        Assert.True(source.StartsWith(other));
        Assert.True(source.StartsWith(other, IntEquality()));

        source = IntSpan(1, 2, 3);
        other = IntSpan(2, 3);
        Assert.False(source.StartsWith(other));
        Assert.False(source.StartsWith(other, IntEquality()));

        source = IntSpan(1, 2, 3);
        other = IntSpan(1, 2);
        Assert.True(source.StartsWith(other));
        Assert.True(source.StartsWith(other, IntEquality()));
    }

    [Fact]
    public static void Test_StartsWith_Range_Span_Item()
    {
        var source = ItemSpan();
        var other = ItemSpan();
        //Assert.True(source.StartsWith(other));
        Assert.True(source.StartsWith(other, ItemEquality()));

        source = ItemSpan(1, 2, 3);
        other = ItemSpan(2, 3);
        Assert.False(source.StartsWith(other, ItemEquality()));

        source = ItemSpan(1, 2, 3);
        other = ItemSpan(1, 2);
        Assert.True(source.StartsWith(other, ItemEquality()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_EndsWith_Range_Span_Int()
    {
        var source = IntSpan();
        var other = IntSpan();
        Assert.True(source.EndsWith(other));
        Assert.True(source.EndsWith(other, IntEquality()));

        source = IntSpan(1, 2, 3);
        other = IntSpan(1, 2);
        Assert.False(source.EndsWith(other));
        Assert.False(source.EndsWith(other, IntEquality()));

        source = IntSpan(1, 2, 3);
        other = IntSpan(2, 3);
        Assert.True(source.EndsWith(other));
        Assert.True(source.EndsWith(other, IntEquality()));
    }

    [Fact]
    public static void Test_EndsWith_Range_Span_Item()
    {
        var source = ItemSpan();
        var other = ItemSpan();
        //Assert.True(source.EndsWith(other));
        Assert.True(source.EndsWith(other, ItemEquality()));

        source = ItemSpan(1, 2, 3);
        other = ItemSpan(1, 2);
        Assert.False(source.EndsWith(other, ItemEquality()));

        source = ItemSpan(1, 2, 3);
        other = ItemSpan(2, 3);
        Assert.True(source.EndsWith(other, ItemEquality()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimRangeStart_Span_Int()
    {
        var source = IntSpan();
        var other = IntSpan();
        var result = IntArray();
        Assert.SameSequence(result, source.TrimRangeStart(other), IntEquality());
        Assert.SameSequence(result, source.TrimRangeStart(other, IntEquality()), IntEquality());

        source = IntSpan(1, 2, 3);
        other = IntSpan(1, 9);
        result = IntArray(1, 2, 3);
        Assert.SameSequence(result, source.TrimRangeStart(other), IntEquality());
        Assert.SameSequence(result, source.TrimRangeStart(other, IntEquality()), IntEquality());

        source = IntSpan(9, 9, 9, 9, 9, 1);
        other = IntSpan(9, 9);
        result = IntArray(9, 1);
        Assert.SameSequence(result, source.TrimRangeStart(other), IntEquality());
        Assert.SameSequence(result, source.TrimRangeStart(other, IntEquality()), IntEquality());
    }

    [Fact]
    public static void Test_TrimRangeStart_Span_Item()
    {
        var source = ItemSpan();
        var other = ItemSpan();
        var result = ItemArray();
        //Assert.SameSequence(result, source.TrimRangeStart(other), ItemEquality());
        Assert.SameSequence(result, source.TrimRangeStart(other, ItemEquality()), ItemEquality());

        source = ItemSpan(1, 2, 3);
        other = ItemSpan(1, 9);
        result = ItemArray(1, 2, 3);
        Assert.SameSequence(result, source.TrimRangeStart(other, ItemEquality()), ItemEquality());

        source = ItemSpan(9, 9, 9, 9, 9, 1);
        other = ItemSpan(9, 9);
        result = ItemArray(9, 1);
        Assert.SameSequence(result, source.TrimRangeStart(other, ItemEquality()), ItemEquality());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimRangeEnd_Span_Int()
    {
        var source = IntSpan();
        var other = IntSpan();
        var result = IntArray();
        Assert.SameSequence(result, source.TrimRangeEnd(other), IntEquality());
        Assert.SameSequence(result, source.TrimRangeEnd(other, IntEquality()), IntEquality());

        source = IntSpan(1, 2, 3);
        other = IntSpan(3, 4);
        result = IntArray(1, 2, 3);
        Assert.SameSequence(result, source.TrimRangeEnd(other), IntEquality());
        Assert.SameSequence(result, source.TrimRangeEnd(other, IntEquality()), IntEquality());

        source = IntSpan(1, 9, 9, 9, 9, 9);
        other = IntSpan(9, 9);
        result = IntArray(1, 9);
        Assert.SameSequence(result, source.TrimRangeEnd(other), IntEquality());
        Assert.SameSequence(result, source.TrimRangeEnd(other, IntEquality()), IntEquality());
    }

    [Fact]
    public static void Test_TrimRangeEnd_Span_Item()
    {
        var source = ItemSpan();
        var other = ItemSpan();
        var result = ItemArray();
        //Assert.SameSequence(result, source.TrimRangeEnd(other), ItemEquality());
        Assert.SameSequence(result, source.TrimRangeEnd(other, ItemEquality()), ItemEquality());

        source = ItemSpan(1, 2, 3);
        other = ItemSpan(3, 4);
        result = ItemArray(1, 2, 3);
        Assert.SameSequence(result, source.TrimRangeEnd(other, ItemEquality()), ItemEquality());

        source = ItemSpan(1, 9, 9, 9, 9, 9);
        other = ItemSpan(9, 9);
        result = ItemArray(1, 9);
        Assert.SameSequence(result, source.TrimRangeEnd(other, ItemEquality()), ItemEquality());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimRange_Span_Int()
    {
        var source = IntSpan();
        var other = IntSpan();
        var result = IntArray();
        Assert.SameSequence(result, source.TrimRange(other), IntEquality());
        Assert.SameSequence(result, source.TrimRange(other, IntEquality()), IntEquality());

        source = IntSpan(1, 2, 3);
        other = IntSpan(3, 4);
        result = IntArray(1, 2, 3);
        Assert.SameSequence(result, source.TrimRange(other), IntEquality());
        Assert.SameSequence(result, source.TrimRange(other, IntEquality()), IntEquality());

        source = IntSpan(9, 9, 9, 9, 1, 9, 9, 9, 9, 9);
        other = IntSpan(9, 9);
        result = IntArray(1, 9);
        Assert.SameSequence(result, source.TrimRange(other), IntEquality());
        Assert.SameSequence(result, source.TrimRange(other, IntEquality()), IntEquality());
    }

    [Fact]
    public static void Test_TrimRange_Span_Item()
    {
        var source = ItemSpan();
        var other = ItemSpan();
        var result = ItemArray();
        //Assert.SameSequence(result, source.TrimRange(other), ItemEquality());
        Assert.SameSequence(result, source.TrimRange(other, ItemEquality()), ItemEquality());

        source = ItemSpan(1, 2, 3);
        other = ItemSpan(3, 4);
        result = ItemArray(1, 2, 3);
        Assert.SameSequence(result, source.TrimRange(other, ItemEquality()), ItemEquality());

        source = ItemSpan(9, 9, 9, 9, 1, 9, 9, 9, 9, 9);
        other = ItemSpan(9, 9);
        result = ItemArray(1, 9);
        Assert.SameSequence(result, source.TrimRange(other, ItemEquality()), ItemEquality());
    }
}

// ========================================================
public partial class Test_ROSpanExtensions
{
    // TODO ROSpanEx:  [Fact] public static void Test_IndexOfAny_Span() { }
    // TODO ROSpanEx:  [Fact] public static void Test_LastIndexOfAny_Span() { }
    // TODO ROSpanEx:  [Fact] public static void Test_IndexesOfAny_Span() { }
    
    // TODO ROSpanEx:  [Fact] public static void Test_ContainsAny_Span() { }
    // TODO ROSpanEx:  [Fact] public static void Test_StartsWithAny_Span() { }
    // TODO ROSpanEx:  [Fact] public static void Test_EndsWithAny_Span() { }
    
    // TODO ROSpanEx:  [Fact] public static void Test_TrimStartAny_Span() { }
    // TODO ROSpanEx:  [Fact] public static void Test_TrimEndAny_Span() { }
    // TODO ROSpanEx:  [Fact] public static void Test_TrimAny_Span() { }
}

// ========================================================
public partial class Test_ROSpanExtensions
{
    // TODO ROSpanEx:  [Fact] public static void Test_IndexOfAnyExcept_Span() { }
    // TODO ROSpanEx:  [Fact] public static void Test_LastIndexOfAnyExcept_Span() { }
    // TODO ROSpanEx:  [Fact] public static void Test_IndexesOfAnyExcept_Span() { }

    // TODO ROSpanEx:  [Fact] public static void Test_ContainsAnyExcept_Span() { }
    // TODO ROSpanEx:  [Fact] public static void Test_StartsWithAnyExcept_Span() { }
    // TODO ROSpanEx:  [Fact] public static void Test_EndsWithAnyExcept_Span() { }

    // TODO ROSpanEx:  [Fact] public static void Test_TrimStartAnyExcept_Span() { }
    // TODO ROSpanEx:  [Fact] public static void Test_TrimEndAnyExcept_Span() { }
    // TODO ROSpanEx:  [Fact] public static void Test_TrimAnyExcept_Span() { }
}

// ========================================================
public partial class Test_ROSpanExtensions
{
    // TODO ROSpanEx:  [Fact] public static void Test_AddRange_Span() { }
    // TODO ROSpanEx:  [Fact] public static void Test_InsertRange_Span() { }
    // TODO ROSpanEx:  [Fact] public static void Test_Remove_Range_Span() { }
    // TODO ROSpanEx:  [Fact] public static void Test_RemoveLast_Range_Span() { }
    // TODO ROSpanEx:  [Fact] public static void Test_RemoveAll_Range_Span() { }
}