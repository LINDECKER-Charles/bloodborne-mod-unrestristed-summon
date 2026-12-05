namespace UnrestrictedSummon.Deployment;

/// <summary>
/// bbmod packages whose effect this mod already includes, and which drive the same marks: installed together, each would
/// show and take away a mark the other one owns. The tool refuses to install over one of them.
/// </summary>
internal static class Superseded
{
    /// <summary>The package id, and how to remove it.</summary>
    public static IReadOnlyDictionary<string, string> Packages { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        // Shows Madaras' mark to the League's master (m27, m32, m34): this mod shows it to everyone, the boss alive.
        ["madaras-forever"] = "bb-madaras-forever uninstall bbport|shadps4",
    };

    /// <exception cref="ModException">One of <paramref name="installedIds"/> is superseded by this mod.</exception>
    public static void Check(IEnumerable<string> installedIds)
    {
        ArgumentNullException.ThrowIfNull(installedIds);
        var found = installedIds.Where(Packages.ContainsKey).Order(StringComparer.Ordinal).ToList();
        if (found.Count > 0)
        {
            throw new ModException(
                $"Déjà installé : {string.Join(", ", found)}. Unrestricted summon en fait déjà tout ce qu'il fait et pilote les mêmes " +
                $"marques : retire-le d'abord ({string.Join(" ; ", found.Select(id => Packages[id]))}).");
        }
    }
}
