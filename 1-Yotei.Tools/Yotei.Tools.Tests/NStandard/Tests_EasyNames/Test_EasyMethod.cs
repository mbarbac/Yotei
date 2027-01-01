#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public class Test_EasyMethod
{
    public static string TESTS() => typeof(Test_EasyMethod).Name;
    public static string NSPACE() => typeof(Test_EasyMethod).Namespace!;
    public static string PREFIX() => $"{NSPACE()}.{TESTS()}";

    // ----------------------------------------------------

    interface IFace1 { void Method(int? one); }

    //[Enforced]
    [Fact]
    public static void Test_Returns_Void()
    {
        EasyMethod options;
        string name;
        var type = typeof(IFace1);
        var source = type.GetMethod("Method")!;

        options = EasyMethod.Empty;
        name = source.EasyName(options); Assert.Equal("Method", name);

        options = EasyMethod.Default;
        name = source.EasyName(options); Assert.Equal("Method(int?)", name);

        options = options with { ParameterOptions = EasyParameter.Full };
        name = source.EasyName(options);
        Assert.Equal("Method(System.Nullable<System.Int32> one)", name);

        options = options with
        { ReturnTypeOptions = EasyType.Default, UseAccessibility = true, UseModifiers = true };
        name = source.EasyName(options);
        Assert.Equal("void Method(System.Nullable<System.Int32> one)", name);

        options = EasyMethod.Full;
        name = source.EasyName(options);
        Assert.Equal(
            $"System.Void {PREFIX()}.IFace1.Method(System.Nullable<System.Int32> one)",
            name);
    }

    // ----------------------------------------------------

    interface IFace2 { int? Method(int one); }

    //[Enforced]
    [Fact]
    public static void Test_Returns_ValueType()
    {
        EasyMethod options;
        string name;
        var type = typeof(IFace2);
        var source = type.GetMethod("Method")!;

        options = EasyMethod.Empty;
        name = source.EasyName(options); Assert.Equal("Method", name);

        options = EasyMethod.Default;
        name = source.EasyName(options); Assert.Equal("Method(int)", name);

        options = options with { ParameterOptions = EasyParameter.Full };
        name = source.EasyName(options);
        Assert.Equal("Method(System.Int32 one)", name);

        options = options with
        { ReturnTypeOptions = EasyType.Default, UseAccessibility = true, UseModifiers = true };
        name = source.EasyName(options);
        Assert.Equal("int? Method(System.Int32 one)", name);

        options = EasyMethod.Full;
        name = source.EasyName(options);
        Assert.Equal(
            $"System.Nullable<System.Int32> {PREFIX()}.IFace2.Method(System.Int32 one)",
            name);
    }

    // ----------------------------------------------------

    interface IFace3a { string? Method(int one); }

    //[Enforced]
    [Fact]
    public static void Test_Returns_ReferenceType_NullabilityLost()
    {
        EasyMethod options;
        string name;
        var type = typeof(IFace3a);
        var source = type.GetMethod("Method")!;

        options = EasyMethod.Empty;
        name = source.EasyName(options); Assert.Equal("Method", name);

        options = EasyMethod.Default;
        name = source.EasyName(options); Assert.Equal("Method(int)", name);

        options = options with { ParameterOptions = EasyParameter.Full };
        name = source.EasyName(options);
        Assert.Equal("Method(System.Int32 one)", name);

        options = options with
        { ReturnTypeOptions = EasyType.Default, UseAccessibility = true, UseModifiers = true };
        name = source.EasyName(options);
        Assert.Equal("string Method(System.Int32 one)", name);

        options = EasyMethod.Full;
        name = source.EasyName(options);
        Assert.Equal(
            $"System.String {PREFIX()}.IFace3a.Method(System.Int32 one)",
            name);
    }

    // ----------------------------------------------------

    interface IFace3b { IsNullable<string?> Method(int one); }

    //[Enforced]
    [Fact]
    public static void Test_Returns_ReferenceType_NullabilityWrapped()
    {
        EasyMethod options;
        string name;
        var type = typeof(IFace3b);
        var source = type.GetMethod("Method")!;

        options = EasyMethod.Empty;
        name = source.EasyName(options); Assert.Equal("Method", name);

        options = EasyMethod.Default;
        name = source.EasyName(options); Assert.Equal("Method(int)", name);

        options = options with { ParameterOptions = EasyParameter.Full };
        name = source.EasyName(options);
        Assert.Equal("Method(System.Int32 one)", name);

        options = options with
        { ReturnTypeOptions = EasyType.Default, UseAccessibility = true, UseModifiers = true };
        name = source.EasyName(options);
        Assert.Equal("string? Method(System.Int32 one)", name);

        var ns = NSPACE().RemoveLast(".Tests");
        options = EasyMethod.Full;
        name = source.EasyName(options);
        Assert.Equal(
            $"{ns}.IsNullable<System.String> {PREFIX()}.IFace3b.Method(System.Int32 one)",
            name);
    }

    // ----------------------------------------------------

    interface IFace3c { [IsNullable] string? Method(int one); }

    //[Enforced]
    [Fact]
    public static void Test_Returns_ReferenceType_NullabilityAttribute()
    {
        EasyMethod options;
        string name;
        var type = typeof(IFace3c);
        var source = type.GetMethod("Method")!;

        options = EasyMethod.Empty;
        name = source.EasyName(options); Assert.Equal("Method", name);

        options = EasyMethod.Default;
        name = source.EasyName(options); Assert.Equal("Method(int)", name);

        options = options with { ParameterOptions = EasyParameter.Full };
        name = source.EasyName(options);
        Assert.Equal("Method(System.Int32 one)", name);

        options = options with
        { ReturnTypeOptions = EasyType.Default, UseAccessibility = true, UseModifiers = true };
        name = source.EasyName(options);
        Assert.Equal("string? Method(System.Int32 one)", name);

        options = EasyMethod.Full;
        name = source.EasyName(options);
        Assert.Equal(
            $"System.String? {PREFIX()}.IFace3c.Method(System.Int32 one)",
            name);
    }

    // ----------------------------------------------------

    class RType4a
    {
        static int? RetValue;
        public static ref int? Method1(byte one) => ref RetValue;
        public static ref readonly int? Method2(byte one) => ref RetValue;
    }

    //[Enforced]
    [Fact]
    public static void Test_Returns_ByRef_ValueType()
    {
        EasyMethod options;
        string name;
        var type = typeof(RType4a);
        var source = type.GetMethod("Method1")!;

        options = EasyMethod.Empty;
        name = source.EasyName(options); Assert.Equal("Method1", name);

        options = EasyMethod.Default;
        name = source.EasyName(options); Assert.Equal("Method1(byte)", name);

        options = options with { ParameterOptions = EasyParameter.Full };
        name = source.EasyName(options);
        Assert.Equal("Method1(System.Byte one)", name);

        options = options with
        { ReturnTypeOptions = EasyType.Default, UseAccessibility = true, UseModifiers = true };
        name = source.EasyName(options);
        Assert.Equal("public static ref int? Method1(System.Byte one)", name);

        options = EasyMethod.Full;
        name = source.EasyName(options);
        Assert.Equal(
            $"public static ref System.Nullable<System.Int32> {PREFIX()}.RType4a.Method1(System.Byte one)",
            name);
    }
}