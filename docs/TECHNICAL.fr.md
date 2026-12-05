# Fonctionnement d'Unrestricted summon

<p><a href="../README.fr.md">← README</a> · <a href="TECHNICAL.md">English</a> · <b>Français</b></p>

Étiquettes : **[vérifié]** lu dans les fichiers du jeu ou prouvé par un test sur eux ; **[hypothèse]** raisonné, pas
encore vu en jeu. Tous les identifiants ci-dessous viennent de la version 1.09 (CUSA03173).

## Les invocations du jeu **[vérifié]**

Chaque invocation de PNJ du jeu tient en deux événements, lancés tous deux par l'événement 0 du fichier d'événements
de la carte :

- **L'événement de marque** (un par chasseur, par ex. `12704401` pour Madaras dans les Bois interdits, emplacement 0).
  Il lève le drapeau de la marque et affiche son effet au sol (`2006:2`) tant qu'une liste de conditions tient, et
  retire les deux quand elle cesse de tenir. La liste : la Cloche de chasseur du temps jadis (4312) possédée ; le
  chasseur ni invoqué ni renvoyé ; le boss de la zone en vie ; **moins de deux clients** présents (`3:29`, le plafond
  d'invocations) ; la **quête** du chasseur au bon stade, une rune ou un objet ; **aucun autre chasseur de la zone
  invoqué** (un groupe OU sur un drapeau de la zone, `6001` quand il n'y en a pas) ; le joueur dans son propre monde
  (`3:6` état 0). Comportement au repos 1.
- **L'événement d'invocation** (un par carte, par ex. `12704410`, un emplacement par chasseur). Il attend la cloche
  possédée, le chasseur ni invoqué ni renvoyé, **le drapeau de la marque levé**, le boss en vie et la cloche sonnée à
  la marque (`3:24`, bouton d'action dans la zone du chasseur), puis invoque le chasseur (`2003:51`), ce qui lève
  « invoqué », puis « renvoyé » quand le fantôme repart.

Toutes les restrictions que le mod lève vivent dans l'événement de marque : l'événement d'invocation ne compte rien et
ne connaît aucun autre chasseur, il ne lit que le drapeau de la marque. Aucun événement du jeu, de carte ou de
`common.emevd`, ni aucun script de dialogue, n'abaisse jamais « invoqué » ni « renvoyé ».

| Carte | Zone | Événement d'invocation | Repos | Chasseurs | Événements du mod |
|---|---|---|---|---|---|
| m23_00 | Vieux Yharnam | 12304410 | 1 | 3 | 12309980-12309989 |
| m24_00 | Faubourg de la Cathédrale | 12404410 | 1 | 1 | 12409980-12409989 |
| m24_01 | Centre de Yharnam | 12414410 | 1 | 2 | 12419980-12419989 |
| m24_02 | Faubourg Cathédrale supérieure | 12424410 | 1 | 1 | 12429980-12429989 |
| m27_00 | Bois interdits | 12704410 | 1 | 2 | 12709980-12709989 |
| m28_00 | Yahar'gul le Village invisible | 12804410 | 1 | 2 | 12809980-12809989 |
| m32_00 | Byrgenwerth | 13204410 | 1 | 3 | 13209980-13209989 |
| m34_00 | Cauchemar du chasseur | 13404410 | 1 | 6 | 13409980-13409989 |
| m35_00 | Laboratoires | 13504410 | **0** | 1 | 13509980-13509989 |

Les 21 invocations, avec leurs drapeaux, effets, boss et arguments d'invocation :
`src/UnrestrictedSummon/Events/SummonMap.cs`. Un test lit tous les fichiers d'événements du jeu et prouve la liste
complète hors donjons des calices.

Bloodborne n'a pas de repos sur place : les lanternes envoient le joueur au Rêve du chasseur. « Comportement au repos »
est le champ de l'EMEVD ; quels rechargements du jeu comptent comme un repos est une **[hypothèse]**. Le mod donne à
ses événements la valeur de ceux de la carte.

## Ce que le mod ajoute

Un fragment EMEVD par carte : le fusionneur ajoute ses événements au fichier de la carte et leurs lignes de lancement à
l'événement 0. Les événements du jeu restent identiques octet pour octet.

### Un événement de marque par chasseur

À la place de l'événement de marque du jeu, qu'il arrête, celui du mod pilote la même marque (même drapeau, même
effet) sur moins de conditions. L'événement d'invocation du jeu amène alors le chasseur sans changement.

```
attendre 10 images
arrêter l'événement de marque du jeu pour ce chasseur (2003:8, emplacement 0)
si le drapeau de la marque est levé, aller à AFFICHÉE   ; comme celui du jeu : une marque levée le reste
abaisser le drapeau de la marque, masquer son effet
attendre : cloche possédée, ni invoqué ni renvoyé, boss en vie, [version de Valtr], propre monde
AFFICHÉE :
lever le drapeau de la marque, afficher son effet
attendre, dans son propre monde : non (les mêmes conditions et le drapeau de la marque levé)
abaisser le drapeau de la marque, masquer son effet
recommencer
```

- **Disparus** : le plafond d'invocations, les drapeaux des autres chasseurs, les stades de quête, runes et objets,
  sauf la cloche, sans laquelle l'événement d'invocation du jeu ne répond jamais.
- **Arrêt de l'événement du jeu** (`2003:8`, état 0) : le jeu arrête lui-même ainsi un événement rival, 65 fois (par
  ex. `12205000` arrête `12205001` en m22). Les 10 images laissent l'événement de marque du jeu démarrer d'abord,
  quel que soit l'ordre de l'événement 0.
- **Filet de sécurité** : le drapeau de la marque fait partie des conditions qui la maintiennent. Si l'événement du jeu
  tournait malgré tout et l'abaissait, celui du mod abaisse le reste, recommence et réaffiche la marque à ses propres
  conditions.
- **Valtr** : dans le Cauchemar du chasseur, Valtr est proposé en maître de la Ligue tant que le drapeau 6813 est
  éteint, en Dévoreur de monstres une fois allumé, les deux versions au même endroit devant Ludwig, puis devant
  Laurence. Le mod garde cette seule condition, pour qu'une seule version apparaisse à la fois.

### Un événement de remise à zéro par carte

À chaque démarrage des événements de la carte, dans le propre monde du joueur, il abaisse « invoqué » et « renvoyé »
pour chaque chasseur de la carte, puis se termine. Leurs marques reviennent aux conditions du mod, et l'événement
d'invocation du jeu, qui repart au même moment (même comportement au repos, `0` aux Laboratoires), répond de nouveau
à la cloche.

Aucun événement du jeu n'abaisse ces drapeaux. Que le moteur le fasse à un rechargement est une **[hypothèse]** (à
vérifier en jeu, ci-dessous) : s'il le fait, l'événement de remise à zéro ne fait que le répéter. Dans les deux cas,
il suppose qu'aucun fantôme n'est présent quand les événements de la carte démarrent, ce qu'un rechargement garantit en
renvoyant les fantômes chez eux.

### Identifiants

Le mod réserve dix événements par carte, `1<zone><bloc>9980-9989` (`ModIds.cs`) : `…9980` est l'événement de remise
à zéro, `…9981` et suivants les événements de marque, dans l'ordre de `SummonMap.Spots`. Vérifiés libres dans tous
les fichiers d'événements de carte et tous les scripts de dialogue du jeu, et inscrits au registre bbmod. Aucun
drapeau propre : le mod n'écrit que les drapeaux de marque, « invoqué » et « renvoyé » des 21 chasseurs du jeu (tests
`MarkEventTests`, `ResetEventTests`).

