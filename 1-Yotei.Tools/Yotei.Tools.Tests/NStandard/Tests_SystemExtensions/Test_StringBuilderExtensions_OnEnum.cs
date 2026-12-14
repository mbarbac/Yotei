#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public partial class Test_StringBuilderExtensions
{
    /*
    TODO StringBuilderEx: [Fact] public static void Test_SequenceEqual_Range_Enum()
    {
        var source = new StringBuilder();
        var other = EnumerableInt();
        Assert.True(source.SequenceEqual(other));
        Assert.True(source.SequenceEqual(other, EqualityInt()));

        source = new StringBuilder(1, 2);
        other = EnumerableInt(1, 3);
        Assert.False(source.SequenceEqual(other));
        Assert.False(source.SequenceEqual(other, EqualityInt()));

        source = new StringBuilder(1, 2);
        other = EnumerableInt(1, 2);
        Assert.True(source.SequenceEqual(other));
        Assert.True(source.SequenceEqual(other, EqualityInt()));
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_SequenceCompareTo_Range_Enum()
    {
        var source = new StringBuilder();
        var other = EnumerableInt();
        Assert.IsZero(source.SequenceCompareTo(other));
        Assert.IsZero(source.SequenceCompareTo(other, ComparerInt()));

        source = new StringBuilder(1, 2, 3);
        other = EnumerableInt(1, 2, 3);
        Assert.IsZero(source.SequenceCompareTo(other));
        Assert.IsZero(source.SequenceCompareTo(other, ComparerInt()));

        source = new StringBuilder(1, 2);
        other = EnumerableInt(1, 2, 3);
        Assert.IsNegative(source.SequenceCompareTo(other));
        Assert.IsNegative(source.SequenceCompareTo(other, ComparerInt()));

        source = new StringBuilder(1, 2, 3);
        other = EnumerableInt(1, 2);
        Assert.IsPositive(source.SequenceCompareTo(other));
        Assert.IsPositive(source.SequenceCompareTo(other, ComparerInt()));

        source = new StringBuilder(1, 2, 3);
        other = EnumerableInt(1, 2, 4);
        Assert.IsNegative(source.SequenceCompareTo(other));
        Assert.IsNegative(source.SequenceCompareTo(other, ComparerInt()));

        source = new StringBuilder(1, 2, 4);
        other = EnumerableInt(1, 2, 3);
        Assert.IsPositive(source.SequenceCompareTo(other));
        Assert.IsPositive(source.SequenceCompareTo(other, ComparerInt()));
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_IndexOf_Range_Enum()
    {
        var source = new StringBuilder();
        var other = EnumerableInt();
        Assert.Equal(0, source.IndexOf(other));
        Assert.Equal(0, source.IndexOf(other, EqualityInt()));

        source = new StringBuilder(1, 2, 3, 4);
        other = EnumerableInt(4, 5);
        Assert.Equal(-1, source.IndexOf(other));
        Assert.Equal(-1, source.IndexOf(other, EqualityInt()));

        source = new StringBuilder(1, 2, 3, 4);
        other = EnumerableInt(2, 3);
        Assert.Equal(1, source.IndexOf(other));
        Assert.Equal(1, source.IndexOf(other, EqualityInt()));
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_LastIndexOf_Range_Enum()
    {
        var source = new StringBuilder();
        var other = EnumerableInt();
        Assert.Equal(0, source.LastIndexOf(other));
        Assert.Equal(0, source.LastIndexOf(other, EqualityInt()));

        source = new StringBuilder(1, 2, 3, 4);
        other = EnumerableInt(4, 5);
        Assert.Equal(-1, source.LastIndexOf(other));
        Assert.Equal(-1, source.LastIndexOf(other, EqualityInt()));

        source = new StringBuilder(1, 2, 3, 4, 5);
        other = EnumerableInt(3, 4);
        Assert.Equal(2, source.LastIndexOf(other));
        Assert.Equal(2, source.LastIndexOf(other, EqualityInt()));
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_IndexesOf_Range_Enum()
    {
        var source = new StringBuilder();
        var other = EnumerableInt();
        int[] result = [];
        Assert.SameSequence(result, source.IndexesOf(other));
        Assert.SameSequence(result, source.IndexesOf(other, EqualityInt()));

        source = new StringBuilder(1, 2);
        other = EnumerableInt(9, 9);
        result = [];
        Assert.SameSequence(result, source.IndexesOf(other));
        Assert.SameSequence(result, source.IndexesOf(other, EqualityInt()));

        source = new StringBuilder(1, 9, 9, 9, 9, 9, 2);
        other = EnumerableInt(9, 9);
        result = [1, 3];
        Assert.SameSequence(result, source.IndexesOf(other));
        Assert.SameSequence(result, source.IndexesOf(other, EqualityInt()));
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_Contains_Range_Enum()
    {
        var source = new StringBuilder();
        var other = EnumerableInt();
        Assert.False(source.Contains(other));
        Assert.False(source.Contains(other, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        other = EnumerableInt(4, 5);
        Assert.False(source.Contains(other));
        Assert.False(source.Contains(other, EqualityInt()));

        source = new StringBuilder(1, 2, 3, 4);
        other = EnumerableInt(2, 3);
        Assert.True(source.Contains(other));
        Assert.True(source.Contains(other, EqualityInt()));
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_StartsWith_Range_Enum()
    {
        var source = new StringBuilder();
        var other = EnumerableInt();
        Assert.True(source.StartsWith(other));
        Assert.True(source.StartsWith(other, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        other = EnumerableInt(2, 3);
        Assert.False(source.StartsWith(other));
        Assert.False(source.StartsWith(other, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        other = EnumerableInt(1, 2);
        Assert.True(source.StartsWith(other));
        Assert.True(source.StartsWith(other, EqualityInt()));
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_EndsWith_Range_Enum()
    {
        var source = new StringBuilder();
        var other = EnumerableInt();
        Assert.True(source.EndsWith(other));
        Assert.True(source.EndsWith(other, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        other = EnumerableInt(1, 2);
        Assert.False(source.EndsWith(other));
        Assert.False(source.EndsWith(other, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        other = EnumerableInt(2, 3);
        Assert.True(source.EndsWith(other));
        Assert.True(source.EndsWith(other, EqualityInt()));
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_TrimRangeStart_Enum()
    {
        var source = new StringBuilder();
        var other = EnumerableInt();
        Assert.IsType<int[]>(source.TrimRangeStart(other));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimRangeStart(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeStart(other, EqualityInt()), EqualityInt());

        source = new StringBuilder(1, 2, 3);
        other = EnumerableInt(1, 9);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimRangeStart(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeStart(other, EqualityInt()), EqualityInt());

        source = new StringBuilder(9, 9, 9, 9, 9, 1);
        other = EnumerableInt(9, 9);
        match = ArrayInt(9, 1);
        Assert.SameSequence(match, source.TrimRangeStart(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeStart(other, EqualityInt()), EqualityInt());
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_TrimRangeEnd_Enum()
    {
        var source = new StringBuilder();
        var other = EnumerableInt();
        Assert.IsType<int[]>(source.TrimRangeEnd(other));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimRangeEnd(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeEnd(other, EqualityInt()), EqualityInt());

        source = new StringBuilder(1, 2, 3);
        other = EnumerableInt(3, 4);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimRangeEnd(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeEnd(other, EqualityInt()), EqualityInt());

        source = new StringBuilder(1, 9, 9, 9, 9, 9);
        other = EnumerableInt(9, 9);
        match = ArrayInt(1, 9);
        Assert.SameSequence(match, source.TrimRangeEnd(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeEnd(other, EqualityInt()), EqualityInt());
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_TrimRange_Enum()
    {
        var source = new StringBuilder();
        var other = EnumerableInt();
        Assert.IsType<int[]>(source.TrimRange(other));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimRange(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRange(other, EqualityInt()), EqualityInt());

        source = new StringBuilder(1, 2, 3);
        other = EnumerableInt(3, 4);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimRange(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRange(other, EqualityInt()), EqualityInt());

        source = new StringBuilder(9, 9, 9, 9, 1, 9, 9, 9, 9, 9);
        other = EnumerableInt(9, 9);
        match = ArrayInt(1, 9);
        Assert.SameSequence(match, source.TrimRange(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRange(other, EqualityInt()), EqualityInt());
    }
     */
}

