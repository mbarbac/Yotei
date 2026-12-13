#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public partial class Test_StringBuilderExtensions : Item_TestHelpers
{
    [Fact]
    public static void Test_IsEmpty()
    {
        var source = new StringBuilder(); Assert.True(source.IsEmpty);
        source = new StringBuilder("xxx"); Assert.False(source.IsEmpty);
    }

    [Fact]
    public static void Test_Clone()
    {
        var source = new StringBuilder();
        var result = source.Clone();
        Assert.NotSame(source, result);
        Assert.True(result.IsEmpty);

        source = new StringBuilder("xxx");
        result = source.Clone();
        Assert.NotSame(source, result);
        Assert.Equal("xxx", result.ToString());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Equals()
    {
        var source = new StringBuilder();
        var target = new StringBuilder();
        Assert.True(source.Equals(target));
        Assert.True(source.Equals(target, ignoreCase: false));
        Assert.True(source.Equals(target, StringComparer.Ordinal));
        Assert.True(source.Equals(target, StringComparison.Ordinal));

        source = new StringBuilder("ABC");
        target = new StringBuilder("ABC");
        Assert.True(source.Equals(target));
        Assert.True(source.Equals(target, ignoreCase: false));
        Assert.True(source.Equals(target, StringComparer.Ordinal));
        Assert.True(source.Equals(target, StringComparison.Ordinal));

        source = new StringBuilder("abc");
        target = new StringBuilder("ABC");
        Assert.False(source.Equals(target));
        Assert.False(source.Equals(target, ignoreCase: false));
        Assert.False(source.Equals(target, StringComparer.Ordinal));
        Assert.False(source.Equals(target, StringComparison.Ordinal));

        Assert.True(source.Equals(target, ignoreCase: true));
        Assert.True(source.Equals(target, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Equals(target, StringComparison.OrdinalIgnoreCase));
    }
    
    [Fact]
    public static void Test_Compare()
    {
        // Comparing strings follow two criteria: the char value oriented one, and the lexical
        // oriented one, which is the one given by StringComparison-alike elements.

        var source = new StringBuilder();
        var target = new StringBuilder();
        Assert.IsZero(source.Compare(target));

        source = new StringBuilder("ABC");
        target = new StringBuilder("ABC");
        Assert.IsZero(source.Compare(target));

        source = new StringBuilder("abc");
        target = new StringBuilder("ABC");
        Assert.IsNegative(source.Compare(target));
        Assert.IsNegative(source.Compare(target, ignoreCase: false));
        Assert.IsPositive(source.Compare(target, StringComparison.Ordinal));
        Assert.IsPositive(source.Compare(target, StringComparer.Ordinal));

        Assert.IsZero(source.Compare(target, ignoreCase: true));
        Assert.IsZero(source.Compare(target, StringComparison.OrdinalIgnoreCase));
        Assert.IsZero(source.Compare(target, StringComparer.OrdinalIgnoreCase));
    }
}

// ========================================================
public partial class Test_StringBuilderExtensions
{
    [Fact]
    public static void Test_IndexOf_Value()
    {
        var source = new StringBuilder("abc");
        var value = 'X';
        Assert.Equal(-1, source.IndexOf(value));
        Assert.Equal(-1, source.IndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(value, char.CharEquality()));
        Assert.Equal(-1, source.IndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOf(value, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("axbxc");
        value = 'X';
        Assert.Equal(-1, source.IndexOf(value));
        Assert.Equal(1, source.IndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(value, char.CharEquality()));
        Assert.Equal(1, source.IndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(1, source.IndexOf(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_LastIndexOf_Value()
    {
        var source = new StringBuilder("abc");
        var value = 'X';
        Assert.Equal(-1, source.LastIndexOf(value));
        Assert.Equal(-1, source.LastIndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(value, char.CharEquality()));
        Assert.Equal(-1, source.LastIndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOf(value, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("axbxc");
        value = 'X';
        Assert.Equal(-1, source.LastIndexOf(value));
        Assert.Equal(3, source.LastIndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(value, char.CharEquality()));
        Assert.Equal(3, source.LastIndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(3, source.LastIndexOf(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_IndexesOf_Value()
    {
        var source = new StringBuilder("abc");
        var value = 'X';
        Assert.SameSequence([], source.IndexesOf(value));
        Assert.SameSequence([], source.IndexesOf(value, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(value, char.CharEquality()));
        Assert.SameSequence([], source.IndexesOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([], source.IndexesOf(value, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("axbxc");
        value = 'X';
        Assert.SameSequence([], source.IndexesOf(value));
        Assert.SameSequence([1, 3], source.IndexesOf(value, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(value, char.CharEquality()));
        Assert.SameSequence([1, 3], source.IndexesOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([1, 3], source.IndexesOf(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_Contains_Value()
    {
        var source = new StringBuilder("abc");
        var value = 'X';
        Assert.False(source.Contains(value));
        Assert.False(source.Contains(value, ignoreCase: true));
        Assert.False(source.Contains(value, char.CharEquality()));
        Assert.False(source.Contains(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.Contains(value, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("axbxc");
        value = 'X';
        Assert.False(source.Contains(value));
        Assert.True(source.Contains(value, ignoreCase: true));
        Assert.False(source.Contains(value, char.CharEquality()));
        Assert.True(source.Contains(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Contains(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_StartsWith_Value()
    {
        var source = new StringBuilder("abc");
        var value = 'X';
        Assert.False(source.StartsWith(value));
        Assert.False(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.False(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("xab");
        value = 'X';
        Assert.False(source.StartsWith(value));
        Assert.True(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.True(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_EndsWith_Value()
    {
        var source = new StringBuilder("abc");
        var value = 'X';
        Assert.False(source.EndsWith(value));
        Assert.False(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.False(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));

        source = new StringBuilder("abx");
        value = 'X';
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
        var source = new StringBuilder();
        var value = 'X';
        Assert.Equal("", source.TrimStart(value).ToString());
        Assert.Equal("", source.TrimStart(value, ignoreCase: true).ToString());
        Assert.Equal("", source.TrimStart(value, char.CharEquality()).ToString());
        Assert.Equal("", source.TrimStart(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.TrimStart(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = new StringBuilder("ab"); Assert.Equal("ab", source.TrimStart(value).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.TrimStart(value, ignoreCase: true).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.TrimStart(value, char.CharEquality()).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.TrimStart(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.TrimStart(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = new StringBuilder("xxabc"); Assert.Equal("xxabc", source.TrimStart(value).ToString());
        source = new StringBuilder("xxabc"); Assert.Equal("abc", source.TrimStart(value, ignoreCase: true).ToString());
        source = new StringBuilder("xxabc"); Assert.Equal("xxabc", source.TrimStart(value, char.CharEquality()).ToString());
        source = new StringBuilder("xxabc"); Assert.Equal("abc", source.TrimStart(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new StringBuilder("xxabc"); Assert.Equal("abc", source.TrimStart(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_TrimEnd_Value()
    {
        var source = new StringBuilder();
        var value = 'X';
        Assert.Equal("", source.TrimEnd(value).ToString());
        Assert.Equal("", source.TrimEnd(value, ignoreCase: true).ToString());
        Assert.Equal("", source.TrimEnd(value, char.CharEquality()).ToString());
        Assert.Equal("", source.TrimEnd(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.TrimEnd(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = new StringBuilder("ab"); Assert.Equal("ab", source.TrimEnd(value).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.TrimEnd(value, ignoreCase: true).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.TrimEnd(value, char.CharEquality()).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.TrimEnd(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.TrimEnd(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = new StringBuilder("abcxx"); Assert.Equal("abcxx", source.TrimEnd(value).ToString());
        source = new StringBuilder("abcxx"); Assert.Equal("abc", source.TrimEnd(value, ignoreCase: true).ToString());
        source = new StringBuilder("abcxx"); Assert.Equal("abcxx", source.TrimEnd(value, char.CharEquality()).ToString());
        source = new StringBuilder("abcxx"); Assert.Equal("abc", source.TrimEnd(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new StringBuilder("abcxx"); Assert.Equal("abc", source.TrimEnd(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_Trim_Value()
    {
        var source = new StringBuilder();
        var value = 'X';
        Assert.Equal("", source.Trim(value).ToString());
        Assert.Equal("", source.Trim(value, ignoreCase: true).ToString());
        Assert.Equal("", source.Trim(value, char.CharEquality()).ToString());
        Assert.Equal("", source.Trim(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.Trim(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = new StringBuilder("ab"); Assert.Equal("ab", source.Trim(value).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.Trim(value, ignoreCase: true).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.Trim(value, char.CharEquality()).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.Trim(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new StringBuilder("ab"); Assert.Equal("ab", source.Trim(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = new StringBuilder("xxabcxx"); Assert.Equal("xxabcxx", source.Trim(value).ToString());
        source = new StringBuilder("xxabcxx"); Assert.Equal("abc", source.Trim(value, ignoreCase: true).ToString());
        source = new StringBuilder("xxabcxx"); Assert.Equal("xxabcxx", source.Trim(value, char.CharEquality()).ToString());
        source = new StringBuilder("xxabcxx"); Assert.Equal("abc", source.Trim(value, StringComparer.OrdinalIgnoreCase).ToString());
        source = new StringBuilder("xxabcxx"); Assert.Equal("abc", source.Trim(value, StringComparison.OrdinalIgnoreCase).ToString());
    }
}

// ========================================================
public partial class Test_StringBuilderExtensions
{
    /*
    [Fact]
    public static void Test_Add_Value()
    {
        var source = new StringBuilder();
        var result = source.Add(1);
        Assert.NotSame(source, result);
        Assert.Single(result);
        Assert.Equal(1, result[0]);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Insert_Value()
    {
        var source = new StringBuilder();
        var result = source.Insert(0, 1);
        Assert.NotSame(source, result);
        Assert.Single(result);
        Assert.Equal(1, result[0]);

        source = result;
        result = source.Insert(1, 2);
        Assert.NotSame(source, result);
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
        var result = ArrayInt();
        var source = new StringBuilder();
        try { source.RemoveAt(0); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }

        source = [1];
        result = source.RemoveAt(0);
        Assert.NotSame(source, result);
        Assert.Empty(result);

        source = [1, 2, 3];
        result = source.RemoveAt(1);
        Assert.NotSame(source, result);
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

    [Fact]
    public static void Test_Remove_Value()
    {
        var source = new StringBuilder();
        var result = source.Remove(9);
        Assert.NotSame(source, result);
        Assert.Empty(result);

        source = [1, 9, 2, 9, 3];
        result = source.Remove(9);
        Assert.NotSame(source, result);
        Assert.Equal(4, result.Length);
        Assert.Equal(1, result[0]);
        Assert.Equal(2, result[1]);
        Assert.Equal(9, result[2]);
        Assert.Equal(3, result[3]);

        result = source.RemoveLast(9);
        Assert.NotSame(source, result);
        Assert.Equal(4, result.Length);
        Assert.Equal(1, result[0]);
        Assert.Equal(9, result[1]);
        Assert.Equal(2, result[2]);
        Assert.Equal(3, result[3]);

        result = source.RemoveAll(9);
        Assert.NotSame(source, result);
        Assert.Equal(3, result.Length);
        Assert.Equal(1, result[0]);
        Assert.Equal(2, result[1]);
        Assert.Equal(3, result[2]);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Remove_Predicate()
    {
        var source = new StringBuilder();
        var result = source.Remove(9);
        Assert.NotSame(source, result);
        Assert.Empty(result);

        source = [1, 9, 2, 9, 3];
        result = source.Remove(x => x == 9);
        Assert.NotSame(source, result);
        Assert.Equal(4, result.Length);
        Assert.Equal(1, result[0]);
        Assert.Equal(2, result[1]);
        Assert.Equal(9, result[2]);
        Assert.Equal(3, result[3]);

        result = source.RemoveLast(x => x == 9);
        Assert.NotSame(source, result);
        Assert.Equal(4, result.Length);
        Assert.Equal(1, result[0]);
        Assert.Equal(9, result[1]);
        Assert.Equal(2, result[2]);
        Assert.Equal(3, result[3]);

        result = source.RemoveAll(x => x == 9);
        Assert.NotSame(source, result);
        Assert.Equal(3, result.Length);
        Assert.Equal(1, result[0]);
        Assert.Equal(2, result[1]);
        Assert.Equal(3, result[2]);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Clear()
    {
        var source = new StringBuilder();
        var result = source.Clear();
        Assert.NotSame(source, result);
        Assert.Empty(result);

        source = [1, 2, 3];
        result = source.Clear();
        Assert.NotSame(source, result);
        Assert.Equal(3, result.Length);
        Assert.Equal(0, result[0]);
        Assert.Equal(0, result[1]);
        Assert.Equal(0, result[2]);
    }
     */
}