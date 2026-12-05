using Bloodborne.Formats;

namespace UnrestrictedSummon.Events;

/// <summary>
/// The event that offers a hunter again once their phantom left (died, sent home, or the boss beaten), without waiting
/// for the map to reload. The game's summon event of the hunter summons once, then ends; the engine raises "summoned",
/// then "dismissed" when the phantom leaves. In the player's own world, as soon as one hunter of the map is dismissed,
/// this event lets the game's summon event finish (<see cref="SettleSeconds"/>), then, for each dismissed hunter, clears
/// "summoned" and "dismissed" and starts the game's summon event again, with the very line of event 0 that started it.
/// The mark then comes back on the mod's conditions (<see cref="MarkEvent"/>), and the bell is answered again.
/// <para>
/// The game starts an ended event again the same way: common event 9350 (insight) is started in slot 0 when the player
/// first meets the Blood-starved Beast, then again when it dies, both in one load when it falls at the first meeting
/// (m23 events 12301802 and 12301800). Whether the engine summons a hunter whose phantom died in the same load is to be
/// confirmed in game (docs/TECHNICAL.md).
/// </para>
/// </summary>
internal static class RearmEvent
{
    /// <summary>
    /// Seconds left to the game's summon event, once a hunter is dismissed, to end by itself before it is started again:
    /// it waits 5 s after its summon (<see cref="GameCheck"/> refuses a game where it would wait as long as this).
    /// </summary>
    public const float SettleSeconds = 10f;

    /// <summary>The OR group: one of the map's hunters is dismissed.</summary>
    public const sbyte AnyDismissed = -1;

    /// <summary>The condition group that starts the rearm: in the player's own world, one hunter dismissed.</summary>
    public const sbyte Left = 1;

    public static EmevdEvent Build(SummonMap map)
    {
        ArgumentNullException.ThrowIfNull(map);
        return new EmevdEvent(map.RearmEventId, map.RestBehavior,
        [
            .. map.Spots.Select(spot => EventCode.IfFlag(AnyDismissed, true, spot.DismissedFlag)),
            EventCode.IfMultiplayerState(Left, GameIds.OwnWorld),
            EventCode.IfGroup(Left, true, AnyDismissed),
            EventCode.IfGroup(EventCode.Main, true, Left),
            EventCode.WaitSeconds(SettleSeconds),
            .. map.Spots.SelectMany(spot => Rearm(map, spot)),
            EventCode.Restart(),
        ]);
    }

    /// <summary>Offers <paramref name="spot"/>'s hunter again if dismissed: their summon flags cleared, their summon event started.</summary>
    private static IEnumerable<EmevdInstruction> Rearm(SummonMap map, SummonSpot spot)
    {
        EmevdInstruction[] rearm =
        [
            EventCode.SetFlag(spot.SummonedFlag, false),
            EventCode.SetFlag(spot.DismissedFlag, false),
            map.SummonStart(spot),
        ];
        return [EventCode.SkipIfFlag(checked((byte)rearm.Length), false, spot.DismissedFlag), .. rearm];
    }
}
