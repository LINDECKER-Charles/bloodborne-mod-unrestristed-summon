<p align="center">
  <a href="https://bloodborne-legendary-run.com"><img src="docs/images/blr-logo.png" alt="Bloodborne Legendary Run" width="128"></a>
</p>

<h1 align="center">Unrestricted summon</h1>

<p align="center">
  <i>A Bloodborne mod for <b>bbport</b> and <b>shadPS4</b> — by <a href="https://bloodborne-legendary-run.com">Bloodborne Legendary Run</a></i>
</p>

<p align="center"><b>English</b> · <a href="README.fr.md">Français</a></p>

<p align="center">
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-unrestristed-summon/actions/workflows/ci.yml"><img src="https://github.com/LINDECKER-Charles/bloodborne-mod-unrestristed-summon/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <img src="https://img.shields.io/badge/Bloodborne-PS4%201.09-8a0303?labelColor=131718" alt="Bloodborne PS4 1.09">
  <img src="https://img.shields.io/badge/runs%20on-bbport%20%C2%B7%20shadPS4-9c7c4a?labelColor=131718" alt="Runs on bbport and shadPS4">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-dbd9d5?labelColor=131718" alt="License: MIT"></a>
</p>

<p align="center"><img src="docs/images/banner.png" alt="Unrestricted summon — every NPC summon mark shows as long as the area's boss is alive: ring the Old Hunter Bell at every mark" width="100%"></p>

<p align="center">
  Every NPC summon mark, as long as the area's boss is alive.<br>
  <b>No summon cap, no mark taking another's place, every hunter summonable again.</b>
</p>

<p align="center"><img src="docs/images/how-it-works.png" alt="In the game, a hunter's mark shows only with fewer than two summons present, no other hunter of the area summoned and the hunter's quest, rune or item terms met; with the mod, with the Old Hunter Bell and the area's boss alive, every mark shows, you ring at each, and each hunter is summonable again when the area reloads" width="100%"></p>

In the game, an NPC hunter's summon mark shows only when a list of conditions holds: fewer than two summons present,
no other hunter of the area already summoned, the hunter's quest at the right stage, sometimes a rune worn or an item
owned. With this mod, every mark of an area shows as long as its boss is alive:

- **Visible marks** — each hunter's mark shows while the area's boss lives and you own the Old Hunter Bell, whatever
  the hunter's quest, your runes or your other summons.
- **No cap, no rival marks** — summoning a hunter no longer hides the other marks: ring at each of them.
  *Experimental*: what the game does past two NPC phantoms at once is not checked yet.
