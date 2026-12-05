using Bloodborne.Formats;
using UnrestrictedSummon.Events;
using static UnrestrictedSummon.Tests.Instructions;

namespace UnrestrictedSummon.Tests;

/// <summary>What the mod's mark event may and may not do, read from its instructions (no game needed).</summary>
public sealed class MarkEventTests
{
    public static TheoryData<int> Spots => [.. SummonMap.All.SelectMany(m => m.Spots).Select(s => s.MarkEvent)];

    [Theory]
    [MemberData(nameof(Spots))]
    public void It_writes_only_its_spots_mark_and_stops_only_the_games_mark_event_of_its_spot(int markEvent)
    {
        var (map, spot) = Spot(markEvent);
        var allowed = new[]
        {
            EventCode.StopEvent(spot.MarkEvent, GameIds.MarkSlot),
            EventCode.SetFlag(spot.MarkFlag, true), EventCode.SetFlag(spot.MarkFlag, false),
            EventCode.ShowMapSfx(spot.MarkSfx), EventCode.HideMapSfx(spot.MarkSfx),
        };

        var writes = Writes(MarkEvent.Build(map, spot).Instructions).ToList();

        Assert.Equal(7, writes.Count);
        Assert.All(writes, w => Assert.Contains(allowed, a => a.SameAs(w)));
    }

    [Theory]
    [MemberData(nameof(Spots))]
    public void The_mark_is_shown_while_the_boss_lives_whatever_the_other_summons_and_quests(int markEvent)
    {
        var (map, spot) = Spot(markEvent);
        var instructions = MarkEvent.Build(map, spot).Instructions;

        var shown = Registered(instructions, MarkEvent.Show).Select(Ungrouped).ToList();

        EmevdInstruction[] expected =
        [
            EventCode.IfOwnsGoods(0, GameIds.OldHunterBell),
            EventCode.IfFlag(0, false, spot.SummonedFlag),
            EventCode.IfFlag(0, false, spot.DismissedFlag),
            EventCode.IfFlag(0, false, spot.BossDefeatedFlag),
            .. spot.ShownWhile is { } version ? [EventCode.IfFlag(0, version.State, version.Flag)] : Array.Empty<EmevdInstruction>(),
            EventCode.IfMultiplayerState(0, GameIds.OwnWorld),
        ];
        Assert.Equal(expected, shown, Same);
        // No count of summons (3:29), no other summon's flag, no rune or item but the bell.
        Assert.DoesNotContain(instructions, i => i.Is(3, 29) || i.Is(4, 5));
        Assert.DoesNotContain(instructions, i => i.SameAs(EventCode.IfFlag(MarkEvent.Show, false, spot.ExclusiveFlag)));
    }

    [Theory]
    [MemberData(nameof(Spots))]
    public void The_mark_stays_on_the_conditions_that_showed_it_while_its_flag_holds(int markEvent)
    {
        var (map, spot) = Spot(markEvent);
        var instructions = MarkEvent.Build(map, spot).Instructions;

        var shown = Registered(instructions, MarkEvent.Show).Where(i => !i.Is(3, 6)).Select(Ungrouped).ToList();
        var held = Registered(instructions, MarkEvent.Held).Select(Ungrouped).ToList();

        Assert.Equal([.. shown, Ungrouped(EventCode.IfFlag(MarkEvent.Held, true, spot.MarkFlag))], held, Same);
    }

    [Theory]
    [MemberData(nameof(Spots))]
    public void It_settles_then_stops_the_games_mark_event_before_touching_the_mark(int markEvent)
    {
        var (map, spot) = Spot(markEvent);
        var instructions = MarkEvent.Build(map, spot).Instructions;

        Assert.True(instructions[0].SameAs(EventCode.WaitFrames(MarkEvent.SettleFrames)));
        Assert.True(instructions[1].SameAs(EventCode.StopEvent(spot.MarkEvent, GameIds.MarkSlot)));
        Assert.Equal(1, Writes(instructions).Count(i => i.Is(2003, 8)));
    }

    [Theory]
    [MemberData(nameof(Spots))]
    public void A_mark_already_shown_stays_shown_as_in_the_games_mark_event(int markEvent)
    {
        var (map, spot) = Spot(markEvent);
        var instructions = MarkEvent.Build(map, spot).Instructions;

        var jump = instructions.FindIndex(i => i.SameAs(EventCode.GotoIfFlag(MarkEvent.Shown, true, spot.MarkFlag)));
        var label = instructions.FindIndex(i => i.SameAs(EventCode.Label(MarkEvent.Shown)));

        Assert.InRange(jump, 0, label - 1);
        Assert.True(instructions[label + 1].SameAs(EventCode.SetFlag(spot.MarkFlag, true)));
        Assert.True(instructions[label + 2].SameAs(EventCode.ShowMapSfx(spot.MarkSfx)));
    }

    [Theory]
    [MemberData(nameof(Spots))]
    public void It_only_ever_starts_over_and_rests_as_its_maps_summon_event(int markEvent)
    {
        var (map, spot) = Spot(markEvent);
        var built = MarkEvent.Build(map, spot);

        Assert.Equal(map.MarkEventId(spot), built.Id);
        Assert.Equal(map.RestBehavior, built.RestBehavior);
        Assert.Empty(built.Parameters);
        var ends = built.Instructions.Where(i => EventCode.Ends.Contains((i.Bank, i.Id))).ToList();
        Assert.True(Assert.Single(ends).SameAs(EventCode.Restart()));
        Assert.True(built.Instructions[^1].SameAs(EventCode.Restart()));
    }

    private static (SummonMap Map, SummonSpot Spot) Spot(int markEvent) =>
        SummonMap.All.SelectMany(m => m.Spots.Select(s => (m, s))).Single(p => p.s.MarkEvent == markEvent);
}
