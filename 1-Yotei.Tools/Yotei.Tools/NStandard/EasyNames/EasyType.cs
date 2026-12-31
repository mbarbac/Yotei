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
public record EasyType
{
    /// <summary>
    /// If enabled, use a place holder instead of the type easy name.
    /// </summary>
    public bool UsePlaceHolder { get => _UsePlaceHolder; init => _UsePlaceHolder = value; }
    bool _UsePlaceHolder;

    /// <summary>
    /// If enables, use the type's variance (the 'in' and 'out' keywords), if any.
    /// </summary>
    public bool UseVariance { get => _UseVariance; init => _UseVariance = value; }
    bool _UseVariance;

    /// <summary>
    /// If enabled, use the type's accessibility modifiers ('public', 'internal', etc), if any.
    /// <br/> By convention, the 'private' one is ignored.
    /// </summary>
    public bool UseAccessibility { get => _UseAccessibility; init => _UseAccessibility = value; }
    bool _UseAccessibility;

    /// <summary>
    /// If enabled, use type's standard modifiers ('static', 'abstract', etc), if any.
    /// </summary>
    public bool UseModifiers { get => _UseModifiers; init => _UseModifiers = value; }
    bool _UseModifiers;

    /// <summary>
    /// If enabled, use the type's kind ('class', 'record', etc), if any.
    /// </summary>
    public bool UseKind { get => _UseKind; init => _UseKind = value; }
    bool _UseKind;

    /// <summary>
    /// The style used to obtain the namespace of the type, if any.
    /// </summary>
    public EasyNamespace NamespaceStyle { get => _NamespaceStyle; init => _NamespaceStyle = value; }
    EasyNamespace _NamespaceStyle = EasyNamespace.None;

    /// <summary>
    /// If enabled, use the type's host.
    /// </summary>
    public bool UseHost { get => _UseHost; init => _UseHost = value; }
    bool _UseHost;

    /// <summary>
    /// If enabled, use the type's special name, if possible.
    /// </summary>
    public bool UseSpecialNames { get => _UseSpecialNames; init => _UseSpecialNames = value; }
    bool _UseSpecialNames;

    /// <summary>
    /// If enabled, remove the 'Attribute' suffix, if any.
    /// </summary>
    public bool RemoveAttributeSuffix { get => _RemoveAttributeSuffix; init => _RemoveAttributeSuffix = value; }
    bool _RemoveAttributeSuffix;

    /// <summary>
    /// The style to use with nullability annotations and wrappers.
    /// </summary>
    public EasyNullable NullableStyle { get => _NullableStyle; init => _NullableStyle = value; }
    EasyNullable _NullableStyle = EasyNullable.None;

    /// <summary>
    /// If not null, then the options to use use the list of generic type arguments, if any.
    /// Otherwise, the list is ignored.
    /// </summary>
    public EasyType? TypeArgumentsOptions { get => _TypeArgumentsOptions; init => _TypeArgumentsOptions = value; }
    EasyType? _TypeArgumentsOptions;

    // ----------------------------------------------------

