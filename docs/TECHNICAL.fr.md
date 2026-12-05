# Fonctionnement d'Unrestricted summon

<p><a href="../README.fr.md">← README</a> · <a href="TECHNICAL.md">English</a> · <b>Français</b></p>

Étiquettes : **[vérifié]** lu dans les fichiers du jeu ou prouvé par un test sur eux ; **[hypothèse]** raisonné, pas
encore vu en jeu ; **expérimental** : une fonctionnalité qui repose sur une hypothèse que seul le jeu peut trancher.
Tous les identifiants ci-dessous viennent de la version 1.09 (CUSA03173).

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
  « invoqué », puis « renvoyé » quand le fantôme repart. Il attend alors 5 s et se termine : il ne repart jamais de
  lui-même, et se termine aussitôt s'il démarre avec le boss mort. Après une invocation, plus rien ne répond à la
  cloche à cette marque avant que les événements de la carte repartent.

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

### Un événement de réarmement par carte (expérimental)

Il propose de nouveau un chasseur dont le fantôme est reparti (mort, ou boss vaincu), dans le même chargement :

```
attendre, dans son propre monde : un chasseur de la carte renvoyé
attendre 10 s                                   ; l'événement d'invocation du jeu se termine 5 s après l'invocation
pour chaque chasseur de la carte, s'il est renvoyé :
    abaisser « invoqué » et « renvoyé »
    lancer l'événement d'invocation du jeu pour ce chasseur (2000:0 : son emplacement, ses arguments, la ligne même
    de l'événement 0)
recommencer
```

La marque revient aux conditions du mod, et l'événement d'invocation du jeu, relancé, attend la cloche comme au
chargement. L'invocation du jeu reste telle quelle : le mod la lance, il ne la recopie pas.

- **Relancer un événement terminé** : le jeu le fait. L'événement commun 9350 (Intuition), terminé en quelques
  images, est lancé en emplacement 0 quand le joueur rencontre pour la première fois le Monstre assoiffé de sang (m23
  `12301802`), puis de nouveau quand il meurt (`12301800`) **[vérifié]**. Le vaincre dès la première rencontre, dans un
  seul chargement, donne notoirement l'Intuition des deux.
- **Les 10 s** : l'événement d'invocation du jeu doit être terminé avant d'être relancé. `GameCheck` refuse un jeu dont
  l'événement d'invocation fait autre chose, après l'invocation, qu'agir et attendre, ou attend 10 s ou plus.
- **Au chargement** : l'événement de remise à zéro abaisse les drapeaux. Si l'événement de réarmement a vu un
  chasseur renvoyé juste avant, il le trouve 10 s plus tard non renvoyé et ne fait rien.
- **Boss vaincu** : les fantômes repartent, l'événement de réarmement relance les événements d'invocation, qui se
  terminent aussitôt, le boss étant mort : ni marque ni invocation, comme dans le jeu.
- **[hypothèse]** Que `2003:51` ramène un chasseur dont le fantôme est mort dans ce chargement : le jeu ne le fait
  jamais, et n'a pas d'instruction pour ranimer un personnage. Si le moteur refuse, la marque revient et la cloche
  n'amène personne jusqu'au prochain rechargement.
- **En pratique** : un fantôme mort dans l'arène d'un boss ne peut pas être réinvoqué avant la fin du combat, le
  brouillard y retient le joueur. Le réarmement sert aux fantômes morts en chemin.

### Identifiants

Le mod réserve dix événements par carte, `1<zone><bloc>9980-9989` (`ModIds.cs`) : `…9980` est l'événement de remise
à zéro, `…9981` l'événement de réarmement, `…9982` et suivants les événements de marque, dans l'ordre de
`SummonMap.Spots`. Vérifiés libres dans tous les fichiers d'événements de carte et tous les scripts de dialogue du jeu,
et inscrits au registre bbmod. Aucun drapeau propre : le mod n'écrit que les drapeaux de marque, « invoqué » et
« renvoyé » des 21 chasseurs du jeu, et ne lance que les événements d'invocation du jeu, avec leur propre ligne de
l'événement 0 (tests `MarkEventTests`, `ResetEventTests`, `RearmEventTests`).

## Sécurité

- `GameCheck` refuse de construire si le jeu diffère de ce sur quoi le mod repose, et liste chaque différence : dans
  chaque carte, l'événement 0 et l'événement d'invocation présents, son comportement au repos, les événements du mod
  libres ; pour chaque chasseur, les lignes de l'événement 0 qui lancent les événements de marque et d'invocation avec
  les arguments du catalogue ; l'événement de marque du jeu (une fois ses paramètres recopiés) qui commence par
  abaisser la marque, la lève et affiche son effet sur les drapeaux « invoqué », « renvoyé » et du boss ; l'événement
  d'invocation qui attend exactement la cloche, « invoqué », « renvoyé », le drapeau de la marque, le boss et la cloche
  sonnée à la marque, puis invoque ce chasseur, puis ne fait plus qu'agir et attendre moins de 10 s avant de se
  terminer.
