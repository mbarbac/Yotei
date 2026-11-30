#pragma warning disable IDE0079
#pragma warning disable CA1859

#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public static partial class Test_ArrayExtensions
{
    [Fact]
    public static void Test_IsEmpty()
    {
        int[] nums = []; Assert.True(nums.IsEmpty);
        nums = [1, 2, 3]; Assert.False(nums.IsEmpty);
    }

    [Fact]
    public static void Test_TypedEnumerator()
    {
        int[] nums = [1, 2, 3];

        var iter = nums.GetEnumerator();
        var type = iter.GetType();
        Assert.False(type.IsGenericType);

        var iterex = nums.GetTypedEnumerator();
        type = iterex.GetType();
        Assert.True(type.IsGenericType);
        type = type.GetGenericArguments()[0];
        Assert.Equal(typeof(int), type);
    }

    [Fact]
    public static void Test_Clone()
    {
        var source = Array.Empty<Item<int>>();
        var result = (Item<int>[])source.Clone();
        Assert.NotSame(source, result);
        Assert.True(result.IsEmpty);

        source = ItemArray([1, 2, 3]);
        result = (Item<int>[])source.Clone();
        Assert.NotSame(source, result);
        Assert.Equal(3, result.Length);
        for (int i = 0; i < 3; i++) Assert.Same(source[i], result[i]);

        result = source.Clone(deep: true);
        Assert.NotSame(source, result);
        Assert.Equal(3, result.Length);
        for (int i = 0; i < 3; i++) Assert.NotSame(source[i], result[i]);
        for (int i = 0; i < 3; i++) Assert.Equal(source[i].Value, result[i].Value);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexOf_Value_Int()
    {
        int result;
        var source = Array.Empty<int>();
        result = source.IndexOf(9); Assert.Equal(-1, result);
        result = source.IndexOf(9, IntEquality()); Assert.Equal(-1, result);
        result = source.IndexOf(IntPredicate(9)); Assert.Equal(-1, result);

        source = [1, 9, 3, 4];
        result = source.IndexOf(9); Assert.Equal(1, result);
        result = source.IndexOf(9, IntEquality()); Assert.Equal(1, result);
        result = source.IndexOf(IntPredicate(9)); Assert.Equal(1, result);
    }

    [Fact]
    public static void Test_IndexOf_Value_Item()
    {
        int result;
        var source = Array.Empty<Item<int>>();
        // result = source.IndexOf(Item(9)); // Item<> not IEquatable
        result = source.IndexOf(Item(9), ItemEquality()); Assert.Equal(-1, result);
        result = source.IndexOf(ItemPredicate(9)); Assert.Equal(-1, result);

        source = ItemArray([1, 9, 3, 4]);
        result = source.IndexOf(Item(9), ItemEquality()); Assert.Equal(1, result);
        result = source.IndexOf(ItemPredicate(9)); Assert.Equal(1, result);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_LastIndexOf_Value_Int()
    {
        int result;
        var source = Array.Empty<int>();
        result = source.LastIndexOf(9); Assert.Equal(-1, result);
        result = source.LastIndexOf(9, IntEquality()); Assert.Equal(-1, result);
        result = source.LastIndexOf(IntPredicate(9)); Assert.Equal(-1, result);

        source = [1, 2, 9, 4];
        result = source.LastIndexOf(9); Assert.Equal(2, result);
        result = source.LastIndexOf(9, IntEquality()); Assert.Equal(2, result);
        result = source.LastIndexOf(IntPredicate(9)); Assert.Equal(2, result);
    }

    [Fact]
    public static void Test_LastIndexOf_Value_Item()
    {
        int result;
        var source = Array.Empty<Item<int>>();
        // result = source.LastIndexOf(Item(9)); // Item<> not IEquatable
        result = source.LastIndexOf(Item(9), ItemEquality()); Assert.Equal(-1, result);
        result = source.LastIndexOf(ItemPredicate(9)); Assert.Equal(-1, result);

        source = ItemArray([1, 2, 9, 4]);
        result = source.LastIndexOf(Item(9), ItemEquality()); Assert.Equal(2, result);
        result = source.LastIndexOf(ItemPredicate(9)); Assert.Equal(2, result);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_IndexesOf_Value_Int()
    {
        List<int> result;
        var source = Array.Empty<int>();
        result = source.IndexesOf(9); Assert.True(result.IsEmpty);
        result = source.IndexesOf(9, IntEquality()); Assert.True(result.IsEmpty);
        result = source.IndexesOf(IntPredicate(9)); Assert.True(result.IsEmpty);

        source = [1, 9, 9, 4];
        result = source.IndexesOf(9); Assert.True(result is [1, 2]);
        result = source.IndexesOf(9, IntEquality()); Assert.True(result is [1, 2]);
        result = source.IndexesOf(IntPredicate(9)); Assert.True(result is [1, 2]);
    }

    [Fact]
    public static void Test_IndexesOf_Value_Item()
    {
        List<int> result;
        var source = Array.Empty<Item<int>>();
        // result = source.IndexesOf(Item(9)); // Item<> not IEquatable
        result = source.IndexesOf(Item(9), ItemEquality()); Assert.True(result.IsEmpty);
        result = source.IndexesOf(ItemPredicate(9)); Assert.True(result.IsEmpty);

        source = ItemArray([1, 9, 9, 4]);
        result = source.IndexesOf(Item(9), ItemEquality()); Assert.True(result is [1, 2]);
        result = source.IndexesOf(ItemPredicate(9)); Assert.True(result is [1, 2]);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Contains_Value_Int()
    {
        bool result;
        var source = Array.Empty<int>();
        result = source.Contains(9); Assert.False(result);
        result = source.Contains(9, IntEquality()); Assert.False(result);
        result = source.Contains(IntPredicate(9)); Assert.False(result);

        source = [1, 9, 3];
        result = source.Contains(9); Assert.True(result);
        result = source.Contains(9, IntEquality()); Assert.True(result);
        result = source.Contains(IntPredicate(9)); Assert.True(result);
    }

    [Fact]
    public static void Test_Contains_Value_Item()
    {
        bool result;
        var source = Array.Empty<Item<int>>();
        result = source.Contains(Item(9)); Assert.False(result); // Not needs IEquatable!
        result = source.Contains(Item(9), ItemEquality()); Assert.False(result);
        result = source.Contains(ItemPredicate(9)); Assert.False(result);

        source = ItemArray([1, 9, 3]);
        result = source.Contains(Item(9)); Assert.False(result);
        result = source.Contains(Item(9), ItemEquality()); Assert.True(result);
        result = source.Contains(ItemPredicate(9)); Assert.True(result);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_StartsWith_Value_Int()
    {
        bool result;
        var source = Array.Empty<int>();
        result = source.StartsWith(9); Assert.False(result);
        result = source.StartsWith(9, IntEquality()); Assert.False(result);
        result = source.StartsWith(IntPredicate(9)); Assert.False(result);

        source = [1, 9];
        result = source.StartsWith(9); Assert.False(result);
        result = source.StartsWith(9, IntEquality()); Assert.False(result);
        result = source.StartsWith(IntPredicate(9)); Assert.False(result);

        source = [9, 1];
        result = source.StartsWith(9); Assert.True(result);
        result = source.StartsWith(9, IntEquality()); Assert.True(result);
        result = source.StartsWith(IntPredicate(9)); Assert.True(result);
    }

    [Fact]
    public static void Test_StartsWith_Value_Item()
    {
        bool result;
        var source = Array.Empty<Item<int>>();
        // result = source.StartsWith(9); Assert.False(result); // Needs IEquatable!
        result = source.StartsWith(Item(9), ItemEquality()); Assert.False(result);
        result = source.StartsWith(ItemPredicate(9)); Assert.False(result);

        source = ItemArray([1, 9]);
        result = source.StartsWith(Item(9), ItemEquality()); Assert.False(result);
        result = source.StartsWith(ItemPredicate(9)); Assert.False(result);

        source = ItemArray([9, 1]);
        result = source.StartsWith(Item(9), ItemEquality()); Assert.True(result);
        result = source.StartsWith(ItemPredicate(9)); Assert.True(result);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_EndsWith_Value_Int()
    {
        bool result;
        var source = Array.Empty<int>();
        result = source.EndsWith(9); Assert.False(result);
        result = source.EndsWith(9, IntEquality()); Assert.False(result);
        result = source.EndsWith(IntPredicate(9)); Assert.False(result);

        source = [9, 1];
        result = source.EndsWith(9); Assert.False(result);
        result = source.EndsWith(9, IntEquality()); Assert.False(result);
        result = source.EndsWith(IntPredicate(9)); Assert.False(result);

        source = [1, 9];
        result = source.EndsWith(9); Assert.True(result);
        result = source.EndsWith(9, IntEquality()); Assert.True(result);
        result = source.EndsWith(IntPredicate(9)); Assert.True(result);
    }

    [Fact]
    public static void Test_EndsWith_Value_Item()
    {
        bool result;
        var source = Array.Empty<Item<int>>();
        // result = source.EndsWith(9); Assert.False(result); // Needs IEquatable!
        result = source.EndsWith(Item(9), ItemEquality()); Assert.False(result);
        result = source.EndsWith(ItemPredicate(9)); Assert.False(result);

        source = ItemArray([9, 1]);
        result = source.EndsWith(Item(9), ItemEquality()); Assert.False(result);
        result = source.EndsWith(ItemPredicate(9)); Assert.False(result);

        source = ItemArray([1, 9]);
        result = source.EndsWith(Item(9), ItemEquality()); Assert.True(result);
        result = source.EndsWith(ItemPredicate(9)); Assert.True(result);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimStart_Default_Int()
    {
        var source = IntArray();
        var result = source.TrimStart(); Assert.Empty(result);

        source = [1, 2];
        result = source.TrimStart(); Assert.True(result is [1, 2]);

        source = [0, 0, 1, 2];
        result = source.TrimStart(); Assert.True(result is [1, 2]);
    }

    [Fact]
    public static void Test_TrimStart_Default_Item()
    {
        var source = ItemArray();
        var result = source.TrimStart(); Assert.Empty(result);

        source = ItemArray([1, 2]);
        result = source.TrimStart(); result.SequenceEqual(ItemArray([1, 2]), ItemEquality());

        source = [null!, null!, Item(1), Item(2)];
        result = source.TrimStart(); result.SequenceEqual(ItemArray([1, 2]), ItemEquality());
    }

    [Fact]
    public static void Test_TrimStart_Value_Int()
    {
        var source = IntArray([1, 2]);
        var result = source.TrimStart(9); Assert.True(result is [1, 2]);
        result = source.TrimStart(9, IntEquality()); Assert.True(result is [1, 2]);

        source = [1, 2];
        result = source.TrimStart(9); Assert.True(result is [1, 2]);
        result = source.TrimStart(9, IntEquality()); Assert.True(result is [1, 2]);

        source = [9, 9, 1, 2];
        result = source.TrimStart(9); Assert.True(result is [1, 2]);
        result = source.TrimStart(9, IntEquality()); Assert.True(result is [1, 2]);
    }

    [Fact]
    public static void Test_TrimStart_Value_Item()
    {
        Item<int>[] result;
        var source = ItemArray([1, 2]);
        // result = source.TrimStart(Item(9)); // Item<> not IEquatable
        result = source.TrimStart(Item(9), ItemEquality());
        result.SequenceEqual(ItemArray([1, 2]), ItemEquality());

        source = ItemArray([1, 2]);
        result = source.TrimStart(Item(9), ItemEquality());
        result.SequenceEqual(ItemArray([1, 2]), ItemEquality());

        source = ItemArray([9, 9, 1, 2]);
        result = source.TrimStart(Item(9), ItemEquality());
        result.SequenceEqual(ItemArray([1, 2]), ItemEquality());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_TrimEnd_Default_Int()
    {
        var source = IntArray();
        var result = source.TrimEnd(); Assert.Empty(result);

        source = [1, 2];
        result = source.TrimEnd(); Assert.True(result is [1, 2]);

        source = [1, 2, 0, 0];
        result = source.TrimEnd(); Assert.True(result is [1, 2]);
    }

    [Fact]
    public static void Test_TrimEnd_Default_Item()
    {
        var source = ItemArray();
        var result = source.TrimEnd(); Assert.Empty(result);

        source = ItemArray([1, 2]);
        result = source.TrimEnd(); result.SequenceEqual(ItemArray([1, 2]), ItemEquality());

        source = [Item(1), Item(2), null!, null!];
        result = source.TrimEnd(); result.SequenceEqual(ItemArray([1, 2]), ItemEquality());
    }

    [Fact]
    public static void Test_TrimEnd_Value_Int()
    {
        var source = IntArray([1, 2]);
        var result = source.TrimEnd(9); Assert.True(result is [1, 2]);
        result = source.TrimEnd(9, IntEquality()); Assert.True(result is [1, 2]);

        source = [1, 2];
        result = source.TrimEnd(9); Assert.True(result is [1, 2]);
        result = source.TrimEnd(9, IntEquality()); Assert.True(result is [1, 2]);

        source = [1, 2, 9, 9];
        result = source.TrimEnd(9); Assert.True(result is [1, 2]);
        result = source.TrimEnd(9, IntEquality()); Assert.True(result is [1, 2]);
    }

    [Fact]
    public static void Test_TrimEnd_Value_Item()
    {
        Item<int>[] result;
        var source = ItemArray([1, 2]);
        // result = source.TrimEnd(Item(9)); // Item<> not IEquatable
        result = source.TrimEnd(Item(9), ItemEquality());
        result.SequenceEqual(ItemArray([1, 2]), ItemEquality());

        source = ItemArray([1, 2]);
        result = source.TrimEnd(Item(9), ItemEquality());
        result.SequenceEqual(ItemArray([1, 2]), ItemEquality());

        source = ItemArray([1, 2, 9, 9]);
        result = source.TrimEnd(Item(9), ItemEquality());
        result.SequenceEqual(ItemArray([1, 2]), ItemEquality());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Trim_Default_Int()
    {
        var source = IntArray();
        var result = source.Trim(); Assert.Empty(result);

        source = [1, 2];
        result = source.Trim(); Assert.True(result is [1, 2]);

        source = [0, 0, 1, 2, 0, 0];
        result = source.Trim(); Assert.True(result is [1, 2]);
    }

    [Fact]
    public static void Test_Trim_Default_Item()
    {
        var source = ItemArray();
        var result = source.Trim(); Assert.Empty(result);

        source = ItemArray([1, 2]);
        result = source.Trim(); result.SequenceEqual(ItemArray([1, 2]), ItemEquality());

        source = [null!, null!, Item(1), Item(2), null!, null!];
        result = source.Trim(); result.SequenceEqual(ItemArray([1, 2]), ItemEquality());
    }

    [Fact]
    public static void Test_Trim_Value_Int()
    {
        var source = IntArray([1, 2]);
        var result = source.Trim(9); Assert.True(result is [1, 2]);
        result = source.Trim(9, IntEquality()); Assert.True(result is [1, 2]);

        source = [1, 2];
        result = source.Trim(9); Assert.True(result is [1, 2]);
        result = source.Trim(9, IntEquality()); Assert.True(result is [1, 2]);

        source = [9, 9, 1, 2, 9, 9];
        result = source.Trim(9); Assert.True(result is [1, 2]);
        result = source.Trim(9, IntEquality()); Assert.True(result is [1, 2]);
    }

    [Fact]
    public static void Test_Trim_Value_Item()
    {
        Item<int>[] result;
        var source = ItemArray([1, 2]);
        // result = source.Trim(Item(9)); // Item<> not IEquatable
        result = source.Trim(Item(9), ItemEquality());
        result.SequenceEqual(ItemArray([1, 2]), ItemEquality());

        source = ItemArray([1, 2]);
        result = source.Trim(Item(9), ItemEquality());
        result.SequenceEqual(ItemArray([1, 2]), ItemEquality());

        source = ItemArray([9, 9, 1, 2, 9, 9]);
        result = source.Trim(Item(9), ItemEquality());
        result.SequenceEqual(ItemArray([1, 2]), ItemEquality());
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_ResizeStart()
    {
        var source = new int[] { 1, 2, 3, 4 };
        var target = source.ResizeStart(3);
        Assert.Equal(3, target.Length);
        Assert.Equal(2, target[0]);
        Assert.Equal(3, target[1]);
        Assert.Equal(4, target[2]);

        target = source.ResizeStart(5, 99);
        Assert.Equal(5, target.Length);
        Assert.Equal(99, target[0]);
        Assert.Equal(1, target[1]);
        Assert.Equal(2, target[2]);
        Assert.Equal(3, target[3]);
        Assert.Equal(4, target[4]);
    }

    [Fact]
    public static void Test_ResizeEnd()
    {
        var source = new int[] { 1, 2, 3, 4 };
        var target = source.ResizeEnd(3);
        Assert.Equal(3, target.Length);
        Assert.Equal(1, target[0]);
        Assert.Equal(2, target[1]);
        Assert.Equal(3, target[2]);

        target = source.ResizeEnd(5, 99);
        Assert.Equal(5, target.Length);
        Assert.Equal(1, target[0]);
        Assert.Equal(2, target[1]);
        Assert.Equal(3, target[2]);
        Assert.Equal(4, target[3]);
        Assert.Equal(99, target[4]);
    }
    
    // ----------------------------------------------------

    [Fact]
    public static void Test_Add_Value()
    {
        var source = Array.Empty<int>();
        var target = source.Add(1);
        Assert.NotSame(source, target);
        Assert.Single(target);
        Assert.Equal(1, target[0]);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Insert_Value()
    {
        var source = Array.Empty<int>();
        var target = source.Insert(0, 1);
        Assert.NotSame(source, target);
        Assert.Single(target);
        Assert.Equal(1, target[0]);

        source = target;
        target = source.Insert(1, 2);
        Assert.NotSame(source, target);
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
        var source = Array.Empty<int>();
        var target = Array.Empty<int>();
        try { source.RemoveAt(0); Assert.Fail(""); } catch (ArgumentOutOfRangeException) { }

        source = [1];
        target = source.RemoveAt(0);
        Assert.NotSame(source, target);
        Assert.Empty(target);

        source = [1, 2, 3];
        target = source.RemoveAt(1);
        Assert.NotSame(source, target);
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
        var source = Array.Empty<int>();
        var target = source.RemoveRange(0, 0);
        Assert.NotSame(source, target);
        Assert.Empty(target);

        source = [1, 2, 3, 4];
        target = source.RemoveRange(0, 2);
        Assert.NotSame(source, target);
        Assert.Equal(2, target.Length);
        Assert.Equal(3, target[0]);
        Assert.Equal(4, target[1]);

        target = source.RemoveRange(0, 4);
        Assert.NotSame(source, target);
        Assert.Empty(target);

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
        var source = Array.Empty<int>();
        var target = source.Remove(9);
        Assert.NotSame(source, target);
        Assert.Empty(target);

        source = [1, 2, 3, 1];
        target = source.Remove(1);
        Assert.NotSame(source, target);
        Assert.Equal(3, target.Length);
        Assert.Equal(2, target[0]);
        Assert.Equal(3, target[1]);
        Assert.Equal(1, target[2]);

        target = source.RemoveLast(1);
        Assert.NotSame(source, target);
        Assert.Equal(3, target.Length);
        Assert.Equal(1, target[0]);
        Assert.Equal(2, target[1]);
        Assert.Equal(3, target[2]);

        target = source.RemoveAll(1);
        Assert.NotSame(source, target);
        Assert.Equal(2, target.Length);
        Assert.Equal(2, target[0]);
        Assert.Equal(3, target[1]);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Remove_Predicate()
    {
        var source = Array.Empty<int>();
        var target = source.Remove(9);
        Assert.NotSame(source, target);
        Assert.Empty(target);

        source = [1, 2, 3, 1];
        target = source.Remove(x => x == 1);
        Assert.NotSame(source, target);
        Assert.Equal(3, target.Length);
        Assert.Equal(2, target[0]);
        Assert.Equal(3, target[1]);
        Assert.Equal(1, target[2]);

        target = source.RemoveLast(x => x == 1);
        Assert.NotSame(source, target);
        Assert.Equal(3, target.Length);
        Assert.Equal(1, target[0]);
        Assert.Equal(2, target[1]);
        Assert.Equal(3, target[2]);

        target = source.RemoveAll(x => x == 1);
        Assert.NotSame(source, target);
        Assert.Equal(2, target.Length);
        Assert.Equal(2, target[0]);
        Assert.Equal(3, target[1]);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Clear()
    {
        var source = Array.Empty<int>();
        var target = source.Clear();
        Assert.NotSame(source, target);
        Assert.Empty(target);

        source = [1, 2, 3];
        target = source.Clear();
        Assert.NotSame(source, target);
        Assert.Equal(3, target.Length);
        Assert.Equal(0, target[0]);
        Assert.Equal(0, target[1]);
        Assert.Equal(0, target[2]);
    }
}