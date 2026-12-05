using Bloodborne.Formats;
using Bloodborne.Tests;
using UnrestrictedSummon.Events;

namespace UnrestrictedSummon.Tests;

/// <summary>The game check against the user's dumped game (skipped without one), and against copies of it altered in memory.</summary>
public sealed class GameCheckTests
{
    public static TheoryData<string> Maps => [.. SummonMap.All.Select(m => m.Map)];

    [Fact]
    public void The_dumped_game_is_the_one_the_mod_was_made_for()
    {
        GameCheck.Check(TestGame.Require());
    }

    [Theory]
    [MemberData(nameof(Maps))]
    public void Each_map_starts_its_marks_and_summons_as_the_catalog_says(string name)
    {
        var map = Map(name);

        Assert.Empty(GameCheck.Problems(map, GameCheck.ReadEvents(TestGame.Require(), map.EventsPath)));
    }

    [Fact]
    public void A_summon_that_also_counts_the_summons_present_is_refused()
    {
        // The mod drives the mark only: a summon event that tested anything else could refuse the bell under it.
        var map = SummonMap.ForbiddenWoods;
        var events = GameCheck.ReadEvents(TestGame.Require(), map.EventsPath);
        var summon = events.Find(map.SummonEvent)!;

        // Appended: the parameters of the event keep their instruction indices. 3:29: fewer than 2 clients of type 0.
        summon.Instructions.Add(new EmevdInstruction(3, 29, new byte[] { unchecked((byte)GameIds.SummonGroup), 0, 3, 2 }));

        Assert.Contains(GameCheck.Problems(map, events), p => p.Contains("n'attend plus seulement la cloche", StringComparison.Ordinal));
    }

    [Fact]
    public void A_summon_event_that_starts_over_after_its_summon_is_refused()
    {
        // The mod starts the summon event again once the hunter is dismissed: by then it must have ended.
        var map = SummonMap.ForbiddenWoods;
        var events = GameCheck.ReadEvents(TestGame.Require(), map.EventsPath);

        events.Find(map.SummonEvent)!.Instructions.Add(EventCode.Restart());

        Assert.Contains(GameCheck.Problems(map, events), p => p.Contains("ne se termine plus d'elle-même", StringComparison.Ordinal));
    }

    [Fact]
    public void The_seconds_after_the_summon_are_its_timed_waits_and_nothing_else_may_follow_it()
    {
        EmevdInstruction[] tail =
        [
            EventCode.SummonNpc(5, 2700921, 2702913, 12704421, 12704431), EventCode.SetFlag(1, true), EventCode.WaitSeconds(5f),
            EventCode.ShowMapSfx(1),
        ];

        Assert.Equal(5f, GameCheck.SecondsAfterSummon([EventCode.WaitSeconds(30f), .. tail]));
        Assert.Null(GameCheck.SecondsAfterSummon([.. tail, EventCode.Restart()]));
        Assert.Null(GameCheck.SecondsAfterSummon([.. tail, EventCode.IfGroup(EventCode.Main, true, 1)]));
        Assert.Null(GameCheck.SecondsAfterSummon([.. tail, EventCode.WaitFrames(10)]));
    }

    [Fact]
    public void A_mark_started_with_other_flags_is_refused()
    {
        var map = SummonMap.HuntersNightmare;
        var spot = map.Spots[1];
        var events = GameCheck.ReadEvents(TestGame.Require(), map.EventsPath);
        var constructor = events.Find(0)!;
        var line = constructor.Instructions.FindIndex(i => i.Is(2000, 0) && BitConverter.ToInt32(i.Arguments.Span[4..]) == spot.MarkEvent);
        Assert.True(line >= 0);

        constructor.Instructions[line] = EventCode.Start(GameIds.MarkSlot, spot.MarkEvent, spot.MarkFlag + 1, spot.MarkSfx, spot.SummonedFlag,
            spot.DismissedFlag, spot.BossDefeatedFlag, spot.ExclusiveFlag);

        Assert.Contains(GameCheck.Problems(map, events), p => p.Contains($"{spot.Hunter} : l'événement 0 ne lance plus la marque", StringComparison.Ordinal));
    }

    [Fact]
    public void A_map_already_holding_an_event_of_the_mod_is_refused()
    {
        var map = SummonMap.ResearchHall;
        var events = GameCheck.ReadEvents(TestGame.Require(), map.EventsPath);

        events.Events.Add(new EmevdEvent(map.ResetEventId, 0, []));

        Assert.Contains(GameCheck.Problems(map, events), p => p.Contains($"{map.ResetEventId} existe déjà", StringComparison.Ordinal));
    }

    [Fact]
    public void A_summon_event_that_changed_its_rest_behavior_is_refused()
    {
        var map = SummonMap.ResearchHall;
        var events = GameCheck.ReadEvents(TestGame.Require(), map.EventsPath);
        var summon = events.Find(map.SummonEvent)!;

        events.Events[events.Events.IndexOf(summon)] = new EmevdEvent(summon.Id, 1, summon.Instructions, summon.Parameters);

        Assert.Contains(GameCheck.Problems(map, events), p => p.Contains("au repos", StringComparison.Ordinal));
    }

    [Fact]
    public void Parameters_are_copied_into_the_started_instructions()
    {
        var started = new EmevdEvent(1, 0, [EventCode.SetFlag(0, true)], [new EmevdParameter(0, 0, 4, 4, 0)]);

        var instructions = GameCheck.Started(started, [0, 0, 0, 0, 0x9d, 0x1a, 0, 0]);

        Assert.True(Assert.Single(instructions!).SameAs(EventCode.SetFlag(6813, true)));
    }

    [Theory]
    [InlineData(1, 0, 0, 4)]
    [InlineData(0, 0, 6, 4)]
    [InlineData(0, 6, 0, 4)]
    public void Parameters_reaching_outside_their_arguments_are_refused(long instruction, long target, long source, int count)
    {
        var started = new EmevdEvent(1, 0, [EventCode.SetFlag(0, true)], [new EmevdParameter(instruction, target, source, count, 0)]);

        Assert.Null(GameCheck.Started(started, new byte[8]));
    }

    private static SummonMap Map(string name) => SummonMap.All.Single(m => m.Map == name);
}
