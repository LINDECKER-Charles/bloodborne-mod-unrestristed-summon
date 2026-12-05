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
    public void Madaras_forever_merges_beside_the_mod_and_each_keeps_its_events()
    {
        var game = TestGame.Require();
        var ours = ModPackage.Load(PackageBuilder.Build(game, _out.FullName));
        var madaras = ModPackage.Load(MadarasForever(game, _out.FullName));

        var merged = Merger.Merge([ours, madaras], new DumpBases(game));

        Assert.Equal(SummonMap.All.Select(m => m.EventsPath).Order(), merged.Files.Keys.Order());
        foreach (var map in SummonMap.All)
        {
            var original = GameCheck.ReadEvents(game, map.EventsPath);
            var events = Emevd.Read(Dcx.Decompress(merged.Files[map.EventsPath]).Body);
            var theirs = OtherMods.MadarasForever.Where(m => m.Map == map).Select(m => m.Events.First);
            long[] mods = [.. theirs, .. map.EventIds];

            Assert.Equal(original.Events.Select(e => e.Id).Concat(mods).Order(), events.Events.Select(e => e.Id).Order());
            Assert.All(original.Events.Where(e => e.Id != 0), e => AssertSameGameEvent(e, events.Find(e.Id)!));
            Assert.All(map.Spots, spot => AssertSameEvent(MarkEvent.Build(map, spot), events.Find(map.MarkEventId(spot))!));
            var gameLines = original.Find(0)!.Instructions;
            var constructor = events.Find(0)!.Instructions;
            Assert.Equal(gameLines, constructor.Take(gameLines.Count), Same);
            var added = constructor.Skip(gameLines.Count).ToList();
            Assert.Equal(mods.Length, added.Count);
            Assert.All(mods, id => Assert.Single(added, line => line.SameAs(EventCode.Start(0, id, 0))));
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

    /// <summary>
    /// A stand-in for the <c>madaras-forever</c> package as its tool writes it: in each of its maps, a mark event that
    /// drives Madaras' own mark (the one this mod drives too), started by a line of event 0, and its registered tens.
    /// </summary>
    private static string MadarasForever(GameInstall game, string outRoot)
    {
        var folder = Path.Combine(outRoot, "madaras-forever");
        foreach (var (map, tens) in OtherMods.MadarasForever)
        {
            var id = tens.First;
            var madaras = map.Spots.Single(s => s.Hunter == "Younger Madaras Twin");
            var fragment = GameCheck.ReadEvents(game, map.EventsPath);
            fragment.Events.Clear();
            fragment.Events.Add(new EmevdEvent(0, 0, [EventCode.Start(0, id, 0)]));
            fragment.Events.Add(new EmevdEvent(id, map.RestBehavior,
                [EventCode.WaitFrames(MarkEvent.SettleFrames), EventCode.SetFlag(madaras.MarkFlag, true), EventCode.ShowMapSfx(madaras.MarkSfx)]));
            var path = Path.Combine(folder, "events", $"{map.Map}.emevd");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllBytes(path, fragment.Write());
        }

        var manifest = new ModManifest(BbmodStandard.Version, "madaras-forever", "Madaras forever", "1.0.0", 0,
            new Reservations([], [.. OtherMods.MadarasForever.Select(m => m.Events)], []),
            [.. OtherMods.MadarasForever.Select(m => new EmevdPatch(m.Map.EventsPath, $"events/{m.Map.Map}.emevd"))]);
        File.WriteAllText(Path.Combine(folder, BbmodStandard.ManifestFileName), manifest.ToJson());
        return folder;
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
