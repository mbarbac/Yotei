#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20;
#else
namespace Yotei.Tools;
#endif

// ========================================================
public static partial class ROSpanExtensions
{
    /// <summary>
    /// Returns a new instance that is a clone of the original one. If requested, its elements
    /// also are deep clones of the original ones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="deep"></param>
    /// <returns></returns>
    public static ReadOnlySpan<T> Clone<T>(this ReadOnlySpan<T> source, bool deep = false)
    {
        var span = source.ToArray();
        if (deep) for (int i = 0; i < source.Length; i++) span[i] = source[i].TryClone()!;
        return span;
    }
}