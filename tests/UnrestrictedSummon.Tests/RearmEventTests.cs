using UnrestrictedSummon.Events;
using static UnrestrictedSummon.Tests.Instructions;

namespace UnrestrictedSummon.Tests;

/// <summary>What the mod's rearm event may and may not do, read from its instructions (no game needed).</summary>
public sealed class RearmEventTests
{
    public static TheoryData<string> Maps => [.. SummonMap.All.Select(m => m.Map)];

    [Theory]
    [MemberData(nameof(Maps))]
    public void It_clears_the_summon_flags_and_starts_the_summon_event_of_its_maps_hunters_and_nothing_else(string name)
    {
        var map = Map(name);

        var writes = Writes(RearmEvent.Build(map).Instructions).ToList();

        var expected = map.Spots.SelectMany(s => new[]
        {
            EventCode.SetFlag(s.SummonedFlag, false), EventCode.SetFlag(s.DismissedFlag, false), map.SummonStart(s),
        });
        Assert.Equal(expected, writes, Same);
    }

    [Theory]
    [MemberData(nameof(Maps))]
    public void A_hunter_is_rearmed_only_once_dismissed(string name)
    {
        var map = Map(name);
        var instructions = RearmEvent.Build(map).Instructions;

        Assert.All(map.Spots, spot =>
        {
            var rearm = instructions.FindIndex(i => i.SameAs(EventCode.SetFlag(spot.SummonedFlag, false)));
            Assert.True(instructions[rearm - 1].SameAs(EventCode.SkipIfFlag(3, false, spot.DismissedFlag)));
            Assert.True(instructions[rearm + 1].SameAs(EventCode.SetFlag(spot.DismissedFlag, false)));
            Assert.True(instructions[rearm + 2].SameAs(map.SummonStart(spot)));
        });
    }

    [Theory]
    [MemberData(nameof(Maps))]
    public void It_waits_for_a_hunter_dismissed_in_the_players_own_world_then_lets_the_summon_event_end(string name)
    {
        var map = Map(name);
        var instructions = RearmEvent.Build(map).Instructions;

        // Conditions only, up to the wait that lets the summon event end: nothing is written before.
        var settle = instructions.FindIndex(i => i.SameAs(EventCode.WaitSeconds(RearmEvent.SettleSeconds)));
        var waiting = instructions.Take(settle).ToList();

        Assert.All(waiting, i => Assert.InRange(i.Bank, 0, 999));

        Assert.Equal(map.Spots.Select(s => EventCode.IfFlag(RearmEvent.AnyDismissed, true, s.DismissedFlag)),
            Registered(waiting, RearmEvent.AnyDismissed), Same);
        Assert.Equal(
            [EventCode.IfMultiplayerState(RearmEvent.Left, GameIds.OwnWorld), EventCode.IfGroup(RearmEvent.Left, true, RearmEvent.AnyDismissed)],
            Registered(waiting, RearmEvent.Left), Same);
        Assert.True(Assert.Single(Registered(waiting, EventCode.Main)).SameAs(EventCode.IfGroup(EventCode.Main, true, RearmEvent.Left)));
        Assert.True(waiting[^1].SameAs(EventCode.IfGroup(EventCode.Main, true, RearmEvent.Left)));
    }

    [Theory]
    [MemberData(nameof(Maps))]
    public void It_only_ever_starts_over_and_rests_as_its_maps_summon_event(string name)
    {
        var map = Map(name);

        var built = RearmEvent.Build(map);

        Assert.Equal(map.RearmEventId, built.Id);
        Assert.Equal(map.RestBehavior, built.RestBehavior);
        Assert.Empty(built.Parameters);
        var ends = built.Instructions.Where(i => EventCode.Ends.Contains((i.Bank, i.Id))).ToList();
        Assert.True(Assert.Single(ends).SameAs(EventCode.Restart()));
        Assert.True(built.Instructions[^1].SameAs(EventCode.Restart()));
    }

    private static SummonMap Map(string name) => SummonMap.All.Single(m => m.Map == name);
}