## Sécurité

- `GameCheck` refuse de construire si le jeu diffère de ce sur quoi le mod repose, et liste chaque différence : dans
  chaque carte, l'événement 0 et l'événement d'invocation présents, son comportement au repos, les événements du mod
  libres ; pour chaque chasseur, les lignes de l'événement 0 qui lancent les événements de marque et d'invocation avec
  les arguments du catalogue ; l'événement de marque du jeu (une fois ses paramètres recopiés) qui commence par
  abaisser la marque, la lève et affiche son effet sur les drapeaux « invoqué », « renvoyé » et du boss ; l'événement
  d'invocation qui attend exactement la cloche, « invoqué », « renvoyé », le drapeau de la marque, le boss et la cloche
  sonnée à la marque, puis invoque ce chasseur.
- `DiscoveryTests` lit tous les fichiers d'événements du jeu : chaque invocation de PNJ (`2003:51`) et chaque marque
  (effet affiché cloche possédée) hors donjons des calices est au catalogue, et aucune ne vit dans `common.emevd`.
- Les fichiers fusionnés sont testés : événements du jeu inchangés, l'événement 0 allongé des seules lignes du mod.
- [Madaras forever](https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever) pilote trois des mêmes
  marques : l'outil refuse de s'installer tant que son paquet (`madaras-forever`) est installé.

