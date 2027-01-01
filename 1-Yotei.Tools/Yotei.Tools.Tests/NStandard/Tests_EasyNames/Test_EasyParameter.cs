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

        var tpoptions = EasyType.Default with { NamespaceStyle = EasyNamespace.Chain };
        options = EasyParameter.Default with { TypeOptions = tpoptions };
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

        var tpoptions = EasyType.Default with { NamespaceStyle = EasyNamespace.Chain };
        options = EasyParameter.Default with { TypeOptions = tpoptions };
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

        var tpoptions = EasyType.Default with { NamespaceStyle = EasyNamespace.Chain };
        options = EasyParameter.Default with { TypeOptions = tpoptions };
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

        var tpoptions = EasyType.Default with { NamespaceStyle = EasyNamespace.Chain };
        options = EasyParameter.Default with { TypeOptions = tpoptions };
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

        var tpoptions = EasyType.Default with { NamespaceStyle = EasyNamespace.Chain };
        options = EasyParameter.Default with { TypeOptions = tpoptions };
        name = source.EasyName(options); Assert.Equal("scoped System.Span<int>", name);

        options = EasyParameter.Full;
        name = source.EasyName(options);
        Assert.Equal("scoped System.Span<System.Int32> items", name);
    }

    // ----------------------------------------------------

    interface IFace3 { void Method(byte one, out int? two, in string? three); }

    //[Enforced]
    [Fact]
    public static void Test_InOut()
    {
        EasyMethod options = EasyMethod.Empty;
        string name;
        var type = typeof(IFace3);
        var source = type.GetMethod("Method")!;

        //options = options with { ParameterOptions = EasyParameter.Empty };
        //name = source.EasyName(options); Assert.Equal("Method(one, two, three)", name);

        options = options with { ParameterOptions = EasyParameter.Default };
        name = source.EasyName(options); Assert.Equal("Method(byte, out int?, in string?)", name);

        options = options with { ParameterOptions = EasyParameter.Full };
        name = source.EasyName(options);
        Assert.Equal(
            "Method(System.Byte one, out System.Nullable<System.Int32> two, in System.String? three)",
            name);
    }

    // ----------------------------------------------------

    interface IFace4 { void Method(ref int? one, ref string? two, ref readonly long? three); }

    //[Enforced]
    [Fact]
    public static void Test_Ref()
    {
        EasyMethod options = EasyMethod.Empty;
        string name;
        var type = typeof(IFace4);
        var source = type.GetMethod("Method")!;

        options = options with { ParameterOptions = EasyParameter.Empty };
        name = source.EasyName(options);
        Assert.Equal("Method(one, two, three)", name);

        options = options with { ParameterOptions = EasyParameter.Default };
        name = source.EasyName(options);
        Assert.Equal("Method(ref int?, ref string?, ref readonly long?)", name);

        options = options with { ParameterOptions = EasyParameter.Full };
        name = source.EasyName(options);
        Assert.Equal(
            "Method(ref System.Nullable<System.Int32> one, " +
            "ref System.String? two, ref readonly System.Nullable<System.Int64> three)",
            name);
    }

    // ----------------------------------------------------

    //[Enforced]
    [Fact]
    public static void Test_This()
    {
        EasyMethod options = EasyMethod.Empty;
        string name;
        var type = typeof(STypeA);
        var source = type.GetMethod("Method1")!;

        options = options with { ParameterOptions = EasyParameter.Empty };
        name = source.EasyName(options);
        Assert.Equal("Method1(item)", name);

        options = options with { ParameterOptions = EasyParameter.Default };
        name = source.EasyName(options);
        Assert.Equal("Method1(this DateTime)", name);

        options = options with { ParameterOptions = EasyParameter.Full };
        name = source.EasyName(options); Assert.Equal("Method1(this System.DateTime item)", name);
    }

    //[Enforced]
    [Fact]
    public static void Test_NotThis()
    {
        EasyMethod options = EasyMethod.Empty;
        string name;
        var type = typeof(STypeA);
        var source = type.GetMethod("Method2")!;

        options = options with { ParameterOptions = EasyParameter.Empty };
        name = source.EasyName(options);
        Assert.Equal("Method2(item)", name);

        options = options with { ParameterOptions = EasyParameter.Default };
        name = source.EasyName(options);
        Assert.Equal("Method2(DateTime)", name);

        options = options with { ParameterOptions = EasyParameter.Full };
        name = source.EasyName(options); Assert.Equal("Method2(System.DateTime item)", name);
    }
}

// ========================================================
/// <summary>
/// Used in <see cref="Test_EasyParameter.Test_This"/> and related.
/// </summary>
public static class STypeA
{
    public static void Method1(this DateTime item) { }
    public static void Method2(DateTime item) { }
}