// ========================================================
public partial class Test_StringBuilderExtensions
{
    /*
    TODO StringBuilderEx: [Fact] public static void Test_IndexOfAny_Enum()
    {
        var source = new StringBuilder();
        var values = EnumerableInt();
        Assert.Equal(-1, source.IndexOfAny(values));
        Assert.Equal(-1, source.IndexOfAny(values, EqualityInt()));

        source = new StringBuilder(1, 2);
        values = EnumerableInt(3, 4);
        Assert.Equal(-1, source.IndexOfAny(values));
        Assert.Equal(-1, source.IndexOfAny(values, EqualityInt()));

        source = new StringBuilder(1, 9, 2);
        values = EnumerableInt(8, 9);
        Assert.Equal(1, source.IndexOfAny(values));
        Assert.Equal(1, source.IndexOfAny(values, EqualityInt()));
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_LastIndexOfAny_Enum()
    {
        var source = new StringBuilder();
        var values = EnumerableInt();
        Assert.Equal(-1, source.LastIndexOfAny(values));
        Assert.Equal(-1, source.LastIndexOfAny(values, EqualityInt()));

        source = new StringBuilder(1, 2);
        values = EnumerableInt(3, 4);
        Assert.Equal(-1, source.LastIndexOfAny(values));
        Assert.Equal(-1, source.LastIndexOfAny(values, EqualityInt()));

        source = new StringBuilder(1, 9, 2);
        values = EnumerableInt(8, 9);
        Assert.Equal(1, source.LastIndexOfAny(values));
        Assert.Equal(1, source.LastIndexOfAny(values, EqualityInt()));
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_IndexesOfAny_Enum()
    {
        var source = new StringBuilder();
        var values = EnumerableInt();
        int[] result = [];
        Assert.SameSequence(result, source.IndexesOfAny(values));
        Assert.SameSequence(result, source.IndexesOfAny(values, EqualityInt()));

        source = new StringBuilder(1, 2);
        values = EnumerableInt(3, 4);
        result = [];
        Assert.SameSequence(result, source.IndexesOfAny(values));
        Assert.SameSequence(result, source.IndexesOfAny(values, EqualityInt()));

        source = new StringBuilder(1, 9, 8, 2);
        values = EnumerableInt(8, 9);
        result = [1, 2];
        Assert.SameSequence(result, source.IndexesOfAny(values));
        Assert.SameSequence(result, source.IndexesOfAny(values, EqualityInt()));
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_ContainsAny_Range_Enum()
    {
        var source = new StringBuilder();
        var values = EnumerableInt();
        Assert.False(source.ContainsAny(values));
        Assert.False(source.ContainsAny(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        values = EnumerableInt(4, 5);
        Assert.False(source.ContainsAny(values));
        Assert.False(source.ContainsAny(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3, 4);
        values = EnumerableInt(2, 8);
        Assert.True(source.ContainsAny(values));
        Assert.True(source.ContainsAny(values, EqualityInt()));
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_StartsWithAny_Range_Enum()
    {
        var source = new StringBuilder();
        var values = EnumerableInt();
        Assert.False(source.StartsWithAny(values));
        Assert.False(source.StartsWithAny(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        values = EnumerableInt(4, 5);
        Assert.False(source.StartsWithAny(values));
        Assert.False(source.StartsWithAny(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        values = EnumerableInt(8, 1);
        Assert.True(source.StartsWithAny(values));
        Assert.True(source.StartsWithAny(values, EqualityInt()));
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_EndsWithAny_Range_Enum()
    {
        var source = new StringBuilder();
        var values = EnumerableInt();
        Assert.False(source.EndsWithAny(values));
        Assert.False(source.EndsWithAny(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        values = EnumerableInt(4, 5);
        Assert.False(source.EndsWithAny(values));
        Assert.False(source.EndsWithAny(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        values = EnumerableInt(8, 3);
        Assert.True(source.EndsWithAny(values));
        Assert.True(source.EndsWithAny(values, EqualityInt()));
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_TrimStartAny_Enum()
    {
        var source = new StringBuilder();
        var values = EnumerableInt();
        Assert.IsType<int[]>(source.TrimStartAny(values));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimStartAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimStartAny(values, EqualityInt()), EqualityInt());

        source = new StringBuilder(1, 2, 3);
        values = EnumerableInt(8, 9);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimStartAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimStartAny(values, EqualityInt()), EqualityInt());

        source = new StringBuilder(1, 2, 3, 4, 5);
        values = EnumerableInt(1, 3, 2);
        match = ArrayInt(4, 5);
        Assert.SameSequence(match, source.TrimStartAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimStartAny(values, EqualityInt()), EqualityInt());
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_TrimEndAny_Enum()
    {
        var source = new StringBuilder();
        var values = EnumerableInt();
        Assert.IsType<int[]>(source.TrimEndAny(values));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimEndAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimEndAny(values, EqualityInt()), EqualityInt());

        source = new StringBuilder(1, 2, 3);
        values = EnumerableInt(8, 9);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimEndAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimEndAny(values, EqualityInt()), EqualityInt());

        source = new StringBuilder(1, 2, 3, 4, 5);
        values = EnumerableInt(4, 5, 3);
        match = ArrayInt(1, 2);
        Assert.SameSequence(match, source.TrimEndAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimEndAny(values, EqualityInt()), EqualityInt());
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_TrimAny_Enum()
    {
        var source = new StringBuilder();
        var values = EnumerableInt();
        Assert.IsType<int[]>(source.TrimAny(values));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimAny(values, EqualityInt()), EqualityInt());

        source = new StringBuilder(1, 2, 3);
        values = EnumerableInt(8, 9);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimAny(values, EqualityInt()), EqualityInt());

        source = new StringBuilder(9, 8, 7, 1, 2, 8, 9, 7);
        values = EnumerableInt(7, 8, 9);
        match = ArrayInt(1, 2);
        Assert.SameSequence(match, source.TrimAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimAny(values, EqualityInt()), EqualityInt());
    }
     */
}

