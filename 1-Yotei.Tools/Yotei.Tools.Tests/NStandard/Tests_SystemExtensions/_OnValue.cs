#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public static partial class Test_
{
    [Fact] public static void Test_IsEmpty() { }
    [Fact] public static void Test_Clone() { }
    [Fact] public static void Test_Enumerator() { }
    [Fact] public static void Test_Indexer() { }
}

// ========================================================
public static partial class Test_
{
    [Fact] public static void Test_IndexOf_Value() { }
    [Fact] public static void Test_LastIndexOf_Value() { }
    [Fact] public static void Test_IndexesOf_Value() { }
    [Fact] public static void Test_Contains_Value() { }
    [Fact] public static void Test_StartsWith_Value() { }
    [Fact] public static void Test_EndsWith_Value() { }    
    [Fact] public static void Test_TrimStart_Value() { }
    [Fact] public static void Test_TrimEnd_Value() { }
    [Fact] public static void Test_Trim_Value() { }
}

// ========================================================
public static partial class Test_
{
    [Fact] public static void Test_Add_Value() { }
    [Fact] public static void Test_Insert_Value() { }
    [Fact] public static void Test_RemoveAt() { }
    [Fact] public static void Test_RemoveRange() { }
    [Fact] public static void Test_Remove_Value() { }
    [Fact] public static void Test_RemoveLast_Value() { }
    [Fact] public static void Test_RemoveAll_Value() { }
    [Fact] public static void Test_Remove_Predicate_Value() { }
    [Fact] public static void Test_RemoveLast_Predicate_Value() { }
    [Fact] public static void Test_RemoveAll_Predicate_Value() { }
    [Fact] public static void Test_Clear() { }
}