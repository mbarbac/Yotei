#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public class Test_EasyType
{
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
        Assert.Null(result.TypeArgumentsOptions);
    }
}