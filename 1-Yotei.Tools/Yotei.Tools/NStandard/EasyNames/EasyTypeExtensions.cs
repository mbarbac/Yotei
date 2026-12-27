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
    /// /// Obtains the C#-alike easy name representation of this element, using default options.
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
        source.ThrowWhenNull();
        options.ThrowWhenNull();

        var types = source.GetGenericArguments();
        return EasyName(source, types, options);
    }

    // ----------------------------------------------------

    /// <summary>
    /// Invoked to obtain the type's easy name, once the generic closed/bounded generic arguments,
    /// if any, have been captured (because otherwise they are lost through recursion).
    /// </summary>
    static string EasyName(this Type source, Type[] types, EasyType options)
    {
        // Shortcuts...
        if (options.UsePlaceHolder) return string.Empty;
        if (source.IsArray) return WhenArray(source, options);
        if (source.IsPointer) return WhenPointer(source, options);
        if (source.IsNullableWrapper()) return WhenWrapper(source, options);

        // Working data...
        var sb = new StringBuilder();
        var isgen = source.IsGenericAlike();
        var host = source.DeclaringType;
        var xname = options.UseSpecialNames ? source.ToSpecialName() : null;

        // Add element's variance...
        static void AddVariance(StringBuilder sb, Type source, EasyType options)
        {
            if (!options.UseVariance) return;
            if (!source.IsGenericParameter) return;

            var gpa = source.GenericParameterAttributes;
            var variance = gpa & GenericParameterAttributes.VarianceMask;

            if ((variance & GenericParameterAttributes.Covariant) != 0) sb.Append("out ");
            if ((variance & GenericParameterAttributes.Contravariant) != 0) sb.Append("in ");
        }
        AddVariance(sb, source, options);

        // Add element's accessibility modifiers...
        static void AddAccessibility(StringBuilder sb, Type source, EasyType options)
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
        AddAccessibility(sb, source, options);

        // Add element's standard modifiers...
        static void AddModifiers(StringBuilder sb, Type source, EasyType options)
        {
            if (!options.UseModifiers) return;

            // This combinations are what the compiler uses...
            if (source.IsAbstract && source.IsSealed) { sb.Append("static "); return; }
            if (source.IsAbstract && !source.IsInterface) { sb.Append("abstract "); return; }
            if (source.IsSealed && !source.IsValueType) { sb.Append("sealed "); return; }
        }
        AddModifiers(sb, source, options);

        // Add element's kind...
        static void AddKind(StringBuilder sb, Type source, EasyType options)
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
        AddKind(sb, source, options);

        // Add element's namespace...
        static void AddNamespace(StringBuilder sb, Type source, EasyType options,
            Type? host,
            bool isgen,
            string? xname)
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
        AddNamespace(sb, source, options, host, isgen, xname);

        // Add element's host...
        static void AddHost(StringBuilder sb, EasyType options, Type? host,
            bool isgen,
            string? xname,
            Type[] types)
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

            var str = host.EasyName(types, xoptions);
            if (str.Length > 0) sb.Append(str).Append('.');
        }
        AddHost(sb, options, host, isgen, xname, types);

        // Add element's name...
        static void AddName(StringBuilder sb, Type source, EasyType options, string? xname)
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
        AddName(sb, source, options, xname);

        // Add element's generic arguments...
        static void AddGenerics(
            StringBuilder sb, Type source, EasyType options,
            Type? host,
            string? xname,
            Type[] types)
        {
            if (xname != null || options.TypeArgumentsOptions == null) return;

            var xoptions = options.TypeArgumentsOptions.With(
                useAccessibility: false,
                useModifiers: false,
                useKind: false);

            var args = source.GetGenericArguments();
            var used = host == null ? 0 : host.GetGenericArguments().Length;
            var need = args.Length - used;

            if (need > 0)
            {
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
        AddGenerics(sb, source, options, host, xname, types);

        // Add element's nullability...
        static void AddNullability(StringBuilder sb, Type source, EasyType options)
        {
            if (sb.Length == 0 || sb[^1] == '?') return;
            if (options.NullableStyle == EasyNullable.None) return;

            // No wrappers should reach this point...
            if (source.IsNullableAnnotated()) { sb.Append('?'); return; }
        }
        AddNullability(sb, source, options);

        // Finishing...
        return sb.ToString();

        // ------------------------------------------------

        /// <summary>
        /// Invoked when the source is an array.
        /// </summary>
        static string WhenArray(Type source, EasyType options)
        {
            var xoptions = options with
            { UseVariance = false, UseAccessibility = false, UseModifiers = false, UseKind = false };

            var arg = source.GetElementType();
            var str = arg!.EasyName(xoptions);
            if (string.IsNullOrEmpty(str)) return string.Empty;

            var rank = source.GetArrayRank();
            str = $"{str}[{new string(',', rank - 1)}]";

            var sb = new StringBuilder();
            AddVariance(sb, source, options);
            AddAccessibility(sb, source, options);
            AddModifiers(sb, source, options);
            AddKind(sb, source, options);

            if (sb.Length > 0 && sb[^1] != ' ') sb.Append(' ');
            sb.Append(str);

            AddNullability(sb, source, options);
            return sb.ToString();
        }

        // ------------------------------------------------

        /// <summary>
        /// Invoked when the source is a pointer.
        /// </summary>
        static string WhenPointer(Type source, EasyType options)
        {
            var xoptions = options with
            { UseVariance = false, UseAccessibility = false, UseModifiers = false, UseKind = false };

            var arg = source.GetElementType();
            var str = arg!.EasyName(xoptions);
            if (string.IsNullOrEmpty(str)) return string.Empty;

            var sb = new StringBuilder();
            AddVariance(sb, source, options);
            AddAccessibility(sb, source, options);
            AddModifiers(sb, source, options);
            AddKind(sb, source, options);

            if (sb.Length > 0 && sb[^1] != ' ') sb.Append(' ');
            sb.Append(str).Append('*');

            return sb.ToString();
        }

        // ------------------------------------------------

        /// <summary>
        /// Invoked when the source is a wrapper.
        /// </summary>
        static string WhenWrapper(Type source, EasyType options)
        {
            // Case: use nullable annotations...
            if (options.NullableStyle == EasyNullable.UseAnnotations)
            {
                var xoptions = options.With(
                    useVariance: false, useAccessibility: false, useModifiers: false, useKind: false);

                var arg = source.GetGenericArguments()[0];
                var str = arg.EasyName(xoptions);
                if (str.Length == 0) return string.Empty;

                var sb = new StringBuilder();
                AddVariance(sb, source, options);
                AddAccessibility(sb, source, options);
                AddModifiers(sb, source, options);
                AddKind(sb, source, options);

                if (sb.Length > 0 && sb[^1] != ' ') sb.Append(' ');
                sb.Append(str);
                if (sb[^1] != '?') sb.Append('?');

                return sb.ToString();
            }

            // Case: keep wrappers...
            if (options.NullableStyle == EasyNullable.KeepWrappers)
            {
                var xoptions = options.With(
                    useVariance: false, useAccessibility: false, useModifiers: false, useKind: false);

                var arg = source.GetGenericArguments()[0];
                var str = arg.EasyName(xoptions);
                if (str.Length == 0) return string.Empty;

                var sb = new StringBuilder();
                AddVariance(sb, source, options);
                AddAccessibility(sb, source, options);
                AddModifiers(sb, source, options);
                AddKind(sb, source, options);

                if (sb.Length > 0 && sb[^1] != ' ') sb.Append(' ');
                var name = GetNullableWrapperName(source, options);
                sb.Append($"{name}<{str}>");

                return sb.ToString();
            }

            // Case: no nullability used...
            var temp = GetNullableWrapperName(source, options);
            return temp;
        }

        /// <summary>
        /// Quick & dirty way of obtaining the envelop's name.
        /// </summary>
        static string GetNullableWrapperName(Type source, EasyType options)
        {
            var expand = options.NamespaceStyle != EasyNamespace.None;
            var global = options.NamespaceStyle == EasyNamespace.UseGlobal;

            var name = source.IsCLRNullableWrapper()
                ? (expand ? "System.Nullable" : "Nullable")
                : (expand ? "Yotei.Tools.IsNullable" : "IsNullable");

            if (global) name = $"global::{name}";
            return name;
        }
    }
}