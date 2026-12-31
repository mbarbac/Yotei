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
}