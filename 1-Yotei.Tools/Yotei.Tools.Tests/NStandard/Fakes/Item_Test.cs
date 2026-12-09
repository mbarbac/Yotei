#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public class Item_TestHelpers
{
    public static Type GetSpanType<T>(Span<T> span) => typeof(Span<T>);
    public static Type GetSpanType<T>(ReadOnlySpan<T> span) => typeof(ReadOnlySpan<T>);

    // ----------------------------------------------------

    public static int[] ArrayInt() => [];
    public static int[] ArrayInt(params int[] values) => [.. values];

    public static ReadOnlySpan<int> ROSpanInt() => [];
    public static ReadOnlySpan<int> ROSpanInt(params int[] values) => values;

    public static Span<int> SpanInt() => [];
    public static Span<int> SpanInt(params int[] values) => values;

    public static IEnumerable<int> EnumerableInt() => [];
    public static IEnumerable<int> EnumerableInt(params int[] values) => values;

    public static Predicate<int> PredicateInt(int value) => (x) => x == value;
    public static IEqualityComparer<int> EqualityInt() => EqualityComparer<int>.Default;
    public static IComparer<int> ComparerInt() => Comparer<int>.Default;

    // ----------------------------------------------------

    public static Item<int> Item(int value) => new(value);
    public static Item<int>[] ArrayItem() => [];
    public static Item<int>[] ArrayItem(params int[] values) => [..values.Select(x => Item(x))];

    public static ReadOnlySpan<Item<int>> ROSpanItem() => [];
    public static ReadOnlySpan<Item<int>> ROSpanItem(params int[] values) => ArrayItem(values);

    public static Span<Item<int>> SpanItem() => [];
    public static Span<Item<int>> SpanItem(params int[] values) => ArrayItem(values);

    public static IEnumerable<Item<int>> EnumerableItem() => [];
    public static IEnumerable<Item<int>> EnumerableItem(params int[] values) => ArrayItem(values);

    public static Predicate<Item<int>> PredicateItem(int value) => (x) => x.Value == value;
    public static IEqualityComparer<Item<int>> EqualityItem() => EqualityComparerEx.New<Item<int>>((x, y) =>
    {
        if (ReferenceEquals(x, y)) return true;
        if (x is null && y is null) return true;
        if (x is null || y is null) return false;
        return x.Value == y.Value;
    });
    public static IComparer<Item<int>> ComparerItem() => ComparerEx.New<Item<int>>((x, y) =>
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x is null && y is null) return 0;
        if (x is null) return -1;
        if (y is null) return +1;
        return x.Value.CompareTo(y.Value);
    });
}