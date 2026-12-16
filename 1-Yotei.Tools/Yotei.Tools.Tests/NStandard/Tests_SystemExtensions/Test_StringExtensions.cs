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
}