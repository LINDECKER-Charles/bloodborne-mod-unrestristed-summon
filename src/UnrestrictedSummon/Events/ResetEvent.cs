using Bloodborne.Formats;

namespace UnrestrictedSummon.Events;

/// <summary>
/// The event that makes every hunter of a <see cref="SummonMap"/> summonable again: each time the map's events start over
/// (a map load, and a rest where the map's summon event has rest behaviour 1), in the player's own world, it switches off
/// the flags the engine keeps on a summon, "summoned" and "dismissed". Their marks then come back on the mod's conditions,
/// and the game's summon event, waiting again, answers the bell.
/// <para>
/// No game event clears these flags: whether the engine does on a reload is to be confirmed in game (docs/TECHNICAL.md).
/// If it does, this event only repeats it. Either way it assumes no phantom is present when the map's events start over,
/// which a reload ensures by sending them home.
/// </para>
/// </summary>
internal static class ResetEvent
{
    /// <summary>The condition group that waits for the player's own world.</summary>
    public const sbyte OwnWorld = 1;

    public static EmevdEvent Build(SummonMap map)
    {
        ArgumentNullException.ThrowIfNull(map);
        return new EmevdEvent(map.ResetEventId, map.RestBehavior,
        [
            EventCode.IfMultiplayerState(OwnWorld, GameIds.OwnWorld),
            EventCode.IfGroup(EventCode.Main, true, OwnWorld),
            .. map.Spots.SelectMany(spot => new[]
            {
                EventCode.SetFlag(spot.SummonedFlag, false),
                EventCode.SetFlag(spot.DismissedFlag, false),
            }),
        ]);
    }
}
