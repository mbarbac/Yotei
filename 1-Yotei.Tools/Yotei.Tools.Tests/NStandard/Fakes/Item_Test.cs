#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public class Item_TestHelpers
{
    public static T[] TArray<T>() => [];
    public static T[] TArray<T>(IEnumerable<T> values) => [.. values];

    public static ReadOnlySpan<T> TSpan<T>() => [];
    public static ReadOnlySpan<T> TSpan<T>(IEnumerable<T> values) => values.ToArray();

    public static IEnumerable<T> TEnumerable<T>() => [];
    public static IEnumerable<T> TEnumerable<T>(IEnumerable<T> values) => values;

    public static Predicate<T> TPredicate<T>(T value)
    {
        var comparer = EqualityComparerEx.New<T>();
        return (x) => comparer.Equals(x, value);
    }
    public static IEqualityComparer<T> TEquality<T>() => EqualityComparerEx.New<T>();
    public static IComparer<T> TComparer<T>() => ComparerEx.New<T>();

    // ----------------------------------------------------

    public static Item<T> Item<T>(T value) => new(value);
    public static Item<T>[] ItemArray<T>() => [];
    public static Item<T>[] ItemArray<T>(IEnumerable<T> values) => [..values.Select(x => Item(x))];

    public static ReadOnlySpan<Item<T>> ItemSpan<T>() => [];
    public static ReadOnlySpan<Item<T>> ItemSpan<T>(IEnumerable<T> values) => ItemArray(values);

    public static IEnumerable<Item<T>> ItemEnumerable<T>() => [];
    public static IEnumerable<Item<T>> ItemEnumerable<T>(IEnumerable<T> values) => ItemArray(values);

    public static Predicate<Item<T>> ItemPredicate<T>(T value)
    {
        var comparer = EqualityComparerEx.New<T>();
        return (x) => comparer.Equals(x.Value, value);
    }
    public static IEqualityComparer<Item<T>> ItemEquality<T>() => EqualityComparerEx.New<Item<T>>((x, y) =>
    {
        if (x is null && y is null) return true;
        if (x is null || y is null) return false;

        var comparer = EqualityComparerEx.New<T>();
        return comparer.Equals(x.Value, y.Value);
    });
    public static IComparer<Item<T>> ItemComparer<T>() => ComparerEx.New<Item<T>>((x, y) =>
    {
        if (x is null && y is null) return 0;
        if (x is null) return -1;
        if (y is null) return +1;

        var comparer = ComparerEx.New<T>();
        return comparer.Compare(x.Value, y.Value);
    });
}