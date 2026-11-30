#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static class StringComparerExtensions
{
    extension(StringComparer source)
    {
        /// <summary>
        /// Tries to obtain a comparison value based upon this comparer instance, which is set
        /// to the out argument. If no standard comparison can be found, then that argument is
        /// set to <c>null</c>.
        /// </summary>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public bool TryGetComparison([NotNullWhen(true)] out StringComparison? comparison)
        {
            comparison = source switch
            {
                var c when c == StringComparer.CurrentCulture => StringComparison.CurrentCulture,
                var c when c == StringComparer.CurrentCultureIgnoreCase => StringComparison.CurrentCultureIgnoreCase,
                var c when c == StringComparer.InvariantCulture => StringComparison.InvariantCulture,
                var c when c == StringComparer.InvariantCultureIgnoreCase => StringComparison.InvariantCultureIgnoreCase,
                var c when c == StringComparer.Ordinal => StringComparison.Ordinal,
                var c when c == StringComparer.OrdinalIgnoreCase => StringComparison.OrdinalIgnoreCase,
                _ => null
            };
            return comparison is not null;
        }
    }
}