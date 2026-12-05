using Bloodborne.Modding;
using UnrestrictedSummon.Events;

namespace UnrestrictedSummon.Tests;

/// <summary>The tens of events other mods hold, in the bbmod registry, in the map files this mod adds to.</summary>
internal static class OtherMods
{
    /// <summary>Madaras forever: in each map that offers Madaras, a mark event of its own, the first of its ten.</summary>
    public static IReadOnlyList<(SummonMap Map, IdRange Events)> MadarasForever { get; } =
    [
        (SummonMap.ForbiddenWoods, new(12709990, 12709999)),
        (SummonMap.Byrgenwerth, new(13209990, 13209999)),
        (SummonMap.HuntersNightmare, new(13409990, 13409999)),
    ];

    /// <summary>Repair Tool, in Central Yharnam's file.</summary>
    public static (SummonMap Map, IdRange Events) RepairTool { get; } = (SummonMap.CentralYharnam, new(12419990, 12419999));
}
