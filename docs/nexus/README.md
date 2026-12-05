# Publication sur Nexus Mods

Page du mod : <https://www.nexusmods.com/bloodborne/mods/864>, brouillon créé le 2026-12-05 avec la 0.1.0 (champs,
galerie, fichier `ready` de la release `v0.1.0`, permissions et crédits repris de Madaras forever), pas encore publiée :
le champ obligatoire *Generative AI usage* est laissé au mainteneur. `page`, `modId` et `fileId` sont à reporter dans
`release/nexus.json` une fois la page publiée. Ce fichier garde ce qui a été mis dans chaque champ du formulaire, et dit comment les versions suivantes partent
d'elles-mêmes. Tout le texte destiné aux joueurs est dans ce dossier.

**Un seul fichier sur Nexus : le mod déjà construit pour la 1.09**, comme Repair Tool
(<https://www.nexusmods.com/bloodborne/mods/858>) et Madaras forever (<https://www.nexusmods.com/bloodborne/mods/861>).
Nexus n'accueille aucun exécutable : son analyse antivirus a mis en quarantaine l'archive de l'outil d'un autre mod du
même auteur (Auto-refill from Storage, VirusTotal 0/58), et seul son support peut la lever. L'outil
(`bb-unrestricted-summon-<version>-win-x64.zip`) n'est distribué que sur les
[releases GitHub](https://github.com/LINDECKER-Charles/bloodborne-mod-unrestristed-summon/releases/latest), avec son SHA-256
et son attestation de provenance (`gh attestation verify`). Chaque release GitHub porte aussi le fichier prêt à
l'emploi, identique à l'octet à celui de Nexus : il se construit sur le poste du mainteneur, qui a le jeu, s'ajoute à la
release GitHub, et le workflow `Nexus Mods` (`.github/workflows/nexus.yml`) l'envoie de là sur Nexus.

> Les noms de champs, catégories et tags du formulaire « Add a mod » sont indicatifs : reprendre ceux que propose le
> formulaire, et prévisualiser la description dans l'éditeur Nexus avant de publier (balises BBCode `[line]`,
> `[spoiler]`, `[size]`).

| Fichier | Champ Nexus |
|---|---|
| `summary.txt` | *Brief overview* (limite : 350 caractères) |
| `description.bbcode` | *Description* (bouton *View source* de l'éditeur, puis coller) |
| `ready-description.txt` | Description du fichier prêt à l'emploi (255 caractères au plus) |
| `../../CHANGELOG.md` | *Changelogs* (section de la version) |
| `../images/*.png` | *Images* (1920 × 1080, 16:9) |

## Avant de publier

1. **Dépôt GitHub public** et poussé : la description affiche les images par leur URL
   `raw.githubusercontent.com/.../main/docs/images/*.png` et renvoie vers le dépôt.
2. **Release GitHub** : `<Version>` arrivée sur `main` → le job `release` du workflow `CI` publie
   `bb-unrestricted-summon-<version>-win-x64.zip`, son `.sha256` et son attestation sous le tag `v<version>`. Le fichier de
   Nexus se construit à partir de **cette release**.
3. **Construire le fichier prêt à l'emploi** depuis le poste et l'ajouter à la release
   ([Fichier prêt à l'emploi](#fichier-prêt-à-lemploi)). Envoyer à Nexus ce même fichier
   (`gh release download v<version> --pattern "*-ready-1.09.zip*" --dir artifacts`), pas une reconstruction.
4. **Vérifier son contenu** : 10 entrées (les neuf fichiers d'événements, `README.txt`), séparateurs `/`, **aucun
   exécutable** (ni `.exe`, ni `.cmd`, ni `.dll`).

## Créer la page

Formulaire « Add a mod » sur la page du jeu (<https://www.nexusmods.com/bloodborne>) :

| Champ | Valeur |
|---|---|
| Mod name | `Unrestricted summon` |
| Brief overview | contenu de `summary.txt` |
| Category | *Gameplay* (selon les catégories proposées pour Bloodborne) |
| Language | English |
| Version | `0.1.0` |
| Author | ton pseudo Nexus |
| Description | contenu de `description.bbcode` (passer l'éditeur en BBCode avant de coller) |

Une fois la page créée et le fichier envoyé à la main ([Fichiers](#fichiers)), `release/nexus.json` porte `page`
(l'URL de la page), `modId` et le `fileId` du fichier `ready`. Sans eux (`null`), `python -m release.nexus check`
(lancé aussi par la CI, hors ligne) vérifie le reste (déclaration, noms, changelog) et `publish` refuse de partir.

## Fichiers

**Un seul fichier**, le principal : le mod déjà construit pour la 1.09. L'outil se télécharge sur GitHub : la
description de la page renvoie vers sa [dernière release](https://github.com/LINDECKER-Charles/bloodborne-mod-unrestristed-summon/releases/latest).

Sur le formulaire d'envoi (Manage → Files), le nom d'un fichier tient en **50 caractères**, faits de lettres, chiffres,
espaces et `_ ' ( ) . -` : `python -m release.nexus check` refuse un `displayName` qui en sortirait. La version
proposée par défaut est `1` : toujours saisir celle de `Directory.Build.props`.

**Premier envoi, à la main** (*Add file*) :

| Champ | Valeur |
|---|---|
| File | `artifacts/bb-unrestricted-summon-0.1.0-ready-1.09.zip`, le fichier de la release GitHub `v0.1.0` |
| Display name | `Unrestricted summon 0.1.0 (game 1.09)` (`displayName` du fichier `ready`) |
| File category | Main |
| File version | `0.1.0`, saisie à la main (jamais `1`) |
| Description | contenu de `ready-description.txt` |
| Set as primary file for download | coché : le bouton *Manual* de la page donne ce fichier |
| Mod manager download | absent du nouveau formulaire : rien à régler (l'installation se fait à la main) |

Puis reporter `page`, `modId` et `fileId` dans `release/nexus.json` : `modId` (*Unique Mod ID*) et `fileId` (*File
ID*) sont les identifiants de l'onglet *Advanced* du fichier (Manage → Files → ⋮ → Advanced) ; `modId` n'est pas le
numéro de l'URL. Vérifier avec `python -m release.nexus check --version <version>`.

## Images

Ordre de la galerie ; `cover.png` en image principale (vignette des listes, recadrée au centre) :

1. `cover.png` — vignette du mod.
2. `banner.png` — titre et promesse : la cloche à chaque marque.
3. `how-it-works.png` — le jeu sans le mod, puis avec.
4. `marks.png` — les 21 marques dans les 9 zones.

`install.png` n'illustre que l'outil : elle reste dans la description (section *Installation — tool*), hors galerie.
`legendary-run.png` n'entre **pas** dans la galerie : elle illustre la section *My other mods and projects* au bas de
la description (cliquable vers <https://bloodborne-legendary-run.com/en/download>).

Captures en jeu à ajouter une fois le mod vérifié, **réelles uniquement** (rien n'est simulé ici) : plusieurs marques
visibles à la fois, deux chasseurs invoqués ensemble, une marque revenue après un rechargement. Masquer les chemins
personnels sur toute capture de fenêtre.

Les captures du jeu (© FromSoftware / SIE, via bloodborne-wiki.com) ne sont pas versionnées : liste et provenance dans
`../images/CREDITS.md`. Nexus exige le crédit des images tierces : il figure dans `description.bbcode` (section
*Source code and credits*).

## Requirements, permissions, tags

- **Requirements** : aucun déclaré, comme la page 861 (le nouveau formulaire ne propose que des fichiers d'autres mods
  ou des DLC) ; la description dit bbport ou shadPS4.
- **Permissions & credits** (le code est sous MIT) :
  - upload ailleurs, modification, conversion, réutilisation du code : autorisés avec crédit ;
  - à préciser dans *Credits* : « Ne pas réuploader le fichier prêt à l'emploi ni les fichiers générés (`.dcx`) : ils
    contiennent des données de FromSoftware ».
  - Crédits : communauté du modding FromSoftware (Smithbox, WitchyBND, DarkScript3, Paramdex) ; images © FromSoftware /
    SIE via bloodborne-wiki.com ; lien vers le dépôt GitHub : Nexus exige les crédits et le lien vers les sources dans
    la description, c'est déjà le cas.
- **Tags** : *Gameplay*, *Quality of Life*, *Multiplayer* ou *Co-op* s'il est proposé (l'invocation de PNJ alliés).
- **Generative AI usage** : champ obligatoire, laissé au mainteneur.

## Configuration GitHub

Le workflow `Nexus Mods` ne part que de `main` et seulement si :

- l'environnement `nexus-mods` existe, ouvert à la seule branche `main` (sans relecteur requis : une approbation en
  attente bloquerait l'envoi) ;
- il porte le secret `NEXUS_API_KEY`, la clé d'API Nexus, tirée du coffre du mainteneur
  (`Bloodborne-Legendary-Run/.env.nexus`) : `gh secret set -f <fichier> --env nexus-mods`, jamais en clair dans une
  commande ;
- la variable de dépôt `NEXUS_PUBLISH` vaut `true` : la passer à autre chose coupe l'envoi sans toucher au code.

À poser une fois la page publiée et `release/nexus.json` complété.

## Versions suivantes

1. Nouvelle version dans `Directory.Build.props` et `CHANGELOG.md`, poussée sur `main` : la CI vérifie hors ligne la
   déclaration et le changelog (`python -m release.nexus check`), construit, teste et publie la release GitHub
   (l'outil, son SHA-256, son attestation), puis appelle le workflow `Nexus Mods`, qui constate que la release ne
   porte pas encore le fichier prêt à l'emploi et n'envoie rien.
2. Une fois la release GitHub `v<version>` publiée, construire le fichier prêt à l'emploi et l'ajouter à la
   release ([Construire](#construire)).
3. `ready.ps1 -Upload` lance alors le workflow `Nexus Mods` sur `main`. Il télécharge l'archive de la release, la
   vérifie contre le SHA-256 publié à côté, puis la publie :
   `python -m release.nexus publish --version <version> --archive <archive>`, avec la clé de l'environnement
   `nexus-mods`. À la main, si besoin : `gh workflow run nexus.yml --ref main -f version=<version>`. Chaque push sur
   `main` le relance aussi, pour une version qui n'aurait pas abouti.

   Le publieur envoie l'archive en plusieurs parties (adresses présignées, la clé d'API n'y part jamais), attend
   qu'elle soit disponible, passe la version précédente aux archives, met à jour la version du mod, relit le fichier
   (il doit peser exactement l'archive), ajoute les puces du `CHANGELOG.md` comme changelog Nexus et dit l'état de
   l'analyse antivirus. Une version déjà présente sur Nexus ne repart pas.

Limites : republier sous la même version ne rafraîchit pas Nexus (relever `<Version>`) ; la description de la page, son
résumé et ses images ne sont pas gérés (seuls le fichier et son changelog suivent) ; une version éditée à la main sur
Nexus garde la forme exacte de `Directory.Build.props` (`1.0.0`, pas `1`). Une quarantaine éventuelle est un
avertissement, pas un échec. Le code (`release/nexus/`), repris de Repair Tool, n'emploie que la bibliothèque standard
de Python.

## Fichier prêt à l'emploi

Le mod déjà construit pour Bloodborne 1.09 (CUSA03173) : le fichier `ready` de `release/nexus.json`. Il contient des
fichiers du jeu modifiés : la CI n'a pas de fichiers du jeu, et l'archive ne va jamais dans git. Elle va, identique à
l'octet, dans la release GitHub `v<version>` (à côté de l'outil) et sur Nexus.

### Construire

Une fois la release GitHub `v<version>` publiée par la CI :

```powershell
.\release\ready.ps1 -Version <version> -Game <dossier du jeu dumpé> -Upload
```

Le script télécharge l'outil de la release, vérifie son attestation, et refuse toute source qui n'est pas l'un des neuf
fichiers de la 1.09 listés dans `release/ready/sources-1.09.json` (ceux de m27, m32 et m34 sont aussi ceux de
madaras-forever). Il copie ces neuf fichiers dans un jeu de travail temporaire (jamais le dump ni son `-mods`), y
installe le mod pour shadPS4 avec l'outil de la release (la fusion bbmod sur le jeu seul) et en garde les neuf fichiers
fusionnés. Il produit `artifacts/bb-unrestricted-summon-<version>-ready-1.09.zip` et son `.sha256`, et avec `-Upload`
les ajoute à la release `v<version>`. Un fichier publié n'est jamais remplacé : si la release porte déjà l'archive, le
script s'arrête avant de construire.

| Contenu | Rôle |
|---|---|
| `UnrestrictedSummon/dvdroot_ps4/event/m23_00_00_00.emevd.dcx` | Vieux Yharnam : remise à zéro, réarmement, marques (`12309980-89`) |
| `UnrestrictedSummon/dvdroot_ps4/event/m24_00_00_00.emevd.dcx` | Faubourg de la Cathédrale (`12409980-89`) |
| `UnrestrictedSummon/dvdroot_ps4/event/m24_01_00_00.emevd.dcx` | Centre de Yharnam (`12419980-89`) |
| `UnrestrictedSummon/dvdroot_ps4/event/m24_02_00_00.emevd.dcx` | Faubourg Cathédrale supérieure (`12429980-89`) |
| `UnrestrictedSummon/dvdroot_ps4/event/m27_00_00_00.emevd.dcx` | Bois interdits (`12709980-89`) |
| `UnrestrictedSummon/dvdroot_ps4/event/m28_00_00_00.emevd.dcx` | Yahar'gul (`12809980-89`) |
| `UnrestrictedSummon/dvdroot_ps4/event/m32_00_00_00.emevd.dcx` | Byrgenwerth (`13209980-89`) |
| `UnrestrictedSummon/dvdroot_ps4/event/m34_00_00_00.emevd.dcx` | Cauchemar du chasseur (`13409980-89`) |
| `UnrestrictedSummon/dvdroot_ps4/event/m35_00_00_00.emevd.dcx` | Laboratoires (`13509980-89`) |
| `UnrestrictedSummon/README.txt` | Installation, désinstallation, compatibilité (anglais et français) : `release/ready/README.txt` |

Aucun exécutable, pas de relevé bbmod (`merge.json`) : l'outil ne reconnaît pas cette installation, et refuse de
s'installer par-dessus ; le README dit de la retirer d'abord. Elle remplace m27, m32 et m34 en entier, comme le fichier
prêt à l'emploi de madaras-forever : le README demande de désinstaller celui-ci, que ce mod comprend. L'archive n'a pas
d'attestation propre : seul l'outil qui la construit en a une ; son SHA-256 l'accompagne dans la release.
