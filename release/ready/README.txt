Bloodborne - Unrestricted summon (ready to use, game 1.09)
https://github.com/LINDECKER-Charles/bloodborne-mod-unrestristed-summon

=== ENGLISH ===

Every NPC summon mark of the game shows as long as the area's boss is alive and you own the Old Hunter Bell, whatever
the hunter's quest, your runes or your other summons: no summon cap, no mark hidden by another hunter's summon. A
hunter who was summoned, died or went home is offered again each time the area reloads. Chalice Dungeons are left as
they are. Version 0.1: not yet checked in game (see the GitHub page). Experimental: more than two NPC phantoms at once,
and a hunter offered again in the same load, about ten seconds after their phantom died.

This is the mod already built, for Bloodborne PS4 CUSA03173 at patch 1.09. It replaces nine game files, with the mod's
events added, in dvdroot_ps4\event: m23_00_00_00 (Old Yharnam), m24_00_00_00 (Cathedral Ward), m24_01_00_00 (Central
Yharnam), m24_02_00_00 (Upper Cathedral Ward), m27_00_00_00 (Forbidden Woods), m28_00_00_00 (Yahar'gul),
m32_00_00_00 (Byrgenwerth), m34_00_00_00 (Hunter's Nightmare) and m35_00_00_00 (Research Hall), each .emevd.dcx.
No executable.

INSTALL
  Madaras forever: this mod already includes its summon. Uninstall it first, however you installed it.
  bbport  : extract this archive into bbport's mods folder, so that you get mods\UnrestrictedSummon\dvdroot_ps4.
            Restart the game: bbport enables a new mod folder by itself ("Mods & patches").
  shadPS4 : copy UnrestrictedSummon\dvdroot_ps4 into the "-mods" folder next to the game folder, so that you get
            <game>-mods\dvdroot_ps4 (for a game in D:\Games\CUSA03173: D:\Games\CUSA03173-mods\dvdroot_ps4).
            Restart the game.
  Pick one target per game: bbport also loads shadPS4's "-mods" folder.

UNINSTALL
  bbport  : delete mods\UnrestrictedSummon.
  shadPS4 : delete the nine files you copied into <game>-mods\dvdroot_ps4\event.
  Restart the game. The mod writes no flag of its own, only the game's summon flags, which the game's events take
  over again.

COMPATIBILITY
  It replaces whole files: with another mod that replaces the same event files, the last one loaded wins and the
  other's changes are lost. Under shadPS4, the copy overwrites the other mod's same files in "-mods".
  To keep such mods, or to merge it with your other bbmod mods (Madaras forever included), use the tool instead
  (bb-unrestricted-summon, Windows, from GitHub:
  https://github.com/LINDECKER-Charles/bloodborne-mod-unrestristed-summon/releases/latest). Remove this ready-to-use
  install first: the tool refuses to install over it.

Documentation, what is still to be checked in game and source code: see the GitHub page above.
This file contains FromSoftware data: please do not re-upload it. Link the mod page instead.

=== FRANÇAIS ===

Toutes les marques d'invocation de PNJ du jeu apparaissent tant que le boss de la zone est en vie et que tu possèdes
la Cloche de chasseur du temps jadis, quels que soient la quête du chasseur, tes runes ou tes autres invocations : plus
de plafond, plus de marque qui disparaît parce qu'un autre chasseur est invoqué. Un chasseur invoqué, mort ou renvoyé
est de nouveau proposé à chaque rechargement de la zone. Les donjons des calices restent tels quels. Version 0.1 : pas
encore vérifiée en jeu (voir la page GitHub). Expérimental : plus de deux fantômes PNJ à la fois, et un chasseur
reproposé dans le même chargement, une dizaine de secondes après la mort de son fantôme.

C'est le mod déjà construit, pour Bloodborne PS4 CUSA03173 en version 1.09. Il remplace neuf fichiers du jeu, avec les
événements du mod ajoutés, dans dvdroot_ps4\event : m23_00_00_00 (Vieux Yharnam), m24_00_00_00 (Faubourg de la
Cathédrale), m24_01_00_00 (Centre de Yharnam), m24_02_00_00 (Faubourg Cathédrale supérieure), m27_00_00_00 (Bois
interdits), m28_00_00_00 (Yahar'gul), m32_00_00_00 (Byrgenwerth), m34_00_00_00 (Cauchemar du chasseur) et
m35_00_00_00 (Laboratoires), chacun en .emevd.dcx. Aucun exécutable.

INSTALLER
  Madaras forever : ce mod comprend déjà son invocation. Désinstalle-le d'abord, quelle que soit la façon dont tu l'as
  installé.
  bbport  : extrais cette archive dans le dossier mods de bbport, pour obtenir mods\UnrestrictedSummon\dvdroot_ps4.
            Relance le jeu : bbport active seul un nouveau dossier de mod (« Mods & patches »).
  shadPS4 : copie UnrestrictedSummon\dvdroot_ps4 dans le dossier « -mods » voisin du dossier du jeu, pour obtenir
            <jeu>-mods\dvdroot_ps4 (pour un jeu dans D:\Jeux\CUSA03173 : D:\Jeux\CUSA03173-mods\dvdroot_ps4).
            Relance le jeu.
  Choisis une seule cible par jeu : bbport charge aussi le dossier « -mods » de shadPS4.

DÉSINSTALLER
  bbport  : supprime mods\UnrestrictedSummon.
  shadPS4 : supprime les neuf fichiers copiés dans <jeu>-mods\dvdroot_ps4\event.
  Relance le jeu. Le mod n'écrit aucun drapeau propre, seulement les drapeaux d'invocation du jeu, que les événements
  du jeu reprennent en main.

COMPATIBILITÉ
  Il remplace des fichiers entiers : avec un autre mod qui remplace les mêmes fichiers d'événements, le dernier chargé
  gagne et les changements de l'autre sont perdus. Sous shadPS4, la copie écrase les mêmes fichiers de l'autre mod
  dans « -mods ».
  Pour garder de tels mods, ou le fusionner avec tes autres mods bbmod (Madaras forever compris), prends plutôt
  l'outil (bb-unrestricted-summon, Windows, sur GitHub :
  https://github.com/LINDECKER-Charles/bloodborne-mod-unrestristed-summon/releases/latest). Retire d'abord cette
  installation prête à l'emploi : l'outil refuse de s'installer par-dessus.

Documentation, ce qui reste à vérifier en jeu et code source : voir la page GitHub ci-dessus.
Ce fichier contient des données de FromSoftware : merci de ne pas le réuploader. Partage plutôt la page du mod.
