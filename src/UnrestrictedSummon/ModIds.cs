using Bloodborne.Modding;

namespace UnrestrictedSummon;

/// <summary>
/// The identifiers this mod owns, to be registered for <c>unrestricted-summon</c> in the bbmod registry
/// (<c>lib/bloodborne-formats/docs/bbmod/REGISTRE.md</c>): a ten of events (<c>…9980-…9989</c>) in each map file it adds
/// to, each free in the game (no event, no instruction argument, no talk script uses them). The mod owns no event flag:
/// it writes only the game's own summon flags, as the game's mark and summon events do.
/// </summary>
internal static class ModIds
{
    public const string PackageId = "unrestricted-summon";

    /// <summary>Events added to <c>event/m23_00_00_00.emevd.dcx</c>.</summary>
    public static readonly IdRange OldYharnamEvents = new(12309980, 12309989);

    /// <summary>Events added to <c>event/m24_00_00_00.emevd.dcx</c>.</summary>
    public static readonly IdRange CathedralWardEvents = new(12409980, 12409989);

    /// <summary>Events added to <c>event/m24_01_00_00.emevd.dcx</c>.</summary>
    public static readonly IdRange CentralYharnamEvents = new(12419980, 12419989);

    /// <summary>Events added to <c>event/m24_02_00_00.emevd.dcx</c>.</summary>
    public static readonly IdRange UpperCathedralWardEvents = new(12429980, 12429989);

    /// <summary>Events added to <c>event/m27_00_00_00.emevd.dcx</c>.</summary>
    public static readonly IdRange ForbiddenWoodsEvents = new(12709980, 12709989);

    /// <summary>Events added to <c>event/m28_00_00_00.emevd.dcx</c>.</summary>
    public static readonly IdRange YahargulEvents = new(12809980, 12809989);

    /// <summary>Events added to <c>event/m32_00_00_00.emevd.dcx</c>.</summary>
    public static readonly IdRange ByrgenwerthEvents = new(13209980, 13209989);

    /// <summary>Events added to <c>event/m34_00_00_00.emevd.dcx</c>.</summary>
    public static readonly IdRange HuntersNightmareEvents = new(13409980, 13409989);

    /// <summary>Events added to <c>event/m35_00_00_00.emevd.dcx</c>.</summary>
    public static readonly IdRange ResearchHallEvents = new(13509980, 13509989);

    public static IReadOnlyList<IdRange> Events { get; } =
    [
        OldYharnamEvents, CathedralWardEvents, CentralYharnamEvents, UpperCathedralWardEvents, ForbiddenWoodsEvents,
        YahargulEvents, ByrgenwerthEvents, HuntersNightmareEvents, ResearchHallEvents,
    ];

    public static Reservations Reservations { get; } = new([], Events, []);
}
