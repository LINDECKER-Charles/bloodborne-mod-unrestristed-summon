using System.Globalization;
using UnrestrictedSummon.Events;

namespace UnrestrictedSummon.Tests;

/// <summary>The catalog of summons and the identifiers the mod owns (no game needed).</summary>
public sealed class CatalogTests
{
    [Fact]
    public void The_mod_adds_its_events_in_its_own_ten_of_each_map_numbered_after_the_map()
    {
        Assert.Equal(SummonMap.All.Count, SummonMap.All.Select(m => m.Map).Distinct().Count());
        Assert.Equal(ModIds.Events, SummonMap.All.Select(m => m.Events));
        foreach (var map in SummonMap.All)
        {
            var ids = map.EventIds.ToList();
            Assert.Equal(map.Spots.Count + 2, ids.Distinct().Count());
            Assert.All(ids, id => Assert.True(map.Events.Contains(id), $"{id} hors de {map.Events}"));
            Assert.Equal(map.Events.First, map.ResetEventId);
            Assert.Equal(map.Events.First + 1, map.RearmEventId);
            Assert.Equal(9980, map.Events.First % 10000);
            Assert.Equal(9, map.Events.Last - map.Events.First);
            // A map event is numbered after its area and block: 12309980 for m23_00, 12419980 for m24_01.
            Assert.StartsWith($"1{map.Map[1..3]}{map.Map[5]}", map.Events.First.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        Assert.Empty(ModIds.Reservations.EventFlags);
        Assert.Empty(ModIds.Reservations.Texts);
    }

    [Fact]
    public void The_mods_tens_overlap_none_of_the_other_mods_in_the_same_files()
    {
        var others = OtherMods.MadarasForever.Append(OtherMods.RepairTool).Select(o => o.Events).ToList();

        Assert.All(ModIds.Events, ours => Assert.DoesNotContain(others, ours.Overlaps));
    }

    [Fact]
    public void The_catalog_holds_every_summon_once()
    {
        var spots = SummonMap.All.SelectMany(m => m.Spots).ToList();

        Assert.Equal(21, spots.Count);
        Assert.Equal(spots.Count, spots.Select(s => s.MarkEvent).Distinct().Count());
        Assert.Equal(spots.Count, spots.Select(s => s.MarkFlag).Distinct().Count());
        Assert.Equal(spots.Count, spots.Select(s => s.Npc).Distinct().Count());
        foreach (var map in SummonMap.All)
        {
            Assert.Equal(map.Spots.Count, map.Spots.Select(s => s.SummonSlot).Distinct().Count());
            // The game numbers a map's summon identifiers after its summon event: 1230441x → 1230440x, 1230442x, …
            Assert.All(map.Spots, s => Assert.Equal(map.SummonEvent / 100, s.MarkEvent / 100));
            Assert.All(map.Spots, s => Assert.Equal(map.SummonEvent / 100, s.SummonedFlag / 100));
            Assert.All(map.Spots, s => Assert.Equal(map.SummonEvent / 100, s.DismissedFlag / 100));
        }
    }

    [Fact]
    public void Only_Valtr_has_two_versions_and_exactly_one_is_offered_at_each_place()
    {
        var versioned = SummonMap.All.SelectMany(m => m.Spots).Where(s => s.ShownWhile is not null).ToList();

        Assert.All(versioned, s => Assert.StartsWith("Valtr", s.Hunter, StringComparison.Ordinal));
        Assert.All(versioned, s => Assert.Equal(GameIds.LeagueMasterFlag, s.ShownWhile!.Value.Flag));
        Assert.All(versioned, s => Assert.Equal(s.Hunter.Contains("Beast Eater", StringComparison.Ordinal), s.ShownWhile!.Value.State));

        // Each place: one Master of the League (6813 off), one Beast Eater (6813 on), before the same boss.
        var places = versioned.GroupBy(s => s.BossDefeatedFlag).ToList();
        Assert.Equal(2, places.Count);
        Assert.All(places, place => Assert.Equal([false, true], place.Select(s => s.ShownWhile!.Value.State).Order()));
    }
}
