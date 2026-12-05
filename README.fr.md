<p align="center">
  <a href="https://bloodborne-legendary-run.com"><img src="docs/images/blr-logo.png" alt="Bloodborne Legendary Run" width="128"></a>
</p>

<h1 align="center">Unrestricted summon</h1>

<p align="center">
  <i>Un mod Bloodborne pour <b>bbport</b> et <b>shadPS4</b> — par <a href="https://bloodborne-legendary-run.com">Bloodborne Legendary Run</a></i>
</p>

<p align="center"><a href="README.md">English</a> · <b>Français</b></p>

<p align="center">
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-unrestristed-summon/actions/workflows/ci.yml"><img src="https://github.com/LINDECKER-Charles/bloodborne-mod-unrestristed-summon/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <img src="https://img.shields.io/badge/Bloodborne-PS4%201.09-8a0303?labelColor=131718" alt="Bloodborne PS4 1.09">
  <img src="https://img.shields.io/badge/tourne%20sous-bbport%20%C2%B7%20shadPS4-9c7c4a?labelColor=131718" alt="Tourne sous bbport et shadPS4">
  <a href="LICENSE"><img src="https://img.shields.io/badge/licence-MIT-dbd9d5?labelColor=131718" alt="Licence : MIT"></a>
</p>

<p align="center"><img src="docs/images/banner.png" alt="Unrestricted summon — toutes les marques d'invocation de PNJ apparaissent tant que le boss de la zone est en vie : sonne la Cloche de chasseur du temps jadis à chacune" width="100%"></p>

<p align="center">
  Toutes les marques d'invocation de PNJ, tant que le boss de la zone est en vie.<br>
  <b>Plus de plafond, plus de marque qui en chasse une autre, chaque chasseur de nouveau invocable.</b>
</p>

<p align="center"><img src="docs/images/how-it-works.png" alt="Dans le jeu, la marque d'un chasseur n'apparaît qu'avec moins de deux invocations présentes, aucun autre chasseur de la zone invoqué et la quête, la rune ou l'objet du chasseur au rendez-vous ; avec le mod, avec la Cloche de chasseur du temps jadis et le boss de la zone en vie, toutes les marques apparaissent, tu sonnes à chacune, et chaque chasseur est de nouveau invocable au rechargement de la zone" width="100%"></p>

Dans le jeu, la marque d'invocation d'un chasseur PNJ n'apparaît que si une liste de conditions tient : moins de deux
invocations présentes, aucun autre chasseur de la zone déjà invoqué, la quête du chasseur au bon stade, parfois une
rune portée ou un objet possédé. Avec ce mod, toutes les marques d'une zone apparaissent tant que son boss est en vie :

- **Marques visibles** — la marque de chaque chasseur apparaît tant que le boss de la zone vit et que tu possèdes la
  Cloche de chasseur du temps jadis, quels que soient la quête du chasseur, tes runes ou tes autres invocations.
- **Ni plafond ni concurrence** — invoquer un chasseur ne fait plus disparaître les autres marques : sonne à chacune.
  *Expérimental* : ce que fait le jeu au-delà de deux fantômes PNJ à la fois n'est pas encore vérifié.
- **Réinvocation** — un chasseur invoqué, mort ou renvoyé est de nouveau proposé à chaque rechargement de la zone
  (mort, retour du Rêve du chasseur). *Expérimental* : un chasseur dont le fantôme est mort est aussi reproposé une
  dizaine de secondes plus tard, dans le même chargement, si le jeu accepte de le ramener.

<p align="center"><img src="docs/images/marks.png" alt="Les 21 marques dans 9 zones : la vue de chaque zone, son boss et les chasseurs qu'elle propose" width="100%"></p>

