#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
/// <summary>
/// Describes how to obtain the C#-alike easy name.
/// </summary>
public enum EasyNamespace
{
    /// <summary>
    /// Do not use namespaces.
    /// </summary>
    None,

    /// <summary>
    /// Use the complete namespaces' chain.
    /// </summary>
    Chain,

    /// <summary>
    /// Use the complete namespace chain, preceeded by the 'global::' prefix.
    /// </summary>
    UseGlobal,
}