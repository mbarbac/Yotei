using StringSpan = System.ReadOnlySpan<char>;

#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public static partial class Test_StringSpanExtensions
{
    [Fact]
    public static void Test_IsEmpty()
    {
        var source = "".AsSpan(); Assert.True(source.IsEmpty);
        source = "abc"; Assert.False(source.IsEmpty);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexOf_Char()
    {
        var value = 'x';
        var source = "".AsSpan();
        Assert.Equal(-1, source.IndexOf(value));
        Assert.Equal(-1, source.IndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(value, char.CharEquality()));
        Assert.Equal(-1, source.IndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.IndexOf(value, StringComparison.OrdinalIgnoreCase));

        source = "abXXc".AsSpan();
        Assert.Equal(-1, source.IndexOf(value));
        Assert.Equal(2, source.IndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.IndexOf(value, char.CharEquality()));
        Assert.Equal(2, source.IndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(2, source.IndexOf(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_LastIndexOf_Char()
    {
        var value = 'x';
        var source = "".AsSpan();
        Assert.Equal(-1, source.LastIndexOf(value));
        Assert.Equal(-1, source.LastIndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(value, char.CharEquality()));
        Assert.Equal(-1, source.LastIndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(-1, source.LastIndexOf(value, StringComparison.OrdinalIgnoreCase));

        source = "abXXc".AsSpan();
        Assert.Equal(-1, source.LastIndexOf(value));
        Assert.Equal(3, source.LastIndexOf(value, ignoreCase: true));
        Assert.Equal(-1, source.LastIndexOf(value, char.CharEquality()));
        Assert.Equal(3, source.LastIndexOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.Equal(3, source.LastIndexOf(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_IndexesOf_Char()
    {
        var value = 'x';
        var source = "".AsSpan();
        Assert.SameSequence([], source.IndexesOf(value));
        Assert.SameSequence([], source.IndexesOf(value, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(value, char.CharEquality()));
        Assert.SameSequence([], source.IndexesOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([], source.IndexesOf(value, StringComparison.OrdinalIgnoreCase));

        source = "abXXc".AsSpan();
        Assert.SameSequence([], source.IndexesOf(value));
        Assert.SameSequence([2, 3], source.IndexesOf(value, ignoreCase: true));
        Assert.SameSequence([], source.IndexesOf(value, char.CharEquality()));
        Assert.SameSequence([2, 3], source.IndexesOf(value, StringComparer.OrdinalIgnoreCase));
        Assert.SameSequence([2, 3], source.IndexesOf(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_Contains_Char()
    {
        var value = 'x';
        var source = "".AsSpan();
        Assert.False(source.Contains(value));
        Assert.False(source.Contains(value, ignoreCase: true));
        Assert.False(source.Contains(value, char.CharEquality()));
        Assert.False(source.Contains(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.Contains(value, StringComparison.OrdinalIgnoreCase));

        source = "abXXc".AsSpan();
        Assert.False(source.Contains(value));
        Assert.True(source.Contains(value, ignoreCase: true));
        Assert.False(source.Contains(value, char.CharEquality()));
        Assert.True(source.Contains(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.Contains(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_StartsWith_Char()
    {
        var value = 'x';
        var source = "".AsSpan();
        Assert.False(source.StartsWith(value));
        Assert.False(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.False(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));

        source = "aXb".AsSpan();
        Assert.False(source.StartsWith(value));
        Assert.False(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.False(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));

        source = "Xab".AsSpan();
        Assert.False(source.StartsWith(value));
        Assert.True(source.StartsWith(value, ignoreCase: true));
        Assert.False(source.StartsWith(value, char.CharEquality()));
        Assert.True(source.StartsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.StartsWith(value, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_EndsWith_Char()
    {
        var value = 'x';
        var source = "".AsSpan();
        Assert.False(source.EndsWith(value));
        Assert.False(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.False(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));

        source = "aXb".AsSpan();
        Assert.False(source.EndsWith(value));
        Assert.False(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.False(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));

        source = "abX".AsSpan();
        Assert.False(source.EndsWith(value));
        Assert.True(source.EndsWith(value, ignoreCase: true));
        Assert.False(source.EndsWith(value, char.CharEquality()));
        Assert.True(source.EndsWith(value, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.EndsWith(value, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Trim_Default()
    {
        var source = "".AsSpan();
        Assert.SameSequence([], source.TrimStart());
        Assert.SameSequence([], source.TrimEnd());
        Assert.SameSequence([], source.Trim());

        source = "  ab  ";
        Assert.Equal("ab  ", source.TrimStart().ToString());
        Assert.Equal("  ab", source.TrimEnd().ToString());
        Assert.Equal("ab", source.Trim().ToString());
    }

    [Fact]
    public static void Test_TrimStart_Char()
    {
        var value = 'x';
        var source = "".AsSpan();
        Assert.Equal("", source.TrimStart(value).ToString());
        Assert.Equal("", source.TrimStart(value, ignoreCase: true).ToString());
        Assert.Equal("", source.TrimStart(value, char.CharEquality()).ToString());
        Assert.Equal("", source.TrimStart(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.TrimStart(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = "xXab";
        Assert.Equal("Xab", source.TrimStart(value).ToString());
        Assert.Equal("ab", source.TrimStart(value, ignoreCase: true).ToString());
        Assert.Equal("Xab", source.TrimStart(value, char.CharEquality()).ToString());
        Assert.Equal("ab", source.TrimStart(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("ab", source.TrimStart(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_TrimEnd_Char()
    {
        var value = 'x';
        var source = "".AsSpan();
        Assert.Equal("", source.TrimEnd(value).ToString());
        Assert.Equal("", source.TrimEnd(value, ignoreCase: true).ToString());
        Assert.Equal("", source.TrimEnd(value, char.CharEquality()).ToString());
        Assert.Equal("", source.TrimEnd(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.TrimEnd(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = "abXx";
        Assert.Equal("abX", source.TrimEnd(value).ToString());
        Assert.Equal("ab", source.TrimEnd(value, ignoreCase: true).ToString());
        Assert.Equal("abX", source.TrimEnd(value, char.CharEquality()).ToString());
        Assert.Equal("ab", source.TrimEnd(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("ab", source.TrimEnd(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    [Fact]
    public static void Test_Trim_Char()
    {
        var value = 'x';
        var source = "".AsSpan();
        Assert.Equal("", source.Trim(value).ToString());
        Assert.Equal("", source.Trim(value, ignoreCase: true).ToString());
        Assert.Equal("", source.Trim(value, char.CharEquality()).ToString());
        Assert.Equal("", source.Trim(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("", source.Trim(value, StringComparison.OrdinalIgnoreCase).ToString());

        source = "abXx";
        Assert.Equal("abX", source.Trim(value).ToString());
        Assert.Equal("ab", source.Trim(value, ignoreCase: true).ToString());
        Assert.Equal("abX", source.Trim(value, char.CharEquality()).ToString());
        Assert.Equal("ab", source.Trim(value, StringComparer.OrdinalIgnoreCase).ToString());
        Assert.Equal("ab", source.Trim(value, StringComparison.OrdinalIgnoreCase).ToString());
    }

    /*

    // ----------------------------------------------------

    [Fact]
    public static void Test_Add_Char()
    {
        var source = IntSpan();
        var target = source.Add(1);
        Assert.Equal(1, target.Length);
        Assert.Equal(1, target[0]);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Insert_Char()
    {
        var source = IntSpan();
        var target = source.Insert(0, 1);
        Assert.Equal(1, target.Length);
        Assert.Equal(1, target[0]);

        source = target;
        target = source.Insert(1, 2);
        Assert.Equal(2, target.Length);
        Assert.Equal(1, target[0]);
        Assert.Equal(2, target[1]);

        try { source.Insert(-1, 99); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }
        try { source.Insert(3, 99); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_RemoveAt()
    {
        var source = IntSpan();
        var target = IntSpan();
        try { source.RemoveAt(0); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }

        source = IntSpan([1]);
        target = source.RemoveAt(0);
        Assert.True(target.IsEmpty);

        source = IntSpan([1, 2, 3]);
        target = source.RemoveAt(1);
        Assert.Equal(2, target.Length);
        Assert.Equal(1, target[0]);
        Assert.Equal(3, target[1]);

        try { source.RemoveAt(-1); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }
        try { source.RemoveAt(3); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_RemoveRange()
    {
        var source = IntSpan();
        var target = source.RemoveRange(0, 0);
        Assert.True(target.IsEmpty);

        source = IntSpan([1, 2, 3, 4]);
        target = source.RemoveRange(0, 2);
        Assert.Equal(2, target.Length);
        Assert.Equal(3, target[0]);
        Assert.Equal(4, target[1]);

        target = source.RemoveRange(0, 4);
        Assert.True(target.IsEmpty);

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
    public static void Test_Remove_Char()
    {
        var source = IntSpan();
        var target = source.Remove(9);
        Assert.True(target.IsEmpty);

        source = IntSpan([1, 2, 3, 1]);
        target = source.Remove(1);
        Assert.Equal(3, target.Length);
        Assert.Equal(2, target[0]);
        Assert.Equal(3, target[1]);
        Assert.Equal(1, target[2]);

        target = source.RemoveLast(1);
        Assert.Equal(3, target.Length);
        Assert.Equal(1, target[0]);
        Assert.Equal(2, target[1]);
        Assert.Equal(3, target[2]);

        target = source.RemoveAll(1);
        Assert.Equal(2, target.Length);
        Assert.Equal(2, target[0]);
        Assert.Equal(3, target[1]);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Remove_Predicate()
    {
        var source = IntSpan();
        var target = source.Remove(9);
        Assert.True(target.IsEmpty);

        source = IntSpan([1, 2, 3, 1]);
        target = source.Remove(x => x == 1);
        Assert.Equal(3, target.Length);
        Assert.Equal(2, target[0]);
        Assert.Equal(3, target[1]);
        Assert.Equal(1, target[2]);

        target = source.RemoveLast(x => x == 1);
        Assert.Equal(3, target.Length);
        Assert.Equal(1, target[0]);
        Assert.Equal(2, target[1]);
        Assert.Equal(3, target[2]);

        target = source.RemoveAll(x => x == 1);
        Assert.Equal(2, target.Length);
        Assert.Equal(2, target[0]);
        Assert.Equal(3, target[1]);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Clear()
    {
        var source = IntSpan();
        var target = source.Clear(default!);
        Assert.True(target.IsEmpty);

        source = IntSpan([1, 2, 3]);
        target = source.Clear(default!);
        Assert.Equal(3, target.Length);
        Assert.Equal(0, target[0]);
        Assert.Equal(0, target[1]);
        Assert.Equal(0, target[2]);
    }
     */

    // TODO: StringSpanEx OnChar tests
}