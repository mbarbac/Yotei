#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public partial class Test_SpanExtensions
{
    [Fact]
    public static void Test_SequenceEqual_Range_Enum_Int()
    {
        var source = SpanInt();
        var other = EnumerableInt();
        Assert.True(source.SequenceEqual(other));
        Assert.True(source.SequenceEqual(other, EqualityInt()));

        source = SpanInt(1, 2);
        other = EnumerableInt(1, 3);
        Assert.False(source.SequenceEqual(other));
        Assert.False(source.SequenceEqual(other, EqualityInt()));

        source = SpanInt(1, 2);
        other = EnumerableInt(1, 2);
        Assert.True(source.SequenceEqual(other));
        Assert.True(source.SequenceEqual(other, EqualityInt()));
    }

    [Fact]
    public static void Test_SequenceEqual_Range_Enum_Item()
    {
        var source = SpanItem();
        var other = EnumerableItem();
        //Assert.True(source.SequenceEqual(target));
        Assert.True(source.SequenceEqual(other, EqualityItem()));

        source = SpanItem(1, 2);
        other = EnumerableItem(1, 3);
        Assert.False(source.SequenceEqual(other, EqualityItem()));

        source = SpanItem(1, 2);
        other = EnumerableItem(1, 2);
        Assert.True(source.SequenceEqual(other, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_SequenceCompareTo_Range_Enum_Int()
    {
        var source = SpanInt();
        var other = EnumerableInt();
        Assert.IsZero(source.SequenceCompareTo(other));
        Assert.IsZero(source.SequenceCompareTo(other, ComparerInt()));

        source = SpanInt(1, 2, 3);
        other = EnumerableInt(1, 2, 3);
        Assert.IsZero(source.SequenceCompareTo(other));
        Assert.IsZero(source.SequenceCompareTo(other, ComparerInt()));

        source = SpanInt(1, 2);
        other = EnumerableInt(1, 2, 3);
        Assert.IsNegative(source.SequenceCompareTo(other));
        Assert.IsNegative(source.SequenceCompareTo(other, ComparerInt()));

        source = SpanInt(1, 2, 3);
        other = EnumerableInt(1, 2);
        Assert.IsPositive(source.SequenceCompareTo(other));
        Assert.IsPositive(source.SequenceCompareTo(other, ComparerInt()));

        source = SpanInt(1, 2, 3);
        other = EnumerableInt(1, 2, 4);
        Assert.IsNegative(source.SequenceCompareTo(other));
        Assert.IsNegative(source.SequenceCompareTo(other, ComparerInt()));

        source = SpanInt(1, 2, 4);
        other = EnumerableInt(1, 2, 3);
        Assert.IsPositive(source.SequenceCompareTo(other));
        Assert.IsPositive(source.SequenceCompareTo(other, ComparerInt()));
    }

    [Fact]
    public static void Test_CompareTo_Range_Enum_Item()
    {
        var source = SpanItem();
        var other = EnumerableItem();
        //Assert.IsZero(source.SequenceCompareTo(other));
        Assert.IsZero(source.SequenceCompareTo(other, ComparerItem()));

        source = SpanItem(1, 2, 3);
        other = EnumerableItem(1, 2, 3);
        Assert.IsZero(source.SequenceCompareTo(other, ComparerItem()));

        source = SpanItem(1, 2);
        other = EnumerableItem(1, 2, 3);
        Assert.IsNegative(source.SequenceCompareTo(other, ComparerItem()));

        source = SpanItem(1, 2, 3);
        other = EnumerableItem(1, 2);
        Assert.IsPositive(source.SequenceCompareTo(other, ComparerItem()));

        source = SpanItem(1, 2, 3);
        other = EnumerableItem(1, 2, 4);
        Assert.IsNegative(source.SequenceCompareTo(other, ComparerItem()));

        source = SpanItem(1, 2, 4);
        other = EnumerableItem(1, 2, 3);
        Assert.IsPositive(source.SequenceCompareTo(other, ComparerItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexOf_Range_Enum_Int()
    {
        var source = SpanInt();
        var other = EnumerableInt();
        Assert.Equal(0, source.IndexOf(other));
        Assert.Equal(0, source.IndexOf(other, EqualityInt()));

        source = SpanInt(1, 2, 3, 4);
        other = EnumerableInt(4, 5);
        Assert.Equal(-1, source.IndexOf(other));
        Assert.Equal(-1, source.IndexOf(other, EqualityInt()));

        source = SpanInt(1, 2, 3, 4);
        other = EnumerableInt(2, 3);
        Assert.Equal(1, source.IndexOf(other));
        Assert.Equal(1, source.IndexOf(other, EqualityInt()));
    }

    [Fact]
    public static void Test_IndexOf_Range_Enum_Item()
    {
        var source = SpanItem();
        var other = EnumerableItem();
        //Assert.Equal(0, source.IndexOf(other));
        Assert.Equal(0, source.IndexOf(other, EqualityItem()));

        source = SpanItem(1, 2, 3, 4);
        other = EnumerableItem(4, 5);
        Assert.Equal(-1, source.IndexOf(other, EqualityItem()));

        source = SpanItem(1, 2, 3, 4);
        other = EnumerableItem(2, 3);
        Assert.Equal(1, source.IndexOf(other, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_LastIndexOf_Range_Enum_Int()
    {
        var source = SpanInt();
        var other = EnumerableInt();
        Assert.Equal(0, source.LastIndexOf(other));
        Assert.Equal(0, source.LastIndexOf(other, EqualityInt()));

        source = SpanInt(1, 2, 3, 4);
        other = EnumerableInt(4, 5);
        Assert.Equal(-1, source.LastIndexOf(other));
        Assert.Equal(-1, source.LastIndexOf(other, EqualityInt()));

        source = SpanInt(1, 2, 3, 4, 5);
        other = EnumerableInt(3, 4);
        Assert.Equal(2, source.LastIndexOf(other));
        Assert.Equal(2, source.LastIndexOf(other, EqualityInt()));
    }

    [Fact]
    public static void Test_LastIndexOf_Range_Enum_Item()
    {
        var source = SpanItem();
        var other = EnumerableItem();
        //Assert.Equal(0, source.LastIndexOf(other));
        Assert.Equal(0, source.LastIndexOf(other, EqualityItem()));

        source = SpanItem(1, 2, 3, 4);
        other = EnumerableItem(4, 5);
        Assert.Equal(-1, source.LastIndexOf(other, EqualityItem()));

        source = SpanItem(1, 2, 3, 4, 5);
        other = EnumerableItem(3, 4);
        Assert.Equal(2, source.LastIndexOf(other, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexesOf_Range_Enum_Int()
    {
        var source = SpanInt();
        var other = EnumerableInt();
        int[] result = [];
        Assert.SameSequence(result, source.IndexesOf(other));
        Assert.SameSequence(result, source.IndexesOf(other, EqualityInt()));

        source = SpanInt(1, 2);
        other = EnumerableInt(9, 9);
        result = [];
        Assert.SameSequence(result, source.IndexesOf(other));
        Assert.SameSequence(result, source.IndexesOf(other, EqualityInt()));

        source = SpanInt(1, 9, 9, 9, 9, 9, 2);
        other = EnumerableInt(9, 9);
        result = [1, 3];
        Assert.SameSequence(result, source.IndexesOf(other));
        Assert.SameSequence(result, source.IndexesOf(other, EqualityInt()));
    }

    [Fact]
    public static void Test_IndexesOf_Range_Enum_Item()
    {
        var source = SpanItem();
        var other = EnumerableItem();
        int[] result = [];
        //Assert.SameSequence(result, source.IndexesOf(other));
        Assert.SameSequence(result, source.IndexesOf(other, EqualityItem()));

        source = SpanItem(1, 2);
        other = EnumerableItem(9, 9);
        result = [];
        Assert.SameSequence(result, source.IndexesOf(other, EqualityItem()));

        source = SpanItem(1, 9, 9, 9, 9, 9, 2);
        other = EnumerableItem(9, 9);
        result = [1, 3];
        Assert.SameSequence(result, source.IndexesOf(other, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Contains_Range_Enum_Int()
    {
        var source = SpanInt();
        var other = EnumerableInt();
        Assert.False(source.Contains(other));
        Assert.False(source.Contains(other, EqualityInt()));

        source = SpanInt(1, 2, 3);
        other = EnumerableInt(4, 5);
        Assert.False(source.Contains(other));
        Assert.False(source.Contains(other, EqualityInt()));

        source = SpanInt(1, 2, 3, 4);
        other = EnumerableInt(2, 3);
        Assert.True(source.Contains(other));
        Assert.True(source.Contains(other, EqualityInt()));
    }

    [Fact]
    public static void Test_Contains_Range_Enum_Item()
    {
        var source = SpanItem();
        var other = EnumerableItem();
        //Assert.False(source.Contains(other));
        Assert.False(source.Contains(other, EqualityItem()));

        source = SpanItem(1, 2, 3);
        other = EnumerableItem(4, 5);
        Assert.False(source.Contains(other, EqualityItem()));

        source = SpanItem(1, 2, 3, 4);
        other = EnumerableItem(2, 3);
        Assert.True(source.Contains(other, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_StartsWith_Range_Enum_Int()
    {
        var source = SpanInt();
        var other = EnumerableInt();
        Assert.True(source.StartsWith(other));
        Assert.True(source.StartsWith(other, EqualityInt()));

        source = SpanInt(1, 2, 3);
        other = EnumerableInt(2, 3);
        Assert.False(source.StartsWith(other));
        Assert.False(source.StartsWith(other, EqualityInt()));

        source = SpanInt(1, 2, 3);
        other = EnumerableInt(1, 2);
        Assert.True(source.StartsWith(other));
        Assert.True(source.StartsWith(other, EqualityInt()));
    }

    [Fact]
    public static void Test_StartsWith_Range_Enum_Item()
    {
        var source = SpanItem();
        var other = EnumerableItem();
        //Assert.True(source.StartsWith(other));
        Assert.True(source.StartsWith(other, EqualityItem()));

        source = SpanItem(1, 2, 3);
        other = EnumerableItem(2, 3);
        Assert.False(source.StartsWith(other, EqualityItem()));

        source = SpanItem(1, 2, 3);
        other = EnumerableItem(1, 2);
        Assert.True(source.StartsWith(other, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_EndsWith_Range_Enum_Int()
    {
        var source = SpanInt();
        var other = EnumerableInt();
        Assert.True(source.EndsWith(other));
        Assert.True(source.EndsWith(other, EqualityInt()));

        source = SpanInt(1, 2, 3);
        other = EnumerableInt(1, 2);
        Assert.False(source.EndsWith(other));
        Assert.False(source.EndsWith(other, EqualityInt()));

        source = SpanInt(1, 2, 3);
        other = EnumerableInt(2, 3);
        Assert.True(source.EndsWith(other));
        Assert.True(source.EndsWith(other, EqualityInt()));
    }

    [Fact]
    public static void Test_EndsWith_Range_Enum_Item()
    {
        var source = SpanItem();
        var other = EnumerableItem();
        //Assert.True(source.EndsWith(other));
        Assert.True(source.EndsWith(other, EqualityItem()));

        source = SpanItem(1, 2, 3);
        other = EnumerableItem(1, 2);
        Assert.False(source.EndsWith(other, EqualityItem()));

        source = SpanItem(1, 2, 3);
        other = EnumerableItem(2, 3);
        Assert.True(source.EndsWith(other, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimRangeStart_Enum_Int()
    {
        var source = SpanInt();
        var other = EnumerableInt();
        Assert.Equal(typeof(Span<int>), GetSpanType(source.TrimRangeStart(other)));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimRangeStart(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeStart(other, EqualityInt()), EqualityInt());

        source = SpanInt(1, 2, 3);
        other = EnumerableInt(1, 9);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimRangeStart(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeStart(other, EqualityInt()), EqualityInt());

        source = SpanInt(9, 9, 9, 9, 9, 1);
        other = EnumerableInt(9, 9);
        match = ArrayInt(9, 1);
        Assert.SameSequence(match, source.TrimRangeStart(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeStart(other, EqualityInt()), EqualityInt());
    }

    [Fact]
    public static void Test_TrimRangeStart_Enum_Item()
    {
        var source = SpanItem();
        var other = EnumerableItem();
        Assert.Equal(
            typeof(Span<Item<int>>), GetSpanType(source.TrimRangeStart(other, EqualityItem())));

        var match = ArrayItem();
        //Assert.SameSequence(match, source.TrimRangeStart(other), ItemEquality());
        Assert.SameSequence(match, source.TrimRangeStart(other, EqualityItem()), EqualityItem());

        source = SpanItem(1, 2, 3);
        other = EnumerableItem(1, 9);
        match = ArrayItem(1, 2, 3);
        Assert.SameSequence(match, source.TrimRangeStart(other, EqualityItem()), EqualityItem());

        source = SpanItem(9, 9, 9, 9, 9, 1);
        other = EnumerableItem(9, 9);
        match = ArrayItem(9, 1);
        Assert.SameSequence(match, source.TrimRangeStart(other, EqualityItem()), EqualityItem());
    }

    // ----------------------------------------------------

    [Fact]public static void Test_TrimRangeEnd_Enum_Int()
    {
        var source = SpanInt();
        var other = EnumerableInt();
        Assert.Equal(typeof(Span<int>), GetSpanType(source.TrimRangeEnd(other)));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimRangeEnd(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeEnd(other, EqualityInt()), EqualityInt());

        source = SpanInt(1, 2, 3);
        other = EnumerableInt(3, 4);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimRangeEnd(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeEnd(other, EqualityInt()), EqualityInt());

        source = SpanInt(1, 9, 9, 9, 9, 9);
        other = EnumerableInt(9, 9);
        match = ArrayInt(1, 9);
        Assert.SameSequence(match, source.TrimRangeEnd(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeEnd(other, EqualityInt()), EqualityInt());
    }

    [Fact]
    public static void Test_TrimRangeEnd_Enum_Item()
    {
        var source = SpanItem();
        var other = EnumerableItem();
        Assert.Equal(
            typeof(Span<Item<int>>), GetSpanType(source.TrimRangeEnd(other, EqualityItem())));

        var match = ArrayItem();
        //Assert.SameSequence(match, source.TrimRangeEnd(other), ItemEquality());
        Assert.SameSequence(match, source.TrimRangeEnd(other, EqualityItem()), EqualityItem());

        source = SpanItem(1, 2, 3);
        other = EnumerableItem(3, 4);
        match = ArrayItem(1, 2, 3);
        Assert.SameSequence(match, source.TrimRangeEnd(other, EqualityItem()), EqualityItem());

        source = SpanItem(1, 9, 9, 9, 9, 9);
        other = EnumerableItem(9, 9);
        match = ArrayItem(1, 9);
        Assert.SameSequence(match, source.TrimRangeEnd(other, EqualityItem()), EqualityItem());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimRange_Enum_Int()
    {
        var source = SpanInt();
        var other = EnumerableInt();
        Assert.Equal(typeof(Span<int>), GetSpanType(source.TrimRange(other)));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimRange(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRange(other, EqualityInt()), EqualityInt());

        source = SpanInt(1, 2, 3);
        other = EnumerableInt(3, 4);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimRange(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRange(other, EqualityInt()), EqualityInt());

        source = SpanInt(9, 9, 9, 9, 1, 9, 9, 9, 9, 9);
        other = EnumerableInt(9, 9);
        match = ArrayInt(1, 9);
        Assert.SameSequence(match, source.TrimRange(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRange(other, EqualityInt()), EqualityInt());
    }

    [Fact]
    public static void Test_TrimRange_Enum_Item()
    {
        var source = SpanItem();
        var other = EnumerableItem();
        Assert.Equal(
            typeof(Span<Item<int>>), GetSpanType(source.TrimRange(other, EqualityItem())));

        var match = ArrayItem();
        //Assert.SameSequence(match, source.TrimRange(other), ItemEquality());
        Assert.SameSequence(match, source.TrimRange(other, EqualityItem()), EqualityItem());

        source = SpanItem(1, 2, 3);
        other = EnumerableItem(3, 4);
        match = ArrayItem(1, 2, 3);
        Assert.SameSequence(match, source.TrimRange(other, EqualityItem()), EqualityItem());

        source = SpanItem(9, 9, 9, 9, 1, 9, 9, 9, 9, 9);
        other = EnumerableItem(9, 9);
        match = ArrayItem(1, 9);
        Assert.SameSequence(match, source.TrimRange(other, EqualityItem()), EqualityItem());
    }
}

// ========================================================
public partial class Test_SpanExtensions
{
    [Fact]
    public static void Test_IndexOfAny_Enum_Int()
    {
        var source = SpanInt();
        var values = EnumerableInt();
        Assert.Equal(-1, source.IndexOfAny(values));
        Assert.Equal(-1, source.IndexOfAny(values, EqualityInt()));

        source = SpanInt(1, 2);
        values = EnumerableInt(3, 4);
        Assert.Equal(-1, source.IndexOfAny(values));
        Assert.Equal(-1, source.IndexOfAny(values, EqualityInt()));

        source = SpanInt(1, 9, 2);
        values = EnumerableInt(8, 9);
        Assert.Equal(1, source.IndexOfAny(values));
        Assert.Equal(1, source.IndexOfAny(values, EqualityInt()));
    }

    [Fact]
    public static void Test_IndexOfAny_Enum_Item()
    {
        var source = SpanItem();
        var values = EnumerableItem();
        //Assert.Equal(-1, source.IndexOfAny(values));
        Assert.Equal(-1, source.IndexOfAny(values, EqualityItem()));

        source = SpanItem(1, 2);
        values = EnumerableItem(3, 4);
        Assert.Equal(-1, source.IndexOfAny(values, EqualityItem()));

        source = SpanItem(1, 9, 2);
        values = EnumerableItem(8, 9);
        Assert.Equal(1, source.IndexOfAny(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_LastIndexOfAny_Enum_Int()
    {
        var source = SpanInt();
        var values = EnumerableInt();
        Assert.Equal(-1, source.LastIndexOfAny(values));
        Assert.Equal(-1, source.LastIndexOfAny(values, EqualityInt()));

        source = SpanInt(1, 2);
        values = EnumerableInt(3, 4);
        Assert.Equal(-1, source.LastIndexOfAny(values));
        Assert.Equal(-1, source.LastIndexOfAny(values, EqualityInt()));

        source = SpanInt(1, 9, 2);
        values = EnumerableInt(8, 9);
        Assert.Equal(1, source.LastIndexOfAny(values));
        Assert.Equal(1, source.LastIndexOfAny(values, EqualityInt()));
    }

    [Fact]
    public static void Test_LastIndexOfAny_Enum_Item()
    {
        var source = SpanItem();
        var values = EnumerableItem();
        //Assert.Equal(-1, source.LastIndexOfAny(values));
        Assert.Equal(-1, source.LastIndexOfAny(values, EqualityItem()));

        source = SpanItem(1, 2);
        values = EnumerableItem(3, 4);
        Assert.Equal(-1, source.LastIndexOfAny(values, EqualityItem()));

        source = SpanItem(1, 9, 2);
        values = EnumerableItem(8, 9);
        Assert.Equal(1, source.LastIndexOfAny(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexesOfAny_Enum_Int()
    {
        var source = SpanInt();
        var values = EnumerableInt();
        int[] result = [];
        Assert.SameSequence(result, source.IndexesOfAny(values));
        Assert.SameSequence(result, source.IndexesOfAny(values, EqualityInt()));

        source = SpanInt(1, 2);
        values = EnumerableInt(3, 4);
        result = [];
        Assert.SameSequence(result, source.IndexesOfAny(values));
        Assert.SameSequence(result, source.IndexesOfAny(values, EqualityInt()));

        source = SpanInt(1, 9, 8, 2);
        values = EnumerableInt(8, 9);
        result = [1, 2];
        Assert.SameSequence(result, source.IndexesOfAny(values));
        Assert.SameSequence(result, source.IndexesOfAny(values, EqualityInt()));
    }

    [Fact]
    public static void Test_IndexesOfAny_Enum_Item()
    {
        var source = SpanItem();
        var values = EnumerableItem();
        int[] result = [];
        //Assert.SameSequence(result, source.IndexesOfAny(values));
        Assert.SameSequence(result, source.IndexesOfAny(values, EqualityItem()));

        source = SpanItem(1, 2);
        values = EnumerableItem(3, 4);
        result = [];
        Assert.SameSequence(result, source.IndexesOfAny(values, EqualityItem()));

        source = SpanItem(1, 9, 8, 2);
        values = EnumerableItem(8, 9);
        result = [1, 2];
        Assert.SameSequence(result, source.IndexesOfAny(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_ContainsAny_Range_Enum_Int()
    {
        var source = SpanInt();
        var values = EnumerableInt();
        Assert.False(source.ContainsAny(values));
        Assert.False(source.ContainsAny(values, EqualityInt()));

        source = SpanInt(1, 2, 3);
        values = EnumerableInt(4, 5);
        Assert.False(source.ContainsAny(values));
        Assert.False(source.ContainsAny(values, EqualityInt()));

        source = SpanInt(1, 2, 3, 4);
        values = EnumerableInt(2, 8);
        Assert.True(source.ContainsAny(values));
        Assert.True(source.ContainsAny(values, EqualityInt()));
    }

    [Fact]
    public static void Test_ContainsAny_Range_Enum_Item()
    {
        var source = SpanItem();
        var values = EnumerableItem();
        //Assert.False(source.ContainsAny(values));
        Assert.False(source.ContainsAny(values, EqualityItem()));

        source = SpanItem(1, 2, 3);
        values = EnumerableItem(4, 5);
        Assert.False(source.ContainsAny(values, EqualityItem()));

        source = SpanItem(1, 2, 3, 4);
        values = EnumerableItem(2, 8);
        Assert.True(source.ContainsAny(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_StartsWithAny_Range_Enum_Int()
    {
        var source = SpanInt();
        var values = EnumerableInt();
        Assert.False(source.StartsWithAny(values));
        Assert.False(source.StartsWithAny(values, EqualityInt()));

        source = SpanInt(1, 2, 3);
        values = EnumerableInt(4, 5);
        Assert.False(source.StartsWithAny(values));
        Assert.False(source.StartsWithAny(values, EqualityInt()));

        source = SpanInt(1, 2, 3);
        values = EnumerableInt(8, 1);
        Assert.True(source.StartsWithAny(values));
        Assert.True(source.StartsWithAny(values, EqualityInt()));
    }

    [Fact]
    public static void Test_StartsWithAny_Range_Enum_Item()
    {
        var source = SpanItem();
        var values = EnumerableItem();
        //Assert.False(source.StartsWithAny(values));
        Assert.False(source.StartsWithAny(values, EqualityItem()));

        source = SpanItem(1, 2, 3);
        values = EnumerableItem(4, 5);
        Assert.False(source.StartsWithAny(values, EqualityItem()));

        source = SpanItem(1, 2, 3);
        values = EnumerableItem(8, 1);
        Assert.True(source.StartsWithAny(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_EndsWithAny_Range_Enum_Int()
    {
        var source = SpanInt();
        var values = EnumerableInt();
        Assert.False(source.EndsWithAny(values));
        Assert.False(source.EndsWithAny(values, EqualityInt()));

        source = SpanInt(1, 2, 3);
        values = EnumerableInt(4, 5);
        Assert.False(source.EndsWithAny(values));
        Assert.False(source.EndsWithAny(values, EqualityInt()));

        source = SpanInt(1, 2, 3);
        values = EnumerableInt(8, 3);
        Assert.True(source.EndsWithAny(values));
        Assert.True(source.EndsWithAny(values, EqualityInt()));
    }

    [Fact]
    public static void Test_EndsWithAny_Range_Enum_Item()
    {
        var source = SpanItem();
        var values = EnumerableItem();
        //Assert.False(source.EndsWithAny(values));
        Assert.False(source.EndsWithAny(values, EqualityItem()));

        source = SpanItem(1, 2, 3);
        values = EnumerableItem(4, 5);
        Assert.False(source.EndsWithAny(values, EqualityItem()));

        source = SpanItem(1, 2, 3);
        values = EnumerableItem(8, 3);
        Assert.True(source.EndsWithAny(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimStartAny_Enum_Int()
    {
        var source = SpanInt();
        var values = EnumerableInt();
        Assert.Equal(typeof(Span<int>), GetSpanType(source.TrimStartAny(values)));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimStartAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimStartAny(values, EqualityInt()), EqualityInt());

        source = SpanInt(1, 2, 3);
        values = EnumerableInt(8, 9);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimStartAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimStartAny(values, EqualityInt()), EqualityInt());

        source = SpanInt(1, 2, 3, 4, 5);
        values = EnumerableInt(1, 3, 2);
        match = ArrayInt(4, 5);
        Assert.SameSequence(match, source.TrimStartAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimStartAny(values, EqualityInt()), EqualityInt());
    }

    [Fact]
    public static void Test_TrimStartAny_Enum_Item()
    {
        var source = SpanItem();
        var values = EnumerableItem();
        Assert.Equal(
            typeof(Span<Item<int>>), GetSpanType(source.TrimStartAny(values, EqualityItem())));

        var match = ArrayItem();
        //Assert.SameSequence(match, source.TrimStartAny(values), EqualityItem());
        Assert.SameSequence(match, source.TrimStartAny(values, EqualityItem()), EqualityItem());

        source = SpanItem(1, 2, 3);
        values = EnumerableItem(8, 9);
        match = ArrayItem(1, 2, 3);
        Assert.SameSequence(match, source.TrimStartAny(values, EqualityItem()), EqualityItem());

        source = SpanItem(1, 2, 3, 4, 5);
        values = EnumerableItem(1, 3, 2);
        match = ArrayItem(4, 5);
        Assert.SameSequence(match, source.TrimStartAny(values, EqualityItem()), EqualityItem());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimEndAny_Enum_Int()
    {
        var source = SpanInt();
        var values = EnumerableInt();
        Assert.Equal(typeof(Span<int>), GetSpanType(source.TrimEndAny(values)));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimEndAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimEndAny(values, EqualityInt()), EqualityInt());

        source = SpanInt(1, 2, 3);
        values = EnumerableInt(8, 9);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimEndAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimEndAny(values, EqualityInt()), EqualityInt());

        source = SpanInt(1, 2, 3, 4, 5);
        values = EnumerableInt(4, 5, 3);
        match = ArrayInt(1, 2);
        Assert.SameSequence(match, source.TrimEndAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimEndAny(values, EqualityInt()), EqualityInt());
    }

    [Fact]
    public static void Test_TrimEndAny_Enum_Item()
    {
        var source = SpanItem();
        var values = EnumerableItem();
        Assert.Equal(
            typeof(Span<Item<int>>), GetSpanType(source.TrimEndAny(values, EqualityItem())));

        var match = ArrayItem();
        //Assert.SameSequence(match, source.TrimEndAny(values), EqualityItem());
        Assert.SameSequence(match, source.TrimEndAny(values, EqualityItem()), EqualityItem());

        source = SpanItem(1, 2, 3);
        values = EnumerableItem(8, 9);
        match = ArrayItem(1, 2, 3);
        Assert.SameSequence(match, source.TrimEndAny(values, EqualityItem()), EqualityItem());

        source = SpanItem(1, 2, 3, 4, 5);
        values = EnumerableItem(4, 5, 3);
        match = ArrayItem(1, 2);
        Assert.SameSequence(match, source.TrimEndAny(values, EqualityItem()), EqualityItem());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimAny_Enum_Int()
    {
        var source = SpanInt();
        var values = EnumerableInt();
        Assert.Equal(typeof(Span<int>), GetSpanType(source.TrimAny(values)));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimAny(values, EqualityInt()), EqualityInt());

        source = SpanInt(1, 2, 3);
        values = EnumerableInt(8, 9);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimAny(values, EqualityInt()), EqualityInt());

        source = SpanInt(9, 8, 7, 1, 2, 8, 9, 7);
        values = EnumerableInt(7, 8, 9);
        match = ArrayInt(1, 2);
        Assert.SameSequence(match, source.TrimAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimAny(values, EqualityInt()), EqualityInt());
    }

    [Fact]
    public static void Test_TrimAny_Enum_Item()
    {
        var source = SpanItem();
        var values = EnumerableItem();
        Assert.Equal(
            typeof(Span<Item<int>>), GetSpanType(source.TrimAny(values, EqualityItem())));

        var match = ArrayItem();
        //Assert.SameSequence(match, source.TrimAny(values), EqualityItem());
        Assert.SameSequence(match, source.TrimAny(values, EqualityItem()), EqualityItem());

        source = SpanItem(1, 2, 3);
        values = EnumerableItem(8, 9);
        match = ArrayItem(1, 2, 3);
        Assert.SameSequence(match, source.TrimAny(values, EqualityItem()), EqualityItem());

        source = SpanItem(9, 8, 7, 1, 2, 8, 9, 7);
        values = EnumerableItem(7, 8, 9);
        match = ArrayItem(1, 2);
        Assert.SameSequence(match, source.TrimAny(values, EqualityItem()), EqualityItem());
    }
}

// ========================================================
public partial class Test_SpanExtensions
{

    [Fact]
    public static void Test_IndexOfAnyExcept_Enum_Int()
    {
        var source = SpanInt();
        var values = EnumerableInt();
        Assert.Equal(-1, source.IndexOfAnyExcept(values));
        Assert.Equal(-1, source.IndexOfAnyExcept(values, EqualityInt()));

        source = SpanInt(1, 2);
        values = EnumerableInt(2, 1);
        Assert.Equal(-1, source.IndexOfAnyExcept(values));
        Assert.Equal(-1, source.IndexOfAnyExcept(values, EqualityInt()));

        source = SpanInt(9, 2, 3);
        values = EnumerableInt(8, 9);
        Assert.Equal(1, source.IndexOfAnyExcept(values));
        Assert.Equal(1, source.IndexOfAnyExcept(values, EqualityInt()));
    }

    [Fact]
    public static void Test_IndexOfAnyExcept_Enum_Item()
    {
        var source = SpanItem();
        var values = EnumerableItem();
        //Assert.Equal(-1, source.IndexOfAnyExcept(values));
        Assert.Equal(-1, source.IndexOfAnyExcept(values, EqualityItem()));

        source = SpanItem(1, 2);
        values = EnumerableItem(2, 1);
        Assert.Equal(-1, source.IndexOfAnyExcept(values, EqualityItem()));

        source = SpanItem(9, 2, 3);
        values = EnumerableItem(8, 9);
        Assert.Equal(1, source.IndexOfAnyExcept(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_LastIndexOfAnyExcept_Enum_Int()
    {
        var source = SpanInt();
        var values = EnumerableInt();
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values));
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values, EqualityInt()));

        source = SpanInt(1, 2);
        values = EnumerableInt(2, 1);
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values));
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values, EqualityInt()));

        source = SpanInt(1, 2, 3, 9);
        values = EnumerableInt(8, 9);
        Assert.Equal(2, source.LastIndexOfAnyExcept(values));
        Assert.Equal(2, source.LastIndexOfAnyExcept(values, EqualityInt()));
    }

    [Fact]
    public static void Test_LastIndexOfAnyExcept_Enum_Item()
    {
        var source = SpanItem();
        var values = EnumerableItem();
        //Assert.Equal(-1, source.LastIndexOfAnyExcept(values));
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values, EqualityItem()));

        source = SpanItem(1, 2);
        values = EnumerableItem(2, 1);
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values, EqualityItem()));

        source = SpanItem(1, 2, 3, 9);
        values = EnumerableItem(8, 9);
        Assert.Equal(2, source.LastIndexOfAnyExcept(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexesOfAnyExcept_Enum_Int()
    {
        var source = SpanInt();
        var values = EnumerableInt();
        int[] result = [];
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values));
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values, EqualityInt()));

        source = SpanInt(1, 2);
        values = EnumerableInt(2, 1);
        result = [];
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values));
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values, EqualityInt()));

        source = SpanInt(1, 2, 3, 4);
        values = EnumerableInt(4, 1);
        result = [1, 2];
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values));
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values, EqualityInt()));
    }

    [Fact]
    public static void Test_IndexesOfAnyExcept_Enum_Item()
    {
        var source = SpanItem();
        var values = EnumerableItem();
        int[] result = [];
        //Assert.SameSequence(result, source.IndexesOfAnyExcept(values));
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values, EqualityItem()));

        source = SpanItem(1, 2);
        values = EnumerableItem(2, 1);
        result = [];
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values, EqualityItem()));

        source = SpanItem(1, 2, 3, 4);
        values = EnumerableItem(4, 1);
        result = [1, 2];
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_ContainsAnyExcept_Enum_Int()
    {
        var source = SpanInt();
        var values = EnumerableInt();
        Assert.False(source.ContainsAnyExcept(values));
        Assert.False(source.ContainsAnyExcept(values, EqualityInt()));

        source = SpanInt(1, 2, 3);
        values = EnumerableInt();
        Assert.True(source.ContainsAnyExcept(values));
        Assert.True(source.ContainsAnyExcept(values, EqualityInt()));

        source = SpanInt(1, 2, 2, 1);
        values = EnumerableInt(1, 2);
        Assert.False(source.ContainsAnyExcept(values));
        Assert.False(source.ContainsAnyExcept(values, EqualityInt()));

        source = SpanInt(1, 2, 3, 2, 1);
        values = EnumerableInt(1, 2);
        Assert.True(source.ContainsAnyExcept(values));
        Assert.True(source.ContainsAnyExcept(values, EqualityInt()));
    }

    [Fact]
    public static void Test_ContainsAnyExcept_Enum_Item()
    {
        var source = SpanItem();
        var values = EnumerableItem();
        //Assert.False(source.ContainsAnyExcept(values));
        Assert.False(source.ContainsAnyExcept(values, EqualityItem()));

        source = SpanItem(1, 2, 3);
        values = EnumerableItem();
        Assert.True(source.ContainsAnyExcept(values, EqualityItem()));

        source = SpanItem(1, 2, 2, 1);
        values = EnumerableItem(1, 2);
        Assert.False(source.ContainsAnyExcept(values, EqualityItem()));

        source = SpanItem(1, 2, 3, 2, 1);
        values = EnumerableItem(1, 2);
        Assert.True(source.ContainsAnyExcept(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_StartsWithAnyExcept_Enum_Int()
    {
        var source = SpanInt();
        var values = EnumerableInt();
        Assert.False(source.StartsWithAnyExcept(values));
        Assert.False(source.StartsWithAnyExcept(values, EqualityInt()));

        source = SpanInt(1, 2, 3);
        values = EnumerableInt();
        Assert.True(source.StartsWithAnyExcept(values));
        Assert.True(source.StartsWithAnyExcept(values, EqualityInt()));

        source = SpanInt(1);
        values = EnumerableInt(1, 2);
        Assert.False(source.StartsWithAnyExcept(values));
        Assert.False(source.StartsWithAnyExcept(values, EqualityInt()));

        source = SpanInt(3);
        values = EnumerableInt(1, 2);
        Assert.True(source.StartsWithAnyExcept(values));
        Assert.True(source.StartsWithAnyExcept(values, EqualityInt()));
    }

    [Fact]
    public static void Test_StartsWithAnyExcept_Enum_Item()
    {
        var source = SpanItem();
        var values = EnumerableItem();
        //Assert.False(source.StartsWithAnyExcept(values));
        Assert.False(source.StartsWithAnyExcept(values, EqualityItem()));

        source = SpanItem(1, 2, 3);
        values = EnumerableItem();
        Assert.True(source.StartsWithAnyExcept(values, EqualityItem()));

        source = SpanItem(1);
        values = EnumerableItem(1, 2);
        Assert.False(source.StartsWithAnyExcept(values, EqualityItem()));

        source = SpanItem(3);
        values = EnumerableItem(1, 2);
        Assert.True(source.StartsWithAnyExcept(values, EqualityItem()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_EndsWithAnyExcept_Enum_Int()
    {
        var source = SpanInt();
        var values = EnumerableInt();
        Assert.False(source.EndsWithAnyExcept(values));
        Assert.False(source.EndsWithAnyExcept(values, EqualityInt()));

        source = SpanInt(1, 2, 3);
        values = EnumerableInt();
        Assert.True(source.EndsWithAnyExcept(values));
        Assert.True(source.EndsWithAnyExcept(values, EqualityInt()));

        source = SpanInt(2, 1);
        values = EnumerableInt(1, 2);
        Assert.False(source.EndsWithAnyExcept(values));
        Assert.False(source.EndsWithAnyExcept(values, EqualityInt()));

        source = SpanInt(1, 2, 3);
        values = EnumerableInt(1, 2);
        Assert.True(source.EndsWithAnyExcept(values));
        Assert.True(source.EndsWithAnyExcept(values, EqualityInt()));
    }

    [Fact]
    public static void Test_EndsWithAnyExcept_Enum_Item()
    {
        var source = SpanItem();
        var values = EnumerableItem();
        //Assert.False(source.EndsWithAnyExcept(values));
        Assert.False(source.EndsWithAnyExcept(values, EqualityItem()));

        source = SpanItem(1, 2, 3);
        values = EnumerableItem();
        Assert.True(source.EndsWithAnyExcept(values, EqualityItem()));

        source = SpanItem(2, 1);
        values = EnumerableItem(1, 2);
        Assert.False(source.EndsWithAnyExcept(values, EqualityItem()));

        source = SpanItem(1, 2, 3);
        values = EnumerableItem(1, 2);
        Assert.True(source.EndsWithAnyExcept(values, EqualityItem()));
    }
}

// ========================================================
public partial class Test_SpanExtensions
{
     [Fact]
    public static void Test_AddRange_Enum()
    {
        var source = SpanInt();
        var values = EnumerableInt();
        var result = source.AddRange(values);
        Assert.False(result.Overlaps(source));
        Assert.True(result.IsEmpty);

        source = ArrayInt(1, 2);
        values = ArrayInt(3, 4);
        result = source.AddRange(values);
        Assert.False(result.Overlaps(source));
        Assert.True(result is [1, 2, 3, 4]);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_InsertRange_Enum()
    {
        var source = SpanInt();
        var values = EnumerableInt();
        var result = source.InsertRange(0, values);
        Assert.False(result.Overlaps(source));
        Assert.True(result.IsEmpty);

        source = ArrayInt(1, 2);
        values = ArrayInt(3, 4);
        result = source.InsertRange(0, values);
        Assert.False(result.Overlaps(source));
        Assert.True(result is [3, 4, 1, 2]);

        result = source.InsertRange(1, values);
        Assert.False(result.Overlaps(source));
        Assert.True(result is [1, 3, 4, 2]);

        result = source.InsertRange(2, values);
        Assert.False(result.Overlaps(source));
        Assert.True(result is [1, 2, 3, 4]);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Remove_Range_Enum()
    {
        var source = SpanInt();
        var values = EnumerableInt();
        var result = source.Remove(values);
        Assert.False(result.Overlaps(source));
        Assert.True(result.IsEmpty);

        source = ArrayInt([1, 8, 9, 2, 3, 8, 9, 4]);
        values = EnumerableInt(8, 9);

        result = source.Remove(values);
        Assert.False(result.Overlaps(source));
        Assert.True(result is [1, 2, 3, 8, 9, 4]);

        result = source.RemoveLast(values);
        Assert.False(result.Overlaps(source));
        Assert.True(result is [1, 8, 9, 2, 3, 4]);

        result = source.RemoveAll(values);
        Assert.False(result.Overlaps(source));
        Assert.True(result is [1, 2, 3, 4]);
    }
}