- `DiscoveryTests` lit tous les fichiers d'événements du jeu : chaque invocation de PNJ (`2003:51`) et chaque marque
  (effet affiché cloche possédée) hors donjons des calices est au catalogue, et aucune ne vit dans `common.emevd`.
- Les fichiers fusionnés sont testés : événements du jeu inchangés, l'événement 0 allongé des seules lignes du mod.

## Avec d'autres mods

- **[Madaras forever](https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever)** : les deux s'installent
  ensemble, dans n'importe quel ordre. Il ajoute aux Bois interdits, à Byrgenwerth et au Cauchemar du chasseur un
  événement de marque à lui (`…9990`, à côté des `…9980-9989` de ce mod) qui montre la marque de Madaras, même drapeau
  et même effet, au maître de la Ligue. La fusion garde les événements et les lignes de lancement des deux mods, ceux
  du jeu inchangés : testé avec un paquet de substitution (`PackageBuilderTests`) **[vérifié]**. Ses conditions sont
  celles de ce mod (cloche, Madaras ni invoqué ni renvoyé, boss en vie, propre monde) et d'autres en plus : maître de
  la Ligue, rune Impureté portée, moins de deux clients, pas d'invocation rivale, Madaras en vie. Les deux montrent
  donc la marque, ou ce mod seul ; quand les conditions de Madaras forever cessent de tenir (rune retirée, second
  fantôme, Damian ou Henriett invoqués), il retire la marque, et l'événement de ce mod, dont les conditions comprennent
  le drapeau de la marque, la remontre aussitôt : un clignement d'environ 10 images **[hypothèse]**, jamais une
  boucle. Avec ce mod installé, Madaras forever n'ajoute rien : il peut rester, ou partir.
  - Son archive prête à l'emploi (fichiers d'événements entiers, hors bbmod) : sous bbport, avec `zz-bbmod` en dernier
    dans « Mods & patches », ses fichiers sont la base de la fusion et les fichiers fusionnés portent les événements
    des deux mods (chargée après `zz-bbmod`, la fusion refuse). Sous shadPS4, ses fichiers dans `<jeu>-mods` n'ont
    pas été écrits par bbmod et la fusion refuse de les remplacer : les supprimer d'abord.
- **[Repair Tool](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon)** (`gameparam`,
  `common.emevd`, textes des objets, icônes du menu) et **[Auto-refill from Storage](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-from-storage)**
  (`gameparam`) : aucun fichier en commun avec ce mod, qui n'ajoute qu'à neuf fichiers d'événements de carte, ni aucun
  identifiant : la dizaine de Repair Tool au registre en m24_01 est `12419990-12419999`, celle de ce mod
  `12419980-12419989`. Les mods bbmod qui ajoutent à `common.emevd`, aux params ou aux scripts des lanternes et de la
  Poupée ne partagent pas non plus de fichier avec lui.

## Limites

