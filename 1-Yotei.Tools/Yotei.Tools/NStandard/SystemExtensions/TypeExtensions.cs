#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static class TypeExtensions
{
    extension(Type source)
    {
        /// <summary>
        /// Determines if the type is a nullable one.
        /// </summary>
        public bool IsNullable
        {
            get
            {
                if (Nullable.GetUnderlyingType(source) != null) return true;
                if (source.IsClass || source.IsInterface || source.IsArray) return true;

                if (source.GetCustomAttribute<NullableAttribute>() != null) return true;
                if (source.IsGenericType &&
                    source.GetGenericTypeDefinition() == typeof(Nullable<>)) return true;

                return false;
            }
        }

        /// <summary>
        /// Determines if the type is a compiler generated one.
        /// </summary>
        public bool IsCompilerGenerated =>
           source.GetCustomAttributes<CompilerGeneratedAttribute>().Any();

        /// <summary>
        /// Determines if the type is a static one.
        /// </summary>
        public bool IsStatic =>
           source.Attributes.HasFlag(TypeAttributes.Abstract) &&
           source.Attributes.HasFlag(TypeAttributes.Sealed);

        /// <summary>
        /// Determines if the type is an anonymous one.
        /// </summary>
        public bool IsAnonymous
            => source.IsCompilerGenerated
            && source.IsGenericType
            && source.Namespace is null
            && source.Name.Contains("AnonymousType")
            // && source.Name.StartsWith("<>")
            ;

        // ------------------------------------------------

        /// <summary>
        /// Determines if the given type is a reference of a collection of references. The value
        /// of this property is useful to determine, for instance, if an array of elements of this
        /// type must be cleared before returning it to a shared pool.
        /// </summary>
        public bool IsReferenceOrContainsReferences
        {
            get
            {
                lock (_IsReferenceOrContainsReferences)
                {
                    if (_IsReferenceOrContainsReferences.TryGetValue(
                        source, out var value))
                        return value;

                    if (!source.IsValueType) value = true;
                    else if (source.IsPrimitive || source.IsEnum) value = false;
                    else
                    {
                        var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

                        value = false;
                        foreach (var item in source.GetFields(flags))
                            if (item.FieldType.IsReferenceOrContainsReferences) value = true;
                    }

                    _IsReferenceOrContainsReferences[source] = value;
                    return value;
                }
            }
        }

        // ------------------------------------------------

#if NETSTANDARD2_0
        /// <summary>
        /// Determines if an instance of this type can be assigned to a variable of the given
        /// target type, or not.
        /// </summary>
        /// <param name="targetType"></param>
        /// <returns></returns>
        public bool IsAssignableTo(
            [NotNullWhen(true)] Type? targetType) => targetType?.IsAssignableFrom(source) ?? false;
#endif
    }

    // ====================================================

    static Dictionary<Type, bool> _IsReferenceOrContainsReferences = [];
}