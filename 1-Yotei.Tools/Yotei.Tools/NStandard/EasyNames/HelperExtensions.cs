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
    /// Determines if the given custom attributes represent a nullable enabled one.
    /// </summary>
    /// <param name="items"></param>
    /// <returns></returns>
    internal static bool IsNullableAnnotated(this CustomAttributeData at)
    {
        ArgumentNullException.ThrowIfNull(at);

        if (at != null && at.ConstructorArguments.Count == 1)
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
        var at = items.FirstOrDefault(x => x.AttributeType.FullName == NULLABLEATTRIBUTE);
        return at != null && at.IsNullableAnnotated();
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
    /// Factorizes common code.
    /// </summary>
    static bool IsNullableAnnotatedHelper(
        Type memberType,
        MemberInfo host,
        IEnumerable<CustomAttributeData> attributes)
    {
        // Member type may be a value type...
        if (memberType.IsValueType) return Nullable.GetUnderlyingType(memberType) != null;

        // Using member's custom attributes...
        if (attributes.IsAnyNullableAnnotated()) return true;

        // Checking [NullableContext] on enclosing types/methods...
        for (var type = host; type != null; type = type.DeclaringType)
        {
            var ctx = type.CustomAttributes
                .FirstOrDefault(x => x.AttributeType.FullName == NULLABLECONTEXTATTRIBUTE);

            if (ctx != null &&
                ctx.ConstructorArguments.Count == 1 &&
                ctx.ConstructorArguments[0].ArgumentType == typeof(byte))
            {
                return (byte)ctx.ConstructorArguments[0].Value! == 2;
            }
        }

        // Default...
        return false;
    }

    /// <summary>
    /// Determines if the element is annotated as a nullable one.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsNullableAnnotated(this PropertyInfo source)
    {
#if NET6_0_OR_GREATER
        var nic = new NullabilityInfoContext();
        var info = nic.Create(source);
        if (info.ReadState == NullabilityState.Nullable ||
            info.WriteState == NullabilityState.Nullable)
            return true;
#endif
        var type = source.PropertyType;
        var host = source.DeclaringType;
        var atts = source.CustomAttributes;
        if (IsNullableAnnotatedHelper(type, host!, atts)) return true;

        if (source.GetCustomAttributes(typeof(NullableAttribute), false).Any(x =>
            ((NullableAttribute)x).NullableFlags.Length > 0 &&
            ((NullableAttribute)x).NullableFlags[0] == 2))
            return true;

        if (source.GetCustomAttributes(typeof(IsNullableAttribute), false).Length != 0)
            return true;

        return false;
    }

    /// <summary>
    /// Determines if the element is annotated as a nullable one.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsNullableAnnotated(this FieldInfo source)
    {
#if NET6_0_OR_GREATER
        var nic = new NullabilityInfoContext();
        var info = nic.Create(source);
        if (info.ReadState == NullabilityState.Nullable ||
            info.WriteState == NullabilityState.Nullable)
            return true;
#endif
        var type = source.FieldType;
        var host = source.DeclaringType;
        var atts = source.CustomAttributes;
        if (IsNullableAnnotatedHelper(type, host!, atts)) return true;



        if (source.GetCustomAttributes(typeof(NullableAttribute), false).Any(x =>
            ((NullableAttribute)x).NullableFlags.Length > 0 &&
            ((NullableAttribute)x).NullableFlags[0] == 2))
            return true;

        if (source.GetCustomAttributes(typeof(IsNullableAttribute), false).Length != 0)
            return true;

        return false;
    }

    /// <summary>
    /// Determines if the element is annotated as a nullable one.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsNullableAnnotated(this ParameterInfo source)
    {
#if NET6_0_OR_GREATER
        var nic = new NullabilityInfoContext();
        var info = nic.Create(source);
        if (info.ReadState == NullabilityState.Nullable ||
            info.WriteState == NullabilityState.Nullable)
            return true;
#endif
        var type = source.ParameterType;
        var host = source.Member;
        var atts = source.CustomAttributes;
        if (IsNullableAnnotatedHelper(type, host!, atts)) return true;

        if (source.GetCustomAttributes(typeof(NullableAttribute), false).Any(x =>
            ((NullableAttribute)x).NullableFlags.Length > 0 &&
            ((NullableAttribute)x).NullableFlags[0] == 2))
            return true;

        if (source.GetCustomAttributes(typeof(IsNullableAttribute), false).Length != 0)
            return true;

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
        var nic = new NullabilityInfoContext();
        var info = nic.Create(source);
        if (info.ReadState == NullabilityState.Nullable ||
            info.WriteState == NullabilityState.Nullable)
            return true;
#endif
        if (source.GetCustomAttributes(typeof(NullableAttribute), false) .Any(x =>
            ((NullableAttribute)x).NullableFlags.Length > 0 &&
            ((NullableAttribute)x).NullableFlags[0] == 2))
            return true;

        if (source.GetCustomAttributes(typeof(IsNullableAttribute), false).Length != 0)
            return true;

        return false;
    }
}