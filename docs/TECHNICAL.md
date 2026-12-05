# How Unrestricted summon works

<p><a href="../README.md">← README</a> · <b>English</b> · <a href="TECHNICAL.fr.md">Français</a></p>

Tags: **[verified]** read in the game's files or proven by a test on them; **[hypothesis]** reasoned, not yet seen in
game. Every identifier below comes from patch 1.09 (CUSA03173).

## The game's summons **[verified]**

Each NPC summon of the game is two events, both started by event 0 of the map's event file:

- **The mark event** (one per hunter, e.g. `12704401` for Madaras in the Forbidden Woods, slot 0). It raises the
  mark's flag and shows its effect on the ground (`2006:2`) while a list of conditions holds, and takes both away when
  it stops holding. The list: the Old Hunter Bell (4312) owned; the hunter not summoned, not dismissed; the area's boss
  alive; **fewer than two clients** present (`3:29`, the summon cap); the hunter's **quest** at the right stage, a rune
  or an item; **no other hunter of the area summoned** (an OR group on a flag of the area, `6001` when there is none);
  the player in their own world (`3:6` state 0). Rest behaviour 1.
- **The summon event** (one per map, e.g. `12704410`, a slot per hunter). It waits for the bell owned, the hunter not
  summoned nor dismissed, **the mark's flag on**, the boss alive and the bell rung at the mark (`3:24`, action button in
  the hunter's area), then summons the hunter (`2003:51`), which raises "summoned", then "dismissed" when the phantom
  leaves.

Every restriction the mod lifts lives in the mark event: the summon event counts nothing and knows no other hunter, it
only reads the mark's flag. No event of the game, map or `common.emevd`, nor any talk script, ever lowers "summoned"
or "dismissed".

| Map | Area | Summon event | Rest behaviour | Hunters | Mod events |
|---|---|---|---|---|---|
| m23_00 | Old Yharnam | 12304410 | 1 | 3 | 12309980-12309989 |
| m24_00 | Cathedral Ward | 12404410 | 1 | 1 | 12409980-12409989 |
| m24_01 | Central Yharnam | 12414410 | 1 | 2 | 12419980-12419989 |
| m24_02 | Upper Cathedral Ward | 12424410 | 1 | 1 | 12429980-12429989 |
| m27_00 | Forbidden Woods | 12704410 | 1 | 2 | 12709980-12709989 |
| m28_00 | Yahar'gul, Unseen Village | 12804410 | 1 | 2 | 12809980-12809989 |
| m32_00 | Byrgenwerth | 13204410 | 1 | 3 | 13209980-13209989 |
| m34_00 | Hunter's Nightmare | 13404410 | 1 | 6 | 13409980-13409989 |
| m35_00 | Research Hall | 13504410 | **0** | 1 | 13509980-13509989 |

The 21 summons, with their flags, effects, bosses and summon arguments: `src/UnrestrictedSummon/Events/SummonMap.cs`.
A test reads every event file of the game and proves the list complete outside the Chalice Dungeons.

Bloodborne has no rest in place: lamps send the player to the Hunter's Dream. "Rest behaviour" is the EMEVD field;
which of the game's reloads count as a rest is **[hypothesis]**. The mod gives its events the value of the map's own.

## What the mod adds

One EMEVD fragment per map: the merger adds its events to the map's file and appends their start lines to event 0. The
game's events stay byte for byte as they were.

### A mark event per hunter

In place of the game's mark event, which it stops, the mod's own drives the same mark (the same flag, the same effect)
on fewer conditions. The game's summon event then brings the hunter in unchanged.

```
wait 10 frames
stop the game's mark event of the hunter (2003:8, slot 0)
if the mark's flag is on, go to SHOWN            ; as the game's: a mark already on stays on
lower the mark's flag, hide its effect
wait: bell owned, not summoned, not dismissed, boss alive, [Valtr's version], own world
SHOWN:
raise the mark's flag, show its effect
wait, in own world: not (the same conditions and the mark's flag on)
lower the mark's flag, hide its effect
start over
```

- **Gone**: the summon cap, the other hunters' flags, the quest stages, runes and items, except the bell, without which
  the game's summon event never answers.
- **Stopping the game's event** (`2003:8`, state 0): the game itself stops a rival event so, 65 times (e.g. `12205000`
  stops `12205001` in m22). The 10 frames let the game's mark event start first, whatever the order of event 0.
