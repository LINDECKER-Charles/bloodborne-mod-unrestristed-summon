using System.Buffers.Binary;
using Bloodborne.Formats;
using Bloodborne.Tests;
using UnrestrictedSummon.Events;

namespace UnrestrictedSummon.Tests;

/// <summary>
/// The catalog against every event file of the user's dumped game (skipped without one): it must list every NPC summon
/// and every mark the game offers outside the chalice dungeons, whose summons the mod leaves alone.
/// </summary>
public sealed class DiscoveryTests
{
    /// <summary>The chalice dungeons: <c>m29.emevd</c>, shared by every dungeon, and their own folders.</summary>
    private const string ChaliceArea = "m29";

    [Fact]
    public void Every_summon_of_the_game_is_in_the_catalog()
    {
        var game = TestGame.Require();

        var found = MapFiles(game)
            .SelectMany(file => Started(file.Events).Where(s => Summons(file.Events.Find(s.EventId))).Select(s => (file.Map, s.EventId, s.Slot)))
            .Order()
            .ToList();

        var catalog = SummonMap.All.SelectMany(m => m.Spots.Select(s => (m.Map, (long)m.SummonEvent, s.SummonSlot))).Order().ToList();
        Assert.Equal(catalog, found);
    }

    [Fact]
    public void No_summon_lives_in_the_events_every_map_runs()
    {
        var common = GameCheck.ReadEvents(TestGame.Require(), GamePaths.CommonEvents);

        Assert.DoesNotContain(common.Events, Summons);
    }

    [Fact]
    public void Every_mark_of_the_game_is_in_the_catalog()
    {
        var game = TestGame.Require();

        var found = MapFiles(game)
            .SelectMany(file => Started(file.Events).Where(s => Marks(file.Events.Find(s.EventId))).Select(s => (file.Map, s.EventId)))
            .Order()
            .ToList();

        var catalog = SummonMap.All.SelectMany(m => m.Spots.Select(s => (m.Map, (long)s.MarkEvent))).Order().ToList();
        Assert.Equal(catalog, found);
    }

    /// <summary>Every map event file of the game, its update included.</summary>
    private static IEnumerable<(string Map, Emevd Events)> MapFiles(GameInstall game) =>
        new[] { game.Root, game.UpdateRoot }
            .OfType<string>()
            .Select(root => Path.Combine(root, GamePaths.DataFolder, "event"))
            .Where(Directory.Exists)
            .SelectMany(folder => Directory.EnumerateFiles(folder, "m??_??_??_??.emevd.dcx"))
            .Select(path => Path.GetFileName(path)[..^".emevd.dcx".Length])
            .Distinct(StringComparer.Ordinal)
            .Where(map => !map.StartsWith(ChaliceArea, StringComparison.Ordinal))
            .Select(map => (map, GameCheck.ReadEvents(game, $"event/{map}.emevd.dcx")));

    /// <summary>The events event 0 starts, with their slot.</summary>
    private static IEnumerable<(long EventId, int Slot)> Started(Emevd events) =>
        events.Find(0)?.Instructions.Where(i => i.Is(2000, 0)).Select(i => (
            (long)BinaryPrimitives.ReadUInt32LittleEndian(i.Arguments.Span[4..]),
            BinaryPrimitives.ReadInt32LittleEndian(i.Arguments.Span))) ?? [];

    private static bool Summons(EmevdEvent? started) => started?.Instructions.Any(i => i.Is(2003, 51)) == true;

    /// <summary>A mark: an event that shows a map effect once the player owns the Old Hunter Bell.</summary>
    private static bool Marks(EmevdEvent? started) =>
        started is not null && started.Instructions.Any(i => i.Is(2006, 2)) &&
        started.Instructions.Any(i => i.Is(3, 4) && BinaryPrimitives.ReadInt32LittleEndian(i.Arguments.Span[4..]) == GameIds.OldHunterBell);
}