## Limites

- **Pas de seconde invocation dans le même chargement.** Un chasseur mort ou renvoyé est de nouveau proposé quand les
  événements de la carte repartent (mort, retour du Rêve), pas avant : l'événement d'invocation du jeu a déjà répondu,
  et le jeu n'a pas d'instruction pour ranimer un personnage. Que `2003:51` puisse ramener un fantôme reparti est une
  **[hypothèse]**, non essayée.
- **Plus de deux fantômes PNJ** : le mod retire la condition du jeu ; ce que fait le moteur d'une troisième invocation
  est une **[hypothèse]**.
- **Quêtes** : un chasseur est proposé quel que soit le stade de sa quête, même quand son personnage dans ton monde est
  mort ou hostile (l'invocation est un personnage à part). Les événements du jeu liés à une invocation (`12404490` en
  m24_00, `12414470` et `12414490` en m24_01) tournent comme d'habitude.
- **Donjons des calices** : non couverts. Leurs invocations sont des événements partagés par toutes les strates
  (`m29`, `12906962`, `12906966`).
- **Premières images d'un chargement** : tant que l'événement de marque du jeu n'est pas arrêté, il peut afficher ou
  masquer une marque pendant 10 images.
- **Seamless co-op** : les fichiers d'événements de `<jeu>-mods` l'emportent sur la fusion, comme pour tout mod bbmod.

## À vérifier en jeu

La version 0.1 n'est pas encore vérifiée en jeu. Dans cet ordre, avec le mod construit depuis la version 1.09 :

1. **L'événement de marque du jeu est arrêté.** Bois interdits, Ombres de Yharnam en vie : les marques d'Henryk et de
   Madaras apparaissent toutes deux. Invoque Henryk : la marque de Madaras reste (avec le jeu seul, elle part). Si
   elle clignote, l'arrêt a échoué et le filet de sécurité joue ; si elle part pour de bon, le signaler.
2. **Plus de deux fantômes PNJ.** Byrgenwerth (Damian, Madaras, Henryk) ou le Cauchemar du chasseur : les invoquer
   tous. Noter combien viennent.
3. **Valtr.** Cauchemar du chasseur : un seul Valtr devant Ludwig, un seul devant Laurence, le maître de la Ligue tant
   que sa quête n'est pas finie, le Dévoreur de monstres après.
4. **Réinvocation.** Invoquer un chasseur, mourir (ou aller au Rêve et revenir) : la marque est revenue. Puis sans le
   mod : si la marque revient aussi, le moteur abaisse « invoqué » et « renvoyé » de lui-même et l'événement de remise
   à zéro est redondant.
5. **Laboratoires** (comportement au repos 0) : comme en 4.
6. **Boss tué** : les marques de ce boss n'apparaissent plus, dans aucune zone.
7. **Quêtes** : un chasseur que le jeu ne propose plus (Madaras une fois la quête de Valtr finie et la rune retirée,
   Alfred une fois sa quête finie) apparaît et vient.
8. **Désinstallation** : les règles du jeu s'appliquent de nouveau.
9. **Fantôme reparti** (pour une version suivante) : après la mort d'un chasseur, rien ne le ramène avant un
   rechargement ; noter si sa marque réapparaît (elle ne devrait pas).

## Ligne de commande

Ferme d'abord le jeu. Pour bbport, `install` et `uninstall` refusent de tourner tant qu'un programme lancé depuis son
dossier tourne.

