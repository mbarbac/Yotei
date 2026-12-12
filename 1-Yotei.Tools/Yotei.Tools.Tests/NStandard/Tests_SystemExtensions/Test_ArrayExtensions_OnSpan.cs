#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public partial class Test_ArrayExtensions
{
    [Fact]
    public static void Test_SequenceEqual_Range_Span_Int()
    {
        var source = ArrayInt();
        var other = ROSpanInt();
        Assert.True(source.SequenceEqual(other));
        Assert.True(source.SequenceEqual(other, EqualityInt()));

        source = ArrayInt(1, 2);
        other = ROSpanInt(1, 3);
        Assert.False(source.SequenceEqual(other));
        Assert.False(source.SequenceEqual(other, EqualityInt()));

        source = ArrayInt(1, 2);
        other = ROSpanInt(1, 2);
        Assert.True(source.SequenceEqual(other));
        Assert.True(source.SequenceEqual(other, EqualityInt()));
    }

    [Fact]
    public static void Test_SequenceEqual_Range_Span_Item()
    {
        var source = ArrayItem();
        var other = ROSpanItem();
        //Assert.True(source.SequenceEqual(other));
        Assert.True(source.SequenceEqual(other, EqualityItem()));

        source = ArrayItem(1, 2);
        other = ROSpanItem(1, 3);
        Assert.False(source.SequenceEqual(other, EqualityItem()));

        source = ArrayItem(1, 2);
        other = ROSpanItem(1, 2);
        Assert.True(source.SequenceEqual(other, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_SequenceCompareTo_Range_Span_Int()
    {
        var source = ArrayInt();
        var other = ROSpanInt();
        Assert.IsZero(source.SequenceCompareTo(other));
        Assert.IsZero(source.SequenceCompareTo(other, ComparerInt()));

        source = ArrayInt(1, 2, 3);
        other = ROSpanInt(1, 2, 3);
        Assert.IsZero(source.SequenceCompareTo(other));
        Assert.IsZero(source.SequenceCompareTo(other, ComparerInt()));

        source = ArrayInt(1, 2);
        other = ROSpanInt(1, 2, 3);
        Assert.IsNegative(source.SequenceCompareTo(other));
        Assert.IsNegative(source.SequenceCompareTo(other, ComparerInt()));

        source = ArrayInt(1, 2, 3);
        other = ROSpanInt(1, 2);
        Assert.IsPositive(source.SequenceCompareTo(other));
        Assert.IsPositive(source.SequenceCompareTo(other, ComparerInt()));

        source = ArrayInt(1, 2, 3);
        other = ROSpanInt(1, 2, 4);
        Assert.IsNegative(source.SequenceCompareTo(other));
        Assert.IsNegative(source.SequenceCompareTo(other, ComparerInt()));

        source = ArrayInt(1, 2, 4);
        other = ROSpanInt(1, 2, 3);
        Assert.IsPositive(source.SequenceCompareTo(other));
        Assert.IsPositive(source.SequenceCompareTo(other, ComparerInt()));
    }

    [Fact]
    public static void Test_CompareTo_Range_Span_Item()
    {
        var source = ArrayItem();
        var other = ROSpanItem();
        //Assert.IsZero(source.SequenceCompareTo(other));
        Assert.IsZero(source.SequenceCompareTo(other, ComparerItem()));

        source = ArrayItem(1, 2, 3);
        other = ROSpanItem(1, 2, 3);
        Assert.IsZero(source.SequenceCompareTo(other, ComparerItem()));

        source = ArrayItem(1, 2);
        other = ROSpanItem(1, 2, 3);
        Assert.IsNegative(source.SequenceCompareTo(other, ComparerItem()));

        source = ArrayItem(1, 2, 3);
        other = ROSpanItem(1, 2);
        Assert.IsPositive(source.SequenceCompareTo(other, ComparerItem()));

        source = ArrayItem(1, 2, 3);
        other = ROSpanItem(1, 2, 4);
        Assert.IsNegative(source.SequenceCompareTo(other, ComparerItem()));

        source = ArrayItem(1, 2, 4);
        other = ROSpanItem(1, 2, 3);
        Assert.IsPositive(source.SequenceCompareTo(other, ComparerItem()));
    }

    // ----------------------------------------------------
    
    [Fact]
    public static void Test_IndexOf_Range_Span_Int()
    {
        var source = ArrayInt();
        var other = ROSpanInt();
        Assert.Equal(0, source.IndexOf(other));
        Assert.Equal(0, source.IndexOf(other, EqualityInt()));

        source = ArrayInt(1, 2, 3, 4);
        other = ROSpanInt(4, 5);
        Assert.Equal(-1, source.IndexOf(other));
        Assert.Equal(-1, source.IndexOf(other, EqualityInt()));

        source = ArrayInt(1, 2, 3, 4);
        other = ROSpanInt(2, 3);
        Assert.Equal(1, source.IndexOf(other));
        Assert.Equal(1, source.IndexOf(other, EqualityInt()));
    }

    [Fact]
    public static void Test_IndexOf_Range_Span_Item()
    {
        var source = ArrayItem();
        var other = ROSpanItem();
        //Assert.Equal(0, source.IndexOf(other));
        Assert.Equal(0, source.IndexOf(other, EqualityItem()));

        source = ArrayItem(1, 2, 3, 4);
        other = ROSpanItem(4, 5);
        Assert.Equal(-1, source.IndexOf(other, EqualityItem()));

        source = ArrayItem(1, 2, 3, 4);
        other = ROSpanItem(2, 3);
        Assert.Equal(1, source.IndexOf(other, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_LastIndexOf_Range_Span_Int()
    {
        var source = ArrayInt();
        var other = ROSpanInt();
        Assert.Equal(0, source.LastIndexOf(other));
        Assert.Equal(0, source.LastIndexOf(other, EqualityInt()));

        source = ArrayInt(1, 2, 3, 4);
        other = ROSpanInt(4, 5);
        Assert.Equal(-1, source.LastIndexOf(other));
        Assert.Equal(-1, source.LastIndexOf(other, EqualityInt()));

        source = ArrayInt(1, 2, 3, 4, 5);
        other = ROSpanInt(3, 4);
        Assert.Equal(2, source.LastIndexOf(other));
        Assert.Equal(2, source.LastIndexOf(other, EqualityInt()));
    }

    [Fact]
    public static void Test_LastIndexOf_Range_Span_Item()
    {
        var source = ArrayItem();
        var other = ROSpanItem();
        //Assert.Equal(0, source.LastIndexOf(other));
        Assert.Equal(0, source.LastIndexOf(other, EqualityItem()));

        source = ArrayItem(1, 2, 3, 4);
        other = ROSpanItem(4, 5);
        Assert.Equal(-1, source.LastIndexOf(other, EqualityItem()));

        source = ArrayItem(1, 2, 3, 4, 5);
        other = ROSpanItem(3, 4);
        Assert.Equal(2, source.LastIndexOf(other, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexesOf_Range_Span_Int()
    {
        var source = ArrayInt();
        var other = ROSpanInt();
        int[] result = [];
        Assert.SameSequence(result, source.IndexesOf(other));
        Assert.SameSequence(result, source.IndexesOf(other, EqualityInt()));

        source = ArrayInt(1, 2);
        other = ROSpanInt(9, 9);
        result = [];
        Assert.SameSequence(result, source.IndexesOf(other));
        Assert.SameSequence(result, source.IndexesOf(other, EqualityInt()));

        source = ArrayInt(1, 9, 9, 9, 9, 9, 2);
        other = ROSpanInt(9, 9);
        result = [1, 3];
        Assert.SameSequence(result, source.IndexesOf(other));
        Assert.SameSequence(result, source.IndexesOf(other, EqualityInt()));
    }

    [Fact]
    public static void Test_IndexesOf_Range_Span_Item()
    {
        var source = ArrayItem();
        var other = ROSpanItem();
        int[] result = [];
        //Assert.SameSequence(result, source.IndexesOf(other));
        Assert.SameSequence(result, source.IndexesOf(other, EqualityItem()));

        source = ArrayItem(1, 2);
        other = ROSpanItem(9, 9);
        result = [];
        Assert.SameSequence(result, source.IndexesOf(other, EqualityItem()));

        source = ArrayItem(1, 9, 9, 9, 9, 9, 2);
        other = ROSpanItem(9, 9);
        result = [1, 3];
        Assert.SameSequence(result, source.IndexesOf(other, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Contains_Range_Span_Int()
    {
        var source = ArrayInt();
        var other = ROSpanInt();
        Assert.False(source.Contains(other));
        Assert.False(source.Contains(other, EqualityInt()));

        source = ArrayInt(1, 2, 3);
        other = ROSpanInt(4, 5);
        Assert.False(source.Contains(other));
        Assert.False(source.Contains(other, EqualityInt()));

        source = ArrayInt(1, 2, 3, 4);
        other = ROSpanInt(2, 3);
        Assert.True(source.Contains(other));
        Assert.True(source.Contains(other, EqualityInt()));
    }

    [Fact]
    public static void Test_Contains_Range_Span_Item()
    {
        var source = ArrayItem();
        var other = ROSpanItem();
        //Assert.False(source.Contains(other));
        Assert.False(source.Contains(other, EqualityItem()));

        source = ArrayItem(1, 2, 3);
        other = ROSpanItem(4, 5);
        Assert.False(source.Contains(other, EqualityItem()));

        source = ArrayItem(1, 2, 3, 4);
        other = ROSpanItem(2, 3);
        Assert.True(source.Contains(other, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_StartsWith_Range_Span_Int()
    {
        var source = ArrayInt();
        var other = ROSpanInt();
        Assert.True(source.StartsWith(other));
        Assert.True(source.StartsWith(other, EqualityInt()));

        source = ArrayInt(1, 2, 3);
        other = ROSpanInt(2, 3);
        Assert.False(source.StartsWith(other));
        Assert.False(source.StartsWith(other, EqualityInt()));

        source = ArrayInt(1, 2, 3);
        other = ROSpanInt(1, 2);
        Assert.True(source.StartsWith(other));
        Assert.True(source.StartsWith(other, EqualityInt()));
    }

    [Fact]
    public static void Test_StartsWith_Range_Span_Item()
    {
        var source = ArrayItem();
        var other = ROSpanItem();
        //Assert.True(source.StartsWith(other));
        Assert.True(source.StartsWith(other, EqualityItem()));

        source = ArrayItem(1, 2, 3);
        other = ROSpanItem(2, 3);
        Assert.False(source.StartsWith(other, EqualityItem()));

        source = ArrayItem(1, 2, 3);
        other = ROSpanItem(1, 2);
        Assert.True(source.StartsWith(other, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_EndsWith_Range_Span_Int()
    {
        var source = ArrayInt();
        var other = ROSpanInt();
        Assert.True(source.EndsWith(other));
        Assert.True(source.EndsWith(other, EqualityInt()));

        source = ArrayInt(1, 2, 3);
        other = ROSpanInt(1, 2);
        Assert.False(source.EndsWith(other));
        Assert.False(source.EndsWith(other, EqualityInt()));

        source = ArrayInt(1, 2, 3);
        other = ROSpanInt(2, 3);
        Assert.True(source.EndsWith(other));
        Assert.True(source.EndsWith(other, EqualityInt()));
    }

    [Fact]
    public static void Test_EndsWith_Range_Span_Item()
    {
        var source = ArrayItem();
        var other = ROSpanItem();
        //Assert.True(source.EndsWith(other));
        Assert.True(source.EndsWith(other, EqualityItem()));

        source = ArrayItem(1, 2, 3);
        other = ROSpanItem(1, 2);
        Assert.False(source.EndsWith(other, EqualityItem()));

        source = ArrayItem(1, 2, 3);
        other = ROSpanItem(2, 3);
        Assert.True(source.EndsWith(other, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimRangeStart_Span_Int()
    {
        var source = ArrayInt();
        var other = ROSpanInt();
        Assert.IsType<int[]>(source.TrimRangeStart(other));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimRangeStart(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeStart(other, EqualityInt()), EqualityInt());

        source = ArrayInt(1, 2, 3);
        other = ROSpanInt(1, 9);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimRangeStart(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeStart(other, EqualityInt()), EqualityInt());

        source = ArrayInt(9, 9, 9, 9, 9, 1);
        other = ROSpanInt(9, 9);
        match = ArrayInt(9, 1);
        Assert.SameSequence(match, source.TrimRangeStart(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeStart(other, EqualityInt()), EqualityInt());
    }

    [Fact]
    public static void Test_TrimRangeStart_Span_Item()
    {
        var source = ArrayItem();
        var other = ROSpanItem();
        Assert.IsType<Item<int>[]>(source.TrimRangeStart(other, EqualityItem()));

        var match = ArrayItem();
        //Assert.SameSequence(match, source.TrimRangeStart(other), ItemEquality());
        Assert.SameSequence(match, source.TrimRangeStart(other, EqualityItem()), EqualityItem());

        source = ArrayItem(1, 2, 3);
        other = ROSpanItem(1, 9);
        match = ArrayItem(1, 2, 3);
        Assert.SameSequence(match, source.TrimRangeStart(other, EqualityItem()), EqualityItem());

        source = ArrayItem(9, 9, 9, 9, 9, 1);
        other = ROSpanItem(9, 9);
        match = ArrayItem(9, 1);
        Assert.SameSequence(match, source.TrimRangeStart(other, EqualityItem()), EqualityItem());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimRangeEnd_Span_Int()
    {
        var source = ArrayInt();
        var other = ROSpanInt();
        Assert.IsType<int[]>(source.TrimRangeEnd(other));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimRangeEnd(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeEnd(other, EqualityInt()), EqualityInt());

        source = ArrayInt(1, 2, 3);
        other = ROSpanInt(3, 4);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimRangeEnd(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeEnd(other, EqualityInt()), EqualityInt());

        source = ArrayInt(1, 9, 9, 9, 9, 9);
        other = ROSpanInt(9, 9);
        match = ArrayInt(1, 9);
        Assert.SameSequence(match, source.TrimRangeEnd(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeEnd(other, EqualityInt()), EqualityInt());
    }

    [Fact]
    public static void Test_TrimRangeEnd_Span_Item()
    {
        var source = ArrayItem();
        var other = ROSpanItem();
        Assert.IsType<Item<int>[]>(source.TrimRangeEnd(other, EqualityItem()));

        var match = ArrayItem();
        //Assert.SameSequence(match, source.TrimRangeEnd(other), ItemEquality());
        Assert.SameSequence(match, source.TrimRangeEnd(other, EqualityItem()), EqualityItem());

        source = ArrayItem(1, 2, 3);
        other = ROSpanItem(3, 4);
        match = ArrayItem(1, 2, 3);
        Assert.SameSequence(match, source.TrimRangeEnd(other, EqualityItem()), EqualityItem());

        source = ArrayItem(1, 9, 9, 9, 9, 9);
        other = ROSpanItem(9, 9);
        match = ArrayItem(1, 9);
        Assert.SameSequence(match, source.TrimRangeEnd(other, EqualityItem()), EqualityItem());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimRange_Span_Int()
    {
        var source = ArrayInt();
        var other = ROSpanInt();
        Assert.IsType<int[]>(source.TrimRange(other));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimRange(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRange(other, EqualityInt()), EqualityInt());

        source = ArrayInt(1, 2, 3);
        other = ROSpanInt(3, 4);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimRange(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRange(other, EqualityInt()), EqualityInt());

        source = ArrayInt(9, 9, 9, 9, 1, 9, 9, 9, 9, 9);
        other = ROSpanInt(9, 9);
        match = ArrayInt(1, 9);
        Assert.SameSequence(match, source.TrimRange(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRange(other, EqualityInt()), EqualityInt());
    }

    [Fact]
    public static void Test_TrimRange_Span_Item()
    {
        var source = ArrayItem();
        var other = ROSpanItem();
        Assert.IsType<Item<int>[]>(source.TrimRange(other, EqualityItem()));

        var match = ArrayItem();
        //Assert.SameSequence(match, source.TrimRange(other), ItemEquality());
        Assert.SameSequence(match, source.TrimRange(other, EqualityItem()), EqualityItem());

        source = ArrayItem(1, 2, 3);
        other = ROSpanItem(3, 4);
        match = ArrayItem(1, 2, 3);
        Assert.SameSequence(match, source.TrimRange(other, EqualityItem()), EqualityItem());

        source = ArrayItem(9, 9, 9, 9, 1, 9, 9, 9, 9, 9);
        other = ROSpanItem(9, 9);
        match = ArrayItem(1, 9);
        Assert.SameSequence(match, source.TrimRange(other, EqualityItem()), EqualityItem());
    }
}

// ========================================================
public partial class Test_ArrayExtensions
{
    [Fact]
    public static void Test_IndexOfAny_Span_Int()
    {
        var source = ArrayInt();
        var values = ROSpanInt();
        Assert.Equal(-1, source.IndexOfAny(values));
        Assert.Equal(-1, source.IndexOfAny(values, EqualityInt()));

        source = ArrayInt(1, 2);
        values = ROSpanInt(3, 4);
        Assert.Equal(-1, source.IndexOfAny(values));
        Assert.Equal(-1, source.IndexOfAny(values, EqualityInt()));

        source = ArrayInt(1, 9, 2);
        values = ROSpanInt(8, 9);
        Assert.Equal(1, source.IndexOfAny(values));
        Assert.Equal(1, source.IndexOfAny(values, EqualityInt()));
    }

    [Fact]
    public static void Test_IndexOfAny_Span_Item()
    {
        var source = ArrayItem();
        var values = ROSpanItem();
        //Assert.Equal(-1, source.IndexOfAny(values));
        Assert.Equal(-1, source.IndexOfAny(values, EqualityItem()));

        source = ArrayItem(1, 2);
        values = ROSpanItem(3, 4);
        Assert.Equal(-1, source.IndexOfAny(values, EqualityItem()));

        source = ArrayItem(1, 9, 2);
        values = ROSpanItem(8, 9);
        Assert.Equal(1, source.IndexOfAny(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_LastIndexOfAny_Span_Int()
    {
        var source = ArrayInt();
        var values = ROSpanInt();
        Assert.Equal(-1, source.LastIndexOfAny(values));
        Assert.Equal(-1, source.LastIndexOfAny(values, EqualityInt()));

        source = ArrayInt(1, 2);
        values = ROSpanInt(3, 4);
        Assert.Equal(-1, source.LastIndexOfAny(values));
        Assert.Equal(-1, source.LastIndexOfAny(values, EqualityInt()));

        source = ArrayInt(1, 9, 2);
        values = ROSpanInt(8, 9);
        Assert.Equal(1, source.LastIndexOfAny(values));
        Assert.Equal(1, source.LastIndexOfAny(values, EqualityInt()));
    }

    [Fact]
    public static void Test_LastIndexOfAny_Span_Item()
    {
        var source = ArrayItem();
        var values = ROSpanItem();
        //Assert.Equal(-1, source.LastIndexOfAny(values));
        Assert.Equal(-1, source.LastIndexOfAny(values, EqualityItem()));

        source = ArrayItem(1, 2);
        values = ROSpanItem(3, 4);
        Assert.Equal(-1, source.LastIndexOfAny(values, EqualityItem()));

        source = ArrayItem(1, 9, 2);
        values = ROSpanItem(8, 9);
        Assert.Equal(1, source.LastIndexOfAny(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexesOfAny_Span_Int()
    {
        var source = ArrayInt();
        var values = ROSpanInt();
        int[] result = [];
        Assert.SameSequence(result, source.IndexesOfAny(values));
        Assert.SameSequence(result, source.IndexesOfAny(values, EqualityInt()));

        source = ArrayInt(1, 2);
        values = ROSpanInt(3, 4);
        result = [];
        Assert.SameSequence(result, source.IndexesOfAny(values));
        Assert.SameSequence(result, source.IndexesOfAny(values, EqualityInt()));

        source = ArrayInt(1, 9, 8, 2);
        values = ROSpanInt(8, 9);
        result = [1, 2];
        Assert.SameSequence(result, source.IndexesOfAny(values));
        Assert.SameSequence(result, source.IndexesOfAny(values, EqualityInt()));
    }

    [Fact]
    public static void Test_IndexesOfAny_Span_Item()
    {
        var source = ArrayItem();
        var values = ROSpanItem();
        int[] result = [];
        //Assert.SameSequence(result, source.IndexesOfAny(values));
        Assert.SameSequence(result, source.IndexesOfAny(values, EqualityItem()));

        source = ArrayItem(1, 2);
        values = ROSpanItem(3, 4);
        result = [];
        Assert.SameSequence(result, source.IndexesOfAny(values, EqualityItem()));

        source = ArrayItem(1, 9, 8, 2);
        values = ROSpanItem(8, 9);
        result = [1, 2];
        Assert.SameSequence(result, source.IndexesOfAny(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_ContainsAny_Range_Span_Int()
    {
        var source = ArrayInt();
        var values = ROSpanInt();
        Assert.False(source.ContainsAny(values));
        Assert.False(source.ContainsAny(values, EqualityInt()));

        source = ArrayInt(1, 2, 3);
        values = ROSpanInt(4, 5);
        Assert.False(source.ContainsAny(values));
        Assert.False(source.ContainsAny(values, EqualityInt()));

        source = ArrayInt(1, 2, 3, 4);
        values = ROSpanInt(2, 8);
        Assert.True(source.ContainsAny(values));
        Assert.True(source.ContainsAny(values, EqualityInt()));
    }

    [Fact]
    public static void Test_ContainsAny_Range_Span_Item()
    {
        var source = ArrayItem();
        var values = ROSpanItem();
        //Assert.False(source.ContainsAny(values));
        Assert.False(source.ContainsAny(values, EqualityItem()));

        source = ArrayItem(1, 2, 3);
        values = ROSpanItem(4, 5);
        Assert.False(source.ContainsAny(values, EqualityItem()));

        source = ArrayItem(1, 2, 3, 4);
        values = ROSpanItem(2, 8);
        Assert.True(source.ContainsAny(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_StartsWithAny_Range_Span_Int()
    {
        var source = ArrayInt();
        var values = ROSpanInt();
        Assert.False(source.StartsWithAny(values));
        Assert.False(source.StartsWithAny(values, EqualityInt()));

        source = ArrayInt(1, 2, 3);
        values = ROSpanInt(4, 5);
        Assert.False(source.StartsWithAny(values));
        Assert.False(source.StartsWithAny(values, EqualityInt()));

        source = ArrayInt(1, 2, 3);
        values = ROSpanInt(8, 1);
        Assert.True(source.StartsWithAny(values));
        Assert.True(source.StartsWithAny(values, EqualityInt()));
    }

    [Fact]
    public static void Test_StartsWithAny_Range_Span_Item()
    {
        var source = ArrayItem();
        var values = ROSpanItem();
        //Assert.False(source.StartsWithAny(values));
        Assert.False(source.StartsWithAny(values, EqualityItem()));

        source = ArrayItem(1, 2, 3);
        values = ROSpanItem(4, 5);
        Assert.False(source.StartsWithAny(values, EqualityItem()));

        source = ArrayItem(1, 2, 3);
        values = ROSpanItem(8, 1);
        Assert.True(source.StartsWithAny(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_EndsWithAny_Range_Span_Int()
    {
        var source = ArrayInt();
        var values = ROSpanInt();
        Assert.False(source.EndsWithAny(values));
        Assert.False(source.EndsWithAny(values, EqualityInt()));

        source = ArrayInt(1, 2, 3);
        values = ROSpanInt(4, 5);
        Assert.False(source.EndsWithAny(values));
        Assert.False(source.EndsWithAny(values, EqualityInt()));

        source = ArrayInt(1, 2, 3);
        values = ROSpanInt(8, 3);
        Assert.True(source.EndsWithAny(values));
        Assert.True(source.EndsWithAny(values, EqualityInt()));
    }

    [Fact]
    public static void Test_EndsWithAny_Range_Span_Item()
    {
        var source = ArrayItem();
        var values = ROSpanItem();
        //Assert.False(source.EndsWithAny(values));
        Assert.False(source.EndsWithAny(values, EqualityItem()));

        source = ArrayItem(1, 2, 3);
        values = ROSpanItem(4, 5);
        Assert.False(source.EndsWithAny(values, EqualityItem()));

        source = ArrayItem(1, 2, 3);
        values = ROSpanItem(8, 3);
        Assert.True(source.EndsWithAny(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimStartAny_Span_Int()
    {
        var source = ArrayInt();
        var values = ROSpanInt();
        Assert.IsType<int[]>(source.TrimStartAny(values));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimStartAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimStartAny(values, EqualityInt()), EqualityInt());

        source = ArrayInt(1, 2, 3);
        values = ROSpanInt(8, 9);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimStartAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimStartAny(values, EqualityInt()), EqualityInt());

        source = ArrayInt(1, 2, 3, 4, 5);
        values = ROSpanInt(1, 3, 2);
        match = ArrayInt(4, 5);
        Assert.SameSequence(match, source.TrimStartAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimStartAny(values, EqualityInt()), EqualityInt());
    }

    [Fact]
    public static void Test_TrimStartAny_Span_Item()
    {
        var source = ArrayItem();
        var values = ROSpanItem();
        Assert.IsType<Item<int>[]>(source.TrimStartAny(values, EqualityItem()));

        var match = ArrayItem();
        //Assert.SameSequence(match, source.TrimStartAny(values), EqualityItem());
        Assert.SameSequence(match, source.TrimStartAny(values, EqualityItem()), EqualityItem());

        source = ArrayItem(1, 2, 3);
        values = ROSpanItem(8, 9);
        match = ArrayItem(1, 2, 3);
        Assert.SameSequence(match, source.TrimStartAny(values, EqualityItem()), EqualityItem());

        source = ArrayItem(1, 2, 3, 4, 5);
        values = ROSpanItem(1, 3, 2);
        match = ArrayItem(4, 5);
        Assert.SameSequence(match, source.TrimStartAny(values, EqualityItem()), EqualityItem());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimEndAny_Span_Int()
    {
        var source = ArrayInt();
        var values = ROSpanInt();
        Assert.IsType<int[]>(source.TrimEndAny(values));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimEndAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimEndAny(values, EqualityInt()), EqualityInt());

        source = ArrayInt(1, 2, 3);
        values = ROSpanInt(8, 9);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimEndAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimEndAny(values, EqualityInt()), EqualityInt());

        source = ArrayInt(1, 2, 3, 4, 5);
        values = ROSpanInt(4, 5, 3);
        match = ArrayInt(1, 2);
        Assert.SameSequence(match, source.TrimEndAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimEndAny(values, EqualityInt()), EqualityInt());
    }

    [Fact]
    public static void Test_TrimEndAny_Span_Item()
    {
        var source = ArrayItem();
        var values = ROSpanItem();
        Assert.IsType<Item<int>[]>(source.TrimEndAny(values, EqualityItem()));

        var match = ArrayItem();
        //Assert.SameSequence(match, source.TrimEndAny(values), EqualityItem());
        Assert.SameSequence(match, source.TrimEndAny(values, EqualityItem()), EqualityItem());

        source = ArrayItem(1, 2, 3);
        values = ROSpanItem(8, 9);
        match = ArrayItem(1, 2, 3);
        Assert.SameSequence(match, source.TrimEndAny(values, EqualityItem()), EqualityItem());

        source = ArrayItem(1, 2, 3, 4, 5);
        values = ROSpanItem(4, 5, 3);
        match = ArrayItem(1, 2);
        Assert.SameSequence(match, source.TrimEndAny(values, EqualityItem()), EqualityItem());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimAny_Span_Int()
    {
        var source = ArrayInt();
        var values = ROSpanInt();
        Assert.IsType<int[]>(source.TrimAny(values));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimAny(values, EqualityInt()), EqualityInt());

        source = ArrayInt(1, 2, 3);
        values = ROSpanInt(8, 9);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimAny(values, EqualityInt()), EqualityInt());

        source = ArrayInt(9, 8, 7, 1, 2, 8, 9, 7);
        values = ROSpanInt(7, 8, 9);
        match = ArrayInt(1, 2);
        Assert.SameSequence(match, source.TrimAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimAny(values, EqualityInt()), EqualityInt());
    }

    [Fact]
    public static void Test_TrimAny_Span_Item()
    {
        var source = ArrayItem();
        var values = ROSpanItem();
        Assert.IsType<Item<int>[]>(source.TrimAny(values, EqualityItem()));

        var match = ArrayItem();
        //Assert.SameSequence(match, source.TrimAny(values), EqualityItem());
        Assert.SameSequence(match, source.TrimAny(values, EqualityItem()), EqualityItem());

        source = ArrayItem(1, 2, 3);
        values = ROSpanItem(8, 9);
        match = ArrayItem(1, 2, 3);
        Assert.SameSequence(match, source.TrimAny(values, EqualityItem()), EqualityItem());

        source = ArrayItem(9, 8, 7, 1, 2, 8, 9, 7);
        values = ROSpanItem(7, 8, 9);
        match = ArrayItem(1, 2);
        Assert.SameSequence(match, source.TrimAny(values, EqualityItem()), EqualityItem());
    }
}

// ========================================================
public partial class Test_ArrayExtensions
{

    [Fact]
    public static void Test_IndexOfAnyExcept_Span_Int()
    {
        var source = ArrayInt();
        var values = ROSpanInt();
        Assert.Equal(-1, source.IndexOfAnyExcept(values));
        Assert.Equal(-1, source.IndexOfAnyExcept(values, EqualityInt()));

        source = ArrayInt(1, 2);
        values = ROSpanInt(2, 1);
        Assert.Equal(-1, source.IndexOfAnyExcept(values));
        Assert.Equal(-1, source.IndexOfAnyExcept(values, EqualityInt()));

        source = ArrayInt(9, 2, 3);
        values = ROSpanInt(8, 9);
        Assert.Equal(1, source.IndexOfAnyExcept(values));
        Assert.Equal(1, source.IndexOfAnyExcept(values, EqualityInt()));
    }

    [Fact]
    public static void Test_IndexOfAnyExcept_Span_Item()
    {
        var source = ArrayItem();
        var values = ROSpanItem();
        //Assert.Equal(-1, source.IndexOfAnyExcept(values));
        Assert.Equal(-1, source.IndexOfAnyExcept(values, EqualityItem()));

        source = ArrayItem(1, 2);
        values = ROSpanItem(2, 1);
        Assert.Equal(-1, source.IndexOfAnyExcept(values, EqualityItem()));

        source = ArrayItem(9, 2, 3);
        values = ROSpanItem(8, 9);
        Assert.Equal(1, source.IndexOfAnyExcept(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_LastIndexOfAnyExcept_Span_Int()
    {
        var source = ArrayInt();
        var values = ROSpanInt();
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values));
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values, EqualityInt()));

        source = ArrayInt(1, 2);
        values = ROSpanInt(2, 1);
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values));
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values, EqualityInt()));

        source = ArrayInt(1, 2, 3, 9);
        values = ROSpanInt(8, 9);
        Assert.Equal(2, source.LastIndexOfAnyExcept(values));
        Assert.Equal(2, source.LastIndexOfAnyExcept(values, EqualityInt()));
    }

    [Fact]
    public static void Test_LastIndexOfAnyExcept_Span_Item()
    {
        var source = ArrayItem();
        var values = ROSpanItem();
        //Assert.Equal(-1, source.LastIndexOfAnyExcept(values));
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values, EqualityItem()));

        source = ArrayItem(1, 2);
        values = ROSpanItem(2, 1);
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values, EqualityItem()));

        source = ArrayItem(1, 2, 3, 9);
        values = ROSpanItem(8, 9);
        Assert.Equal(2, source.LastIndexOfAnyExcept(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexesOfAnyExcept_Span_Int()
    {
        var source = ArrayInt();
        var values = ROSpanInt();
        int[] result = [];
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values));
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values, EqualityInt()));

        source = ArrayInt(1, 2);
        values = ROSpanInt(2, 1);
        result = [];
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values));
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values, EqualityInt()));

        source = ArrayInt(1, 2, 3, 4);
        values = ROSpanInt(4, 1);
        result = [1, 2];
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values));
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values, EqualityInt()));
    }

    [Fact]
    public static void Test_IndexesOfAnyExcept_Span_Item()
    {
        var source = ArrayItem();
        var values = ROSpanItem();
        int[] result = [];
        //Assert.SameSequence(result, source.IndexesOfAnyExcept(values));
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values, EqualityItem()));

        source = ArrayItem(1, 2);
        values = ROSpanItem(2, 1);
        result = [];
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values, EqualityItem()));

        source = ArrayItem(1, 2, 3, 4);
        values = ROSpanItem(4, 1);
        result = [1, 2];
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_ContainsAnyExcept_Span_Int()
    {
        var source = ArrayInt();
        var values = ROSpanInt();
        Assert.False(source.ContainsAnyExcept(values));
        Assert.False(source.ContainsAnyExcept(values, EqualityInt()));

        source = ArrayInt(1, 2, 3);
        values = ROSpanInt();
        Assert.True(source.ContainsAnyExcept(values));
        Assert.True(source.ContainsAnyExcept(values, EqualityInt()));

        source = ArrayInt(1, 2, 2, 1);
        values = ROSpanInt(1, 2);
        Assert.False(source.ContainsAnyExcept(values));
        Assert.False(source.ContainsAnyExcept(values, EqualityInt()));

        source = ArrayInt(1, 2, 3, 2, 1);
        values = ROSpanInt(1, 2);
        Assert.True(source.ContainsAnyExcept(values));
        Assert.True(source.ContainsAnyExcept(values, EqualityInt()));
    }

    [Fact]
    public static void Test_ContainsAnyExcept_Span_Item()
    {
        var source = ArrayItem();
        var values = ROSpanItem();
        //Assert.False(source.ContainsAnyExcept(values));
        Assert.False(source.ContainsAnyExcept(values, EqualityItem()));

        source = ArrayItem(1, 2, 3);
        values = ROSpanItem();
        Assert.True(source.ContainsAnyExcept(values, EqualityItem()));

        source = ArrayItem(1, 2, 2, 1);
        values = ROSpanItem(1, 2);
        Assert.False(source.ContainsAnyExcept(values, EqualityItem()));

        source = ArrayItem(1, 2, 3, 2, 1);
        values = ROSpanItem(1, 2);
        Assert.True(source.ContainsAnyExcept(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_StartsWithAnyExcept_Span_Int()
    {
        var source = ArrayInt();
        var values = ROSpanInt();
        Assert.False(source.StartsWithAnyExcept(values));
        Assert.False(source.StartsWithAnyExcept(values, EqualityInt()));

        source = ArrayInt(1, 2, 3);
        values = ROSpanInt();
        Assert.True(source.StartsWithAnyExcept(values));
        Assert.True(source.StartsWithAnyExcept(values, EqualityInt()));

        source = ArrayInt(1);
        values = ROSpanInt(1, 2);
        Assert.False(source.StartsWithAnyExcept(values));
        Assert.False(source.StartsWithAnyExcept(values, EqualityInt()));

        source = ArrayInt(3);
        values = ROSpanInt(1, 2);
        Assert.True(source.StartsWithAnyExcept(values));
        Assert.True(source.StartsWithAnyExcept(values, EqualityInt()));
    }

    [Fact]
    public static void Test_StartsWithAnyExcept_Span_Item()
    {
        var source = ArrayItem();
        var values = ROSpanItem();
        //Assert.False(source.StartsWithAnyExcept(values));
        Assert.False(source.StartsWithAnyExcept(values, EqualityItem()));

        source = ArrayItem(1, 2, 3);
        values = ROSpanItem();
        Assert.True(source.StartsWithAnyExcept(values, EqualityItem()));

        source = ArrayItem(1);
        values = ROSpanItem(1, 2);
        Assert.False(source.StartsWithAnyExcept(values, EqualityItem()));

        source = ArrayItem(3);
        values = ROSpanItem(1, 2);
        Assert.True(source.StartsWithAnyExcept(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_EndsWithAnyExcept_Span_Int()
    {
        var source = ArrayInt();
        var values = ROSpanInt();
        Assert.False(source.EndsWithAnyExcept(values));
        Assert.False(source.EndsWithAnyExcept(values, EqualityInt()));

        source = ArrayInt(1, 2, 3);
        values = ROSpanInt();
        Assert.True(source.EndsWithAnyExcept(values));
        Assert.True(source.EndsWithAnyExcept(values, EqualityInt()));

        source = ArrayInt(2, 1);
        values = ROSpanInt(1, 2);
        Assert.False(source.EndsWithAnyExcept(values));
        Assert.False(source.EndsWithAnyExcept(values, EqualityInt()));

        source = ArrayInt(1, 2, 3);
        values = ROSpanInt(1, 2);
        Assert.True(source.EndsWithAnyExcept(values));
        Assert.True(source.EndsWithAnyExcept(values, EqualityInt()));
    }

    [Fact]
    public static void Test_EndsWithAnyExcept_Span_Item()
    {
        var source = ArrayItem();
        var values = ROSpanItem();
        //Assert.False(source.EndsWithAnyExcept(values));
        Assert.False(source.EndsWithAnyExcept(values, EqualityItem()));

        source = ArrayItem(1, 2, 3);
        values = ROSpanItem();
        Assert.True(source.EndsWithAnyExcept(values, EqualityItem()));

        source = ArrayItem(2, 1);
        values = ROSpanItem(1, 2);
        Assert.False(source.EndsWithAnyExcept(values, EqualityItem()));

        source = ArrayItem(1, 2, 3);
        values = ROSpanItem(1, 2);
        Assert.True(source.EndsWithAnyExcept(values, EqualityItem()));
    }
}

// ========================================================
public partial class Test_ArrayExtensions
{
    [Fact]
    public static void Test_AddRange_Span()
    {
        var source = IntArray();
        var values = IntSpan();
        var result = source.AddRange(values);
        Assert.NotSame(source, result);
        Assert.True(result.IsEmpty);

        source = IntArray([1, 2]);
        values = IntArray([3, 4]);
        result = source.AddRange(values);
        Assert.NotSame(source, result);
        Assert.True(result is [1, 2, 3, 4]);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_InsertRange_Span()
    {
        var source = IntArray();
        var values = IntSpan();
        var result = source.InsertRange(0, values);
        Assert.NotSame(source, result);
        Assert.True(result.IsEmpty);

        source = IntArray([1, 2]);
        values = IntArray([3, 4]);
        result = source.InsertRange(0, values);
        Assert.NotSame(source, result);
        Assert.True(result is [3, 4, 1, 2]);

        result = source.InsertRange(1, values);
        Assert.NotSame(source, result);
        Assert.True(result is [1, 3, 4, 2]);

        result = source.InsertRange(2, values);
        Assert.NotSame(source, result);
        Assert.True(result is [1, 2, 3, 4]);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Remove_Range_Span()
    {
        var source = IntArray();
        var values = IntSpan();
        var result = source.Remove(values);
        Assert.NotSame(source, result);
        Assert.True(result.IsEmpty);

        source = IntArray([1, 2, 3, 4, 1, 2]);
        values = IntSpan([1, 2]);

        result = source.Remove(values);
        Assert.NotSame(source, result);
        Assert.True(result is [3, 4, 1, 2]);

        result = source.RemoveLast(values);
        Assert.NotSame(source, result);
        Assert.True(result is [1, 2, 3, 4]);

        result = source.RemoveAll(values);
        Assert.NotSame(source, result);
        Assert.True(result is [3, 4]);
    }

    // TODO ArrayEx: [Fact] public static void Test_AddRange_Span() { }
    // TODO ArrayEx: [Fact] public static void Test_InsertRange_Span() { }
    // TODO ArrayEx: [Fact] public static void Test_Remove_Range_Span() { }
    // TODO ArrayEx: [Fact] public static void Test_RemoveLast_Range_Span() { }
    // TODO ArrayEx: [Fact] public static void Test_RemoveAll_Range_Span() { }
}