    readonly long Id;
    static long LastId = 0;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append($"#{Id}");
        if (UsePlaceHolder) sb.Append(", UsePlaceHolder");
        if (UseVariance) sb.Append(", UseVariance");
        if (UseAccessibility) sb.Append(", UseAccessibility");
        if (UseModifiers) sb.Append(", UseModifiers");
        if (UseKind) sb.Append(", UseKind");
        switch (NamespaceStyle)
        {
            case EasyNamespace.Chain: sb.Append(", UseNamespaces"); break;
            case EasyNamespace.UseGlobal: sb.Append(", UseGlobalNamespaces"); break;
        }
        if (UseHost) sb.Append(", UseHost");
        if (UseSpecialNames) sb.Append(", UseSpecialNames");
        if (RemoveAttributeSuffix) sb.Append(", RemoveAttributeSuffix");
        switch (NullableStyle)
        {
            case EasyNullable.UseAnnotations: sb.Append(", UseNullability"); break;
            case EasyNullable.KeepWrappers: sb.Append(", KeepNullableWrappers"); break;
        }
        if (TypeArgumentsOptions != null) sb.Append($", ArgumentsOptions:{TypeArgumentsOptions.Id}");
        return sb.ToString();
    }

    // ----------------------------------------------------

    /// <summary>
    /// A shared empty instance.
    /// </summary>
    public static EasyType Empty { get; } = new(BuildMode.Empty);

    /// <summary>
    /// A shared instance with default values.
    /// </summary>
    public static EasyType Default { get; } = new(BuildMode.Default);

    /// <summary>
    /// A shared instance with full values.
    /// </summary>
    public static EasyType Full { get; } = new(BuildMode.Full);

    /// <summary>
    /// Initializes a new empty instance.
    /// </summary>
    public EasyType() : this(BuildMode.Empty) { }

    /// <summary>
    /// Specifies the build mode.
    /// </summary>
    public enum BuildMode { Empty, Default, Full };

    /// <summary>
    /// Initializes a new instance using the given build mode.
    /// </summary>
    /// <param name="mode"></param>
    public EasyType(BuildMode mode)
    {
        Id = Interlocked.Increment(ref LastId);

        UsePlaceHolder = false; // Always false except explicitly set
        UseVariance = false;
        UseAccessibility = false;
        UseModifiers = false;
        UseKind = false;
        NamespaceStyle = EasyNamespace.None;
        UseHost = false;
        UseSpecialNames = false;
        RemoveAttributeSuffix = false;
        NullableStyle = EasyNullable.None;
        TypeArgumentsOptions = null;

        switch (mode)
        {
            case BuildMode.Default:
                UseSpecialNames = true;
                RemoveAttributeSuffix = true;
                NullableStyle = EasyNullable.UseAnnotations;
                TypeArgumentsOptions = this;
                break;

            case BuildMode.Full:
                UseVariance = true;
                UseAccessibility = true;
                UseModifiers = true;
                UseKind = true;
                NamespaceStyle = EasyNamespace.Chain;
                UseHost = true;
                NullableStyle = EasyNullable.KeepWrappers;
                TypeArgumentsOptions = this;
                break;
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// FOR INTERNAL USAGE ONLY.
    /// <br/> Returns a new instance where the values of any not-null argument set to it, and into
    /// its generic options, provided that this element is not a null-one.
    /// </summary>
    /// <returns></returns>
    internal EasyType With(
        bool? usePlaceHolder = null, bool? useVariance = null, bool? useAccessibility = null,
        bool? useModifiers = null, bool? useKind = null, EasyNamespace? namespaceStyle = null,
        bool? useHost = null, bool? useSpecialNames = null, bool? removeAttributeSuffix = null,
        EasyNullable? nullableStyle = null)
    {
        // Detecting if changes are requested...
        if (usePlaceHolder == null && useVariance == null && useAccessibility == null &&
            useModifiers == null && useKind == null && namespaceStyle == null &&
            useHost == null && useSpecialNames == null && removeAttributeSuffix == null &&
            nullableStyle == null)
            return this;

        // Setting core values...
        var item = GetClone(this);
        if (usePlaceHolder.HasValue) item._UsePlaceHolder = usePlaceHolder.Value;
        if (useVariance.HasValue) item._UseVariance = useVariance.Value;
        if (useAccessibility.HasValue) item._UseAccessibility = useAccessibility.Value;        
        if (useModifiers.HasValue) item._UseModifiers = useModifiers.Value;
        if (useKind.HasValue) item._UseKind = useKind.Value;
        if (namespaceStyle.HasValue) item._NamespaceStyle = namespaceStyle.Value;
        if (useHost.HasValue) item._UseHost = useHost.Value;
        if (useSpecialNames.HasValue) item._UseSpecialNames = useSpecialNames.Value;
        if (removeAttributeSuffix.HasValue) item._RemoveAttributeSuffix = removeAttributeSuffix.Value;
        if (nullableStyle.HasValue) item._NullableStyle = nullableStyle.Value;

        // Setting generic arguments' options...
        var options = item.TypeArgumentsOptions;
        if (options != null && !LimitedEquals(item, options))
        {
            item._TypeArgumentsOptions = options.With(
                usePlaceHolder, useVariance, useAccessibility, useModifiers, useKind,
                namespaceStyle, useHost, useSpecialNames, removeAttributeSuffix, nullableStyle);
        }

        // Finishing...
        return item;

        /// <summary>
        /// Gets a clone preserving the self-referencing nature, if needed...
        /// </summary>
        static EasyType GetClone(EasyType source)
        {
            var item = new EasyType(BuildMode.Empty)
            {
                _UsePlaceHolder = source.UsePlaceHolder,
                _UseVariance = source.UseVariance,
                _UseAccessibility = source.UseAccessibility,
                _UseModifiers = source.UseModifiers,
                _UseKind = source.UseKind,
                _NamespaceStyle = source.NamespaceStyle,
                _UseHost = source.UseHost,
                _UseSpecialNames = source.UseSpecialNames,
                _NullableStyle = source.NullableStyle,
                _RemoveAttributeSuffix = source.RemoveAttributeSuffix,
            };
            if (source.TypeArgumentsOptions != null)
            {
                var same = ReferenceEquals(source, source.TypeArgumentsOptions);
                item._TypeArgumentsOptions = same ? item : GetClone(source.TypeArgumentsOptions);
            }
            return item;
        }

        /// <summary>
        /// Determines equality except for generic options.
        /// </summary>
        static bool LimitedEquals(EasyType x, EasyType y)
        {
            return x.Id == y.Id || (
                x.UsePlaceHolder == y.UsePlaceHolder &&
                x.UseVariance == y.UseVariance &&
                x.UseAccessibility == y.UseAccessibility &&
                x.UseModifiers == y.UseModifiers &&
                x.UseKind == y.UseKind &&
                x.NamespaceStyle == y.NamespaceStyle &&
                x.UseHost == y.UseHost &&
                x.UseSpecialNames == y.UseSpecialNames &&
                x.RemoveAttributeSuffix == y.RemoveAttributeSuffix &&
                x.NullableStyle == y.NullableStyle);
        }
    }
}