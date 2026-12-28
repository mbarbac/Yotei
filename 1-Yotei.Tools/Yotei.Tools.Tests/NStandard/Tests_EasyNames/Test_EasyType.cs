#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public class Test_EasyType
{
    public static string TESTS() => typeof(Test_EasyType).Name;
    public static string NSPACE() => typeof(Test_EasyType).Namespace!;
    public static string PREFIX() => $"{NSPACE()}.{TESTS()}";

    // ----------------------------------------------------

    [Fact]
    public static void Test_With_Self_Referencing()
    {
        // Using the fact that 'usePlaceHolder' is 'false' by default...
        EasyType source, result;

        source = EasyType.Empty;
        result = source.With(usePlaceHolder: true);
        Assert.True(result.UsePlaceHolder);
        Assert.Null(result.TypeArgumentsOptions);

        source = EasyType.Default;
        result = source.With(usePlaceHolder: true);
        Assert.True(result.UsePlaceHolder);
        Assert.True(result.TypeArgumentsOptions!.UsePlaceHolder);

        source = EasyType.Full;
        result = source.With(usePlaceHolder: true);
        Assert.True(result.UsePlaceHolder);
        Assert.True(result.TypeArgumentsOptions!.UsePlaceHolder);
    }

    [Fact]
    public static void Test_With_Custom_Recursive()
    {
        // Using the fact that 'usePlaceHolder' is 'false' by default...
        EasyType source, result;

        source = EasyType.Empty with { TypeArgumentsOptions = EasyType.Empty };
        result = source.With(usePlaceHolder: true);
        Assert.True(result.UsePlaceHolder);
        Assert.True(result.TypeArgumentsOptions!.UsePlaceHolder);

        source = EasyType.Default with { TypeArgumentsOptions = EasyType.Full };
        result = source.With(usePlaceHolder: true);
        Assert.True(result.UsePlaceHolder);
        Assert.True(result.TypeArgumentsOptions!.UsePlaceHolder);
    }
    
    // ----------------------------------------------------

    [Fact]
    public static void Test_SpecialName_ValueType()
    {
        var source = typeof(int);
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("Int32", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("int", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal("public struct System.Int32", name);
    }

    [Fact]
    public static void Test_SpecialName_ValueType_Annotated()
    {
        var source = typeof(int?);
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("Nullable", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("int?", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal("public struct System.Nullable<System.Int32>", name);
    }
    
    // ----------------------------------------------------

    [Fact]
    public static void Test_SpecialName_ReferenceType()
    {
        var source = typeof(string);
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("String", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("string", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal("public sealed class System.String", name);
    }

    [Fact]
    public static void Test_SpecialName_ReferenceType_Annotated()
    {
        // 'typeof(string?)' produces error CS8639: 'typeof operator cannot be used on a nullable
        // reference type'. This is one of the use cases the workaround types were created for.

        var source = typeof(IsNullable<string>);
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("IsNullable", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("string?", name);

        var ns = typeof(Test_EasyType).Namespace!.RemoveLast(".Tests");
        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal($"public sealed class {ns}.IsNullable<System.String>", name);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_ValueType()
    {
        var source = typeof(DateTime);
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("DateTime", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("DateTime", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal("public struct System.DateTime", name);
    }

    [Fact]
    public static void Test_ValueType_Annotated()
    {
        var source = typeof(DateTime?);
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("Nullable", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("DateTime?", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal("public struct System.Nullable<System.DateTime>", name);
    }

    // ----------------------------------------------------

    // 'IFace<T?>' produces error CS1003: 'syntax error'.
    // 'interface IFace2<IsNullable<T>>' also produces CS1003 plus a lot other ones.
    // This are one of the use cases the workaround types were created for.

    interface IFace1<[IsNullable] T> { }

    [Fact]
    public static void Test_GenericArgument_Unbound()
    {
        var source = typeof(IFace1<>);
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("IFace1", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("IFace1<T?>", name);

        options = EasyType.Default with
        { TypeArgumentsOptions = options.TypeArgumentsOptions! with { UsePlaceHolder = true } };
        name = source.EasyName(options); Assert.Equal("IFace1<>", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal($"private interface {PREFIX()}.IFace1<T?>", name);

        options = EasyType.Full with { TypeArgumentsOptions = null };
        name = source.EasyName(options);
        Assert.Equal($"private interface {PREFIX()}.IFace1", name);
    }
}