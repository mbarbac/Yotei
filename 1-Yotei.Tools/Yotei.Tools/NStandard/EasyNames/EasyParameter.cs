#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
/// <summary>
/// Describes how to obtain the C#-alike easy name.
/// <br/> Instances of this type are intended to be immutable ones.
/// </summary>
public record EasyParameter
{
    /// <summary>
    /// If enabled, and if the parameter is the first one of an extension method, then use the 
    /// 'this' prefix.
    /// </summary>
    public bool UseThis { get; init; }

    /// <summary>
    /// If enabled, then use the parameter modifiers (such as: params, scoped, ref, in, out...)
    /// if any.
    /// </summary>
    public bool UseModifiers { get; init; }

    /// <summary>
    /// If not null, then the options to use to obtain the easy name of the parameter's type.
    /// If null, then the type is ignored.
    /// </summary>
    public EasyType? TypeOptions { get; init; }

    /// <summary>
    /// If enabled, then use the parameter's name. Otherwise, it is ignored.
    /// </summary>
    public bool UseName { get; init; }

    // ----------------------------------------------------

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        var sb = new StringBuilder();
        if (UseThis) Add("UseThis");
        if (UseModifiers) Add("UseModifiers");
        if (TypeOptions != null) Add($"Type:{{{TypeOptions}}}");
        if (UseName) Add("UseName");
        return sb.ToString();

        void Add(string str)
        {
            if (sb.Length > 0) sb.Append(", ");
            sb.Append(str);
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// A shared empty instance.
    /// </summary>
    public static EasyParameter Empty { get; } = new(BuildMode.Empty);

    /// <summary>
    /// A shared instance with default values.
    /// </summary>
    public static EasyParameter Default { get; } = new(BuildMode.Default);

    /// <summary>
    /// A shared instance with full values.
    /// </summary>
    public static EasyParameter Full { get; } = new(BuildMode.Full);

    /// <summary>
    /// Initializes a new empty instance.
    /// </summary>
    public EasyParameter() : this(BuildMode.Empty) { }

    /// <summary>
    /// Specifies the build mode.
    /// </summary>
    public enum BuildMode { Empty, Default, Full };

    /// <summary>
    /// Initializes a new instance using the given build mode.
    /// </summary>
    /// <param name="mode"></param>
    public EasyParameter(BuildMode mode)
    {
        UseThis = false;
        UseModifiers = false;
        TypeOptions = null;
        UseName = false;

        switch (mode)
        {
            case BuildMode.Empty:
                UseName = true;
                break;

            case BuildMode.Default:
                UseThis = true;
                UseModifiers = true;
                TypeOptions = EasyType.Default;
                break;

            case BuildMode.Full:
                UseThis = true;
                UseModifiers = true;
                TypeOptions = EasyType.Full;
                UseName = true;
                break;
        }
    }
}