```sh
bb-unrestricted-summon install bbport|shadps4      # construit le paquet depuis ton jeu et le fusionne dans zz-bbmod
bb-unrestricted-summon status bbport|shadps4       # ce que contient la fusion bbmod, et si elle est à jour
bb-unrestricted-summon uninstall bbport|shadps4    # retire le paquet et refusionne les autres mods bbmod
bb-unrestricted-summon build --game <dump> --out <dossier>   # écrit <dossier>\unrestricted-summon sans l'installer
```

Options, pour `bbport` : `--bbport <dossier>` (contient `Bloodborne.exe`), `--game <dump>` (contient `dvdroot_ps4`),
`--mods <dossier>`. Pour `shadps4` : `--game <dossier>`, le dossier du jeu lancé par shadPS4 (contient `eboot.bin`).
`bb-unrestricted-summon --help` liste tout.

Les dossiers viennent de la ligne de commande, puis de `local.settings.json` (à côté de l'exécutable, sinon dans le
dossier courant ; voir `local.settings.example.json`), puis de la détection :

- **bbport** : son dossier est le plus proche au-dessus du jeu de son launcher (`%APPDATA%\bbport-launcher\settings.json`,
  dont seuls `game_dir` et `mods_dir` sont lus), sinon au-dessus de l'outil. Son dossier des mods est le `mods_dir`
  du launcher, sinon `<bbport>\mods`.
- **shadPS4** : pas de détection. Indique le dossier du jeu avec `--game`, ou `shadps4GameDir` dans
  `local.settings.json`. Il n'est jamais déduit de `gameDir` : bbport charge aussi `<jeu>-mods`.

## Développement

Il faut le SDK .NET 10 ou plus récent, et le sous-module des formats : cloner avec `--recurse-submodules` (ou
`git submodule update --init`).

```sh
dotnet build BloodborneUnrestrictedSummon.slnx   # warnings = erreurs
dotnet test BloodborneUnrestrictedSummon.slnx    # tests sur les fichiers du jeu ignorés sans dump (BB_GAME_DIR ou local.settings.json)
dotnet run --project src/UnrestrictedSummon -- status bbport
```

| Dossier | Contenu |
|---|---|
| `lib/bloodborne-formats` | Sous-module ([bloodborne-formats](https://github.com/LINDECKER-Charles/bloodborne-formats)) : les formats du jeu (`Bloodborne.Formats`) et le standard bbmod (`Bloodborne.Modding`). |
| `src/UnrestrictedSummon/Events` | Le catalogue des invocations, les événements du mod, le contrôle du jeu et les identifiants sur lesquels ils reposent. |
| `src/UnrestrictedSummon/Packaging` | Le paquet bbmod (`unrestricted-summon`). |
| `src/UnrestrictedSummon/Deployment` | Trouver bbport, son jeu et son dossier des mods ; les paquets que ce mod remplace. |
| `release/` | Empaquetage de la release (`package.ps1`) et les fichiers livrés à côté de l'exécutable. |

`release/package.ps1` construit l'archive Windows autonome dans `artifacts/` ; la CI la construit à chaque push et
pull request, et la publie en release GitHub quand la version change sur `main`. Voir
[CONTRIBUTING.md](../CONTRIBUTING.md#releases).

## Mentions légales

Projet de fan non officiel, ni affilié ni approuvé par FromSoftware ou Sony Interactive Entertainment. Bloodborne est
une marque de Sony Interactive Entertainment. Ce dépôt ne contient **aucun fichier du jeu** : l'outil construit le mod
sur ta machine depuis ta propre copie du jeu. Les fichiers qu'il génère (le paquet `unrestricted-summon`, la fusion
`zz-bbmod`) contiennent des données de FromSoftware : ne les redistribue pas ; donne plutôt le lien de la page du mod.

Code sous [licence MIT](../LICENSE). Les illustrations montrent des images du jeu © FromSoftware / Sony Interactive
Entertainment, via bloodborne-wiki.com, et le logo de Bloodborne Legendary Run appartient à son projet : ni les unes ni
l'autre ne relèvent de la licence MIT (voir [docs/images/CREDITS.md](images/CREDITS.md)).
