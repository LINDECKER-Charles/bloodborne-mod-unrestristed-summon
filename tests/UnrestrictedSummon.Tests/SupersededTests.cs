using UnrestrictedSummon.Deployment;

namespace UnrestrictedSummon.Tests;

public sealed class SupersededTests
{
    [Fact]
    public void Madaras_forever_installed_is_refused_with_how_to_remove_it()
    {
        var refused = Assert.Throws<ModException>(() => Superseded.Check(["repair-tool", "madaras-forever"]));

        Assert.Contains("madaras-forever", refused.Message, StringComparison.Ordinal);
        Assert.Contains("bb-madaras-forever uninstall", refused.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Other_packages_and_this_mod_itself_are_accepted()
    {
        Superseded.Check([]);
        Superseded.Check(["repair-tool", "auto-sell", ModIds.PackageId]);
    }
}