// ========================================================
public partial class Test_StringBuilderExtensions
{
    /*
    TODO StringBuilderEx: [Fact] public static void Test_IndexOfAnyExcept_Enum()
    {
        var source = new StringBuilder();
        var values = EnumerableInt();
        Assert.Equal(-1, source.IndexOfAnyExcept(values));
        Assert.Equal(-1, source.IndexOfAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2);
        values = EnumerableInt(2, 1);
        Assert.Equal(-1, source.IndexOfAnyExcept(values));
        Assert.Equal(-1, source.IndexOfAnyExcept(values, EqualityInt()));

        source = new StringBuilder(9, 2, 3);
        values = EnumerableInt(8, 9);
        Assert.Equal(1, source.IndexOfAnyExcept(values));
        Assert.Equal(1, source.IndexOfAnyExcept(values, EqualityInt()));
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_LastIndexOfAnyExcept_Enum()
    {
        var source = new StringBuilder();
        var values = EnumerableInt();
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values));
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2);
        values = EnumerableInt(2, 1);
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values));
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3, 9);
        values = EnumerableInt(8, 9);
        Assert.Equal(2, source.LastIndexOfAnyExcept(values));
        Assert.Equal(2, source.LastIndexOfAnyExcept(values, EqualityInt()));
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_IndexesOfAnyExcept_Enum()
    {
        var source = new StringBuilder();
        var values = EnumerableInt();
        int[] result = [];
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values));
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2);
        values = EnumerableInt(2, 1);
        result = [];
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values));
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3, 4);
        values = EnumerableInt(4, 1);
        result = [1, 2];
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values));
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values, EqualityInt()));
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_ContainsAnyExcept_Enum()
    {
        var source = new StringBuilder();
        var values = EnumerableInt();
        Assert.False(source.ContainsAnyExcept(values));
        Assert.False(source.ContainsAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        values = EnumerableInt();
        Assert.True(source.ContainsAnyExcept(values));
        Assert.True(source.ContainsAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2, 2, 1);
        values = EnumerableInt(1, 2);
        Assert.False(source.ContainsAnyExcept(values));
        Assert.False(source.ContainsAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3, 2, 1);
        values = EnumerableInt(1, 2);
        Assert.True(source.ContainsAnyExcept(values));
        Assert.True(source.ContainsAnyExcept(values, EqualityInt()));
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_StartsWithAnyExcept_Enum()
    {
        var source = new StringBuilder();
        var values = EnumerableInt();
        Assert.False(source.StartsWithAnyExcept(values));
        Assert.False(source.StartsWithAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        values = EnumerableInt();
        Assert.True(source.StartsWithAnyExcept(values));
        Assert.True(source.StartsWithAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1);
        values = EnumerableInt(1, 2);
        Assert.False(source.StartsWithAnyExcept(values));
        Assert.False(source.StartsWithAnyExcept(values, EqualityInt()));

        source = new StringBuilder(3);
        values = EnumerableInt(1, 2);
        Assert.True(source.StartsWithAnyExcept(values));
        Assert.True(source.StartsWithAnyExcept(values, EqualityInt()));
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_EndsWithAnyExcept_Enum()
    {
        var source = new StringBuilder();
        var values = EnumerableInt();
        Assert.False(source.EndsWithAnyExcept(values));
        Assert.False(source.EndsWithAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        values = EnumerableInt();
        Assert.True(source.EndsWithAnyExcept(values));
        Assert.True(source.EndsWithAnyExcept(values, EqualityInt()));

        source = new StringBuilder(2, 1);
        values = EnumerableInt(1, 2);
        Assert.False(source.EndsWithAnyExcept(values));
        Assert.False(source.EndsWithAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        values = EnumerableInt(1, 2);
        Assert.True(source.EndsWithAnyExcept(values));
        Assert.True(source.EndsWithAnyExcept(values, EqualityInt()));
    }
     */
}

