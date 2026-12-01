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
    public static void Test_SequenceEqual_OnSpan()
    {
        var values = "".AsSpan();
        var source = "".AsSpan();
        Assert.True(source.SequenceEqual(values));

        values = "xy";
        source = "abc";
        Assert.False(source.SequenceEqual(values));
        Assert.False(source.SequenceEqual(values, ignoreCase: true));
        Assert.False(source.SequenceEqual(values, char.CharEquality()));
        Assert.False(source.SequenceEqual(values, StringComparer.OrdinalIgnoreCase));
        Assert.False(source.SequenceEqual(values, StringComparison.OrdinalIgnoreCase));

        source = "XY";
        Assert.False(source.SequenceEqual(values));
        Assert.True(source.SequenceEqual(values, ignoreCase: true));
        Assert.False(source.SequenceEqual(values, char.CharEquality()));
        Assert.True(source.SequenceEqual(values, StringComparer.OrdinalIgnoreCase));
        Assert.True(source.SequenceEqual(values, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public static void Test_SequenceCompareTo_OnSpan()
    {
        var values = "".AsSpan();
        var source = "".AsSpan();
        Assert.Equal(0, source.SequenceCompareTo(values));

        source = "";
        values = "ab";
        Assert.IsNegative(source.SequenceCompareTo(values));
        Assert.IsNegative(source.SequenceCompareTo(values, ignoreCase: true));
        Assert.IsNegative(source.SequenceCompareTo(values, char.CharComparer()));
        Assert.IsNegative(source.SequenceCompareTo(values, StringComparer.OrdinalIgnoreCase));
        Assert.IsNegative(source.SequenceCompareTo(values, StringComparison.OrdinalIgnoreCase));

        source = "ab";
        values = "";
        Assert.IsPositive(source.SequenceCompareTo(values));
        Assert.IsPositive(source.SequenceCompareTo(values, ignoreCase: true));
        Assert.IsPositive(source.SequenceCompareTo(values, char.CharComparer()));
        Assert.IsPositive(source.SequenceCompareTo(values, StringComparer.OrdinalIgnoreCase));
        Assert.IsPositive(source.SequenceCompareTo(values, StringComparison.OrdinalIgnoreCase));

        source = "AB";
        values = "ab";
        Assert.IsNegative(source.SequenceCompareTo(values));
        Assert.IsZero(source.SequenceCompareTo(values, ignoreCase: true));
        Assert.IsNegative(source.SequenceCompareTo(values, char.CharComparer()));
        Assert.IsZero(source.SequenceCompareTo(values, StringComparer.OrdinalIgnoreCase));
        Assert.IsZero(source.SequenceCompareTo(values, StringComparison.OrdinalIgnoreCase));

        source = "ab";
        values = "AB";
        Assert.IsPositive(source.SequenceCompareTo(values));
        Assert.IsZero(source.SequenceCompareTo(values, ignoreCase: true));
        Assert.IsPositive(source.SequenceCompareTo(values, char.CharComparer()));
        Assert.IsZero(source.SequenceCompareTo(values, StringComparer.OrdinalIgnoreCase));
        Assert.IsZero(source.SequenceCompareTo(values, StringComparison.OrdinalIgnoreCase));

        source = "ab";
        values = "abc";
        Assert.IsNegative(source.SequenceCompareTo(values));
        Assert.IsNegative(source.SequenceCompareTo(values, ignoreCase: true));
        Assert.IsNegative(source.SequenceCompareTo(values, char.CharComparer()));
        Assert.IsNegative(source.SequenceCompareTo(values, StringComparer.OrdinalIgnoreCase));
        Assert.IsNegative(source.SequenceCompareTo(values, StringComparison.OrdinalIgnoreCase));

        source = "abc";
        values = "ab";
        Assert.IsPositive(source.SequenceCompareTo(values));
        Assert.IsPositive(source.SequenceCompareTo(values, ignoreCase: true));
        Assert.IsPositive(source.SequenceCompareTo(values, char.CharComparer()));
        Assert.IsPositive(source.SequenceCompareTo(values, StringComparer.OrdinalIgnoreCase));
        Assert.IsPositive(source.SequenceCompareTo(values, StringComparison.OrdinalIgnoreCase));
    }

    // ----------------------------------------------------

    // TODO: StringSpanEx OnSpan tests
}