| Zone | Boss | Chasseurs |
|---|---|---|
| Centre de Yharnam | Monstre clérical | Père Gascoigne, Alfred le chasseur de Vilsangs |
| Faubourg de la Cathédrale | Vicaire Amelia | Henriett |
| Vieux Yharnam | Monstre assoiffé de sang, Paarl Sombrebête | Alfred le chasseur de Vilsangs, Rénégat Antal, Yamamura le Vagabond |
| Bois interdits | Ombres de Yharnam | Henryk, Cadet des jumeaux Madaras |
| Byrgenwerth | Rom, l'araignée stupide | Savant de Mensis Damian, Cadet des jumeaux Madaras, Henryk |
| Yahar'gul le Village invisible | Celui qui renaquit | Yamamura le Vagabond, Rénégat Antal |
| Faubourg Cathédrale supérieure | Ebrietas, fille du Cosmos | Savant de Mensis Damian |
| Cauchemar du chasseur | Ludwig, Laurence | Henriett, Valtr, Cadet des jumeaux Madaras |
| Laboratoires | Expériences ratées | Yamamura le Vagabond |

Chaque marque garde son boss : elle disparaît une fois ce boss mort. Valtr apparaît en maître de la Ligue avant la fin
de sa quête et en Dévoreur de monstres après, jamais les deux, comme dans le jeu. Les donjons des calices restent tels
quels.

