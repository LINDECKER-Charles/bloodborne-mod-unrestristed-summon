# Bloodborne — Unrestricted summon

Mod Bloodborne (PS4 1.09, bbport en ligne et shadPS4) : toutes les marques d'invocation de PNJ hors donjons des
calices (21 chasseurs, 9 cartes) apparaissent tant que le boss de la zone vit et que la Cloche de chasseur du temps
jadis est possédée, sans plafond d'invocations, sans marque concurrente, sans condition de quête ; chaque chasseur est
de nouveau invocable quand les événements de la carte repartent, et (expérimental) une dizaine de secondes après le
départ de son fantôme. Livré au standard bbmod (paquet `unrestricted-summon`
fusionné dans `zz-bbmod`), généré par un outil C# depuis les fichiers que le jeu charge. Voir `README.md`.

- Fonctionnement, hypothèses et plan de vérification en jeu : `docs/TECHNICAL.md` (et sa traduction
  `docs/TECHNICAL.fr.md`, à tenir à jour ensemble, comme `README.md` et `README.fr.md`). Journal, dans le dépôt
  voisin : `..\bloodborne-mod-auto-from-storage\kb\journal\2026-12-04-unrestricted-summon.md`.
- Formats et standard bbmod (`Bloodborne.Formats`, `Bloodborne.Modding`, `docs/bbmod/`) : sous-module
  `lib/bloodborne-formats`. Toute évolution s'y fait (worktree dans le dossier voisin
  `..\bloodborne-formats-worktrees`), jamais dans une copie ; ne pas pousser le sous-module sans accord.
- Catalogue des invocations : `src/UnrestrictedSummon/Events/SummonMap.cs` (relevé dans le jeu, prouvé complet par
  `DiscoveryTests`). Identifiants réservés au registre bbmod (`ModIds.cs`) : événements `1<zone><bloc>9980-9989` sur
  les 9 cartes (`…9980` remise à zéro, `…9981` réarmement, `…9982+` marques). Aucun drapeau propre.
- Invariants (tests `MarkEventTests`, `ResetEventTests`, `RearmEventTests`) : l'événement de marque du mod n'écrit que
  le drapeau et l'effet de la marque de son chasseur et n'arrête que l'événement de marque du jeu de ce chasseur ;
  l'événement de remise à zéro n'écrit que « invoqué » et « renvoyé » des chasseurs de sa carte, en propre monde ;
  l'événement de réarmement (expérimental), en propre monde, n'écrit que « invoqué » et « renvoyé » d'un chasseur de
  sa carte déjà renvoyé et ne lance que l'événement d'invocation du jeu de ce chasseur, par la ligne même de
  l'événement 0 (`SummonMap.SummonStart`) ; tous trois prennent le comportement au repos de l'événement d'invocation
  de la carte (0 en m35).
- `GameCheck` refuse d'écrire si le jeu diffère de ce sur quoi le mod repose (lignes de l'événement 0, événement de
  marque du jeu paramétré, conditions exactes de l'événement d'invocation, qui se termine de lui-même moins de
  `RearmEvent.SettleSeconds` après l'invocation). Le mettre à jour avec le mod.
- Expérimental, à vérifier en jeu par l'utilisateur (`docs/TECHNICAL.md` § To check in game) : plus de deux fantômes
  PNJ à la fois, réinvocation dans le même chargement. Ne pas les présenter comme acquis.
- Cohabite avec `madaras-forever` sans refus : même marque de Madaras, mais ses conditions englobent celles du mod,
  dont l'événement de marque la remontre dès qu'on la lui retire (drapeau de la marque dans ses conditions). Fusion
  des deux testée (`PackageBuilderTests`, paquet de substitution). Le mod n'arrête pas son événement : la marque
  cligne quand ses conditions propres tombent (voir `docs/TECHNICAL.md` § With other mods).
- Base de connaissance partagée (locale, gitignorée) : `..\bloodborne-mod-auto-from-storage\kb\`. Y consigner
  chaque fait nouveau ([vérifié] / [hypothèse]).
- Ne jamais versionner de fichier du jeu, d'extrait binaire du jeu ni de sortie générée. Lecture seule sur le dump et
  sur bbport, hors de la fusion `zz-bbmod` que l'outil écrit par la bibliothèque.
- Instructions d'événement : recopier l'encodage d'une instruction du jeu et le citer (`Events/EventCode.cs`, test
  `EventCodeTests`).
- Après modification : `dotnet build BloodborneUnrestrictedSummon.slnx` (warnings = erreurs) et
  `dotnet test BloodborneUnrestrictedSummon.slnx` (avec `BB_GAME_DIR` ou `gameDir` de `local.settings.json` vers le
  jeu, sinon les tests du jeu sont ignorés). Archive : `.\release\package.ps1` (dans `artifacts/`).
- Publieur Nexus (`release/nexus`) : `python -m unittest discover --start-directory release/tests --top-level-directory .`
  et `python -m release.nexus check --version <version>`.
- Release : une `<Version>` nouvelle arrivée sur `main` est publiée par la CI (tag `v*` immuable). Le fichier Nexus
  prêt à l'emploi (les neuf EMEVD fusionnés pour la 1.09) : `.\release\ready.ps1 -Version <version> -Game <dump>
  -Upload` sur le poste, une fois la release publiée ; jamais en CI, jamais sur le dump ni son `-mods`. Page Nexus
  864 (brouillon au 2026-12-05) : voir `docs/nexus/README.md`.

## commit

Carte `chemin → scope` (Conventional Commits en français). Les tests prennent le scope du code testé.

| Chemin | Scope |
|---|---|
| `src/UnrestrictedSummon/Events/**`, `src/UnrestrictedSummon/ModIds.cs` | `events` |
| `src/UnrestrictedSummon/Packaging/**` | `package` |
| `src/UnrestrictedSummon/Deployment/**` | `deploy` |
| `src/UnrestrictedSummon/` (autres fichiers) | `cli` |
| `release/**` | `release` |
| `README*.md`, `CHANGELOG.md`, `CONTRIBUTING.md`, `SECURITY.md`, `CLAUDE.md`, `docs/**` | `docs` |
| `.github/workflows/**`, `.github/dependabot.yml` | `ci` (sans scope) |
| `lib/bloodborne-formats` (sous-module) | `build(deps)` |
| `*.slnx`, `Directory.*.props`, `global.json`, `nuget.config`, `.gitignore`, `.gitattributes`, `.gitmodules`, `local.settings.example.json`, `LICENSE`, `.github/ISSUE_TEMPLATE/**` | `build` / `chore` (sans scope) |
