#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public class Test_EasyParameter
{
    public static string TESTS() => typeof(Test_EasyParameter).Name;
    public static string NSPACE() => typeof(Test_EasyParameter).Namespace!;
    public static string PREFIX() => $"{NSPACE()}.{TESTS()}";

    // ----------------------------------------------------

    interface IFace1a { void Method(params int?[]? items); }

    //[Enforced]
    [Fact]
    public static void Test_Params_ValueType()
    {
        EasyParameter options;
        string name;
        var type = typeof(IFace1a);
        var method = type.GetMethod("Method")!;
        var source = method.GetParameters()[0];

        options = EasyParameter.Empty;
        name = source.EasyName(options); Assert.Equal("items", name);

        options = EasyParameter.Default;
        name = source.EasyName(options); Assert.Equal("params int?[]?", name);

        options.TypeOptions = options.TypeOptions! with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal("params int?[]?", name);

        options = EasyParameter.Full;
        name = source.EasyName(options);
        Assert.Equal("params System.Nullable<System.Int32>[]? items", name);
    }

    // ----------------------------------------------------

    interface IFace1b
    {
        void Method1(params string?[]? items);
        void Method2(params IsNullable<string?>[]? items);
        void Method3([IsNullable] params string?[]? items);
    }

    //[Enforced]
    [Fact]
    public static void Test_Params_ReferenceType_ElementNullability_Lost()
    {
        EasyParameter options;
        string name;
        var type = typeof(IFace1b);
        var method = type.GetMethod("Method1")!;
        var source = method.GetParameters()[0];

        options = EasyParameter.Empty;
        name = source.EasyName(options); Assert.Equal("items", name);

        options = EasyParameter.Default;
        name = source.EasyName(options); Assert.Equal("params string[]?", name);

        options.TypeOptions = options.TypeOptions! with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal("params string[]?", name);

        options = EasyParameter.Full;
        name = source.EasyName(options);
        Assert.Equal("params System.String[]? items", name);
    }

    //[Enforced]
    [Fact]
    public static void Test_Params_ReferenceType_ElementNullabilityWrapped()
    {
        EasyParameter options;
        string name;
        var type = typeof(IFace1b);
        var method = type.GetMethod("Method2")!;
        var source = method.GetParameters()[0];

        options = EasyParameter.Empty;
        name = source.EasyName(options); Assert.Equal("items", name);

        options = EasyParameter.Default;
        name = source.EasyName(options); Assert.Equal("params string?[]?", name);

        options.TypeOptions = options.TypeOptions! with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal("params string?[]?", name);

        var ns = NSPACE().RemoveLast(".Tests");
        options = EasyParameter.Full;
        name = source.EasyName(options);
        Assert.Equal($"params {ns}.IsNullable<System.String>[]? items", name);
    }

    //[Enforced]
    [Fact]
    public static void Test_Params_ReferenceType_ElementNullabilityDecorated_Lost()
    {
        EasyParameter options;
        string name;
        var type = typeof(IFace1b);
        var method = type.GetMethod("Method3")!;
        var source = method.GetParameters()[0];

        options = EasyParameter.Empty;
        name = source.EasyName(options); Assert.Equal("items", name);

        options = EasyParameter.Default;
        name = source.EasyName(options); Assert.Equal("params string[]?", name);

        options.TypeOptions = options.TypeOptions! with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal("params string[]?", name);

        options = EasyParameter.Full;
        name = source.EasyName(options);
        Assert.Equal("params System.String[]? items", name);
    }

    // ----------------------------------------------------

    interface IFace2 { void Method(scoped Span<int> items); }

    //[Enforced]
    [Fact]
    public static void Test_Scoped()
    {
        EasyParameter options;
        string name;
        var type = typeof(IFace2);
        var method = type.GetMethod("Method")!;
        var source = method.GetParameters()[0];

        options = EasyParameter.Empty;
        name = source.EasyName(options); Assert.Equal("items", name);

        options = EasyParameter.Default;
        name = source.EasyName(options); Assert.Equal("scoped Span<int>", name);

        options.TypeOptions = options.TypeOptions! with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal("scoped System.Span<int>", name);

        options = EasyParameter.Full;
        name = source.EasyName(options);
        Assert.Equal("scoped System.Span<System.Int32> items", name);
    }
}