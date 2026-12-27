#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static partial class EasyNameExtensions
{
    private const string ATTRIBUTE = "Attribute";
    private const string ISREADONLYATTRIBUTE = "System.Runtime.CompilerServices.IsReadOnlyAttribute";
    private const string SCOPEDREFATTRIBUTE = "System.Runtime.CompilerServices.ScopedRefAttribute";
    private const string REQUIRESLOCATIONATTRIBUTE = "System.Runtime.CompilerServices.RequiresLocationAttribute";

    // ----------------------------------------------------

    /// <summary>
    /// Returns the special name associated to the type, or <see langword="null"/> if any.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static string? ToSpecialName(this Type source) => source switch
    {
        Type t when t == typeof(void) => "void",
        Type t when t == typeof(object) => "object",
        Type t when t == typeof(string) => "string",
        Type t when t == typeof(bool) => "bool",
        Type t when t == typeof(char) => "char",
        Type t when t == typeof(byte) => "byte",
        Type t when t == typeof(sbyte) => "sbyte",
        Type t when t == typeof(short) => "short",
        Type t when t == typeof(ushort) => "ushort",
        Type t when t == typeof(int) => "int",
        Type t when t == typeof(uint) => "uint",
        Type t when t == typeof(long) => "long",
        Type t when t == typeof(ulong) => "ulong",
        Type t when t == typeof(float) => "float",
        Type t when t == typeof(double) => "double",
        Type t when t == typeof(decimal) => "decimal",
        _ => null
    };

    /// <summary>
    /// Returns the special name associated to the type, or to the underlying type is the source
    /// one is an array, a pointer, a by-ref one, or a nullable wrapper, or <see langword="null"/>
    /// if such is not a special one.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static string? ToUnderlyingSpecialName(this Type source)
    {
        if (source.IsByRef) return ToSpecialName(source.GetElementType() ?? source);
        if (source.IsArray) return ToSpecialName(source.GetElementType() ?? source);
        if (source.IsNullableWrapper()) return ToSpecialName(source.GetGenericArguments()[0]);
        return ToSpecialName(source);
    }

    // ----------------------------------------------------

    /// <summary>
    /// Determines whether the type is a CLR <see cref="Nullable{T}"/> wrapper.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsCLRNullableWrapper(this Type source) =>
        source.GetGenericArguments().Length == 1 && (
        source.Name.StartsWith("Nullable`1"));

    /// <summary>
    /// Determines whether the type is a either CLR <see cref="Nullable{T}"/> wrapper or a custom
    /// <see cref="IsNullable{T}"/> one.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsNullableWrapper(this Type source) =>
        source.GetGenericArguments().Length == 1 && (
        source.Name.StartsWith("Nullable`1") ||
        source.Name.StartsWith("IsNullable`1"));

    // ----------------------------------------------------

    /// <summary>
    /// Determines if the given attribute enables nullability in its decorated element, or not.
    /// <para>
    /// FOR INTERNAL USAGE ONLY.
    /// <br/> The attribute itself is not intended for source code usage and poorly documented.
    /// <br/> In addition, the parameter would be less accessible than the method itself.
    /// </para>
    /// </summary>
    /// <param name="at"></param>
    /// <returns></returns>
    internal static bool IsNullableAttributeEnabled(this NullableAttribute at) =>
        at.NullableFlags.Length > 0 &&
        at.NullableFlags[0] == 2;

    // ----------------------------------------------------

    /// <summary>
    /// Determines if the given element is decorated with a read-only attribute or not.
    /// </summary>
    /// <param name="info"></param>
    /// <returns></returns>
    public static bool HasReadOnlyAttribute(this ICustomAttributeProvider info)
    {
        return info
            .GetCustomAttributes(false)
            .Any(x => x.GetType().FullName == ISREADONLYATTRIBUTE);
    }

    // ----------------------------------------------------

    /// <summary>
    /// Determines if the given type is a generic <c>T</c>-alike one, or not.
    /// <br/> This method is for EasyName purposes only.
    /// </summary>
    internal static bool IsGenericAlike(this Type source)
    {
        // Types such 'Predicate<T>' are not considered 'T'-alike ones...
        if (source.GetGenericArguments().Length > 0) return false;

        return source.FullName == null ||
            source.IsGenericType ||
            source.IsGenericParameter ||
            source.IsGenericTypeDefinition ||
            source.IsGenericTypeParameter ||
            source.IsGenericMethodParameter;
    }

#if NETSTANDARD2_0
    extension(Type source)
    {
        /// <summary>
        /// Determines if the type is a generic type parameter, or not.
        /// </summary>
        internal bool IsGenericTypeParameter
            => source.IsGenericParameter && source.DeclaringMethod == null;

        /// <summary>
        /// Determines if the type is a generic method parameter, or not.
        /// </summary>
        internal bool IsGenericMethodParameter
            => source.IsGenericParameter && source.DeclaringMethod != null;
    }
#endif

    // ----------------------------------------------------

    /// <summary>
    /// Determines if the type is annotated as a nullable one or not, because its metadata carries
    /// a <see cref="NullableAttribute"/> attribute, or an <see cref="IsNullableAttribute"/> one.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsNullableAnnotated(this Type source)
    {
        // All but T-alike types...
        if (source.FullName != null)
        {
            if (source.GetCustomAttributes(typeof(NullableAttribute), false)
                .Any(x => IsNullableAttributeEnabled((NullableAttribute)x)))
                return true;
        }

        // Finding custom attributes...
        if (source.GetCustomAttributes(typeof(IsNullableAttribute), false).Length != 0)
            return true;

        // Default...
        return false;
    }

    /// <summary>
    /// Determines if the element is annotated as a nullable one or not, because its metadata has
    /// a <see cref="NullableAttribute"/> attribute, or an <see cref="IsNullableAttribute"/> one.
    /// <para>
    /// Valid elements for this method are: <see cref="Assembly"/>, <see cref="Module"/>, and the
    /// family of <see cref="MemberInfo"/> ones (including Type, MethodBase, PropertyInfo, FieldInfo
    /// and EventInfo).
    /// </para>
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsNullableAnnotated(this ICustomAttributeProvider source)
    {
        if (source.GetCustomAttributes(typeof(NullableAttribute), false)
            .Any(x => IsNullableAttributeEnabled((NullableAttribute)x)))
            return true;

        if (source.GetCustomAttributes(typeof(IsNullableAttribute), false).Length != 0)
            return true;

        return false;
    }

#if NET6_0_OR_GREATER
    /// <summary>
    /// Determines if the element is annotated as a nullable one or not, because its metadata has
    /// a <see cref="NullableAttribute"/> attribute, or an <see cref="IsNullableAttribute"/> one.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsNullableAnnotated(this ParameterInfo source)
    {
        var nic = new NullabilityInfoContext();
        var info = nic.Create(source);
        var done =
            info.ReadState == NullabilityState.Nullable ||
            info.WriteState == NullabilityState.Nullable;

        return done || ((ICustomAttributeProvider)source).IsNullableAnnotated();
    }

    /// <summary>
    /// Determines if the element is annotated as a nullable one or not, because its metadata has
    /// a <see cref="NullableAttribute"/> attribute, or an <see cref="IsNullableAttribute"/> one.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsNullableAnnotated(this PropertyInfo source)
    {
        var nic = new NullabilityInfoContext();
        var info = nic.Create(source);
        var done =
            info.ReadState == NullabilityState.Nullable ||
            info.WriteState == NullabilityState.Nullable;

        return done || ((ICustomAttributeProvider)source).IsNullableAnnotated();
    }

    /// <summary>
    /// Determines if the element is annotated as a nullable one or not, because its metadata has
    /// a <see cref="NullableAttribute"/> attribute, or an <see cref="IsNullableAttribute"/> one.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsNullableAnnotated(this FieldInfo source)
    {
        var nic = new NullabilityInfoContext();
        var info = nic.Create(source);
        var done =
            info.ReadState == NullabilityState.Nullable ||
            info.WriteState == NullabilityState.Nullable;

        return done || ((ICustomAttributeProvider)source).IsNullableAnnotated();
    }

    /// <summary>
    /// Determines if the element is annotated as a nullable one or not, because its metadata has
    /// a <see cref="NullableAttribute"/> attribute, or an <see cref="IsNullableAttribute"/> one.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsNullableAnnotated(this EventInfo source)
    {
        var nic = new NullabilityInfoContext();
        var info = nic.Create(source);
        var done =
            info.ReadState == NullabilityState.Nullable ||
            info.WriteState == NullabilityState.Nullable;

        return done || ((ICustomAttributeProvider)source).IsNullableAnnotated();
    }
#endif
}