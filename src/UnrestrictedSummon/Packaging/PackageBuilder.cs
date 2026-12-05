using System.Reflection;
using Bloodborne.Formats;
using Bloodborne.Modding;
using UnrestrictedSummon.Events;

namespace UnrestrictedSummon.Packaging;

/// <summary>
/// Writes the mod as a bbmod package (<c>bbmod.json</c> and the files it cites): one EMEVD fragment per map that offers
/// NPC summons, never a whole game file. The merger adds them to the files the game loads, other mods included.
/// </summary>
internal static class PackageBuilder
{
    public const string Name = "Unrestricted summon";

    public static string Version { get; } =
        typeof(PackageBuilder).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0]
        ?? throw new InvalidOperationException("Version de l'outil introuvable.");

    /// <summary>The fragment of <paramref name="map"/>, relative to the package's folder.</summary>
    public static string FragmentPath(SummonMap map)
    {
        ArgumentNullException.ThrowIfNull(map);
        return $"events/{map.Map}.emevd";
    }

    /// <summary>Builds the package from <paramref name="game"/> into <c>&lt;outRoot&gt;/unrestricted-summon</c>, replaced if present.</summary>
    /// <returns>The package folder.</returns>
    /// <exception cref="ModException">The game is not the one the mod was made for, or the folder belongs to someone else.</exception>
    public static string Build(GameInstall game, string outRoot)
    {
        ArgumentNullException.ThrowIfNull(game);
        GameCheck.Check(game);

        var manifest = new ModManifest(
            BbmodStandard.Version,
            ModIds.PackageId,
            Name,
            Version,
            0,
            ModIds.Reservations,
            [.. SummonMap.All.Select(map => new EmevdPatch(map.EventsPath, FragmentPath(map)))]);

        return Write(outRoot, manifest, SummonMap.All.ToDictionary(FragmentPath, map => EventsFragment(game, map)));
    }

    /// <summary>
    /// The events the mod adds to <paramref name="map"/>'s file: the reset event, the rearm event, then one mark event
    /// per spot, each started by a line of event 0.
    /// </summary>
    internal static IReadOnlyList<EmevdEvent> Events(SummonMap map)
    {
        ArgumentNullException.ThrowIfNull(map);
        return
        [
            new EmevdEvent(0, 0, map.EventIds.Select(id => EventCode.Start(0, id, 0))),
            ResetEvent.Build(map),
            RearmEvent.Build(map),
            .. map.Spots.Select(spot => MarkEvent.Build(map, spot)),
        ];
    }

    /// <summary>
    /// The EMEVD fragment of <paramref name="map"/> (standard § 4.2): event 0 lists the lines that start the mod's events,
    /// which follow. The layout comes from the map's own file, whose events are dropped: the merger ignores the fragment's
    /// strings and linked files.
    /// </summary>
    internal static byte[] EventsFragment(GameInstall game, SummonMap map)
    {
        var template = GameCheck.ReadEvents(game, map.EventsPath);
        template.Events.Clear();
        template.Events.AddRange(Events(map));
        return template.Write();
    }

    private static string Write(string outRoot, ModManifest manifest, IReadOnlyDictionary<string, byte[]> files)
    {
        var folder = Path.GetFullPath(Path.Combine(outRoot, manifest.Id));
        var staging = folder + ".new";
        if (Directory.Exists(staging))
        {
            Directory.Delete(staging, recursive: true);
        }

        foreach (var (relative, data) in files)
        {
            var path = Path.Combine(staging, relative.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllBytes(path, data);
        }

        File.WriteAllText(Path.Combine(staging, BbmodStandard.ManifestFileName), manifest.ToJson());

        // The written package must load as the merger will load it: a manifest it refuses never leaves the staging folder.
        ModPackage.Load(staging);
        if (Directory.Exists(folder))
        {
            // Only a package of this mod is replaced: any other folder of that name is the user's.
            if (!IsOwnPackage(folder))
            {
                Directory.Delete(staging, recursive: true);
                throw new ModException($"{folder} existe et n'est pas un paquet {manifest.Id} : rien n'est remplacé.");
            }

            Directory.Delete(folder, recursive: true);
        }

        Directory.Move(staging, folder);
        return folder;
    }

    private static bool IsOwnPackage(string folder)
    {
        try
        {
            return ModPackage.Load(folder).Id == ModIds.PackageId;
        }
        catch (Exception e) when (e is BbmodException or IOException)
        {
            return false;
        }
    }
}