- **Summon again** — a hunter who was summoned, died or went home is offered again each time the area reloads (death,
  return from the Hunter's Dream). *Experimental*: a hunter whose phantom died is also offered again about ten seconds
  later, in the same load, if the game agrees to bring them back.

<p align="center"><img src="docs/images/marks.png" alt="The 21 marks in 9 areas: each area's view, its boss and the hunters it offers" width="100%"></p>

| Area | Boss | Hunters |
|---|---|---|
| Central Yharnam | Cleric Beast | Father Gascoigne, Vileblood Hunter Alfred |
| Cathedral Ward | Vicar Amelia | Henriett |
| Old Yharnam | Blood-starved Beast, Darkbeast Paarl | Vileblood Hunter Alfred, Defector Antal, Yamamura the Wanderer |
| Forbidden Woods | Shadows of Yharnam | Old Hunter Henryk, Younger Madaras Twin |
| Byrgenwerth | Rom | Mensis Scholar Damian, Younger Madaras Twin, Old Hunter Henryk |
| Yahar'gul, Unseen Village | The One Reborn | Yamamura the Wanderer, Defector Antal |
| Upper Cathedral Ward | Ebrietas | Mensis Scholar Damian |
| Hunter's Nightmare | Ludwig, Laurence | Henriett, Valtr, Younger Madaras Twin |
| Research Hall | Living Failures | Yamamura the Wanderer |

Each mark keeps its own boss: it disappears once that boss is dead. Valtr shows as the Master of the League before his
quest ends and as the Beast Eater after, never both, as in the game. Chalice Dungeons are left as they are.

> [!IMPORTANT]
> **Version 0.1: not yet checked in game.** The tool, its checks against patch 1.09 and the bbmod merge are tested. Two
> features are **experimental**, as only the game can tell whether they work: more than two NPC phantoms at once, and
> summoning a hunter again in the same load after their phantom died. See
> [what is still to be checked](docs/TECHNICAL.md#to-check-in-game).

## Install

Requires **bbport** or **shadPS4** and Bloodborne PS4 (CUSA03173, patch 1.09). Pick **one target per game**: bbport
also loads shadPS4's `<game>-mods` folder. Two ways:

### 1. Ready to use

The mod already built for patch 1.09: `bb-unrestricted-summon-<version>-ready-1.09.zip` from the
[latest release](https://github.com/LINDECKER-Charles/bloodborne-mod-unrestristed-summon/releases/latest). It is a
plain archive, no executable: the game's nine event files of the areas above, with the mod's events added.
[Madaras forever](https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever), which this mod includes, must
be uninstalled first.

- **bbport**: extract it into bbport's `mods` folder so that you get `mods\UnrestrictedSummon\dvdroot_ps4`, then
  restart the game: bbport enables the new folder by itself.
- **shadPS4**: copy `UnrestrictedSummon\dvdroot_ps4` into `<game>-mods` so that you get `<game>-mods\dvdroot_ps4`,
  the folder next to the game folder (for `D:\Games\CUSA03173`: `D:\Games\CUSA03173-mods`), then restart the game.

It replaces whole event files: another mod that replaces the same ones overrides it, or is overridden. With such mods,
take the tool.

### 2. With the tool

<p align="center"><img src="docs/images/install.png" alt="Install: extract the latest release outside bbport's mods folder, Madaras forever can stay installed, double-click install-bbport.cmd or drop the shadPS4 game folder onto install-shadps4.cmd, keep zz-bbmod last, then start the game" width="100%"></p>

The tool builds the mod from **your own dump** and merges it with your other
[bbmod](https://github.com/LINDECKER-Charles/bloodborne-formats/blob/main/docs/bbmod/STANDARD.md) mods into
`zz-bbmod`, on top of the files the game loads. Windows only.

1. **Extract** `bb-unrestricted-summon-<version>-win-x64.zip` from the
   [latest release](https://github.com/LINDECKER-Charles/bloodborne-mod-unrestristed-summon/releases/latest) anywhere
   — **not** into bbport's `mods` folder.
2. **Close the game**, then **double-click** the script for your target; it shows the folders it uses.
   - **bbport**: `install-bbport.cmd`. It finds bbport above the game its launcher plays; otherwise, drop your bbport
     folder (the one holding `Bloodborne.exe`) onto the script.
   - **shadPS4**: drop the game folder shadPS4 runs (the one holding `eboot.bin`) onto `install-shadps4.cmd`.
3. **Start the game.** Under bbport, keep `zz-bbmod` last in "Mods & patches".

[Madaras forever](https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever) can stay installed: this mod
already includes it. Its ready-to-use files under shadPS4 must go first
([details](docs/TECHNICAL.md#with-other-mods)). The tool refuses to install over this mod's ready-to-use file: remove
that one first.

## Uninstall

- **Ready to use**: delete `mods\UnrestrictedSummon` (bbport), or the nine files you copied into
  `<game>-mods\dvdroot_ps4\event` (shadPS4), then restart the game.
- **With the tool**: close the game, then double-click `uninstall-bbport.cmd` or `uninstall-shadps4.cmd` (or run
  `bb-unrestricted-summon uninstall bbport|shadps4`): the mod's events are removed and your other bbmod mods merged
  again. `status-bbport.cmd` / `status-shadps4.cmd` show what the merge holds.

## Good to know

<table>
  <tr>
    <td width="50%" valign="top"><b>Game files</b><br>None in this repository: the tool builds the mod from your own
    dump, and refuses to write anything if your game differs from what it expects.</td>
    <td width="50%" valign="top"><b>Online</b><br>Only local event files change, nothing is sent to the server. No
    executable patch. Marks show in your own world only, as in the game.</td>
  </tr>
  <tr>
    <td valign="top"><b>Other mods</b><br>bbmod mods are merged together into <code>zz-bbmod</code>. A mod that
    replaces the same event files outside bbmod can override it: keep <code>zz-bbmod</code> last.</td>
    <td valign="top"><b>Your save</b><br>No flag of its own: the mod only writes the game's own summon flags (the mark,
    "summoned", "dismissed"), which the game's events take over again once it is uninstalled.</td>
  </tr>
</table>

## Technical sheet

How it works, its safety checks and limits, what is still to be checked in game, the command line and development:
**[docs/TECHNICAL.md](docs/TECHNICAL.md)**.

---

<sub>Unofficial fan project, not affiliated with or endorsed by FromSoftware or Sony Interactive Entertainment.
Bloodborne is a trademark of Sony Interactive Entertainment. Code under the [MIT license](LICENSE). The illustrations
show game imagery © FromSoftware / Sony Interactive Entertainment, via bloodborne-wiki.com, and the Bloodborne
Legendary Run logo belongs to its project: neither is covered by the MIT license
([credits](docs/images/CREDITS.md)).</sub>
