using Bloodborne.Formats;
using Bloodborne.Modding;

namespace UnrestrictedSummon.Events;

/// <summary>
/// A map that offers NPC summons: its summon event (one, started once per hunter in its own slot), the marks it offers,
/// and the ten of events the mod adds to its file (<see cref="ModIds"/>): <see cref="ResetEventId"/>,
/// <see cref="RearmEventId"/>, then one mark event per spot, in the order of <see cref="Spots"/>.
/// </summary>
/// <param name="Map">The map, as its files are named (<c>m27_00_00_00</c>).</param>
/// <param name="Place">The map's name, for messages.</param>
/// <param name="SummonEvent">The game's summon event of the map.</param>
/// <param name="RestBehavior">
/// The rest behaviour of the map's summon and mark events in the EMEVD (1: they start over when the game rests the map;
/// 0: they do not, and wait for the next map load). Bloodborne has no rest in place: which of its reloads count as a rest
/// is to be confirmed in game. The mod's events take the same value, so that a mark never comes back while the summon
/// event cannot answer the bell.
/// </param>
/// <param name="Events">The mod's events in the map's file.</param>
/// <param name="Spots">Every summon mark of the map, as its event 0 starts them.</param>
internal sealed record SummonMap(
    string Map,
    string Place,
    int SummonEvent,
    uint RestBehavior,
    IdRange Events,
    IReadOnlyList<SummonSpot> Spots)
{
    /// <summary>Old Yharnam: Blood-starved Beast (12301800), Darkbeast Paarl (12301700).</summary>
    public static SummonMap OldYharnam { get; } = new("m23_00_00_00", "Old Yharnam", 12304410, 1, ModIds.OldYharnamEvents,
    [
        new("Vileblood Hunter Alfred", 12304400, 12304440, 2303400, 12304420, 12304430, 12301800, 6001, 0, 0, 2300740, 2302720, 10576),
        new("Defector Antal", 12304401, 12304441, 2303910, 12304421, 12304431, 12301700, 12304422, 1, 0, 2300930, 2302910, 10568),
        new("Yamamura the Wanderer", 12304402, 12304442, 2303911, 12304422, 12304432, 12301700, 12304421, 2, 5, 2300931, 2302913, 10564),
    ]);

    /// <summary>Cathedral Ward: Vicar Amelia (12401800).</summary>
    public static SummonMap CathedralWard { get; } = new("m24_00_00_00", "Cathedral Ward", 12404410, 1, ModIds.CathedralWardEvents,
    [
        new("Henriett", 12404400, 12404440, 2403910, 12404420, 12404430, 12401800, 6001, 0, 0, 2400910, 2402910, 10567),
    ]);

    /// <summary>Central Yharnam: Cleric Beast (12411700).</summary>
    public static SummonMap CentralYharnam { get; } = new("m24_01_00_00", "Central Yharnam", 12414410, 1, ModIds.CentralYharnamEvents,
    [
        new("Father Gascoigne", 12414400, 12414440, 2413230, 12414420, 12414430, 12411700, 6001, 0, 7, 2410158, 2412920, 10575),
        new("Vileblood Hunter Alfred", 12414401, 12414441, 2413233, 12414421, 12414431, 12411700, 6001, 1, 0, 2410740, 2412921, 10576),
    ]);

    /// <summary>Upper Cathedral Ward: Ebrietas, Daughter of the Cosmos (12421800).</summary>
    public static SummonMap UpperCathedralWard { get; } = new("m24_02_00_00", "Upper Cathedral Ward", 12424410, 1, ModIds.UpperCathedralWardEvents,
    [
        new("Mensis Scholar Damian", 12424400, 12424440, 2423910, 12424420, 12424430, 12421800, 6001, 0, 0, 2420910, 2422910, 10566),
    ]);

    /// <summary>Forbidden Woods: Shadows of Yharnam (12701800).</summary>
    public static SummonMap ForbiddenWoods { get; } = new("m27_00_00_00", "Forbidden Woods", 12704410, 1, ModIds.ForbiddenWoodsEvents,
    [
        new("Old Hunter Henryk", 12704400, 12704440, 2703910, 12704420, 12704430, 12701800, 6001, 0, 5, 2700920, 2702910, 10561),
        new("Younger Madaras Twin", 12704401, 12704441, 2703911, 12704421, 12704431, 12701800, 6001, 1, 5, 2700921, 2702913, 10565),
    ]);

    /// <summary>Yahar'gul, Unseen Village: The One Reborn (12801800).</summary>
    public static SummonMap Yahargul { get; } = new("m28_00_00_00", "Yahar'gul, Unseen Village", 12804410, 1, ModIds.YahargulEvents,
    [
        new("Yamamura the Wanderer", 12804400, 12804440, 2803920, 12804420, 12804430, 12801800, 12804421, 0, 5, 2800910, 2802910, 10564),
        new("Defector Antal", 12804401, 12804441, 2803921, 12804421, 12804431, 12801800, 12804420, 1, 0, 2800911, 2802913, 10568),
    ]);

    /// <summary>Byrgenwerth: Rom, the Vacuous Spider (13201800).</summary>
    public static SummonMap Byrgenwerth { get; } = new("m32_00_00_00", "Byrgenwerth", 13204410, 1, ModIds.ByrgenwerthEvents,
    [
        new("Mensis Scholar Damian", 13204400, 13204440, 3203910, 13204420, 13204430, 13201800, 6001, 0, 0, 3200910, 3202910, 10566),
        new("Younger Madaras Twin", 13204401, 13204441, 3203911, 13204421, 13204431, 13201800, 13204420, 1, 5, 3200911, 3202913, 10565),
        new("Old Hunter Henryk", 13204402, 13204442, 3203912, 13204422, 13204432, 13201800, 13204420, 2, 5, 3200912, 3202914, 10561),
    ]);

    /// <summary>
    /// The Hunter's Nightmare (The Old Hunters): Ludwig (13401800), Laurence, the First Vicar (13401850). Before each boss,
    /// Valtr stands at one place in two versions: the Master of the League, then the Beast Eater once the player is the
    /// League's master.
    /// </summary>
    public static SummonMap HuntersNightmare { get; } = new("m34_00_00_00", "Hunter's Nightmare", 13404410, 1, ModIds.HuntersNightmareEvents,
    [
        new("Henriett", 13404401, 13404441, 3403911, 13404421, 13404431, 13401800, 6001, 1, 0, 3400921, 3402921, 10567),
        new("Valtr, Master of the League", 13404402, 13404442, 3403912, 13404422, 13404432, 13401800, 13404421, 2, 6, 3400922, 3402922, 10562,
            new(GameIds.LeagueMasterFlag, false)),
        new("Valtr, Beast Eater", 13404403, 13404443, 3403913, 13404423, 13404433, 13401800, 13404421, 3, 6, 3400923, 3402923, 10563,
            new(GameIds.LeagueMasterFlag, true)),
        new("Younger Madaras Twin", 13404404, 13404444, 3403914, 13404424, 13404434, 13401800, 13404421, 4, 5, 3400924, 3402924, 10565),
        new("Valtr, Master of the League", 13404405, 13404445, 3403915, 13404425, 13404435, 13401850, 13404421, 5, 6, 3400925, 3402925, 10562,
            new(GameIds.LeagueMasterFlag, false)),
        new("Valtr, Beast Eater", 13404406, 13404446, 3403916, 13404426, 13404436, 13401850, 13404421, 6, 6, 3400926, 3402926, 10563,
            new(GameIds.LeagueMasterFlag, true)),
    ]);

    /// <summary>
    /// The Research Hall (The Old Hunters): Living Failures (13501850). Its summon and mark events have rest behaviour 0:
    /// they only start over with a map load.
    /// </summary>
    public static SummonMap ResearchHall { get; } = new("m35_00_00_00", "Research Hall", 13504410, 0, ModIds.ResearchHallEvents,
    [
        new("Yamamura the Wanderer", 13504400, 13504440, 3503910, 13504420, 13504430, 13501850, 6001, 0, 5, 3500940, 3502920, 10564),
    ]);

    /// <summary>Every map that offers an NPC summon, read from all the event files of the game, chalice dungeons aside.</summary>
    public static IReadOnlyList<SummonMap> All { get; } =
    [
        OldYharnam, CathedralWard, CentralYharnam, UpperCathedralWard, ForbiddenWoods, Yahargul, Byrgenwerth, HuntersNightmare,
        ResearchHall,
    ];

    /// <summary>The map's event file, under <c>dvdroot_ps4</c>.</summary>
    public string EventsPath => $"event/{Map}.emevd.dcx";

    /// <summary>The mod's event that lets every hunter of the map be summoned again, when the map's events start over.</summary>
    public long ResetEventId => Events.First;

    /// <summary>The mod's event that offers again a hunter whose phantom left, without waiting for a reload.</summary>
    public long RearmEventId => Events.First + 1;

    /// <summary>The mod's mark event of <paramref name="spot"/>, which must be one of <see cref="Spots"/>.</summary>
    public long MarkEventId(SummonSpot spot)
    {
        var index = Spots.ToList().IndexOf(spot);
        if (index < 0)
        {
            throw new ArgumentException($"{spot.Hunter} ({spot.MarkEvent}) n'est pas une marque de {Place}.", nameof(spot));
        }

        return Events.First + 2 + index;
    }

    /// <summary>Every event the mod adds to the map's file: the reset event, the rearm event, then the mark events.</summary>
    public IEnumerable<long> EventIds => [ResetEventId, RearmEventId, .. Spots.Select(MarkEventId)];

    /// <summary>
    /// The line of event 0 that starts the map's summon event for <paramref name="spot"/>, in the spot's slot, with the
    /// arguments its parameters copy in (<see cref="GameCheck"/> proves the game holds it).
    /// </summary>
    public EmevdInstruction SummonStart(SummonSpot spot)
    {
        ArgumentNullException.ThrowIfNull(spot);
        return EventCode.Start(spot.SummonSlot, SummonEvent, spot.SummonType, spot.Npc, spot.SummonPoint, spot.SummonedFlag,
            spot.DismissedFlag, spot.MarkFlag, spot.BossDefeatedFlag, spot.ActionButton);
    }
}