// ========================================================
public partial class Test_StringBuilderExtensions
{
    /*
    TODO StringBuilderEx: [Fact] public static void Test_AddRange_Enum()
    {
        var source = new StringBuilder();
        var values = EnumerableInt();
        var result = source.AddRange(values);
        Assert.NotSame(source, result);
        Assert.True(result.IsEmpty);

        source = new StringBuilder(1, 2);
        values = EnumerableInt(3, 4);
        result = source.AddRange(values);
        Assert.NotSame(source, result);
        Assert.True(result is [1, 2, 3, 4]);
    }

    // ----------------------------------------------------

    TODO StringBuilderEx: [Fact] public static void Test_InsertRange_Enum()
    {
        var source = new StringBuilder();
        var values = EnumerableInt();
        var result = source.InsertRange(0, values);
        Assert.NotSame(source, result);
        Assert.True(result.IsEmpty);

        source = new StringBuilder(1, 2);
        values = EnumerableInt(3, 4);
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

    TODO StringBuilderEx: [Fact] public static void Test_Remove_Range_Enum()
    {
        var source = new StringBuilder();
        var values = EnumerableInt();
        var result = source.Remove(values);
        Assert.NotSame(source, result);
        Assert.True(result.IsEmpty);

        source = new StringBuilder([1, 8, 9, 2, 3, 8, 9, 4]);
        values = EnumerableInt(8, 9);

        result = source.Remove(values);
        Assert.NotSame(source, result);
        Assert.True(result is [1, 2, 3, 8, 9, 4]);

        result = source.RemoveLast(values);
        Assert.NotSame(source, result);
        Assert.True(result is [1, 8, 9, 2, 3, 4]);

        result = source.RemoveAll(values);
        Assert.NotSame(source, result);
        Assert.True(result is [1, 2, 3, 4]);
    }
     */
}