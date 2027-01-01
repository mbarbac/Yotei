using System.Collections.ObjectModel;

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
    private const string NULLABLEATTRIBUTE = "System.Runtime.CompilerServices.NullableAttribute";
    private const string NULLABLECONTEXTATTRIBUTE = "System.Runtime.CompilerServices.NullableContextAttribute";

    // ----------------------------------------------------

    /// <summary>
    /// Returns the special name associated to the type, or to the underlying type is the source
    /// one is an array, a pointer, a by-ref one, or a nullable wrapper, or <see langword="null"/>
    /// if such is not a special one.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static string? ToSpecialName(this Type source)
    {
        if (source.IsByRef) return ToCoreSpecialName(source.GetElementType() ?? source);
        if (source.IsArray) return ToCoreSpecialName(source.GetElementType() ?? source);
        if (source.IsNullableWrapper()) return ToCoreSpecialName(source.GetGenericArguments()[0]);
        return ToCoreSpecialName(source);

        static string? ToCoreSpecialName(Type source) => source switch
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
    }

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
    /// Determines if the given custom attribute represents a nullable enabled one.
    /// </summary>
    /// <param name="items"></param>
    /// <returns></returns>
    internal static bool IsNullableEnabled(this CustomAttributeData at)
    {
        ArgumentNullException.ThrowIfNull(at);

        if (at.AttributeType.FullName == NULLABLEATTRIBUTE &&
            at.ConstructorArguments.Count == 1)
        {
            var arg = at.ConstructorArguments[0];
            if (arg.ArgumentType == typeof(byte[]))
            {
                var values = (ReadOnlyCollection<CustomAttributeTypedArgument>)arg.Value!;
                if (values.Count > 0 && values[0].ArgumentType == typeof(byte))
                    return (byte)values[0].Value! == 2;
            }
            else if (arg.ArgumentType == typeof(byte))
            {
                return (byte)arg.Value! == 2;
            }
        }
        return false;
    }

    /// <summary>
    /// Determines if any of the given custom attributes represent a nullable enabled one.
    /// </summary>
    /// <param name="items"></param>
    /// <returns></returns>
    internal static bool IsAnyNullableAnnotated(this IEnumerable<CustomAttributeData> items)
    {
        return items.Any(x => x.IsNullableEnabled());
    }

    /// <summary>
    /// Walks up the declaring chain to determine the default context nullability info.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    internal static bool IsContextNullableEnabled(Type source)
    {
        while (source != null)
        {
            var context = source.CustomAttributes
                .FirstOrDefault(x => x.AttributeType.FullName == NULLABLECONTEXTATTRIBUTE);

            if (context != null &&
                context.ConstructorArguments.Count == 1 &&
                context.ConstructorArguments[0].ArgumentType == typeof(byte))
            {
                return (byte)context.ConstructorArguments[0].Value! == 2;
            }

            source = source.DeclaringType!;
        }
        return false;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Determines if the element is annotated as a nullable one.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsNullableAnnotated(this Type source)
    {
        // Case: source is a value type...
        if (source.IsValueType) return Nullable.GetUnderlyingType(source) != null;

        // Case: [Nullable] attribute...
        var ats = CustomAttributeData.GetCustomAttributes(source);
        if (ats.IsAnyNullableAnnotated()) return true;

        // Case: [IsNullable] attribute...
        if (source.GetCustomAttributes(typeof(IsNullableAttribute), false).Length != 0)
            return true;

        // Default...
        return false;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Determines if the element is annotated as a nullable one.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsNullableAnnotated(this PropertyInfo source)
    {
#if NET6_0_OR_GREATER
        // Using the newer API if available...
        var nic = new NullabilityInfoContext();
        var info = nic.Create(source);
        if (info.ReadState == NullabilityState.Nullable ||
            info.WriteState == NullabilityState.Nullable)
            return true;
#endif
        // Member type may be a value type...
        var type = source.PropertyType;
        if (type.IsValueType) return Nullable.GetUnderlyingType(type) != null;

        // [Nullable] custom attributes...
        var atts = source.CustomAttributes; if (atts.IsAnyNullableAnnotated()) return true;
        atts = type.CustomAttributes; if (atts.IsAnyNullableAnnotated()) return true;

        // [IsNullable] custom attributes...
        if (source.GetCustomAttributes(typeof(IsNullableAttribute), false).Length != 0 ||
            type.GetCustomAttributes(typeof(IsNullableAttribute), false).Length != 0)
            return true;

        // Default...
        return false;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Determines if the element is annotated as a nullable one.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsNullableAnnotated(this FieldInfo source)
    {
#if NET6_0_OR_GREATER
        // Using the newer API if available...
        var nic = new NullabilityInfoContext();
        var info = nic.Create(source);
        if (info.ReadState == NullabilityState.Nullable ||
            info.WriteState == NullabilityState.Nullable)
            return true;
#endif
        // Member type may be a value type...
        var type = source.FieldType;
        if (type.IsValueType) return Nullable.GetUnderlyingType(type) != null;

        // [Nullable] custom attributes...
        var atts = source.CustomAttributes; if (atts.IsAnyNullableAnnotated()) return true;
        atts = type.CustomAttributes; if (atts.IsAnyNullableAnnotated()) return true;

        // [IsNullable] custom attributes...
        if (source.GetCustomAttributes(typeof(IsNullableAttribute), false).Length != 0 ||
            type.GetCustomAttributes(typeof(IsNullableAttribute), false).Length != 0)
            return true;

        // Default...
        return false;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Determines if the element is annotated as a nullable one.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsNullableAnnotated(this ParameterInfo source)
    {
#if NET6_0_OR_GREATER
        // Using the newer API if available...
        var nic = new NullabilityInfoContext();
        var info = nic.Create(source);
        if (info.ReadState == NullabilityState.Nullable ||
            info.WriteState == NullabilityState.Nullable)
            return true;
#endif
        // Member type may be a value type...
        var type = source.ParameterType;
        if (type.IsValueType) return Nullable.GetUnderlyingType(type) != null;

        // [Nullable] custom attributes...
        var atts = source.CustomAttributes; if (atts.IsAnyNullableAnnotated()) return true;
        atts = type.CustomAttributes; if (atts.IsAnyNullableAnnotated()) return true;

        // [IsNullable] custom attributes...
        if (source.GetCustomAttributes(typeof(IsNullableAttribute), false).Length != 0 ||
            type.GetCustomAttributes(typeof(IsNullableAttribute), false).Length != 0)
            return true;

        // Default...
        return false;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Determines if the element is annotated as a nullable one.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsNullableAnnotated(this EventInfo source)
    {
#if NET6_0_OR_GREATER
        // Using the newer API if available...
        var nic = new NullabilityInfoContext();
        var info = nic.Create(source);
        if (info.ReadState == NullabilityState.Nullable ||
            info.WriteState == NullabilityState.Nullable)
            return true;
#endif
        // [Nullable] custom attributes...
        var atts = source.CustomAttributes;
        if (atts.IsAnyNullableAnnotated()) return true;

        // [IsNullable] custom attributes...
        if (source.GetCustomAttributes(typeof(IsNullableAttribute), false).Length != 0)
            return true;

        // Default...
        return false;
    }

    // ----------------------------------------------------

    /// <summary>
    /// Determines if the element is annotated as a nullable one.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsNullableAnnotated(this MethodBase source)
    {
        // Member type may be a value type...
        var type = source switch
        {
            MethodInfo item => item.ReturnType,
            ConstructorInfo item => item.DeclaringType,
            _ => throw new UnExpectedException()
        };
        if (type!.IsValueType) return Nullable.GetUnderlyingType(type) != null;

        // [Nullable] custom attributes...
        var atts = source.CustomAttributes; if (atts.IsAnyNullableAnnotated()) return true;
        atts = type.CustomAttributes; if (atts.IsAnyNullableAnnotated()) return true;

        // [IsNullable] custom attributes...
        if (source.GetCustomAttributes(typeof(IsNullableAttribute), false).Length != 0 ||
            type.GetCustomAttributes(typeof(IsNullableAttribute), false).Length != 0)
            return true;

        // Default...
        return false;
    }
}