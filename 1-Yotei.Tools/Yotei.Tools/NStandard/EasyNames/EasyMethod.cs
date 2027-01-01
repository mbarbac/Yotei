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
public record EasyMethod
{
    /// <summary>
    /// If enabled, then use accessibility modifiers, if any. Otherwise, they are ignored.
    /// </summary>
    public bool UseAccessibility { get; init; }

    /// <summary>
    /// If enabled, then use method's modifiers (such as static, abstract, virtual, override,
    /// new, and ref-alike ones). Otherwise, they are ignored.
    /// </summary>
    public bool UseModifiers { get; init; }

    /// <summary>
    /// If not null, then the options to use to obtain the easy name of the method's return type.
    /// If null, then it is ignored.
    /// </summary>
    public EasyType? ReturnTypeOptions { get; init; }

    /// <summary>
    /// If not null, then the options to use to obtain the easy name of the method's host type.
    /// If null, then it is ignored.
    /// </summary>
    public EasyType? HostTypeOptions { get; init; }

    /// <summary>
    /// If enabled, and if the method is a constructor-alike one, then add the CLR name to the
    /// display string. Otherwise, the host plain name is used instead.
    /// </summary>
    public bool UseTechName { get; init; }

    /// <summary>
    /// If not null, then the use these options to obtain the list of generic type arguments. If
    /// null, then that list is ignored. When not null, then the value of this property typically
    /// refers to this host instance in a recursive fashion.
    /// </summary>
    public EasyType? TypeArgumentOptions { get; init; }

    /// <summary>
    /// If enabled, then use parenthesis even if no parameter options were specified.
    /// </summary>
    public bool UseBrackets { get; init; }

    /// <summary>
    /// If not null, then the options to obtain the display string of the method's arguments. If
    /// null, then they are ignored.
    /// </summary>
    public EasyParameter? ParameterOptions { get; init; }

    // ----------------------------------------------------

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        var sb = new StringBuilder();
        if (UseAccessibility) Add("UseAccessibility");
        if (UseModifiers) Add("UseModifiers");
        if (ReturnTypeOptions != null) Add($"Return:{{{ReturnTypeOptions}}}");
        if (HostTypeOptions != null) Add($"Host:{{{HostTypeOptions}}}");
        if (UseTechName) Add("UseTechName");
        if (TypeArgumentOptions != null) Add($"TypeArguments:{{{TypeArgumentOptions}}}");
        if (UseBrackets) Add("UseBrackets");
        if (ParameterOptions != null) Add($"Parameters:{{{ParameterOptions}}}");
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
    public static EasyMethod Empty { get; } = new(BuildMode.Empty);

    /// <summary>
    /// A shared instance with default values.
    /// </summary>
    public static EasyMethod Default { get; } = new(BuildMode.Default);

    /// <summary>
    /// A shared instance with full values.
    /// </summary>
    public static EasyMethod Full { get; } = new(BuildMode.Full);

    /// <summary>
    /// Initializes a new empty instance.
    /// </summary>
    public EasyMethod() : this(BuildMode.Empty) { }

    /// <summary>
    /// Specifies the build mode.
    /// </summary>
    public enum BuildMode { Empty, Default, Full };

    /// <summary>
    /// Initializes a new instance using the given build mode.
    /// </summary>
    /// <param name="mode"></param>
    public EasyMethod(BuildMode mode)
    {
        UseAccessibility = false;
        UseModifiers = false;
        ReturnTypeOptions = null;
        HostTypeOptions = null;
        UseTechName = false;
        TypeArgumentOptions = null;
        UseBrackets = false;
        ParameterOptions = null;

        switch (mode)
        {
            case BuildMode.Default:
                TypeArgumentOptions = EasyType.Default;
                UseBrackets = true;
                ParameterOptions = EasyParameter.Default;
                break;

            case BuildMode.Full:
                UseAccessibility = true;
                UseModifiers = true;
                ReturnTypeOptions = EasyType.Full;
                HostTypeOptions = EasyType.Full;
                UseTechName = true;
                TypeArgumentOptions = EasyType.Full;
                UseBrackets = true;
                ParameterOptions = EasyParameter.Full;
                break;
        }
    }
}