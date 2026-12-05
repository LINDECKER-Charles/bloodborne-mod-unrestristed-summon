Bloodborne - Unrestricted summon
https://github.com/LINDECKER-Charles/bloodborne-mod-unrestristed-summon

=== ENGLISH ===

Every NPC summon mark of the game shows as long as the area's boss is alive and you own the Old Hunter Bell, whatever
the hunter's quest, your runes or your other summons: no summon cap, no mark hidden by another hunter's summon. A
hunter who was summoned, died or went home is offered again each time the area reloads. Chalice Dungeons are left as
they are. Version 0.1: not yet checked in game (see the GitHub page). Experimental: more than two NPC phantoms at once,
and a hunter offered again in the same load, about ten seconds after their phantom died.

This archive holds a tool, not game files. It builds the mod on your machine from YOUR OWN copy of Bloodborne
(PS4 CUSA03173, patch 1.09), for bbport or shadPS4. The mod is a bbmod package: the tool merges it with your other
bbmod mods into the zz-bbmod folder.

INSTALL
  Madaras forever can stay installed: this mod includes it. Under shadPS4, delete its ready-to-use files first.
  Close the game. Double-click install-bbport.cmd (bbport) or install-shadps4.cmd (shadPS4), then start the game.
  bbport: the tool finds bbport above the game its launcher plays and shows the folders it uses. Not found? Drop your
  bbport folder (the one holding Bloodborne.exe) onto the .cmd file. Keep zz-bbmod last in "Mods & patches".
  shadPS4: drop the game folder shadPS4 runs (the one holding eboot.bin) onto the .cmd file.
  To keep a folder, copy local.settings.example.json to local.settings.json and fill it in.

UNINSTALL
  Same with uninstall-bbport.cmd or uninstall-shadps4.cmd. Your other bbmod mods are merged again.

CHECK
  status-bbport.cmd or status-shadps4.cmd: what the bbmod merge holds, and whether it is current. Changes nothing.

NOTES
  - The console messages are in French. "Erreur" lines explain what is missing (usually a folder).
  - Windows may warn that the publisher is unknown: the executable is not code-signed. It is built from the public
    source by GitHub Actions, and never connects to the internet.
  - The files the tool generates contain FromSoftware data: do not share them.

Documentation, what is still to be checked in game and source code: see the GitHub page above.

=== FRANÇAIS ===

Toutes les marques d'invocation de PNJ du jeu apparaissent tant que le boss de la zone est en vie et que tu possèdes
la Cloche de chasseur du temps jadis, quels que soient la quête du chasseur, tes runes ou tes autres invocations : plus
de plafond, plus de marque qui disparaît parce qu'un autre chasseur est invoqué. Un chasseur invoqué, mort ou renvoyé
est de nouveau proposé à chaque rechargement de la zone. Les donjons des calices restent tels quels. Version 0.1 : pas
encore vérifiée en jeu (voir la page GitHub). Expérimental : plus de deux fantômes PNJ à la fois, et un chasseur
reproposé dans le même chargement, une dizaine de secondes après la mort de son fantôme.

Cette archive contient un outil, pas de fichier du jeu. Il construit le mod sur ta machine depuis TA PROPRE copie de
Bloodborne (PS4 CUSA03173, version 1.09), pour bbport ou shadPS4. Le mod est un paquet bbmod : l'outil le fusionne
avec tes autres mods bbmod dans le dossier zz-bbmod.

INSTALLER
  Madaras forever peut rester installé : ce mod le comprend. Sous shadPS4, supprime d'abord ses fichiers prêts à
  l'emploi.
  Ferme le jeu. Double-clique install-bbport.cmd (bbport) ou install-shadps4.cmd (shadPS4), puis lance le jeu.
  bbport : l'outil trouve bbport au-dessus du jeu que lance son launcher et affiche les dossiers retenus.
  Introuvable ? Glisse ton dossier bbport (celui qui contient Bloodborne.exe) sur le .cmd. Garde zz-bbmod en dernier
  dans « Mods & patches ».
  shadPS4 : glisse le dossier du jeu lancé par shadPS4 (celui qui contient eboot.bin) sur le .cmd.
  Pour retenir un dossier, copie local.settings.example.json en local.settings.json et renseigne-le.

DÉSINSTALLER
  Pareil avec uninstall-bbport.cmd ou uninstall-shadps4.cmd. Tes autres mods bbmod sont refusionnés.

VÉRIFIER
  status-bbport.cmd ou status-shadps4.cmd : ce que contient la fusion bbmod, et si elle est à jour. Ne modifie rien.

À SAVOIR
  - Windows peut signaler un éditeur inconnu : l'exécutable n'est pas signé. Il est compilé depuis le code public par
    GitHub Actions et ne se connecte jamais à internet.
  - Les fichiers générés contiennent des données de FromSoftware : ne les partage pas.

Documentation, ce qui reste à vérifier en jeu et code source : page GitHub ci-dessus.
