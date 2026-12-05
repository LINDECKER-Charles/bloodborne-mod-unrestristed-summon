# Contributing

Issues and pull requests are welcome: bug reports and ideas. Report a bug with the
[report template](https://github.com/LINDECKER-Charles/bloodborne-mod-unrestristed-summon/issues/new?template=bug_report.yml).

## Ground rules

- **No game files, ever.** Do not commit, attach or paste `.dcx`, `.bnd`, `.emevd`, `.param`, `.fmg` files or what
  the tool generates (the `unrestricted-summon` package, the `zz-bbmod` merge). The repository contains only code;
  the mod is built on each player's machine from their own dump.
- Tests that need the game read it from `BB_GAME_DIR` or `local.settings.json` and are skipped without it, so CI
  never needs game files.
- The mod only adds events, through the [bbmod](https://github.com/LINDECKER-Charles/bloodborne-formats/blob/main/docs/bbmod/STANDARD.md)
  merger: it never changes an event of the game, and writes only the game's mark flags and effects and the "summoned"
  and "dismissed" flags of the hunters it covers (`MarkEventTests`, `ResetEventTests`). Each instruction it writes
  copies the layout of an instruction of the game (`EventCodeTests`).
- `GameCheck` refuses to build when the game differs from what the mod relies on: change it together with the mod.
  `DiscoveryTests` prove the catalogue of summons (`SummonMap`) complete against the game.
- **Security issues are reported privately**, never in a public issue: see [SECURITY.md](SECURITY.md).

## Build and test

Requires the .NET 10 SDK or newer. The game formats and the bbmod standard are a git submodule
(`lib/bloodborne-formats`, repository [bloodborne-formats](https://github.com/LINDECKER-Charles/bloodborne-formats)):
clone with `--recurse-submodules`, or run `git submodule update --init` in an existing clone.

```sh
dotnet build BloodborneUnrestrictedSummon.slnx   # warnings are errors
dotnet test BloodborneUnrestrictedSummon.slnx
```

To run the tests against your own dump: `BB_GAME_DIR=<game folder> dotnet test BloodborneUnrestrictedSummon.slnx`.

`release/package.ps1` builds the Windows archive into `artifacts/`, as CI does on every push and pull request.

## Commits

[Conventional Commits](https://www.conventionalcommits.org/): `type(scope): description`, one coherent change per
commit. The history is written in French; English is fine too. The scope names the area touched: `events`
(`src/UnrestrictedSummon/Events`, `ModIds.cs`), `package` (`src/UnrestrictedSummon/Packaging`), `deploy`
(`src/UnrestrictedSummon/Deployment`), `cli` (rest of `src/UnrestrictedSummon`), `release`, `docs`. Tests take the scope of
the code they test; CI and build files take none, and moving the `lib/bloodborne-formats` submodule is `build(deps)`.
Changes to the formats or to the bbmod standard go to the bloodborne-formats repository.

## Releases

Declaring a version publishes it: no tag to push by hand.

1. Set `<Version>` in `Directory.Build.props` and add its `## [<version>] - <date>` section to `CHANGELOG.md`, in the
   same change. CI fails a version without its section (`release/notes.ps1`).
2. Merge to `main`. Once the `CI` workflow has built, tested and packaged that commit, its `release` job tags
   `v<version>` on it and publishes the GitHub release: the zip that run tested, its SHA-256, a signed build provenance
   attestation ([SECURITY.md](SECURITY.md#verify-a-release)) and the CHANGELOG section as notes. A version already
   tagged is skipped, so every other push to `main` publishes nothing. Release tags cannot be moved or deleted. A
   SemVer pre-release version (`1.1.0-beta.1`) is published as a GitHub pre-release.
