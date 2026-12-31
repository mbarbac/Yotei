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
        this ParameterInfo source) => source.EasyName(EasyParameter.Default);

    /// <summary>
    /// Obtains the C#-alike easy name representation of this element, using the given options.
    /// </summary>
    /// <param name="source"></param>
    /// <param name="options"></param>
    /// <returns></returns>
    public static string EasyName(this ParameterInfo source, EasyParameter options)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(options);

        var sb = new StringBuilder();

        // Parameter's type...
        if (options.TypeOptions != null)
        {
            var xoptions = options.TypeOptions.With(
                useVariance: false,
                useAccessibility: false,
                useModifiers: false,
                useKind: false);

            var arg = source.ParameterType;
            var str = arg.EasyName(xoptions);

            if (str.Length > 0)
            {
                // Nullability...
                var pointer = str.EndsWith('*');
                if (pointer) str = str[..^1].NotNullNotEmpty(trim: false); // Temporary removal...

                while (str[^1] != '?' && xoptions.NullableStyle != EasyNullable.None)
                {
                    if (xoptions.NullableStyle == EasyNullable.KeepWrappers &&
                        arg.IsNullableWrapper() &&
                        !arg.IsArray &&
                        !arg.IsPointer)
                        break;
                    
                    if (xoptions.NullableStyle != EasyNullable.None && (
                        arg.IsNullableWrapper() ||
                        arg.IsNullableAnnotated() ||
                        source.IsNullableAnnotated())) { str += '?'; break; }

                    break;
                }
                if (pointer) str += '*'; // Restoring pointer...

                // Adding...
                sb.Append(str);
            }
        }

        // Parameter's name...
        if (options.UseName)
        {
            if (sb.Length > 0) sb.Append(' ');
            sb.Append(source.Name);
        }

        // Parameter's modifiers...
        if (sb.Length > 0)
        {
            // Special case for 'this'...
            if (options.UseThis && source.Name != null)
            {
                var method = source.Member as MethodBase;

                if (method != null &&
                    method.IsDefined(typeof(ExtensionAttribute), false) &&
                    source.Position == 0)
                    sb.Insert(0, "this ");
            }

            // Other modifiers...
            if (options.UseModifiers)
            {
                // Traditional 'in' modifier...
                if (source.ParameterType.IsByRef &&
                    source.IsIn &&
                    source.HasReadOnlyAttribute())
                    sb.Insert(0, "in ");

                // Special case: 'ref readonly'...
                else if (source.ParameterType.IsByRef &&
                    source.GetCustomAttributes().Any(x => x.GetType().FullName == REQUIRESLOCATIONATTRIBUTE))
                    sb.Insert(0, "ref readonly ");


                // Other ref-alike cases...
                else if (source.IsIn) sb.Insert(0, "in ");
                else if (source.IsOut) sb.Insert(0, "out ");
                else if (source.ParameterType.IsByRef) sb.Insert(0, "ref ");

                // Params...
                if (source.IsDefined(typeof(ParamArrayAttribute), false)) sb.Insert(0, "params ");

                // Scoped...
                if (source
                    .GetCustomAttributes()
                    .Any(x => x.GetType().FullName == SCOPEDREFATTRIBUTE))
                    sb.Insert(0, "scoped ");
            }
        }

        // Finishing...
        return sb.ToString();
    }
}