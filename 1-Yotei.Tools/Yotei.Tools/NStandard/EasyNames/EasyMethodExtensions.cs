#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static partial class EasyNameExtensions
{
    /// <summary>
    /// Obtains the C#-alike easy name representation of this element, using default options.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static string EasyName(
        this MethodInfo source) => source.EasyName(EasyMethod.Default);

    /// <summary>
    /// Obtains the C#-alike easy name representation of this element, using the given options.
    /// </summary>
    /// <param name="source"></param>
    /// <param name="options"></param>
    /// <returns></returns>
    public static string EasyName(this MethodInfo source, EasyMethod options)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(options);

        return EasyMethodName(source, options);
    }

    // ----------------------------------------------------

    /// <summary>
    /// Obtains the C#-alike easy name representation of this element, using default options.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static string EasyName(
        this ConstructorInfo source) => source.EasyName(EasyMethod.Default);

    /// <summary>
    /// Obtains the C#-alike easy name representation of this element, using the given options.
    /// </summary>
    /// <param name="source"></param>
    /// <param name="options"></param>
    /// <returns></returns>
    public static string EasyName(this ConstructorInfo source, EasyMethod options)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(options);

        return EasyMethodName(source, options);
    }

    // ----------------------------------------------------

    /// <summary>
    /// Common code for regular methods and constructor ones.
    /// </summary>
    static string EasyMethodName(this MethodBase source, EasyMethod options)
    {
        throw null;
    }
}