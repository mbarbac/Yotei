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

        var ns = NSPACE().RemoveLast(".Tests");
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

    [Fact]
    public static void Test_GenericArgument_BoundTo_Nullable_ValueType()
    {
        var source = typeof(IFace1<int?>);
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("IFace1", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("IFace1<int?>", name);

        options = EasyType.Default with
        { TypeArgumentsOptions = options.TypeArgumentsOptions! with { UsePlaceHolder = true } };
        name = source.EasyName(options); Assert.Equal("IFace1<>", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal(
            $"private interface {PREFIX()}.IFace1<System.Nullable<System.Int32>>",
            name);

        options = EasyType.Full with { TypeArgumentsOptions = null };
        name = source.EasyName(options);
        Assert.Equal($"private interface {PREFIX()}.IFace1", name);
    }

    [Fact]
    public static void Test_GenericArgument_BoundTo_Nullable_ReferenceType_NullabilityLost()
    {
        var source = typeof(IFace1<string?>);
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("IFace1", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("IFace1<string>", name);

        options = EasyType.Default with
        { TypeArgumentsOptions = options.TypeArgumentsOptions! with { UsePlaceHolder = true } };
        name = source.EasyName(options); Assert.Equal("IFace1<>", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal($"private interface {PREFIX()}.IFace1<System.String>", name);

        options = EasyType.Full with { TypeArgumentsOptions = null };
        name = source.EasyName(options);
        Assert.Equal($"private interface {PREFIX()}.IFace1", name);
    }

    [Fact]
    public static void Test_GenericArgument_BoundTo_Nullable_ReferenceType_Wrapped()
    {
        // 'IFace1<[IsNullable] string>' produces error CS1031: 'type expected'.

        var source = typeof(IFace1<IsNullable<string>>);
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("IFace1", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("IFace1<string?>", name);

        options = EasyType.Default with
        { TypeArgumentsOptions = options.TypeArgumentsOptions! with { UsePlaceHolder = true } };
        name = source.EasyName(options); Assert.Equal("IFace1<>", name);

        var ns = NSPACE().RemoveLast(".Tests");
        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal(
            $"private interface {PREFIX()}.IFace1<{ns}.IsNullable<System.String>>",
            name);

        options = EasyType.Full with { TypeArgumentsOptions = null };
        name = source.EasyName(options);
        Assert.Equal($"private interface {PREFIX()}.IFace1", name);
    }

    // ----------------------------------------------------

    interface IFace2<[IsNullable] T> { void MyMethod(Predicate<T?> _); }

    [Fact]
    public static void Test_GenericParameter_Unbound()
    {
        var type = typeof(IFace2<>);
        var method = type.GetMethod("MyMethod")!;
        var source = method.GetParameters()[0].ParameterType;
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("Predicate", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("Predicate<T?>", name);

        options = EasyType.Default with
        { TypeArgumentsOptions = options.TypeArgumentsOptions! with { UsePlaceHolder = true } };
        name = source.EasyName(options); Assert.Equal("Predicate<>", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal($"public sealed Delegate System.Predicate<T?>", name);

        options = EasyType.Full with { TypeArgumentsOptions = null };
        name = source.EasyName(options);
        Assert.Equal($"public sealed Delegate System.Predicate", name);
    }

    [Fact]
    public static void Test_GenericParameter_BoundTo_Nullable_ValueType()
    {
        var type = typeof(IFace2<int?>);
        var method = type.GetMethod("MyMethod")!;
        var source = method.GetParameters()[0].ParameterType;
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("Predicate", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("Predicate<int?>", name);

        options = EasyType.Default with
        { TypeArgumentsOptions = options.TypeArgumentsOptions! with { UsePlaceHolder = true } };
        name = source.EasyName(options); Assert.Equal("Predicate<>", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal(
            $"public sealed Delegate System.Predicate<System.Nullable<System.Int32>>",
            name);

        options = EasyType.Full with { TypeArgumentsOptions = null };
        name = source.EasyName(options);
        Assert.Equal($"public sealed Delegate System.Predicate", name);
    }

    [Fact]
    public static void Test_GenericParameter_BoundTo_Nullable_ReferenceType_NullabilityLost()
    {
        var type = typeof(IFace2<string?>);
        var method = type.GetMethod("MyMethod")!;
        var source = method.GetParameters()[0].ParameterType;
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("Predicate", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("Predicate<string>", name);

        options = EasyType.Default with
        { TypeArgumentsOptions = options.TypeArgumentsOptions! with { UsePlaceHolder = true } };
        name = source.EasyName(options); Assert.Equal("Predicate<>", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal($"public sealed Delegate System.Predicate<System.String>", name);

        options = EasyType.Full with { TypeArgumentsOptions = null };
        name = source.EasyName(options);
        Assert.Equal($"public sealed Delegate System.Predicate", name);
    }

    [Fact]
    public static void Test_GenericParameter_BoundTo_Nullable_ReferenceType_NullabilityLost_Wrapped()
    {
        var type = typeof(IFace2<IsNullable<string?>>);
        var method = type.GetMethod("MyMethod")!;
        var source = method.GetParameters()[0].ParameterType;
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("Predicate", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("Predicate<string?>", name);

        options = EasyType.Default with
        { TypeArgumentsOptions = options.TypeArgumentsOptions! with { UsePlaceHolder = true } };
        name = source.EasyName(options); Assert.Equal("Predicate<>", name);

        var ns = NSPACE().RemoveLast(".Tests");
        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal(
            $"public sealed Delegate System.Predicate<{ns}.IsNullable<System.String>>",
            name);

        options = EasyType.Full with { TypeArgumentsOptions = null };
        name = source.EasyName(options);
        Assert.Equal($"public sealed Delegate System.Predicate", name);
    }

    // ----------------------------------------------------

    interface IFace3a<[IsNullable] T> { }
    interface IFace3b<T> : IFace3a<T?> { }

    [Fact]
    public static void Test_FromParent_Unbound_NullabilityLost()
    {
        var type = typeof(IFace3b<>);
        var source = type.GetInterface("IFace3a`1")!;
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("IFace3a", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("IFace3a<T>", name);

        options = EasyType.Default with
        { TypeArgumentsOptions = options.TypeArgumentsOptions! with { UsePlaceHolder = true } };
        name = source.EasyName(options); Assert.Equal("IFace3a<>", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal($"private interface {PREFIX()}.IFace3a<T>", name);

        options = EasyType.Full with { TypeArgumentsOptions = null };
        name = source.EasyName(options);
        Assert.Equal($"private interface {PREFIX()}.IFace3a", name);
    }

    // ----------------------------------------------------

    interface IFace3c<T> : IFace3a<IsNullable<T>> { }

    [Fact]
    public static void Test_FromParent_Unbound_Wrapped()
    {
        var type = typeof(IFace3c<>);
        var source = type.GetInterface("IFace3a`1")!;
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("IFace3a", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("IFace3a<T?>", name);

        options = EasyType.Default with
        { TypeArgumentsOptions = options.TypeArgumentsOptions! with { UsePlaceHolder = true } };
        name = source.EasyName(options); Assert.Equal("IFace3a<>", name);

        var ns = NSPACE().RemoveLast(".Tests");
        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal($"private interface {PREFIX()}.IFace3a<{ns}.IsNullable<T>>", name);

        options = EasyType.Full with { TypeArgumentsOptions = null };
        name = source.EasyName(options);
        Assert.Equal($"private interface {PREFIX()}.IFace3a", name);
    }

    [Fact]
    public static void Test_FromParent_Unbound_Wrapped_ValueType()
    {
        var type = typeof(IFace3c<int?>);
        var source = type.GetInterface("IFace3a`1")!;
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("IFace3a", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("IFace3a<int?>", name);

        options = EasyType.Default with
        { TypeArgumentsOptions = options.TypeArgumentsOptions! with { UsePlaceHolder = true } };
        name = source.EasyName(options); Assert.Equal("IFace3a<>", name);

        var ns = NSPACE().RemoveLast(".Tests");
        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal(
            $"private interface {PREFIX()}.IFace3a<{ns}.IsNullable<System.Nullable<System.Int32>>>",
            name);

        options = EasyType.Full with { TypeArgumentsOptions = null };
        name = source.EasyName(options);
        Assert.Equal($"private interface {PREFIX()}.IFace3a", name);
    }

    [Fact]
    public static void Test_FromParent_BoundTo_Nullable_ReferenceType()
    {
        var type = typeof(IFace3c<string?>);
        var source = type.GetInterface("IFace3a`1")!;
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("IFace3a", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("IFace3a<string?>", name);

        options = EasyType.Default with
        { TypeArgumentsOptions = options.TypeArgumentsOptions! with { UsePlaceHolder = true } };
        name = source.EasyName(options); Assert.Equal("IFace3a<>", name);

        var ns = NSPACE().RemoveLast(".Tests");
        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal(
            $"private interface {PREFIX()}.IFace3a<{ns}.IsNullable<System.String>>",
            name);

        options = EasyType.Full with { TypeArgumentsOptions = null };
        name = source.EasyName(options);
        Assert.Equal($"private interface {PREFIX()}.IFace3a", name);
    }

    // ----------------------------------------------------

    // Nested interfaces are public by default...
    interface IFace4a<K, T> { interface IFace4b<R> { interface IFace4c<S, V> { } } }

    [Fact]
    public static void Test_Nested_Unbound()
    {
        var source = typeof(IFace4a<,>.IFace4b<>.IFace4c<,>);
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("IFace4c", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("IFace4c<S, V>", name);

        options = EasyType.Default with { UseHost = true };
        name = source.EasyName(options);
        Assert.Equal($"{TESTS()}.IFace4a<K, T>.IFace4b<R>.IFace4c<S, V>", name);

        options = EasyType.Default with
        { TypeArgumentsOptions = options.TypeArgumentsOptions! with { UsePlaceHolder = true } };
        name = source.EasyName(options); Assert.Equal("IFace4c<,>", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal($"public interface {PREFIX()}.IFace4a<K, T>.IFace4b<R>.IFace4c<S, V>", name);

        options = EasyType.Full with { TypeArgumentsOptions = null };
        name = source.EasyName(options);
        Assert.Equal($"public interface {PREFIX()}.IFace4a.IFace4b.IFace4c", name);
    }

    [Fact]
    public static void Test_Nested_BoundTo_Nullable_LostOnReferenceType()
    {
        var source = typeof(IFace4a<byte?, short?>.IFace4b<int?>.IFace4c<long?, string?>);
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("IFace4c", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("IFace4c<long?, string>", name);

        options = EasyType.Default with { UseHost = true };
        name = source.EasyName(options);
        Assert.Equal($"{TESTS()}.IFace4a<byte?, short?>.IFace4b<int?>.IFace4c<long?, string>", name);

        options = EasyType.Default with
        { TypeArgumentsOptions = options.TypeArgumentsOptions! with { UsePlaceHolder = true } };
        name = source.EasyName(options); Assert.Equal("IFace4c<,>", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal(
            $"public interface {PREFIX()}." +
            $"IFace4a<System.Nullable<System.Byte>, System.Nullable<System.Int16>>." +
            $"IFace4b<System.Nullable<System.Int32>>." +
            $"IFace4c<System.Nullable<System.Int64>, System.String>",
            name);

        options = EasyType.Full with { TypeArgumentsOptions = null };
        name = source.EasyName(options);
        Assert.Equal($"public interface {PREFIX()}.IFace4a.IFace4b.IFace4c", name);
    }

    [Fact]
    public static void Test_Nested_BoundTo_Nullable_WrappedReferenceType()
    {
        var source = typeof(IFace4a<byte?, short?>.IFace4b<int?>.IFace4c<long?, IsNullable<string>>);
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("IFace4c", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("IFace4c<long?, string?>", name);

        options = EasyType.Default with { UseHost = true };
        name = source.EasyName(options);
        Assert.Equal(
            $"{TESTS()}.IFace4a<byte?, short?>.IFace4b<int?>.IFace4c<long?, string?>",
            name);

        options = EasyType.Default with
        { TypeArgumentsOptions = options.TypeArgumentsOptions! with { UsePlaceHolder = true } };
        name = source.EasyName(options); Assert.Equal("IFace4c<,>", name);

        var ns = NSPACE().RemoveLast(".Tests");
        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal(
            $"public interface {PREFIX()}." +
            $"IFace4a<System.Nullable<System.Byte>, System.Nullable<System.Int16>>." +
            $"IFace4b<System.Nullable<System.Int32>>." +
            $"IFace4c<System.Nullable<System.Int64>, {ns}.IsNullable<System.String>>",
            name);

        options = EasyType.Full with { TypeArgumentsOptions = null };
        name = source.EasyName(options);
        Assert.Equal($"public interface {PREFIX()}.IFace4a.IFace4b.IFace4c", name);
    }

    // ----------------------------------------------------

    interface IFace5a<K, T> { interface IFace5b<R> { interface IFace5c<[IsNullable] S, [IsNullable] V> { } } }

    [Fact]
    public static void Test_NestedWithAttribute_Unbound()
    {
        var source = typeof(IFace5a<,>.IFace5b<>.IFace5c<,>);
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("IFace5c", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("IFace5c<S?, V?>", name);

        options = EasyType.Default with { UseHost = true };
        name = source.EasyName(options);
        Assert.Equal($"{TESTS()}.IFace5a<K, T>.IFace5b<R>.IFace5c<S?, V?>", name);

        options = EasyType.Default with
        { TypeArgumentsOptions = options.TypeArgumentsOptions! with { UsePlaceHolder = true } };
        name = source.EasyName(options); Assert.Equal("IFace5c<,>", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal($"public interface {PREFIX()}.IFace5a<K, T>.IFace5b<R>.IFace5c<S?, V?>", name);

        options = EasyType.Full with { TypeArgumentsOptions = null };
        name = source.EasyName(options);
        Assert.Equal($"public interface {PREFIX()}.IFace5a.IFace5b.IFace5c", name);
    }

    [Fact]
    public static void Test_NestedWithAttribute_BoundTo_Nullable_LostOnReferenceType()

    {
        var source = typeof(IFace5a<byte?, short?>.IFace5b<int?>.IFace5c<long?, string?>);
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("IFace5c", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("IFace5c<long?, string>", name);

        options = EasyType.Default with { UseHost = true };
        name = source.EasyName(options);
        Assert.Equal(
            $"{TESTS()}.IFace5a<byte?, short?>.IFace5b<int?>.IFace5c<long?, string>",
            name);

        options = EasyType.Default with
        { TypeArgumentsOptions = options.TypeArgumentsOptions! with { UsePlaceHolder = true } };
        name = source.EasyName(options); Assert.Equal("IFace5c<,>", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal(
            $"public interface {PREFIX()}." +
            $"IFace5a<System.Nullable<System.Byte>, System.Nullable<System.Int16>>." +
            $"IFace5b<System.Nullable<System.Int32>>." +
            $"IFace5c<System.Nullable<System.Int64>, System.String>",
            name);

        options = EasyType.Full with { TypeArgumentsOptions = null };
        name = source.EasyName(options);
        Assert.Equal($"public interface {PREFIX()}.IFace5a.IFace5b.IFace5c", name);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Core_Attribute()
    {
        var source = typeof(Attribute);
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("Attribute", name);

        options = EasyType.Default;
        Assert.True(options.RemoveAttributeSuffix);
        name = source.EasyName(options); Assert.Equal("Attribute", name);

        options = EasyType.Full;
        Assert.False(options.RemoveAttributeSuffix);
        name = source.EasyName(options);
        Assert.Equal("public abstract class System.Attribute", name);
    }

    [Fact]
    public static void Test_Custom_Attribute()
    {
        var source = typeof(IsNullableAttribute);
        var options = EasyType.Empty;
        var name = source.EasyName(options); Assert.Equal("IsNullableAttribute", name);

        options = EasyType.Default;
        Assert.True(options.RemoveAttributeSuffix);
        name = source.EasyName(options); Assert.Equal("IsNullable", name);

        var ns = NSPACE().RemoveLast(".Tests");
        options = EasyType.Full;
        Assert.False(options.RemoveAttributeSuffix);
        name = source.EasyName(options);
        Assert.Equal($"public sealed class {ns}.IsNullableAttribute", name);
    }

    // ----------------------------------------------------

    [Fact]
    public static void Test_Global_Namespace()
    {
        var ns = NSPACE().RemoveLast(".Tests");
        var source = typeof(IsNullableAttribute);
        var options = EasyType.Empty with { NamespaceStyle = EasyNamespace.UseGlobal };
        var name = source.EasyName(options);
        Assert.Equal($"global::{ns}.IsNullableAttribute", name);

        options = EasyType.Default with { NamespaceStyle = EasyNamespace.UseGlobal };
        name = source.EasyName(options);
        Assert.Equal($"global::{ns}.IsNullable", name);

        options = EasyType.Full with { NamespaceStyle = EasyNamespace.UseGlobal };
        name = source.EasyName(options);
        Assert.Equal($"public sealed class global::{ns}.IsNullableAttribute", name);
    }

    // ----------------------------------------------------

    [SuppressMessage("", "IDE0079")]
    [SuppressMessage("", "CA1822")]
    class RType9a<T>
    {
        public int?[]? Foo1() => throw null!;
        public IsNullable<IsNullable<int>[]>? Foo2() => throw null!;
        [IsNullable] public int?[]? Foo3() => throw null!;
    }

    //[Enforced]
    [Fact]
    public static void Test_Array_ValueType_ArrayNullability_Lost()
    {
        EasyType options;
        string name;
        var type = typeof(RType9a<>);
        var method = type.GetMethod("Foo1")!;
        var source = method.ReturnType;

        options = EasyType.Empty;
        name = source.EasyName(options); Assert.Equal("Nullable[]", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("int?[]", name);

        options = options with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal("int?[]", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal("public sealed class System.Nullable<System.Int32>[]", name);
    }

    //[Enforced]
    [Fact]
    public static void Test_Array_ValueType_ArrayNullability_Wrapped()
    {
        EasyType options;
        string name;
        var type = typeof(RType9a<>);
        var method = type.GetMethod("Foo2")!;
        var source = method.ReturnType;

        options = EasyType.Empty;
        name = source.EasyName(options); Assert.Equal("IsNullable", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("int?[]?", name);

        options = options with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal("int?[]?", name);

        var ns = NSPACE().RemoveLast(".Tests");
        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal(
            $"public sealed class {ns}.IsNullable<{ns}.IsNullable<System.Int32>[]>",
            name);
    }

    //[Enforced]
    [Fact]
    public static void Test_Array_ValueType_ArrayNullability_Decorated_LostOnReturnType()
    {
        EasyType options;
        string name;
        var type = typeof(RType9a<>);
        var method = type.GetMethod("Foo3")!;
        var source = method.ReturnType;

        // Syntax suggests that the return type is the decorated element, but in reality is the
        // method the one decorated.

        options = EasyType.Empty;
        name = source.EasyName(options); Assert.Equal("Nullable[]", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("int?[]", name);

        options = options with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal("int?[]", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal(
            "public sealed class System.Nullable<System.Int32>[]",
            name);
    }

    // ----------------------------------------------------

    [SuppressMessage("", "IDE0079")]
    [SuppressMessage("", "CA1822")]
    class RType9b<T>
    {
        public string?[]? Foo1() => throw null!;
        public IsNullable<IsNullable<string>[]>? Foo2() => throw null!;
        [IsNullable] public IsNullable<string?>[]? Foo3() => throw null!;
    }

    //[Enforced]
    [Fact]
    public static void Test_Array_ReferenceType_ArrayAndElementNullability_Lost()
    {
        EasyType options;
        string name;
        var type = typeof(RType9b<>);
        var method = type.GetMethod("Foo1")!;
        var source = method.ReturnType;

        options = EasyType.Empty;
        name = source.EasyName(options); Assert.Equal("String[]", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("string[]", name);

        options = options with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal("string[]", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal("public sealed class System.String[]", name);
    }

    //[Enforced]
    [Fact]
    public static void Test_Array_ReferenceType_ArrayAndElementNullability_Wrapped()
    {
        EasyType options;
        string name;
        var type = typeof(RType9b<>);
        var method = type.GetMethod("Foo2")!;
        var source = method.ReturnType;

        options = EasyType.Empty;
        name = source.EasyName(options); Assert.Equal("IsNullable", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("string?[]?", name);

        options = options with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal("string?[]?", name);

        var ns = NSPACE().RemoveLast(".Tests");
        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal(
            $"public sealed class {ns}.IsNullable<{ns}.IsNullable<System.String>[]>",
            name);
    }

    //[Enforced]
    [Fact]
    public static void Test_Array_ReferenceType_ArrayAndElementNullability_Decorated_LostOnReturnType()
    {
        EasyType options;
        string name;
        var type = typeof(RType9b<>);
        var method = type.GetMethod("Foo3")!;
        var source = method.ReturnType;

        // Syntax suggests that the return type is the decorated element, but in reality is the
        // method the one decorated.

        options = EasyType.Empty;
        name = source.EasyName(options); Assert.Equal("IsNullable[]", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("string?[]", name);

        options = options with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal("string?[]", name);

        var ns = NSPACE().RemoveLast(".Tests");
        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal(
            $"public sealed class {ns}.IsNullable<System.String>[]",
            name);
    }

    // ----------------------------------------------------

    [SuppressMessage("", "IDE0079")]
    [SuppressMessage("", "CA1822")]
    class RType9c<T>
    {
        public T?[]? Foo1() => throw null!;
        public IsNullable<IsNullable<T>[]>? Foo2() => throw null!;
        [IsNullable] public IsNullable<T?>[]? Foo3() => throw null!;
    }

    //[Enforced]
    [Fact]
    public static void Test_Array_GenericType_ArrayAndElementNullability_Lost()
    {
        EasyType options;
        string name;
        var type = typeof(RType9c<>);
        var method = type.GetMethod("Foo1")!;
        var source = method.ReturnType;

        options = EasyType.Empty;
        name = source.EasyName(options); Assert.Equal("T[]", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("T[]", name);

        options = options with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal("T[]", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal("public sealed class T[]", name);
    }

    //[Enforced]
    [Fact]
    public static void Test_Array_GenericType_ArrayAndElementNullability_Wrapped()
    {
        EasyType options;
        string name;
        var type = typeof(RType9c<>);
        var method = type.GetMethod("Foo2")!;
        var source = method.ReturnType;

        options = EasyType.Empty;
        name = source.EasyName(options); Assert.Equal("IsNullable", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("T?[]?", name);

        options = options with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal("T?[]?", name);

        var ns = NSPACE().RemoveLast(".Tests");
        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal($"public sealed class {ns}.IsNullable<{ns}.IsNullable<T>[]>", name);
    }

    //[Enforced]
    [Fact]
    public static void Test_Array_GenericType_ArrayNullability_Decorated_LostOnReturnType()
    {
        EasyType options;
        string name;
        var type = typeof(RType9c<>);
        var method = type.GetMethod("Foo3")!;
        var source = method.ReturnType;

        // Syntax suggests that the return type is the decorated element, but in reality is the
        // method the one decorated.

        options = EasyType.Empty;
        name = source.EasyName(options); Assert.Equal("IsNullable[]", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("T?[]", name);

        options = options with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal("T?[]", name);

        var ns = NSPACE().RemoveLast(".Tests");
        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal($"public sealed class {ns}.IsNullable<T>[]", name);
    }

    // ----------------------------------------------------

    // Sentences like 'int*?' are syntax errors.

    [SuppressMessage("", "IDE0079")]
    [SuppressMessage("", "CA1822")]
    unsafe class RType8a<T> { public int?* Foo1() => throw null!; }

    //[Enforced]
    [Fact]
    public static void Test_Pointer_ValueType()
    {
        EasyType options;
        string name;
        var type = typeof(RType8a<>);
        var method = type.GetMethod("Foo1")!;
        var source = method.ReturnType;

        options = EasyType.Empty;
        name = source.EasyName(options); Assert.Equal("Nullable*", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("int?*", name);

        options = options with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal("int?*", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal("public struct System.Nullable<System.Int32>*", name);
    }

    // ----------------------------------------------------

    // Sentences like 'string*?' are syntax errors.

    [SuppressMessage("", "IDE0079")]
    [SuppressMessage("", "CA1822")]
    unsafe class RType8b<T>
    {
        public string?* Foo1() => throw null!;
        public IsNullable<string?>* Foo2() => throw null!;
        [IsNullable] public string?* Foo3() => throw null!;
    }

    //[Enforced]
    [Fact]
    public static void Test_Pointer_ReferenceType_Nullability_Lost()
    {
        EasyType options;
        string name;
        var type = typeof(RType8b<>);
        var method = type.GetMethod("Foo1")!;
        var source = method.ReturnType;

        options = EasyType.Empty;
        name = source.EasyName(options); Assert.Equal("String*", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("string*", name);

        options = options with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal("string*", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal("public sealed class System.String*", name);
    }

    //[Enforced]
    [Fact]
    public static void Test_Pointer_ReferenceType_Nullability_Wrapped()
    {
        EasyType options;
        string name;
        var type = typeof(RType8b<>);
        var method = type.GetMethod("Foo2")!;
        var source = method.ReturnType;

        options = EasyType.Empty;
        name = source.EasyName(options); Assert.Equal("IsNullable*", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("string?*", name);

        options = options with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal("string?*", name);

        var ns = NSPACE().RemoveLast(".Tests");
        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal($"public sealed class {ns}.IsNullable<System.String>*", name);
    }

    //[Enforced]
    [Fact]
    public static void Test_Pointer_ReferenceType_Nullability_Decorated_LostOnReturnType()
    {
        EasyType options;
        string name;
        var type = typeof(RType8b<>);
        var method = type.GetMethod("Foo3")!;
        var source = method.ReturnType;

        // Syntax suggests that the return type is the decorated element, but in reality is the
        // method the one decorated.

        options = EasyType.Empty;
        name = source.EasyName(options); Assert.Equal("String*", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("string*", name);

        options = options with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal("string*", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal("public sealed class System.String*", name);
    }

    // ----------------------------------------------------

    // Sentences like 'T*?' are syntax errors.
    unsafe class RType8c<T>
    {
        public T?* Foo1() => throw null!;
        public IsNullable<T?>* Foo2() => throw null!;
    }

    //[Enforced]
    [Fact]
    public static void Test_Pointer_GenericType_Nullability_Lost()
    {
        EasyType options;
        string name;
        var type = typeof(RType8c<>);
        var method = type.GetMethod("Foo1")!;
        var source = method.ReturnType;

        options = EasyType.Empty;
        name = source.EasyName(options); Assert.Equal("T*", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("T*", name);

        options = options with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal("T*", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal("public class T*", name);
    }

    //[Enforced]
    [Fact]
    public static void Test_Pointer_GenericType_Nullability_Wrapped()
    {
        EasyType options;
        string name;
        var type = typeof(RType8c<>);
        var method = type.GetMethod("Foo2")!;
        var source = method.ReturnType;

        options = EasyType.Empty;
        name = source.EasyName(options); Assert.Equal("IsNullable*", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("T?*", name);

        options = options with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal("T?*", name);

        var ns = NSPACE().RemoveLast(".Tests");
        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal($"public sealed class {ns}.IsNullable<T>*", name);
    }

    // ----------------------------------------------------

    //[Enforced]
    [Fact]
    public static void Test_Public()
    {
        var source = typeof(Test_EasyType);
        var options = EasyType.Full;
        var name = source.EasyName(options);
        Assert.Equal($"public class {PREFIX()}", name);
    }

    // ----------------------------------------------------

    public class RType9a { }

    //[Enforced]
    [Fact]
    public static void Test_Nested_Public()
    {
        var source = typeof(RType9a);
        var options = EasyType.Full;
        var name = source.EasyName(options);
        Assert.Equal($"public class {PREFIX()}.RType9a", name);
    }

    // ----------------------------------------------------

    protected class RType9b { }

    //[Enforced]
    [Fact]
    public static void Test_Nested_Protected()
    {
        var source = typeof(RType9b);
        var options = EasyType.Full;
        var name = source.EasyName(options);
        Assert.Equal($"protected class {PREFIX()}.RType9b", name);
    }

    // ----------------------------------------------------

    protected internal class RType9c { }

    //[Enforced]
    [Fact]
    public static void Test_Nested_Protected_Internal()
    {
        var source = typeof(RType9c);
        var options = EasyType.Full;
        var name = source.EasyName(options);
        Assert.Equal($"protected internal class {PREFIX()}.RType9c", name);
    }

    // ----------------------------------------------------

    private protected class RType9d { }

    //[Enforced]
    [Fact]
    public static void Test_Nested_Private_Protected()
    {
        var source = typeof(RType9d);
        var options = EasyType.Full;
        var name = source.EasyName(options);
        Assert.Equal($"private protected class {PREFIX()}.RType9d", name);
    }

    // ----------------------------------------------------

    private class RType9e { }

    //[Enforced]
    [Fact]
    public static void Test_Nested_Private()
    {
        var source = typeof(RType9e);
        var options = EasyType.Full;
        var name = source.EasyName(options);
        Assert.Equal($"private class {PREFIX()}.RType9e", name);
    }

    // ----------------------------------------------------

    internal class RType9f { }

    //[Enforced]
    [Fact]
    public static void Test_Nested_Internal()
    {
        var source = typeof(RType9f);
        var options = EasyType.Full;
        var name = source.EasyName(options);
        Assert.Equal($"internal class {PREFIX()}.RType9f", name);
    }

    // ----------------------------------------------------

    public enum EType1 { One, Two }

    //[Enforced]
    [Fact]
    public static void Test_Enum()
    {
        EasyType options;
        string name;
        var source = typeof(EType1);

        options = EasyType.Empty;
        name = source.EasyName(options); Assert.Equal("EType1", name);

        options = EasyType.Default;
        name = source.EasyName(options); Assert.Equal("EType1", name);

        options = options with { NamespaceStyle = EasyNamespace.Chain };
        name = source.EasyName(options); Assert.Equal($"{PREFIX()}.EType1", name);

        options = EasyType.Full;
        name = source.EasyName(options);
        Assert.Equal($"public enum {PREFIX()}.EType1", name);
    }
}