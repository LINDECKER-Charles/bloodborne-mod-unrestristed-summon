using Bloodborne.Formats;

namespace UnrestrictedSummon.Events;

/// <summary>
/// The event the mod puts in place of the game's mark event of a <see cref="SummonSpot"/>. The game's shows the mark only
/// while a list of conditions holds: fewer than two summons present, no other summon taking the place, the hunter's quest
/// at the right stage, a rune worn, an item owned. This one shows it while the boss is alive, the hunter is not summoned
/// and was not dismissed, and the player owns the Old Hunter Bell, without which the game's summon event never answers.
/// <para>
/// It keeps the game's mark event's own shape (a mark already on stays on when the event starts over) and drives the
/// game's mark (its flag and its effect), so the game's summon event brings the hunter in unchanged. It lets the game's
/// mark event settle each time both start, then stops it: the mark then has one owner. Should the game's event run anyway,
/// the mark is shown again as soon as it is taken away under this one.
/// </para>
/// </summary>
internal static class MarkEvent
{
    /// <summary>Frames left to the game's mark event, each time both start, before it is stopped.</summary>
    public const int SettleFrames = 10;

    /// <summary>The condition group that shows the mark.</summary>
    public const sbyte Show = 1;

    /// <summary>The condition group that holds while the mark stays.</summary>
    public const sbyte Held = 2;

    /// <summary>The condition group that takes the mark away.</summary>
    public const sbyte Withdrawn = 3;

    /// <summary>The label of the mark shown, as in the game's mark event.</summary>
    public const byte Shown = 0;

    /// <summary>The mod's mark event of <paramref name="spot"/>, one of <paramref name="map"/>'s.</summary>
    public static EmevdEvent Build(SummonMap map, SummonSpot spot)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(spot);
        return new EmevdEvent(map.MarkEventId(spot), map.RestBehavior,
        [
            EventCode.WaitFrames(SettleFrames),
            EventCode.StopEvent(spot.MarkEvent, GameIds.MarkSlot),
            EventCode.GotoIfFlag(Shown, true, spot.MarkFlag),
            EventCode.SetFlag(spot.MarkFlag, false),
            EventCode.HideMapSfx(spot.MarkSfx),
            .. Offered(Show, spot),
            EventCode.IfMultiplayerState(Show, GameIds.OwnWorld),
            EventCode.IfGroup(EventCode.Main, true, Show),
            EventCode.Label(Shown),
            EventCode.SetFlag(spot.MarkFlag, true),
            EventCode.ShowMapSfx(spot.MarkSfx),
            .. Offered(Held, spot),
            EventCode.IfFlag(Held, true, spot.MarkFlag),
            EventCode.IfMultiplayerState(Withdrawn, GameIds.OwnWorld),
            EventCode.IfGroup(Withdrawn, false, Held),
            EventCode.IfGroup(EventCode.Main, true, Withdrawn),
            EventCode.SetFlag(spot.MarkFlag, false),
            EventCode.HideMapSfx(spot.MarkSfx),
            EventCode.Restart(),
        ]);
    }

    /// <summary>
    /// Registers in <paramref name="group"/> the conditions of the mark: the bell owned, the hunter neither summoned nor
    /// dismissed, the boss alive, and for a hunter in two versions, the version's state.
    /// </summary>
    internal static IEnumerable<EmevdInstruction> Offered(sbyte group, SummonSpot spot)
    {
        yield return EventCode.IfOwnsGoods(group, GameIds.OldHunterBell);
        yield return EventCode.IfFlag(group, false, spot.SummonedFlag);
        yield return EventCode.IfFlag(group, false, spot.DismissedFlag);
        yield return EventCode.IfFlag(group, false, spot.BossDefeatedFlag);
        if (spot.ShownWhile is { } version)
        {
            yield return EventCode.IfFlag(group, version.State, version.Flag);
        }
    }
}
