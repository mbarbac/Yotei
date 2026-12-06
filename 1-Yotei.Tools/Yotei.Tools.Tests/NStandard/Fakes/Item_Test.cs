#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public class Item_TestHelpers
{
    public static int[] IntArray() => [];
    public static int[] IntArray(params int[] values) => [.. values];

    public static ReadOnlySpan<int> IntSpan() => [];
    public static ReadOnlySpan<int> IntSpan(params int[] values) => values.ToArray();

    public static IEnumerable<int> IntEnumerable() => [];
    public static IEnumerable<int> IntEnumerable(params int[] values) => values;

    public static Predicate<int> IntPredicate(int value) => (x) => x == value;
    public static IEqualityComparer<int> IntEquality() => EqualityComparer<int>.Default;
    public static IComparer<int> IntComparer() => Comparer<int>.Default;

    // ----------------------------------------------------

    public static Item<int> Item(int value) => new(value);
    public static Item<int>[] ItemArray() => [];
    public static Item<int>[] ItemArray(params int[] values) => [..values.Select(x => Item(x))];

    public static ReadOnlySpan<Item<int>> ItemSpan() => [];
    public static ReadOnlySpan<Item<int>> ItemSpan(params int[] values) => ItemArray(values);

    public static IEnumerable<Item<int>> ItemEnumerable() => [];
    public static IEnumerable<Item<int>> ItemEnumerable(params int[] values) => ItemArray(values);

    public static Predicate<Item<int>> ItemPredicate(int value) => (x) => x.Value == value;
    public static IEqualityComparer<Item<int>> ItemEquality() => EqualityComparerEx.New<Item<int>>((x, y) =>
    {
        if (ReferenceEquals(x, y)) return true;
        if (x is null && y is null) return true;
        if (x is null || y is null) return false;
        return x.Value == y.Value;
    });
    public static IComparer<Item<int>> ItemComparer() => ComparerEx.New<Item<int>>((x, y) =>
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x is null && y is null) return 0;
        if (x is null) return -1;
        if (y is null) return +1;
        return x.Value.CompareTo(y.Value);
    });
}