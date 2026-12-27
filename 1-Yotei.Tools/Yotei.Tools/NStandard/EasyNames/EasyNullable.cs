#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
/// <summary>
/// Describes how to obtain the C#-alike easy name.
/// </summary>
public enum EasyNullable
{
    /// <summary>
    /// Do not use nullable annotations at all.
    /// </summary>
    None,

    /// <summary>
    /// Use nullable annotations, if possible, intercepting nullable wrappers.
    /// </summary>
    UseAnnotations,

    /// <summary>
    /// Keep nullable wrappers, if possible, and in any case, use nullable annotations.
    /// </summary>
    KeepWrappers,
}