- **Safety net**: the mark's flag is one of the conditions that keep the mark. Should the game's mark event run anyway
  and lower it, the mod's event lowers what is left, starts over and shows the mark again on its own conditions.
- **Valtr**: in the Hunter's Nightmare, Valtr is offered as the Master of the League while flag 6813 is off and as the
  Beast Eater once it is on, both versions standing at the same place before Ludwig, and again before Laurence. The mod
  keeps that one condition, so that only one version shows at a time.

### A reset event per map

Each time the map's events start, in the player's own world, it lowers "summoned" and "dismissed" for every hunter of
the map, then ends. Their marks come back on the mod's conditions, and the game's summon event, which starts over at the
same time (same rest behaviour, `0` in the Research Hall), answers the bell again.

No game event lowers these flags. Whether the engine does on a reload is **[hypothesis]** (to check in game, below):
if it does, the reset event only repeats it. Either way it assumes that no phantom is present when the map's events
start, which a reload ensures by sending phantoms home.

### Identifiers

The mod reserves ten events per map, `1<area><block>9980-9989` (`ModIds.cs`): `…9980` is the reset event, `…9981` and
up the mark events, in the order of `SummonMap.Spots`. Checked free in every map event file and every talk script of
the game, and registered in the bbmod registry. No flag of its own: the mod only writes the game's mark flags,
"summoned" and "dismissed" of the 21 hunters (tests `MarkEventTests`, `ResetEventTests`).

## Safety

- `GameCheck` refuses to build if the game differs from what the mod relies on, and lists every difference: in each
  map, event 0 and the summon event present, its rest behaviour, the mod's events free; for each hunter, the event 0
  lines that start the mark and summon events with the catalogue's arguments; the game's mark event (once its
  parameters copy those arguments in) starting by lowering the mark, raising it and showing its effect on the
  "summoned", "dismissed" and boss flags; the summon event waiting on exactly the bell, "summoned", "dismissed", the
  mark's flag, the boss and the bell rung at the mark, then summoning this hunter.
- `DiscoveryTests` read every event file of the game: every NPC summon (`2003:51`) and every mark (effect shown with the
  bell owned) outside the Chalice Dungeons is in the catalogue, and none lives in `common.emevd`.
- The merged files are tested: the game's events unchanged, event 0 longer by the mod's lines only.
- [Madaras forever](https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever) drives three of the same
  marks: the tool refuses to install while its package (`madaras-forever`) is installed.

## Limits

- **No second summon in the same load.** A hunter who died or went home is offered again when the map's events start
  over (death, return from the Dream), not before: the game's summon event has already answered, and the game has no
  instruction to revive a character. Whether `2003:51` could bring back a phantom that left is **[hypothesis]**, not
  tried.
- **More than two NPC phantoms**: the mod removes the game's condition; what the engine does with a third summon is
  **[hypothesis]**.
- **Quests**: a hunter is offered whatever the stage of their quest, also when their character in your world is dead or
  hostile (the summon is a character of its own). The game's events tied to a summon (`12404490` in m24_00,
  `12414470` and `12414490` in m24_01) run as usual.
- **Chalice Dungeons**: not covered. Their summons are events shared by every layer (`m29`, `12906962`, `12906966`).
- **First frames of a load**: until the game's mark event is stopped, it may show or hide a mark for 10 frames.
- **Seamless co-op**: `<game>-mods` event files win over the merge, as for every bbmod mod.

## To check in game

Version 0.1 is not checked in game yet. In this order, with the mod built from patch 1.09:

1. **The game's mark event is stopped.** Forbidden Woods, Shadows of Yharnam alive: Henryk's and Madaras' marks both
   show. Summon Henryk: Madaras' mark stays (in the game alone, it goes). If it flickers, the stop failed and the
   safety net works; if it goes for good, report it.
2. **More than two NPC phantoms.** Byrgenwerth (Damian, Madaras, Henryk) or the Hunter's Nightmare: summon them all.
   Note how many come.
3. **Valtr.** Hunter's Nightmare: one Valtr only before Ludwig, one before Laurence, the Master of the League while
   Valtr's quest is not over, the Beast Eater after.
