#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static class RuntimeExtensions
{
    extension(RuntimeHelpers)
    {
#if NETSTANDARD2_0
        /// <summary>
        /// Determines if the given type is a reference of a collection of references.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static bool IsReferenceOrContainsReferences<T>()
            => RuntimeHelpers.IsReferenceOrContainsReferences(typeof(T));
#endif

#if NETSTANDARD2_0
        /// <summary>
        /// Determines if the given type is a reference of a collection of references.
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static bool IsReferenceOrContainsReferences(Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            lock (_IsReferenceOrContainsReferences)
            {
                if (_IsReferenceOrContainsReferences.TryGetValue(type, out var value)) return value;

                if (!type.IsValueType) value = true;
                else if (type.IsPrimitive || type.IsEnum) value = false;
                else
                {
                    var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

                    value = false;
                    foreach (var field in type.GetFields(flags))
                        if (IsReferenceOrContainsReferences(field.FieldType)) value = true;
                }
                _IsReferenceOrContainsReferences[type] = value;
                return value;
            }
        }
#endif
    }

    static Dictionary<Type, bool> _IsReferenceOrContainsReferences = [];
}