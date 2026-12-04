#if NETSTANDARD2_0
namespace Yotei.Tools.NStd20.Tests;
#else
namespace Yotei.Tools.Tests;
#endif

// ========================================================
public class Item_Test
{
    // ----------------------------------------------------

    public static Item<int> Item(int value) => new(value);
}