- **Réinvocation dans le même chargement** (expérimental) : repose sur un moteur qui ramène un chasseur dont le
  fantôme est mort (**[hypothèse]**, voir [l'événement de réarmement](#un-événement-de-réarmement-par-carte-expérimental)).
  La marque revient 10 s après le départ du fantôme. Si un chasseur est réinvoqué et repart dans ces 10 s, son
  événement d'invocation peut tourner encore quand le mod le relance : ce que fait alors le moteur est une
  **[hypothèse]** ; au pire la marque s'affiche et la cloche n'amène personne jusqu'au prochain rechargement.
- **Plus de deux fantômes PNJ** (expérimental) : le mod retire la condition du jeu ; ce que fait le moteur d'une
  troisième invocation est une **[hypothèse]**.
- **Quêtes** : un chasseur est proposé quel que soit le stade de sa quête, même quand son personnage dans ton monde est
  mort ou hostile (l'invocation est un personnage à part). Les événements du jeu liés à une invocation (`12404490` en
  m24_00, `12414470` et `12414490` en m24_01) tournent comme d'habitude.
- **Donjons des calices** : non couverts. Leurs invocations sont des événements partagés par toutes les strates
  (`m29`, `12906962`, `12906966`).
- **Premières images d'un chargement** : tant que l'événement de marque du jeu n'est pas arrêté, il peut afficher ou
  masquer une marque pendant 10 images.
- **Avec Madaras forever** : la marque de Madaras cligne chaque fois que les conditions de ce mod-là cessent de tenir
  (voir [Avec d'autres mods](#avec-dautres-mods)).
- **Seamless co-op** : les fichiers d'événements de `<jeu>-mods` l'emportent sur la fusion, comme pour tout mod bbmod.

## À vérifier en jeu

La version 0.1 n'est pas encore vérifiée en jeu. Dans cet ordre, avec le mod construit depuis la version 1.09 :

1. **L'événement de marque du jeu est arrêté.** Bois interdits, Ombres de Yharnam en vie : les marques d'Henryk et de
   Madaras apparaissent toutes deux. Invoque Henryk : la marque de Madaras reste (avec le jeu seul, elle part). Si
   elle clignote, l'arrêt a échoué et le filet de sécurité joue ; si elle part pour de bon, le signaler.
2. **Plus de deux fantômes PNJ** (expérimental). Byrgenwerth (Damian, Madaras, Henryk) ou le Cauchemar du chasseur :
   les invoquer tous. Noter combien viennent, et si ceux déjà là restent.
3. **Valtr.** Cauchemar du chasseur : un seul Valtr devant Ludwig, un seul devant Laurence, le maître de la Ligue tant
   que sa quête n'est pas finie, le Dévoreur de monstres après.
4. **Réinvocation après un rechargement.** Invoquer un chasseur, mourir (ou aller au Rêve et revenir) : la marque est
   revenue, et la cloche amène le chasseur. Puis sans le mod : si le chasseur peut aussi être
   réinvoqué, le moteur abaisse « invoqué » et « renvoyé » de lui-même et l'événement de remise à zéro est redondant.
5. **Laboratoires** (comportement au repos 0) : comme en 4.
6. **Boss tué** : les marques de ce boss n'apparaissent plus, dans aucune zone.
7. **Quêtes** : un chasseur que le jeu ne propose plus (Madaras une fois la quête de Valtr finie et la rune retirée,
   Alfred une fois sa quête finie) apparaît et vient.
8. **Désinstallation** : les règles du jeu s'appliquent de nouveau.
9. **Réinvocation dans le même chargement** (expérimental). Invoquer un chasseur et laisser son fantôme mourir avant
   l'arène du boss, sans mourir soi-même. Noter lequel de ces cas se produit :
   - la marque ne revient pas en 10 s environ : l'événement de réarmement n'a pas tourné ;
   - la marque revient, mais sonner la cloche n'y est pas proposé ou ne fait rien : l'événement d'invocation du jeu
     n'a pas été relancé ;
   - la cloche sonne (son, animation), personne ne vient : le moteur ne ramène pas un chasseur mort ;
   - le chasseur vient, toute sa santé : la fonctionnalité marche. Le laisser mourir encore : elle doit remarcher.
10. **Avec Madaras forever** installé aussi, en maître de la Ligue, rune Impureté portée : la marque de Madaras
    apparaît dans les Bois interdits. Retirer la rune : la marque cligne et reste. L'invoquer : il vient.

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
| `src/UnrestrictedSummon/Deployment` | Trouver bbport, son jeu et son dossier des mods. |
| `release/` | Empaquetage de la release (`package.ps1`) et les fichiers livrés à côté de l'exécutable ; le fichier prêt à l'emploi (`ready.ps1`) et son publieur Nexus Mods (`nexus/`). |

`release/package.ps1` construit l'archive Windows autonome dans `artifacts/` ; la CI la construit à chaque push et
pull request, et la publie en release GitHub quand la version change sur `main`. Le fichier prêt à l'emploi (les neuf
fichiers d'événements fusionnés pour la 1.09) demande le jeu : `release/ready.ps1` le construit sur le poste du
mainteneur avec l'outil attesté de cette release et l'ajoute à la release, d'où il part sur Nexus Mods. Voir
[CONTRIBUTING.md](../CONTRIBUTING.md#releases) et [docs/nexus/README.md](nexus/README.md).

## Mentions légales

Projet de fan non officiel, ni affilié ni approuvé par FromSoftware ou Sony Interactive Entertainment. Bloodborne est
une marque de Sony Interactive Entertainment. Ce dépôt ne contient **aucun fichier du jeu** : l'outil construit le mod
sur ta machine depuis ta propre copie du jeu. Les fichiers qu'il génère (le paquet `unrestricted-summon`, la fusion
`zz-bbmod`) contiennent des données de FromSoftware : ne les redistribue pas ; donne plutôt le lien de la page du mod.

Code sous [licence MIT](../LICENSE). Les illustrations montrent des images du jeu © FromSoftware / Sony Interactive
Entertainment, via bloodborne-wiki.com, et le logo de Bloodborne Legendary Run appartient à son projet : ni les unes ni
l'autre ne relèvent de la licence MIT (voir [docs/images/CREDITS.md](images/CREDITS.md)).
