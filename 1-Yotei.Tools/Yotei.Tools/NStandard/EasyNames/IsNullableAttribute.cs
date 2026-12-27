#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
/// <summary>
/// Used to decorate types that shall be considered nullable ones.
/// <para>
/// C# treats nullability annotations on reference types as syntactic sugar used by the compiler,
/// but not persisted in metadata or custom attributes. In addition, the compiler also prevents
/// them to be used in some constructions. By contrast, nullable value types are instances of the
/// <see cref="Nullable{T}"/> type (which cannot be used to wrap reference ones).
/// <br/> The <see cref="IsNullableAttribute"/> and <see cref="IsNullable{T}"/> types are used as
/// workarounds to persist nullability information for reference types, when the C# syntax or the
/// compiler don't allow so, and when the drawbacks are acceptable.
/// <br/> Generic '<c>T</c>'-alike types are treated, for the purposes of nullability persistence,
/// as if they were reference ones.
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.All)]
public sealed class IsNullableAttribute : Attribute { }