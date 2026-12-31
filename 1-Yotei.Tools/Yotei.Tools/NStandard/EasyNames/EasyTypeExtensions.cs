#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
/* NOTES:
 * - Using reflection there is no way to detect if a type is a 'partial' one.
 * - Using reflection there is no way to detect if a type is a 'file' one.
 */
public static partial class EasyNameExtensions
{
    /// <summary>
    /// Obtains the C#-alike easy name representation of this element, using default options.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static string EasyName(this Type source) => source.EasyName(EasyType.Default);

    /// <summary>
    /// Obtains the C#-alike easy name representation of this element, using the given options.
    /// </summary>
    /// <param name="source"></param>
    /// <param name="options"></param>
    /// <returns></returns>
    public static string EasyName(this Type source, EasyType options)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(options);

        source.ThrowWhenNull();
        options.ThrowWhenNull();

        if (options.UsePlaceHolder) return string.Empty;
        
        var types = source.GetGenericArguments();
        var data = new EasyTypeData(source, options, types);        
        if (source.IsArray) return data.WhenArray();
        if (source.IsPointer) return data.WhenPointer();
        if (source.IsNullableWrapper()) return data.WhenWrapper();
        return data.WhenRegular();
    }

    // ----------------------------------------------------

    /// <summary>
    /// Represents source, options, and candidate types for easy type resolution.
    /// </summary>The source type.The type resolution options.The candidate types.
    record class EasyTypeData(Type _source, EasyType _options, Type[] _types)
    {
        Type source = _source; EasyType options = _options; Type[] types = _types;
        bool isgen; Type? host; string? xname;

        // ------------------------------------------------

        /// <summary>
        /// Invoked when the source type is an array.
        /// </summary>
        public string WhenArray()
        {
            var arg = source.GetElementType(); if (arg is null) return string.Empty;
            var data = new EasyTypeData(arg, options with
            {
                UseVariance = false,
                UseAccessibility = false,
                UseModifiers = false,
                UseKind = false,
            },
            []);
            var str = data.WhenRegular();
            if (string.IsNullOrEmpty(str)) return string.Empty;

            var rank = source.GetArrayRank();
            str = $"{str}[{new string(',', rank - 1)}]";

            var sb = new StringBuilder();
            AddVariance(sb);
            AddAccessibility(sb);
            AddModifiers(sb);
            AddKind(sb);

            if (sb.Length > 0 && sb[^1] != ' ') sb.Append(' ');
            sb.Append(str);
            AddNullability(sb);
            return sb.ToString();
        }

        // ------------------------------------------------

        /// <summary>
        /// Invoked when the source type is a pointer.
        /// </summary>
        public string WhenPointer()
        {
            var arg = source.GetElementType(); if (arg is null) return string.Empty;
            var data = new EasyTypeData(arg, options with
            {
                UseVariance = false,
                UseAccessibility = false,
                UseModifiers = false,
                UseKind = false,
            },
            []);
            var str = data.WhenRegular();
            if (string.IsNullOrEmpty(str)) return string.Empty;

            source = arg;
            var sb = new StringBuilder();
            AddVariance(sb);
            AddAccessibility(sb);
            AddModifiers(sb);
            AddKind(sb);

            if (sb.Length > 0 && sb[^1] != ' ') sb.Append(' ');
            sb.Append(str).Append('*');
            return sb.ToString();
        }

        // ------------------------------------------------

        /// <summary>
        /// Invoked when the source type is a wrapper.
        /// </summary>
        public string WhenWrapper()
        {
            // Case: no nullability...
            if (options.NullableStyle == EasyNullable.None)
            {
                var ns = typeof(EasyNameExtensions).Namespace;
                var expand = options.NamespaceStyle != EasyNamespace.None;
                var name = source.IsCLRNullableWrapper()
                    ? (expand ? "System.Nullable" : "Nullable")
                    : (expand ? $"{ns}.IsNullable" : "IsNullable");

                if (options.NamespaceStyle == EasyNamespace.UseGlobal) name = $"global::{name}";
                return name;
            }

            // Case: use annotations...
            else if (options.NullableStyle == EasyNullable.UseAnnotations)
            {
                var arg = source.GetGenericArguments()[0];
                var str = arg.EasyName(options);

                if (str[^1] != '?') str += '?';
                return str;
            }

            // Case: keep wrappers...
            else // if (options.NullableStyle == EasyNullable.KeepWrappers)
            {
                var arg = source.GetGenericArguments()[0];
                var str = arg.EasyName(options with
                {
                    UseVariance = false,
                    UseAccessibility = false,
                    UseModifiers = false,
                    UseKind = false
                });

                var sb = new StringBuilder();
                AddVariance(sb);
                AddAccessibility(sb);
                AddModifiers(sb);
                AddKind(sb);
                AddNamespace(sb);
                AddHost(sb);

                var name = source.IsCLRNullableWrapper() ? "Nullable" : "IsNullable";
                sb.Append($"{name}<{str}>");
                AddNullability(sb);
                return sb.ToString();
            }
        }

        /// <summary>
        /// Quick & dirty way of obtaining the envelop's name.
        /// </summary>
        //string GetNullableWrapperName(Type source, EasyType options)
        //{
        //    var ns = typeof(EasyNameExtensions).Namespace;
        //    var expand = options.NamespaceStyle != EasyNamespace.None;
        //    var name = source.IsCLRNullableWrapper()
        //        ? (expand ? "System.Nullable" : "Nullable")
        //        : (expand ? $"{ns}.IsNullable" : "IsNullable");

        //    if (options.NamespaceStyle == EasyNamespace.UseGlobal) name = $"global::{name}";
        //    return name;
        //}

        // ------------------------------------------------

        /// <summary>
        /// Invoked when the source type is a regular one.
        /// </summary>
        public string WhenRegular()
        {
            // Capturing...
            var sb = new StringBuilder();
            isgen = source.IsGenericAlike();
            host = source.DeclaringType;
            xname = options.UseSpecialNames ? source.ToSpecialName() : null;

            // Processing...
            AddVariance(sb);
            AddAccessibility(sb);
            AddModifiers(sb);
            AddKind(sb);
            AddNamespace(sb);
            AddHost(sb);
            AddName(sb);
            AddTypeArguments(sb);
            AddNullability(sb);
            return sb.ToString();
        }

        // ------------------------------------------------

        /// <summary>
        /// Adds the element's variance.
        /// </summary>
        void AddVariance(StringBuilder sb)
        {
            if (!options.UseVariance) return;
            if (!source.IsGenericParameter) return;

            var gpa = source.GenericParameterAttributes;
            var variance = gpa & GenericParameterAttributes.VarianceMask;

            if ((variance & GenericParameterAttributes.Covariant) != 0) sb.Append("out ");
            if ((variance & GenericParameterAttributes.Contravariant) != 0) sb.Append("in ");
        }

        /// <summary>
        /// Adds the element's accessibility modifiers.
        /// </summary>
        void AddAccessibility(StringBuilder sb)
        {
            if (!options.UseAccessibility) return;

            if (source.IsPublic) { sb.Append("public "); return; }
            if (source.IsNestedPublic) { sb.Append("public "); return; }
            if (source.IsNestedPrivate) { sb.Append("private "); return; }
            if (source.IsNestedFamily) { sb.Append("protected "); return; }
            if (source.IsNestedFamORAssem) { sb.Append("protected internal "); return; }
            if (source.IsNestedFamANDAssem) { sb.Append("private protected "); return; }
            if (source.IsNestedAssembly) { sb.Append("internal "); return; }
        }

        /// <summary>
        /// Adds the element's standard modifiers.
        /// </summary>
        void AddModifiers(StringBuilder sb)
        {
            if (!options.UseModifiers) return;

            // This combinations are what the compiler uses...
            if (source.IsAbstract && source.IsSealed) { sb.Append("static "); return; }
            if (source.IsAbstract && !source.IsInterface) { sb.Append("abstract "); return; }
            if (source.IsSealed && !source.IsValueType) { sb.Append("sealed "); return; }
        }

        /// <summary>
        /// Adds the element's kind.
        /// </summary>
        void AddKind(StringBuilder sb)
        {
            if (!options.UseKind) return;

            if (source.IsInterface) { sb.Append("interface "); return; }
            if (source.IsEnum) { sb.Append("enum "); return; }
            if (source.IsSubclassOf(typeof(MulticastDelegate))) { sb.Append("Delegate "); return; }

            var flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.NonPublic;
            var method = source.GetMethod("PrintMembers", flags);
            var record = method != null && method.GetParameters().FirstOrDefault()?.ParameterType == typeof(StringBuilder);
            record = record || source.GetMethod("<Clone>$", flags) != null;
            record = record || source.GetProperties(flags).Any(p => p.Name == "EqualityContract");

            if (source.IsValueType) { sb.Append(record ? "record struct " : "struct "); return; }
            if (source.IsClass)
            {
                if (typeof(Delegate).IsAssignableFrom(source)) { sb.Append("Delegate "); return; }
                sb.Append(record ? "record class " : "class ");
                return;
            }
        }

        /// <summary>
        /// Adds the element's namespace.
        /// </summary>
        void AddNamespace(StringBuilder sb)
        {
            if (host != null ||
                isgen ||
                xname != null ||
                options.NamespaceStyle == EasyNamespace.None) return;

            var str = source.Namespace;
            if (str == null || str.Length == 0) return;

            if (options.NamespaceStyle == EasyNamespace.UseGlobal) sb.Append("global::");
            sb.Append(str).Append('.');
        }

        /// <summary>
        /// Adds the element's host.
        /// </summary>
        void AddHost(StringBuilder sb)
        {
            if (host == null ||
                isgen ||
                xname != null ||
                (!options.UseHost && options.NamespaceStyle == EasyNamespace.None)) return;

            var xoptions = options.With(
                useVariance: false,
                useAccessibility: false,
                useModifiers: false,
                useKind: false);

            var temp = this with { source = host, options = xoptions };
            var str = temp.WhenRegular();
            if (str.Length > 0) sb.Append(str).Append('.');
        }

        /// <summary>
        /// Adds the element's name.
        /// </summary>
        void AddName(StringBuilder sb)
        {
            if (xname != null) { sb.Append(xname); return; }

            var name = source.Name;
            var index = name.IndexOf('`'); if (index >= 0) name = name[..index];
            if (name.Length > 0 && name[^1] == '&') name = name[..^1];

            if (options.RemoveAttributeSuffix &&
                name != ATTRIBUTE &&
                name.EndsWith(ATTRIBUTE)) name = name.RemoveLast(ATTRIBUTE).ToString();

            sb.Append(name);
        }

        /// <summary>
        /// Adds the element's generic type arguments.
        /// </summary>
        void AddTypeArguments(StringBuilder sb)
        {
            if (xname != null || options.TypeArgumentsOptions == null) return;

            var args = source.GetGenericArguments();
            var used = host == null ? 0 : host.GetGenericArguments().Length;
            var need = args.Length - used;
            if (need > 0)
            {
                var xoptions = options.TypeArgumentsOptions.With(
                    useAccessibility: false,
                    useModifiers: false,
                    useKind: false);

                sb.Append('<'); for (int i = 0; i < need; i++)
                {
                    var arg = types[used + i];
                    var str = arg.EasyName(xoptions);
                    if (i > 0) sb.Append(str.Length > 0 ? ", " : ",");
                    sb.Append(str);
                }
                sb.Append('>');
            }
        }

        /// <summary>
        /// Adds the element's nullability.
        /// </summary>
        void AddNullability(StringBuilder sb)
        {
            if (sb.Length == 0 || sb[^1] == '?') return;
            if (options.NullableStyle == EasyNullable.None) return;

            if (source.IsNullableWrapper() &&
                options.NullableStyle == EasyNullable.KeepWrappers) return;

            if (source.IsNullableAnnotated() ||
                source.IsNullableWrapper())
            { sb.Append('?'); return; }
        }
    }
}