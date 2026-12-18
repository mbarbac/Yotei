#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public partial class Test_StringExtensions : Item_TestHelpers
{
    [Fact]
    public static void Test_IsEmpty()
    {
        var source = ""; Assert.True(source.IsEmpty);
        source = "abc"; Assert.False(source.IsEmpty);
    }

    // ----------------------------------------------------

    [SuppressMessage("", "IDE0079")]
    [SuppressMessage("", "xUnit2010")]
    [Fact]
    public static void Test_Equals()
    {
        var source = "";
        var target = "";
        Assert.True(source.Equals(target));
        Assert.True(source.Equals(target, ignoreCase: false));
        Assert.True(source.Equals(target, char.CharEquality()));
        Assert.True(source.Equals(target, StringComparer.Ordinal));
        Assert.True(source.Equals(target, StringComparison.Ordinal));

        source = "ABC";
        target = "ABC";
        Assert.True(source.Equals(target));
        Assert.True(source.Equals(target, ignoreCase: false));
        Assert.True(source.Equals(target, char.CharEquality()));
        Assert.True(source.Equals(target, StringComparer.Ordinal));
        Assert.True(source.Equals(target, StringComparison.Ordinal));

        source = "abc";
        target = "ABC";
        Assert.False(source.Equals(target));
        Assert.False(source.Equals(target, ignoreCase: false));
        Assert.False(source.Equals(target, char.CharEquality()));
        Assert.False(source.Equals(target, StringComparer.Ordinal));
        Assert.False(source.Equals(target, StringComparison.Ordinal));

        Assert.True(source.Equals(target, ignoreCase: true));
        Assert.True(source.Equals(target, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(target, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_Compare()
    {
        var source = "";
        var target = "";
        Assert.IsZero(source.CompareTo(target));

        source = "ABC";
        target = "ABC";
        Assert.IsZero(source.Compare(target));
        Assert.IsZero(source.Compare(target, ignoreCase: false));
        Assert.IsZero(source.Compare(target, char.CharComparer()));
        Assert.IsZero(source.Compare(target, StringComparer.Ordinal));
        Assert.IsZero(source.Compare(target, StringComparison.Ordinal));

        source = "abc";
        target = "ABC";
        Assert.IsNegative(source.Compare(target));
        Assert.IsNegative(source.Compare(target, ignoreCase: false));
        Assert.IsPositive(source.Compare(target, char.CharComparer()));
        Assert.IsPositive(source.Compare(target, StringComparer.Ordinal));
        Assert.IsPositive(source.Compare(target, StringComparison.Ordinal));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexOf_Value()
    {
        var value = 'X';
        var source = "";
        Assert.Equal(-1, source.IndexOf(value));
        Assert.Equal(-1, source.IndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(value, char.CharEquality()));
        Assert.Equal(-1, source.IndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOf(value, StringComparison.OrdinalIgnoreCase));

        source = "abxcd";
        Assert.Equal(-1, source.IndexOf(value));
        Assert.Equal(2, source.IndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(value, char.CharEquality()));
        Assert.Equal(2, source.IndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(2, source.IndexOf(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_LastIndexOf_Value()
    {
        var value = 'X';
        var source = "";
        Assert.Equal(-1, source.LastIndexOf(value));
        Assert.Equal(-1, source.LastIndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(value, char.CharEquality()));
        Assert.Equal(-1, source.LastIndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOf(value, StringComparison.OrdinalIgnoreCase));

        source = "abxcd";
        Assert.Equal(-1, source.LastIndexOf(value));
        Assert.Equal(2, source.LastIndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(value, char.CharEquality()));
        Assert.Equal(2, source.LastIndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(2, source.LastIndexOf(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_IndexesOf_Value()
    {
        var value = 'X';
        var source = "";
        Assert.SameSequence([], source.IndexesOf(value));
        Assert.SameSequence([], source.IndexesOf(value, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(value, char.CharEquality()));
        Assert.SameSequence([], source.IndexesOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([], source.IndexesOf(value, StringComparison.OrdinalIgnoreCase));

        source = "axbxbc";
        Assert.SameSequence([], source.IndexesOf(value));
        Assert.SameSequence([1, 3], source.IndexesOf(value, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(value, char.CharEquality()));
        Assert.SameSequence([1, 3], source.IndexesOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([1, 3], source.IndexesOf(value, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Contains_Value()
    {
        var value = 'X';
        var source = "";
        Assert.False(source.Contains(value));
        Assert.False(source.Contains(value, ignoreCase: true));
        Assert.False(source.Contains(value, char.CharEquality()));
        Assert.False(source.Contains(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.Contains(value, StringComparison.OrdinalIgnoreCase));

        source = "axbxbc";
        Assert.False(source.Contains(value));
        Assert.True(source.Contains(value, ignoreCase: true));
        Assert.False(source.Contains(value, char.CharEquality()));
        Assert.True(source.Contains(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Contains(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_StartsWith_Value()
    {
        var value = 'X';
        var source = "";
        Assert.False(source.StartsWith(value));
        Assert.False(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.False(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));

        source = "xab";
        Assert.False(source.StartsWith(value));
        Assert.True(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.True(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_EndsWith_Value()
    {
        var value = 'X';
        var source = "";
        Assert.False(source.EndsWith(value));
        Assert.False(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.False(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));

        source = "abx";
        Assert.False(source.EndsWith(value));
        Assert.True(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.True(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimStart_Value()
    {
        var source = "";
        var value = 'X';
        Assert.Equal("", source.TrimStart(value).ToString());
        Assert.Equal("", source.TrimStart(value, ignoreCase: true).ToString());
        Assert.Equal("", source.TrimStart(value, char.CharEquality()).ToString());
        Assert.Equal("", source.TrimStart(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.TrimStart(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = "ab";
        Assert.Equal("ab", source.TrimStart(value).ToString());
        Assert.Equal("ab", source.TrimStart(value, ignoreCase: true).ToString());
        Assert.Equal("ab", source.TrimStart(value, char.CharEquality()).ToString());
        Assert.Equal("ab", source.TrimStart(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("ab", source.TrimStart(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = "xxabc";
        Assert.Equal("xxabc", source.TrimStart(value).ToString());
        Assert.Equal("abc", source.TrimStart(value, ignoreCase: true).ToString());
        Assert.Equal("xxabc", source.TrimStart(value, char.CharEquality()).ToString());
        Assert.Equal("abc", source.TrimStart(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("abc", source.TrimStart(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_TrimEnd_Value()
    {
        var source = "";
        var value = 'X';
        Assert.Equal("", source.TrimEnd(value).ToString());
        Assert.Equal("", source.TrimEnd(value, ignoreCase: true).ToString());
        Assert.Equal("", source.TrimEnd(value, char.CharEquality()).ToString());
        Assert.Equal("", source.TrimEnd(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.TrimEnd(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = "ab";
        Assert.Equal("ab", source.TrimEnd(value).ToString());
        Assert.Equal("ab", source.TrimEnd(value, ignoreCase: true).ToString());
        Assert.Equal("ab", source.TrimEnd(value, char.CharEquality()).ToString());
        Assert.Equal("ab", source.TrimEnd(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("ab", source.TrimEnd(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = "abcxx";
        Assert.Equal("abcxx", source.TrimEnd(value).ToString());
        Assert.Equal("abc", source.TrimEnd(value, ignoreCase: true).ToString());
        Assert.Equal("abcxx", source.TrimEnd(value, char.CharEquality()).ToString());
        Assert.Equal("abc", source.TrimEnd(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("abc", source.TrimEnd(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_Trim_Value()
    {
        var source = "";
        var value = 'X';
        Assert.Equal("", source.Trim(value).ToString());
        Assert.Equal("", source.Trim(value, ignoreCase: true).ToString());
        Assert.Equal("", source.Trim(value, char.CharEquality()).ToString());
        Assert.Equal("", source.Trim(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.Trim(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = "ab";
        Assert.Equal("ab", source.Trim(value).ToString());
        Assert.Equal("ab", source.Trim(value, ignoreCase: true).ToString());
        Assert.Equal("ab", source.Trim(value, char.CharEquality()).ToString());
        Assert.Equal("ab", source.Trim(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("ab", source.Trim(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = "xxabcxx";
        Assert.Equal("xxabcxx", source.Trim(value).ToString());
        Assert.Equal("abc", source.Trim(value, ignoreCase: true).ToString());
        Assert.Equal("xxabcxx", source.Trim(value, char.CharEquality()).ToString());
        Assert.Equal("abc", source.Trim(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("abc", source.Trim(value, StringComparison.OrdinalIgnoreCase).ToString());
    }
}

// ========================================================
public partial class Test_StringExtensions
{
}

/*
    TODO StringEx: [Fact] public static void Test_Add_Value()
    {
        var source = "";
        var result = source.Add(1);
        Assert.False(result.Overlaps(source));
        Assert.Equal(1, result.Length);
        Assert.Equal(1, result[0]);
    }

    // ----------------------------------------------------

    TODO StringEx: [Fact] public static void Test_Insert_Value()
    {
        var source = "";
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

    TODO StringEx: [Fact] public static void Test_RemoveAt()
    {
        var result = ROSpanInt();
        var source = "";
        try { source.RemoveAt(0); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }

        source = [1];
        result = source.RemoveAt(0);
        Assert.False(result.Overlaps(source));
        Assert.True(result.IsEmpty);

        source = [1, 2, 3];
        result = source.RemoveAt(1);
        Assert.False(result.Overlaps(source));
        Assert.Equal(2, result.Length);
        Assert.Equal(1, result[0]);
        Assert.Equal(3, result[1]);

        try { source.RemoveAt(-1); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }
        try { source.RemoveAt(3); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }
    }

    // ----------------------------------------------------

    TODO StringEx: [Fact] public static void Test_RemoveRange()
    {
        var source = Array.Empty<int>();
        var result = source.RemoveRange(0, 0);
        Assert.NotSame(source, result);
        Assert.Empty(result);

        source = [1, 2, 3, 4];
        result = source.RemoveRange(0, 2);
        Assert.NotSame(source, result);
        Assert.Equal(2, result.Length);
        Assert.Equal(3, result[0]);
        Assert.Equal(4, result[1]);

        result = source.RemoveRange(0, 4);
        Assert.NotSame(source, result);
        Assert.Empty(result);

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

    TODO StringEx: [Fact] public static void Test_Remove_Value()
    {
        var source = "";
        var result = source.Remove(9);
        Assert.False(result.Overlaps(source));
        Assert.Equal(0, result.Length);

        source = [1, 9, 2, 9, 3];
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

    TODO StringEx: [Fact] public static void Test_Remove_Predicate()
    {
        var source = "";
        var result = source.Remove(9);
        Assert.False(result.Overlaps(source));
        Assert.Equal(0, result.Length);

        source = [1, 9, 2, 9, 3];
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
 */