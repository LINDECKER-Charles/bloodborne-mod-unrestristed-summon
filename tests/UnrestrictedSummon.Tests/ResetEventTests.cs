using UnrestrictedSummon.Events;
using static UnrestrictedSummon.Tests.Instructions;

namespace UnrestrictedSummon.Tests;

/// <summary>What the mod's reset event may and may not do, read from its instructions (no game needed).</summary>
public sealed class ResetEventTests
{
    public static TheoryData<string> Maps => [.. SummonMap.All.Select(m => m.Map)];

    [Theory]
    [MemberData(nameof(Maps))]
    public void It_switches_off_the_summon_flags_of_its_maps_hunters_and_nothing_else(string name)
    {
        var map = Map(name);

        var writes = Writes(ResetEvent.Build(map).Instructions).ToList();

        var expected = map.Spots.SelectMany(s => new[] { EventCode.SetFlag(s.SummonedFlag, false), EventCode.SetFlag(s.DismissedFlag, false) });
        Assert.Equal(expected, writes, Same);
    }

    [Theory]
    [MemberData(nameof(Maps))]
    public void It_writes_only_in_the_players_own_world(string name)
    {
        var instructions = ResetEvent.Build(Map(name)).Instructions;

        Assert.True(instructions[0].SameAs(EventCode.IfMultiplayerState(ResetEvent.OwnWorld, GameIds.OwnWorld)));
        Assert.True(instructions[1].SameAs(EventCode.IfGroup(EventCode.Main, true, ResetEvent.OwnWorld)));
        Assert.All(instructions.Skip(2), i => Assert.True(i.Bank >= 2000, i.ToString()));
    }

    [Theory]
    [MemberData(nameof(Maps))]
    public void It_runs_when_the_maps_summon_event_starts_over_and_never_ends_early(string name)
    {
        var map = Map(name);

        var built = ResetEvent.Build(map);

        Assert.Equal(map.ResetEventId, built.Id);
        Assert.Equal(map.RestBehavior, built.RestBehavior);
        Assert.Empty(built.Parameters);
        Assert.DoesNotContain(built.Instructions, i => EventCode.Ends.Contains((i.Bank, i.Id)));
    }

    private static SummonMap Map(string name) => SummonMap.All.Single(m => m.Map == name);
}
