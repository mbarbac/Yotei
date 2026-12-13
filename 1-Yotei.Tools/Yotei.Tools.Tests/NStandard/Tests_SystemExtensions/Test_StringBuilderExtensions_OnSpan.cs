#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public partial class Test_StringBuilderExtensions
{
    [Fact]
    public static void Test_SequenceEqual_Range_Span()
    {
        var source = new StringBuilder();
        var other = "".AsSpan();
        Assert.True(source.Equals(other));
        Assert.True(source.Equals(other, ignoreCase: true));
        Assert.True(source.Equals(other, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(other, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("abc");
        other = "ABC".AsSpan();
        Assert.False(source.Equals(other));
        Assert.False(source.Equals(other, ignoreCase: false));
        Assert.False(source.Equals(other, StringComparer.Ordinal));
        Assert.False(source.Equals(other, StringComparison.Ordinal));

        Assert.False(source.Equals(other));
        Assert.True(source.Equals(other, ignoreCase: true));
        Assert.True(source.Equals(other, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(other, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_SequenceCompareTo_Range_Span()
    {
        var source = new StringBuilder();
        var other = "".AsSpan();
        Assert.IsZero(source.Compare(other));
        Assert.IsZero(source.Compare(other, ignoreCase: true));
        Assert.IsZero(source.Compare(other, StringComparer.OrdinalIgnoreCase));
        Assert.IsZero(source.Compare(other, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("abc");
        other = "ABC".AsSpan();
        Assert.IsNegative(source.Compare(other));
        Assert.IsNegative(source.Compare(other, ignoreCase: false));
        Assert.IsPositive(source.Compare(other, StringComparer.Ordinal));
        Assert.IsPositive(source.Compare(other, StringComparison.Ordinal));

        Assert.IsZero(source.Compare(other, ignoreCase: true));
        Assert.IsZero(source.Compare(other, StringComparer.OrdinalIgnoreCase));
        Assert.IsZero(source.Compare(other, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexOf_Range_Span()
    {
        var source = new StringBuilder();
        var other = "".AsSpan();
        Assert.Equal(0, source.IndexOf(other));
        Assert.Equal(0, source.IndexOf(other, ignoreCase: true));
        Assert.Equal(0, source.IndexOf(other, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(0, source.IndexOf(other, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("abxycdxyef");
        other = "XY".AsSpan();
        Assert.Equal(-1, source.IndexOf(other));
        Assert.Equal(-1, source.IndexOf(other, ignoreCase: false));
        Assert.Equal(-1, source.IndexOf(other, StringComparer.Ordinal));
        Assert.Equal(-1, source.IndexOf(other, StringComparison.Ordinal));

        Assert.Equal(2, source.IndexOf(other, ignoreCase: true));
        Assert.Equal(2, source.IndexOf(other, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(2, source.IndexOf(other, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_LastIndexOf_Range_Span()
    {
        var source = new StringBuilder();
        var other = "".AsSpan();
        Assert.Equal(0, source.LastIndexOf(other));
        Assert.Equal(0, source.LastIndexOf(other, ignoreCase: true));
        Assert.Equal(0, source.LastIndexOf(other, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(0, source.LastIndexOf(other, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("abxycdxyef");
        other = "XY".AsSpan();
        Assert.Equal(-1, source.LastIndexOf(other));
        Assert.Equal(-1, source.LastIndexOf(other, ignoreCase: false));
        Assert.Equal(-1, source.LastIndexOf(other, StringComparer.Ordinal));
        Assert.Equal(-1, source.LastIndexOf(other, StringComparison.Ordinal));

        Assert.Equal(6, source.LastIndexOf(other, ignoreCase: true));
        Assert.Equal(6, source.LastIndexOf(other, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(6, source.LastIndexOf(other, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_IndexesOf_Range_Span()
    {
        var source = new StringBuilder();
        var other = "".AsSpan();
        Assert.SameSequence([], source.IndexesOf(other));
        Assert.SameSequence([], source.IndexesOf(other, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(other, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([], source.IndexesOf(other, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("abxycdxyef");
        other = "XY".AsSpan();
        Assert.SameSequence([], source.IndexesOf(other));
        Assert.SameSequence([], source.IndexesOf(other, ignoreCase: false));
        Assert.SameSequence([], source.IndexesOf(other, StringComparer.Ordinal));
        Assert.SameSequence([], source.IndexesOf(other, StringComparison.Ordinal));

        Assert.SameSequence([2, 6], source.IndexesOf(other, ignoreCase: true));
        Assert.SameSequence([2, 6], source.IndexesOf(other, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([2, 6], source.IndexesOf(other, StringComparison.OrdinalIgnoreCase));
    }


    /*

    // ----------------------------------------------------

    [Fact]
    public static void Test_Contains_Range_Span()
    {
        var source = new StringBuilder();
        var other = ROSpanInt();
        Assert.False(source.Contains(other));
        Assert.False(source.Contains(other, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        other = ROSpanInt(4, 5);
        Assert.False(source.Contains(other));
        Assert.False(source.Contains(other, EqualityInt()));

        source = new StringBuilder(1, 2, 3, 4);
        other = ROSpanInt(2, 3);
        Assert.True(source.Contains(other));
        Assert.True(source.Contains(other, EqualityInt()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_StartsWith_Range_Span()
    {
        var source = new StringBuilder();
        var other = ROSpanInt();
        Assert.True(source.StartsWith(other));
        Assert.True(source.StartsWith(other, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        other = ROSpanInt(2, 3);
        Assert.False(source.StartsWith(other));
        Assert.False(source.StartsWith(other, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        other = ROSpanInt(1, 2);
        Assert.True(source.StartsWith(other));
        Assert.True(source.StartsWith(other, EqualityInt()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_EndsWith_Range_Span()
    {
        var source = new StringBuilder();
        var other = ROSpanInt();
        Assert.True(source.EndsWith(other));
        Assert.True(source.EndsWith(other, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        other = ROSpanInt(1, 2);
        Assert.False(source.EndsWith(other));
        Assert.False(source.EndsWith(other, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        other = ROSpanInt(2, 3);
        Assert.True(source.EndsWith(other));
        Assert.True(source.EndsWith(other, EqualityInt()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimRangeStart_Span()
    {
        var source = new StringBuilder();
        var other = ROSpanInt();
        Assert.IsType<int[]>(source.TrimRangeStart(other));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimRangeStart(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeStart(other, EqualityInt()), EqualityInt());

        source = new StringBuilder(1, 2, 3);
        other = ROSpanInt(1, 9);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimRangeStart(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeStart(other, EqualityInt()), EqualityInt());

        source = new StringBuilder(9, 9, 9, 9, 9, 1);
        other = ROSpanInt(9, 9);
        match = ArrayInt(9, 1);
        Assert.SameSequence(match, source.TrimRangeStart(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeStart(other, EqualityInt()), EqualityInt());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimRangeEnd_Span()
    {
        var source = new StringBuilder();
        var other = ROSpanInt();
        Assert.IsType<int[]>(source.TrimRangeEnd(other));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimRangeEnd(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeEnd(other, EqualityInt()), EqualityInt());

        source = new StringBuilder(1, 2, 3);
        other = ROSpanInt(3, 4);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimRangeEnd(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeEnd(other, EqualityInt()), EqualityInt());

        source = new StringBuilder(1, 9, 9, 9, 9, 9);
        other = ROSpanInt(9, 9);
        match = ArrayInt(1, 9);
        Assert.SameSequence(match, source.TrimRangeEnd(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRangeEnd(other, EqualityInt()), EqualityInt());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimRange_Span()
    {
        var source = new StringBuilder();
        var other = ROSpanInt();
        Assert.IsType<int[]>(source.TrimRange(other));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimRange(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRange(other, EqualityInt()), EqualityInt());

        source = new StringBuilder(1, 2, 3);
        other = ROSpanInt(3, 4);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimRange(other), EqualityInt());
        Assert.SameSequence(match, source.TrimRange(other, EqualityInt()), EqualityInt());

        source = new StringBuilder(9, 9, 9, 9, 1, 9, 9, 9, 9, 9);
        other = ROSpanInt(9, 9);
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
     [Fact]
    public static void Test_IndexOfAny_Span()
    {
        var source = new StringBuilder();
        var values = ROSpanInt();
        Assert.Equal(-1, source.IndexOfAny(values));
        Assert.Equal(-1, source.IndexOfAny(values, EqualityInt()));

        source = new StringBuilder(1, 2);
        values = ROSpanInt(3, 4);
        Assert.Equal(-1, source.IndexOfAny(values));
        Assert.Equal(-1, source.IndexOfAny(values, EqualityInt()));

        source = new StringBuilder(1, 9, 2);
        values = ROSpanInt(8, 9);
        Assert.Equal(1, source.IndexOfAny(values));
        Assert.Equal(1, source.IndexOfAny(values, EqualityInt()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_LastIndexOfAny_Span()
    {
        var source = new StringBuilder();
        var values = ROSpanInt();
        Assert.Equal(-1, source.LastIndexOfAny(values));
        Assert.Equal(-1, source.LastIndexOfAny(values, EqualityInt()));

        source = new StringBuilder(1, 2);
        values = ROSpanInt(3, 4);
        Assert.Equal(-1, source.LastIndexOfAny(values));
        Assert.Equal(-1, source.LastIndexOfAny(values, EqualityInt()));

        source = new StringBuilder(1, 9, 2);
        values = ROSpanInt(8, 9);
        Assert.Equal(1, source.LastIndexOfAny(values));
        Assert.Equal(1, source.LastIndexOfAny(values, EqualityInt()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexesOfAny_Span()
    {
        var source = new StringBuilder();
        var values = ROSpanInt();
        int[] result = [];
        Assert.SameSequence(result, source.IndexesOfAny(values));
        Assert.SameSequence(result, source.IndexesOfAny(values, EqualityInt()));

        source = new StringBuilder(1, 2);
        values = ROSpanInt(3, 4);
        result = [];
        Assert.SameSequence(result, source.IndexesOfAny(values));
        Assert.SameSequence(result, source.IndexesOfAny(values, EqualityInt()));

        source = new StringBuilder(1, 9, 8, 2);
        values = ROSpanInt(8, 9);
        result = [1, 2];
        Assert.SameSequence(result, source.IndexesOfAny(values));
        Assert.SameSequence(result, source.IndexesOfAny(values, EqualityInt()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_ContainsAny_Range_Span()
    {
        var source = new StringBuilder();
        var values = ROSpanInt();
        Assert.False(source.ContainsAny(values));
        Assert.False(source.ContainsAny(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        values = ROSpanInt(4, 5);
        Assert.False(source.ContainsAny(values));
        Assert.False(source.ContainsAny(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3, 4);
        values = ROSpanInt(2, 8);
        Assert.True(source.ContainsAny(values));
        Assert.True(source.ContainsAny(values, EqualityInt()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_StartsWithAny_Range_Span()
    {
        var source = new StringBuilder();
        var values = ROSpanInt();
        Assert.False(source.StartsWithAny(values));
        Assert.False(source.StartsWithAny(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        values = ROSpanInt(4, 5);
        Assert.False(source.StartsWithAny(values));
        Assert.False(source.StartsWithAny(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        values = ROSpanInt(8, 1);
        Assert.True(source.StartsWithAny(values));
        Assert.True(source.StartsWithAny(values, EqualityInt()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_EndsWithAny_Range_Span()
    {
        var source = new StringBuilder();
        var values = ROSpanInt();
        Assert.False(source.EndsWithAny(values));
        Assert.False(source.EndsWithAny(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        values = ROSpanInt(4, 5);
        Assert.False(source.EndsWithAny(values));
        Assert.False(source.EndsWithAny(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        values = ROSpanInt(8, 3);
        Assert.True(source.EndsWithAny(values));
        Assert.True(source.EndsWithAny(values, EqualityInt()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimStartAny_Span()
    {
        var source = new StringBuilder();
        var values = ROSpanInt();
        Assert.IsType<int[]>(source.TrimStartAny(values));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimStartAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimStartAny(values, EqualityInt()), EqualityInt());

        source = new StringBuilder(1, 2, 3);
        values = ROSpanInt(8, 9);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimStartAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimStartAny(values, EqualityInt()), EqualityInt());

        source = new StringBuilder(1, 2, 3, 4, 5);
        values = ROSpanInt(1, 3, 2);
        match = ArrayInt(4, 5);
        Assert.SameSequence(match, source.TrimStartAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimStartAny(values, EqualityInt()), EqualityInt());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimEndAny_Span()
    {
        var source = new StringBuilder();
        var values = ROSpanInt();
        Assert.IsType<int[]>(source.TrimEndAny(values));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimEndAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimEndAny(values, EqualityInt()), EqualityInt());

        source = new StringBuilder(1, 2, 3);
        values = ROSpanInt(8, 9);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimEndAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimEndAny(values, EqualityInt()), EqualityInt());

        source = new StringBuilder(1, 2, 3, 4, 5);
        values = ROSpanInt(4, 5, 3);
        match = ArrayInt(1, 2);
        Assert.SameSequence(match, source.TrimEndAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimEndAny(values, EqualityInt()), EqualityInt());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimAny_Span()
    {
        var source = new StringBuilder();
        var values = ROSpanInt();
        Assert.IsType<int[]>(source.TrimAny(values));

        var match = ArrayInt();
        Assert.SameSequence(match, source.TrimAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimAny(values, EqualityInt()), EqualityInt());

        source = new StringBuilder(1, 2, 3);
        values = ROSpanInt(8, 9);
        match = ArrayInt(1, 2, 3);
        Assert.SameSequence(match, source.TrimAny(values), EqualityInt());
        Assert.SameSequence(match, source.TrimAny(values, EqualityInt()), EqualityInt());

        source = new StringBuilder(9, 8, 7, 1, 2, 8, 9, 7);
        values = ROSpanInt(7, 8, 9);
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
    [Fact]
    public static void Test_IndexOfAnyExcept_Span()
    {
        var source = new StringBuilder();
        var values = ROSpanInt();
        Assert.Equal(-1, source.IndexOfAnyExcept(values));
        Assert.Equal(-1, source.IndexOfAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2);
        values = ROSpanInt(2, 1);
        Assert.Equal(-1, source.IndexOfAnyExcept(values));
        Assert.Equal(-1, source.IndexOfAnyExcept(values, EqualityInt()));

        source = new StringBuilder(9, 2, 3);
        values = ROSpanInt(8, 9);
        Assert.Equal(1, source.IndexOfAnyExcept(values));
        Assert.Equal(1, source.IndexOfAnyExcept(values, EqualityInt()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_LastIndexOfAnyExcept_Span()
    {
        var source = new StringBuilder();
        var values = ROSpanInt();
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values));
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2);
        values = ROSpanInt(2, 1);
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values));
        Assert.Equal(-1, source.LastIndexOfAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3, 9);
        values = ROSpanInt(8, 9);
        Assert.Equal(2, source.LastIndexOfAnyExcept(values));
        Assert.Equal(2, source.LastIndexOfAnyExcept(values, EqualityInt()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexesOfAnyExcept_Span()
    {
        var source = new StringBuilder();
        var values = ROSpanInt();
        int[] result = [];
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values));
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2);
        values = ROSpanInt(2, 1);
        result = [];
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values));
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3, 4);
        values = ROSpanInt(4, 1);
        result = [1, 2];
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values));
        Assert.SameSequence(result, source.IndexesOfAnyExcept(values, EqualityInt()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_ContainsAnyExcept_Span()
    {
        var source = new StringBuilder();
        var values = ROSpanInt();
        Assert.False(source.ContainsAnyExcept(values));
        Assert.False(source.ContainsAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        values = ROSpanInt();
        Assert.True(source.ContainsAnyExcept(values));
        Assert.True(source.ContainsAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2, 2, 1);
        values = ROSpanInt(1, 2);
        Assert.False(source.ContainsAnyExcept(values));
        Assert.False(source.ContainsAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3, 2, 1);
        values = ROSpanInt(1, 2);
        Assert.True(source.ContainsAnyExcept(values));
        Assert.True(source.ContainsAnyExcept(values, EqualityInt()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_StartsWithAnyExcept_Span()
    {
        var source = new StringBuilder();
        var values = ROSpanInt();
        Assert.False(source.StartsWithAnyExcept(values));
        Assert.False(source.StartsWithAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        values = ROSpanInt();
        Assert.True(source.StartsWithAnyExcept(values));
        Assert.True(source.StartsWithAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1);
        values = ROSpanInt(1, 2);
        Assert.False(source.StartsWithAnyExcept(values));
        Assert.False(source.StartsWithAnyExcept(values, EqualityInt()));

        source = new StringBuilder(3);
        values = ROSpanInt(1, 2);
        Assert.True(source.StartsWithAnyExcept(values));
        Assert.True(source.StartsWithAnyExcept(values, EqualityInt()));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_EndsWithAnyExcept_Span()
    {
        var source = new StringBuilder();
        var values = ROSpanInt();
        Assert.False(source.EndsWithAnyExcept(values));
        Assert.False(source.EndsWithAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        values = ROSpanInt();
        Assert.True(source.EndsWithAnyExcept(values));
        Assert.True(source.EndsWithAnyExcept(values, EqualityInt()));

        source = new StringBuilder(2, 1);
        values = ROSpanInt(1, 2);
        Assert.False(source.EndsWithAnyExcept(values));
        Assert.False(source.EndsWithAnyExcept(values, EqualityInt()));

        source = new StringBuilder(1, 2, 3);
        values = ROSpanInt(1, 2);
        Assert.True(source.EndsWithAnyExcept(values));
        Assert.True(source.EndsWithAnyExcept(values, EqualityInt()));
    }
     */
}

// ========================================================
public partial class Test_StringBuilderExtensions
{
    /*
    [Fact]
    public static void Test_AddRange_Span()
    {
        var source = new StringBuilder();
        var values = ROSpanInt();
        var result = source.AddRange(values);
        Assert.NotSame(source, result);
        Assert.True(result.IsEmpty);

        source = new StringBuilder(1, 2);
        values = ArrayInt(3, 4);
        result = source.AddRange(values);
        Assert.NotSame(source, result);
        Assert.True(result is [1, 2, 3, 4]);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_InsertRange_Span()
    {
        var source = new StringBuilder();
        var values = ROSpanInt();
        var result = source.InsertRange(0, values);
        Assert.NotSame(source, result);
        Assert.True(result.IsEmpty);

        source = new StringBuilder(1, 2);
        values = ArrayInt(3, 4);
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
        var source = new StringBuilder();
        var values = ROSpanInt();
        var result = source.Remove(values);
        Assert.NotSame(source, result);
        Assert.True(result.IsEmpty);

        source = new StringBuilder([1, 8, 9, 2, 3, 8, 9, 4]);
        values = ROSpanInt(8, 9);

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