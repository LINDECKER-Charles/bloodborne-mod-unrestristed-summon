using Bloodborne.Formats;
using Bloodborne.Modding;
using Bloodborne.Modding.Merging;
using Bloodborne.Tests;
using UnrestrictedSummon.Events;
using UnrestrictedSummon.Packaging;
using static UnrestrictedSummon.Tests.Instructions;

namespace UnrestrictedSummon.Tests;

/// <summary>Builds from the user's dumped game; skipped without one (no game file is ever part of the repository).</summary>
public sealed class PackageBuilderTests : IDisposable
{
    private readonly DirectoryInfo _out = Directory.CreateTempSubdirectory("bb-unrestricted-summon-tests-");

    public void Dispose() => _out.Delete(recursive: true);

    [Fact]
    public void The_package_loads_as_the_merger_reads_it()
    {
        var package = ModPackage.Load(PackageBuilder.Build(TestGame.Require(), _out.FullName));

        Assert.Equal(ModIds.PackageId, package.Id);
        Assert.Equal(PackageBuilder.Version, package.Manifest.Version);
        Assert.Empty(package.Manifest.Reserves.EventFlags);
        Assert.Equal(ModIds.Events, package.Manifest.Reserves.Events);
        Assert.Equal(
            SummonMap.All.Select(m => (m.EventsPath, PackageBuilder.FragmentPath(m))),
            package.Manifest.Patches.Select(p => Assert.IsType<EmevdPatch>(p)).Select(p => (p.GamePath, p.Fragment)));
    }

    [Fact]
    public void Each_fragment_holds_the_start_lines_and_the_mods_events_only()
    {
        var folder = PackageBuilder.Build(TestGame.Require(), _out.FullName);

        foreach (var map in SummonMap.All)
        {
            var fragment = Emevd.Read(File.ReadAllBytes(Path.Combine(folder, PackageBuilder.FragmentPath(map))));

            Assert.Equal([0L, .. map.EventIds], fragment.Events.Select(e => e.Id));
            var starts = fragment.Find(0)!.Instructions;
            Assert.Equal(map.EventIds.Select(id => EventCode.Start(0, id, 0)), starts, Same);
            Assert.DoesNotContain(starts, i => EventCode.Ends.Contains((i.Bank, i.Id)));
            AssertSameEvent(ResetEvent.Build(map), fragment.Find(map.ResetEventId)!);
            AssertSameEvent(RearmEvent.Build(map), fragment.Find(map.RearmEventId)!);
            Assert.All(map.Spots, spot => AssertSameEvent(MarkEvent.Build(map, spot), fragment.Find(map.MarkEventId(spot))!));
        }
    }

    [Fact]
    public void The_merge_adds_the_mods_events_to_each_map_and_keeps_the_games()
    {
        var game = TestGame.Require();
        var package = ModPackage.Load(PackageBuilder.Build(game, _out.FullName));

        var merged = Merger.Merge([package], new DumpBases(game));

        Assert.Equal(SummonMap.All.Select(m => m.EventsPath).Order(), merged.Files.Keys.Order());
        foreach (var map in SummonMap.All)
        {
            var original = GameCheck.ReadEvents(game, map.EventsPath);
            var events = Emevd.Read(Dcx.Decompress(merged.Files[map.EventsPath]).Body);

            Assert.Equal([.. original.Events.Select(e => e.Id), .. map.EventIds], events.Events.Select(e => e.Id));
            Assert.All(original.Events.Where(e => e.Id != 0), e => AssertSameGameEvent(e, events.Find(e.Id)!));
            var constructor = events.Find(0)!.Instructions;
            Assert.Equal(original.Find(0)!.Instructions.Count + map.EventIds.Count(), constructor.Count);
            Assert.Equal(map.EventIds.Select(id => EventCode.Start(0, id, 0)), constructor.TakeLast(map.EventIds.Count()), Same);
            Assert.Empty(GameCheck.Problems(map, original));
        }
    }

    [Fact]
    public void Rebuilding_replaces_the_package_but_never_a_foreign_folder()
    {
        var game = TestGame.Require();
        var folder = PackageBuilder.Build(game, _out.FullName);

        Assert.Equal(folder, PackageBuilder.Build(game, _out.FullName));

        Directory.Delete(folder, recursive: true);
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "notes.txt"), "à l'utilisateur");
        Assert.Throws<ModException>(() => PackageBuilder.Build(game, _out.FullName));
        Assert.True(File.Exists(Path.Combine(folder, "notes.txt")));
    }

    private static void AssertSameGameEvent(EmevdEvent expected, EmevdEvent actual)
    {
        Assert.Equal(expected.RestBehavior, actual.RestBehavior);
        Assert.Equal(expected.Parameters, actual.Parameters);
        Assert.Equal(expected.Instructions, actual.Instructions, Same);
    }

    /// <summary>The dumped game alone as the merge's base, without bbport's layers or other mods.</summary>
    private sealed class DumpBases(GameInstall game) : IBaseFiles
    {
        public BaseFile? Find(string gamePath) =>
            game.Resolve(gamePath) is var path && File.Exists(path) ? new BaseFile(gamePath, "jeu", path) : null;
    }
}