> [!IMPORTANT]
> **Version 0.1 : pas encore vérifiée en jeu.** L'outil, ses contrôles sur la version 1.09 et la fusion bbmod sont
> testés. Deux fonctionnalités sont **expérimentales**, car seul le jeu peut dire si elles marchent : plus de deux
> fantômes PNJ à la fois, et la réinvocation d'un chasseur dans le même chargement après la mort de son fantôme. Voir
> [ce qui reste à vérifier](docs/TECHNICAL.fr.md#à-vérifier-en-jeu).

## Installer

Il faut **bbport** ou **shadPS4** et Bloodborne PS4 (CUSA03173, version 1.09). Choisis **une seule cible par jeu** :
bbport charge aussi le dossier `<jeu>-mods` de shadPS4. Deux façons :

### 1. Prêt à l'emploi

Le mod déjà construit pour la version 1.09 : `bb-unrestricted-summon-<version>-ready-1.09.zip` de la
[dernière release](https://github.com/LINDECKER-Charles/bloodborne-mod-unrestristed-summon/releases/latest). C'est une
simple archive, sans exécutable : les neuf fichiers d'événements du jeu des zones ci-dessus, avec les événements du
mod ajoutés. [Madaras forever](https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever), que ce mod
comprend, doit être désinstallé d'abord.

- **bbport** : extrais-la dans le dossier `mods` de bbport pour obtenir `mods\UnrestrictedSummon\dvdroot_ps4`, puis
  relance le jeu : bbport active seul le nouveau dossier.
- **shadPS4** : copie `UnrestrictedSummon\dvdroot_ps4` dans `<jeu>-mods` pour obtenir `<jeu>-mods\dvdroot_ps4`, le
  dossier voisin du dossier du jeu (pour `D:\Jeux\CUSA03173` : `D:\Jeux\CUSA03173-mods`), puis relance le jeu.

Elle remplace des fichiers d'événements entiers : un autre mod qui remplace les mêmes l'écrase, ou est écrasé. Avec de
tels mods, prends l'outil.

### 2. Avec l'outil

<p align="center"><img src="docs/images/install.png" alt="Installer : extraire la dernière release hors du dossier mods de bbport, Madaras forever peut rester installé, double-cliquer install-bbport.cmd ou glisser le dossier du jeu shadPS4 sur install-shadps4.cmd, garder zz-bbmod en dernier, puis lancer le jeu" width="100%"></p>

L'outil construit le mod depuis **ton propre dump** et le fusionne avec tes autres mods
[bbmod](https://github.com/LINDECKER-Charles/bloodborne-formats/blob/main/docs/bbmod/STANDARD.md) dans `zz-bbmod`,
par-dessus les fichiers que charge le jeu. Windows seulement.

1. **Extrais** `bb-unrestricted-summon-<version>-win-x64.zip` de la
   [dernière release](https://github.com/LINDECKER-Charles/bloodborne-mod-unrestristed-summon/releases/latest) où tu
   veux — **pas** dans le dossier `mods` de bbport.
2. **Ferme le jeu**, puis **double-clique** le script de ta cible ; il affiche les dossiers retenus.
   - **bbport** : `install-bbport.cmd`. Il trouve bbport au-dessus du jeu que lance son launcher ; sinon, glisse ton
     dossier bbport (celui qui contient `Bloodborne.exe`) sur le script.
   - **shadPS4** : glisse le dossier du jeu lancé par shadPS4 (celui qui contient `eboot.bin`) sur
     `install-shadps4.cmd`.
3. **Lance le jeu.** Sous bbport, garde `zz-bbmod` en dernier dans « Mods & patches ».

[Madaras forever](https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever) peut rester installé : ce mod
le comprend déjà. Ses fichiers prêts à l'emploi sous shadPS4 doivent partir d'abord
([détails](docs/TECHNICAL.fr.md#avec-dautres-mods)). L'outil refuse de s'installer par-dessus le fichier prêt à
l'emploi de ce mod : retire d'abord celui-ci.

## Désinstaller

- **Prêt à l'emploi** : supprime `mods\UnrestrictedSummon` (bbport), ou les neuf fichiers copiés dans
  `<jeu>-mods\dvdroot_ps4\event` (shadPS4), puis relance le jeu.
- **Avec l'outil** : ferme le jeu, puis double-clique `uninstall-bbport.cmd` ou `uninstall-shadps4.cmd` (ou lance
  `bb-unrestricted-summon uninstall bbport|shadps4`) : les événements du mod sont retirés et tes autres mods bbmod
  refusionnés. `status-bbport.cmd` / `status-shadps4.cmd` montrent ce que contient la fusion.

## À savoir

<table>
  <tr>
    <td width="50%" valign="top"><b>Fichiers du jeu</b><br>Aucun dans ce dépôt : l'outil construit le mod depuis ton
    propre dump, et refuse d'écrire quoi que ce soit si ton jeu diffère de ce qu'il attend.</td>
    <td width="50%" valign="top"><b>En ligne</b><br>Seuls des fichiers d'événements locaux changent, rien n'est envoyé
    au serveur. Pas de patch de l'exécutable. Les marques n'apparaissent que dans ton propre monde, comme dans le
    jeu.</td>
  </tr>
  <tr>
    <td valign="top"><b>Autres mods</b><br>Les mods bbmod sont fusionnés ensemble dans <code>zz-bbmod</code>. Un mod
    qui remplace les mêmes fichiers d'événements hors bbmod peut l'écraser : garde <code>zz-bbmod</code> en
    dernier.</td>
    <td valign="top"><b>Ta sauvegarde</b><br>Aucun drapeau propre : le mod n'écrit que les drapeaux d'invocation du jeu
    (la marque, « invoqué », « renvoyé »), que les événements du jeu reprennent une fois le mod désinstallé.</td>
  </tr>
</table>

## Fiche technique

Fonctionnement, contrôles et limites, ce qui reste à vérifier en jeu, ligne de commande et développement :
**[docs/TECHNICAL.fr.md](docs/TECHNICAL.fr.md)**.

---

<sub>Projet de fan non officiel, ni affilié ni approuvé par FromSoftware ou Sony Interactive Entertainment.
Bloodborne est une marque de Sony Interactive Entertainment. Code sous [licence MIT](LICENSE). Les illustrations
montrent des images du jeu © FromSoftware / Sony Interactive Entertainment, via bloodborne-wiki.com, et le logo de
Bloodborne Legendary Run appartient à son projet : ni les unes ni l'autre ne relèvent de la licence MIT
([crédits](docs/images/CREDITS.md)).</sub>
