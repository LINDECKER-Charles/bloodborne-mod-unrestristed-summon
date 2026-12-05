# Changelog

All notable changes to this project. Format: [Keep a Changelog](https://keepachangelog.com/en/1.1.0/); versions follow
[Semantic Versioning](https://semver.org/).

## [0.1.0] - 2026-12-04

First version, not yet checked in game.

### Added

- Every NPC summon mark of the game outside the Chalice Dungeons (21 hunters in 9 areas) shows as long as the area's
  boss is alive and the Old Hunter Bell is owned, whatever the hunter's quest, runes, items or other summons: no
  summon cap, no mark hidden by another hunter's summon. Valtr keeps one version at a time.
- A hunter who was summoned, died or went home is offered again each time the area's events start over.
- Experimental: a hunter whose phantom left is offered again in the same load, about ten seconds later, the game's own
  summon event being started again. More than two NPC phantoms at once is experimental too: neither is checked in
  game yet.
- `bb-unrestricted-summon` command-line tool: `install`, `uninstall` and `status` for bbport and shadPS4, through the
  bbmod merger, and `build`. Installs beside Madaras forever, which this mod includes.
- The game is checked before anything is written: another version, or changed summon events, are refused.
- Self-contained Windows archive with double-click scripts (`install-bbport.cmd`, `install-shadps4.cmd`…).