4. **Summon again.** Summon a hunter, die (or go to the Dream and back): the mark is back. Then without the mod: if the
   mark also comes back, the engine lowers "summoned" and "dismissed" by itself and the reset event is redundant.
5. **Research Hall** (rest behaviour 0): same as 4.
6. **Boss killed**: the marks of that boss no longer show, in any area.
7. **Quests**: a hunter the game no longer offers (Madaras once Valtr's quest is over and the rune off, Alfred once his
   quest is over) shows and comes.
8. **Uninstall**: the game's rules apply again.
9. **Phantom that left** (for a later version): after a hunter dies, nothing brings them back before a reload; note
   whether their mark shows again (it should not).

## Command line

Close the game first. For bbport, `install` and `uninstall` refuse to run while a program started from its folder is
running.

```sh
bb-unrestricted-summon install bbport|shadps4      # build the package from your game and merge it into zz-bbmod
bb-unrestricted-summon status bbport|shadps4       # what the bbmod merge holds, and whether it is current
bb-unrestricted-summon uninstall bbport|shadps4    # remove the package and merge the other bbmod mods again
bb-unrestricted-summon build --game <dump> --out <folder>   # write <folder>\unrestricted-summon without installing it
```

Options, for `bbport`: `--bbport <folder>` (holds `Bloodborne.exe`), `--game <dump>` (holds `dvdroot_ps4`),
`--mods <folder>`. For `shadps4`: `--game <folder>`, the game folder shadPS4 runs (holds `eboot.bin`).
`bb-unrestricted-summon --help` lists everything.

Folders come from the command line, then `local.settings.json` (beside the executable, else in the working folder;
see `local.settings.example.json`), then detection:

- **bbport**: its folder is the nearest one above the game of its launcher (`%APPDATA%\bbport-launcher\settings.json`,
  of which only `game_dir` and `mods_dir` are read), else above the tool. Its mods folder is the launcher's
  `mods_dir`, else `<bbport>\mods`.
- **shadPS4**: no detection. Name the game folder with `--game`, or `shadps4GameDir` in `local.settings.json`. It is
  never deduced from `gameDir`: bbport loads `<game>-mods` too.

## Development

Requires the .NET 10 SDK or newer, and the formats submodule: clone with `--recurse-submodules` (or
`git submodule update --init`).

```sh
dotnet build BloodborneUnrestrictedSummon.slnx   # warnings are errors
dotnet test BloodborneUnrestrictedSummon.slnx    # tests on game files are skipped without a dump (BB_GAME_DIR or local.settings.json)
dotnet run --project src/UnrestrictedSummon -- status bbport
```

| Folder | Content |
|---|---|
| `lib/bloodborne-formats` | Submodule ([bloodborne-formats](https://github.com/LINDECKER-Charles/bloodborne-formats)): the game's formats (`Bloodborne.Formats`) and the bbmod standard (`Bloodborne.Modding`). |
| `src/UnrestrictedSummon/Events` | The catalogue of summons, the mod's events, the game check and the identifiers they rely on. |
| `src/UnrestrictedSummon/Packaging` | The bbmod package (`unrestricted-summon`). |
| `src/UnrestrictedSummon/Deployment` | Finding bbport, its game and its mods folder; the packages this mod supersedes. |
| `release/` | Release packaging (`package.ps1`) and the files shipped next to the executable. |

`release/package.ps1` builds the self-contained Windows archive into `artifacts/`; CI builds it on every push and
pull request, and publishes it as a GitHub release when the version changes on `main`. See
[CONTRIBUTING.md](../CONTRIBUTING.md#releases).

## Legal

Unofficial fan project, not affiliated with or endorsed by FromSoftware or Sony Interactive Entertainment. Bloodborne
is a trademark of Sony Interactive Entertainment. This repository contains **no game file**: the tool builds the mod
on your machine from your own copy of the game. The files it generates (the `unrestricted-summon` package, the
`zz-bbmod` merge) contain FromSoftware data: do not redistribute them; link the mod's page instead.

Code under the [MIT license](../LICENSE). The illustrations show game imagery © FromSoftware / Sony Interactive
Entertainment, via bloodborne-wiki.com, and the Bloodborne Legendary Run logo belongs to its project: neither is
covered by the MIT license (see [docs/images/CREDITS.md](images/CREDITS.md)).
