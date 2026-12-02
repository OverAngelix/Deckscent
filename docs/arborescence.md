# Arborescence du projet

Ce document liste les dossiers et fichiers **utiles** du projet (code, prefabs, scènes, shaders, tests, outils, docs) et dit à quoi chacun sert **dans le jeu**. Les ressources purement visuelles (textures, matériaux, maillages, images des captures) ne sont pas détaillées. Les packs Synty (`Assets/Synty/`) ne sont pas versionnés et ne sont pas listés.

Pour le détail d'un prefab (hiérarchie, composants, réglages), voir [`docs/prefabs/README.md`](prefabs/README.md). Pour le détail d'un système, suivre le lien vers sa doc.

## Racine

| Chemin | À quoi ça sert |
|---|---|
| `CLAUDE.md` | Consignes du projet (manière de travailler, règles de jeu, conventions). |
| `README.md` | Présentation du dépôt. |
| `Assets/` | Tout le contenu Unity : code, prefabs, scènes, shaders, tests. |
| `Captures/` | Images de référence du rendu (scène de test), versionnées pour comparer avant / après. |
| `docs/` | Documentation du jeu et de ses systèmes (voir plus bas). |
| `Tools/` | Scripts PowerShell hors Unity : `planche_tuiles.ps1` (dessine la planche des tuiles), `icone_curseur.ps1` (dessine l'icône et le curseur du jeu). |
| `Packages/`, `ProjectSettings/` | Réglages et paquets Unity (URP, Input System, etc.). |
| `Library/`, `Temp/`, `Logs/`, `UserSettings/` | Générés par Unity, ignorés par git. |
| `*.csproj`, `Deckscent.slnx` | Fichiers générés par Unity pour l'IDE (ignorés en pratique). |

---

## Assets/Scripts : le code du jeu

Namespace `Deckscent`, un dossier par domaine. Le sous-dossier `Editor/` est traité à part (outils d'éditeur, plus bas).

### Maze : le labyrinthe sur grille

| Fichier | Rôle dans le jeu |
|---|---|
| `Maze/Grid.cs` | Conventions de la grille : cases, directions (N, E, S, O), rotations. Partagé par tout le reste. |
| `Maze/Maze.cs` | Construit le labyrinthe à partir d'un plan (murs, sols, plafonds, torches) avec les prefabs. Gère aussi les trous (escalier du boss). |
| `Maze/GridEntity.cs` | Base de tout ce qui occupe une case et joue après le joueur (ennemis, pièges, coffres). Liste `GridEntity.All`. |
| `Maze/TorchFlicker.cs` | Fait vaciller la lumière des torches (et les fait ronfler pendant un hurlement). |

### Player : le joueur

| Fichier | Rôle dans le jeu |
|---|---|
| `Player/PlayerController.cs` | Déplacement case par case, rotation par quart de tour, « bump » contre un mur, attente, lanterne, PV et attaque. Lit les touches d'`InputSystem_Actions`. |
| `Player/Combat.cs` | Règles de combat communes (joueur, ennemis, pièges) : dégâts = attaque − défense, minimum 1. Interfaces `IDamageable` et `IInteractable`. |
| `Player/Experience.cs` | XP et niveaux : paliers, bienfaits proposés (ATQ, DÉF, PV max). Réglages dans l'inspecteur du joueur. |
| `Player/RunStats.cs` | Bilan de la partie (monstres tués, coffres, boss, dégâts) affiché à la mort, sur toute la partie. |

### Tiles : le donjon construit par le joueur

| Fichier | Rôle dans le jeu |
|---|---|
| `Tiles/TileCard.cs` | Une carte-tuile : sa forme (3 × 3 cases, ouvertures, salles ou couloirs), son contenu, sa rotation, ses murs fins. |
| `Tiles/TileDeck.cs` | La main de 5 cartes et le tirage pondéré (réglages dans l'inspecteur du Donjon). Limite le nombre de salles par étage. |
| `Tiles/DungeonBoard.cs` | Le plateau 9 × 9 : règles de pose, départs, recherche de l'emplacement de l'antre du boss. Logique pure, testée. |
| `Tiles/Dungeon.cs` | L'objet « Donjon » de la scène : relie plateau et pioche, réécrit le plan du labyrinthe à chaque pose, gère les étages et la mission. |
| `Tiles/Spawner.cs` | Fait apparaître le contenu des tuiles posées (monstres, pièges, coffres, boss) à partir des cartes annoncées. |
| `Tiles/Ambience.cs` | Décor d'ambiance des tuiles (vases, caisses, statues…) placé sur les cases libres. Logique pure. |
| `Tiles/DemoDungeon.cs` | Donjon de démonstration (une tuile de chaque sorte) pour les captures et les tests. Ne sert pas dans le jeu final. |

Voir [`docs/tuiles.md`](tuiles.md), [`docs/decor.md`](decor.md).

### Enemies : monstres et boss

| Fichier | Rôle dans le jeu |
|---|---|
| `Enemies/Enemy.cs` | Base des ennemis : occupe sa case, PV, attaque, défense, mort (libère sa case tout de suite). |
| `Enemies/Slime.cs` | Le slime : rebondit, suit le joueur du regard. Trois sortes (vert 3 PV, rouge 6 PV, etc.). |
| `Enemies/Mimic.cs` | La mimique : un coffre qui mord. Seul indice, son couvercle frémit. |
| `Enemies/GridPath.cs` | Recherche de chemin sur la grille (largeur d'abord, murs fins compris), pour les ennemis. |
| `Enemies/Boss.cs` | Base commune des boss : réveil dans l'antre, barre de vie, musique de boss, cases rouges annoncées (`MarkDanger`), hurlement. |
| `Enemies/BossArena.cs` | Scènes de test des boss : recommence le donjon au bon sous-sol et remplit la mission pour que l'antre apparaisse. |
| `Enemies/Werewolf.cs` | Boss du sous-sol 1 : le loup-garou (coup armé, charge annoncée, appel des louveteaux à mi-vie). |
| `Enemies/WolfCub.cs` | Louveteau appelé par le loup-garou : petit, rapide, il fonce et mord. |
| `Enemies/WerewolfRig.cs` | Animation procédurale du loup-garou (poses os par os, sans animations). |
| `Enemies/ElementalGolem.cs` | Boss du sous-sol 2 : le golem élémentaire, lent, frappe par zones. |
| `Enemies/GolemRig.cs` | Poses du golem. |
| `Enemies/Slayer.cs` | Boss du sous-sol 3 : le Slayer, bretteur rapide qui varie ses coups. |
| `Enemies/SlayerRig.cs` | Poses du Slayer. |
| `Enemies/BoneRig.cs` | Base commune des animations procédurales (boss du pack Fantasy Rivals). |

Voir [`docs/monstres/`](monstres/), [`docs/antre.md`](antre.md).

### Traps, Props : pièges, coffres, décor interactif

| Fichier | Rôle dans le jeu |
|---|---|
| `Traps/SpikeTrap.cs` | Dalle à pics : les pics sortent un tour sur trois, avec une alerte avant. Se nettoie après usage. |
| `Props/Chest.cs` | Coffre : on l'ouvre en avançant dessus ou avec Interact (un tour). Butin : or et/ou une carte. |
| `Props/Breakable.cs` | Vase ou caisse à briser dans les coins des salles : bloque la case, se brise en un coup, cache parfois une potion (PV), une carte ou quelques pièces d'or. Ne compte pas dans la mission. |
| `Props/Shrine.cs` | Fontaine qui soigne, rare, dans un couloir. |
| `Props/Stairs.cs` | Escalier vers l'étage suivant, ouvert quand le boss tombe (la dalle s'effondre). |
| `Props/LairDecor.cs` | Décor de l'antre (brasero, trône, cage, os) : obstacle, ne joue pas. |
| `Props/DecorFallback.cs` | Décor Synty avec sa version de secours en formes simples si le pack manque. |

Voir [`docs/pieges.md`](pieges.md), [`docs/coffres.md`](coffres.md), [`docs/decor.md`](decor.md).

### Mission et exploration

| Fichier | Rôle dans le jeu |
|---|---|
| `Mission/Mission.cs` | Objectifs d'un étage tirés au hasard (tours à faire, monstres à tuer, salles à nettoyer…). |
| `Mission/MissionTracker.cs` | Suit l'avancement en jeu (tours, kills, coffres, dalles, salles) et le signale au HUD. |
| `Exploration/Exploration.cs` | Mémoire de l'étage (brouillard) : cases vues et tuiles visitées. |
| `Exploration/ExplorationTracker.cs` | Alimente la mémoire en jeu (ligne de vue, salle entière). |

Voir [`docs/mission.md`](mission.md).

### Progression : or, succès, hub

| Fichier | Rôle dans le jeu |
|---|---|
| `Progression/Gold.cs` | L'or de l'expédition en cours. 10 % sont gardés à la mort. |
| `Progression/Progression.cs` | Ce qui dure d'une expédition à l'autre (or mis à l'abri, salles débloquées, améliorations). Sauvegardé en JSON. |
| `Progression/HubCatalog.cs` | Catalogue du camp : salles à débloquer, améliorations par paliers (asset `Resources/Catalogue`). |
| `Progression/Achievements.cs` | Les 17 succès et leurs compteurs. |

Voir [`docs/or.md`](or.md), [`docs/hub.md`](hub.md), [`docs/succes.md`](succes.md).

### Save : sauvegarde

| Fichier | Rôle dans le jeu |
|---|---|
| `Save/SuspendSave.cs` | Sauvegarde de suspension (« Sauvegarder et quitter », « Reprendre » au titre). Effacée au chargement. Décrit ce qui vit sur chaque case. |

Voir [`docs/sauvegarde.md`](sauvegarde.md).

### Camp : le hub à la surface

| Fichier | Rôle dans le jeu |
|---|---|
| `Camp/CampSky.cs` | Ciel de nuit gravé (aplat d'encre, étoiles, croissant de lune). |
| `Camp/CampObstacle.cs` | Pièce du décor du camp qui bloque le joueur (feu, tente, puits…). |
| `Camp/DungeonEntrance.cs` | La grotte : avancer dedans demande confirmation, puis lance l'expédition. |
| `Camp/Merchant.cs` | Les marchands derrière leur étal : le cartographe (salles) et la sorcière (améliorations). |
| `Camp/NpcPose.cs` | Pose des personnages Synty sans animation (bras le long du corps). |

Voir [`docs/camp.md`](camp.md).

### Audio : musique et sons (tout est synthétisé)

| Fichier | Rôle dans le jeu |
|---|---|
| `Audio/MenuMusic.cs` | Musique du menu (bourdon, cloches éparses, écho). |
| `Audio/AdventureSynth.cs` | Synthé de la musique du donjon, à couches (exploration, menace, combat, coffre, boss). Testable sans Play mode. |
| `Audio/DungeonMusic.cs` | Le « musicien » qui joue ce synthé sur la piste Musique. |
| `Audio/MusicDirector.cs` | Décide quelles couches jouer selon la situation (monstres en vue, combat, coffre proche, boss). |
| `Audio/CampAmbience.cs` | Ambiance de nuit du camp (vent, grillons, chouette, hurlement). |
| `Audio/SoundBank.cs` | Effets sonores synthétisés (pas, attaques, coup reçu, pics, slurp). |
| `Audio/SoundEmitter.cs` | Joue les effets d'un objet sur la piste Effets du mixer. |

Voir [`docs/musique.md`](musique.md), [`docs/sons.md`](sons.md).

### FX : particules

| Fichier | Rôle dans le jeu |
|---|---|
| `FX/Fx.cs` | Fait jouer un effet de particules à un endroit, puis le détruit. Ne fait rien si le pack manque. |
| `FX/FxLibrary.cs` | Liste des effets du jeu (asset `Resources/Effets`) : poussière, étoiles du boss sonné, éclats de vase et de caisse. |

Voir [`docs/effets.md`](effets.md).

### UI : écrans et interface (dessinés en gravure)

| Fichier | Rôle dans le jeu |
|---|---|
| `UI/InkCanvas.cs` | Toile de dessin 2D (rectangles, traits, hachures, polygones) qui sert à dessiner toute l'interface. |
| `UI/TextPool.cs` | Textes de l'interface gravure, réutilisés d'une image à l'autre. |
| `UI/Engraving.cs` | Primitives partagées : cadres, bandeaux, cartes à jouer, crânes, flamme, rose des vents. |
| `UI/Hud.cs` | Interface en jeu : PV, Tour / ATQ / DÉF, mission, messages, voile rouge, écran de mort. |
| `UI/MapScreen.cs` | Écran de carte : plateau et main de tuiles, pose à la souris, au clavier ou à la manette. Met le jeu en pause. |
| `UI/LevelUpScreen.cs` | Montée de niveau : trois bienfaits gravés à choisir. |
| `UI/PauseScreen.cs` | Menu pause (Échap / Start) : Continuer, Options, Sauvegarder et quitter, menu, bureau. |
| `UI/AscentScreen.cs` | Fin de sous-biome : remonter (tout l'or au camp) ou descendre. |
| `UI/ConfirmScreen.cs` | Demande oui / non gravée (ex. entrer dans le donjon). |
| `UI/ShopScreen.cs` | Boutique du camp, celle du cartographe ou celle de la sorcière. |
| `UI/MenuScreen.cs` | Écran titre : nom du jeu et choix présentés en main de cartes. |
| `UI/MainMenu.cs` | Scène du menu : une salle du donjon, caméra qui tourne, fondu. |
| `UI/OptionsPanel.cs` | Panneau Options (volumes, langue), commun au titre et à la pause. |
| `UI/AchievementToast.cs` | Petite carte qui annonce un succès débloqué. |
| `UI/SceneFlow.cs` | Passages entre scènes : menu → camp → donjon, retour au camp, retour au menu, quitter. |
| `UI/ControlDevice.cs` | Dernier appareil utilisé (clavier-souris, PlayStation, Xbox, Switch) : décide des touches affichées. |
| `UI/KeyPrompts.cs` | Touches affichées selon l'appareil (textes et pictos de manette). |

Voir [`docs/carte.md`](carte.md), [`docs/menu.md`](menu.md), [`docs/niveaux.md`](niveaux.md), [`docs/remontee.md`](remontee.md).

### Settings : options et langue

| Fichier | Rôle dans le jeu |
|---|---|
| `Settings/GameSettings.cs` | Volumes (général, musique, effets) et langue, sauvegardés et appliqués dès le lancement. |
| `Settings/Loc.cs` | Traduction FR / EN par codes clés (`Loc.T`, `Loc.F`). Aucun texte affiché n'est écrit en dur. |

Voir [`docs/menu.md`](menu.md).

### Rendu : vue et lumière côté code

Le shader est dans `Assets/Shaders/` (plus bas). Côté code, les scripts de rendu sont dans les dossiers ci-dessus (`Camp/CampSky.cs`, `Maze/TorchFlicker.cs`) et dans `Editor/GravureSceneView.cs` (outil).

---

## Assets/Scripts/Editor : outils d'éditeur (hors jeu)

Ces scripts ne tournent pas dans le jeu : ils construisent les prefabs et les scènes, ou produisent les captures et la doc. Chaque menu est sous **Deckscent >** dans Unity.

| Fichier | Menu | Ce qu'il fait |
|---|---|---|
| `PrototypeBuilder.cs` | Construire… | Prefabs du labyrinthe, du joueur, scène Main et scène de test. |
| `ContentBuilder.cs` | Construire les prefabs du contenu / Ajouter… | Prefabs du slime, de la dalle à pics, du coffre, du HUD ; les branche aux scènes. |
| `DecorBuilder.cs` | Construire les prefabs du décor | Vases, caisses, statues, bougies, crânes, mimique. |
| `BossBuilder.cs` | Construire les prefabs du boss | Loup-garou, louveteau, escalier, décor de l'antre. |
| `RivalBuilder.cs` | Construire les prefabs des boss Rivals | Golem élémentaire et Slayer (pack Fantasy Rivals). |
| `CampBuilder.cs` | Construire le camp | Prefabs du camp et scène Camp. |
| `MenuBuilder.cs` | Construire la scène du menu | Écran titre et scène Menu. |
| `PauseBuilder.cs` | (appelé par les autres) | Prefab du menu pause. |
| `LevelUpBuilder.cs` | (idem) | Prefab de l'écran de montée de niveau. |
| `AscentBuilder.cs` | (idem) | Prefab de l'écran de remontée. |
| `AchievementBuilder.cs` | (idem) | Prefab de l'annonce des succès. |
| `MusicBuilder.cs` | Construire la musique du donjon | Prefab de la musique du donjon, ajouté aux scènes. |
| `FxBuilder.cs` | Construire les effets de particules | Copie les effets choisis du pack Particle FX dans `Prefabs/FX/`. |
| `RenderingSetup.cs` | Installer le rendu gravure | Post-process, matériaux toon, ombres. Relançable sans risque. |
| `GravureSceneView.cs` | Gravure dans la vue Scène | Coupe ou rallume le post-process dans la vue Scène. |
| `PrefabDocs.cs` | Documenter les prefabs | Écrit `docs/prefabs/` (liste et une page par prefab). |
| `DocFiles.cs` | (utilitaire) | Écrit les fichiers générés seulement s'ils changent. |
| `TestCaptures.cs` | Captures de la scène de test | Images de référence dans `Captures/`. |
| `TilePlate.cs` | Planche des tuiles | `docs/images/tuiles.png`. |
| `WerewolfPlate.cs` | Planche du loup-garou | `docs/images/loup_garou.png`, pour régler les poses. |
| `BossPlate.cs` | Planche des boss | Poses du golem et du Slayer côte à côte. |

Les `*.asmdef` (`Deckscent.asmdef`, `Deckscent.Editor.asmdef`) séparent le code du jeu et celui de l'éditeur.

---

## Assets/Shaders : le rendu gravure

| Fichier | Rôle |
|---|---|
| `Shaders/Toon.shader` | Shader des objets : frontière nette éclairé / ombre, hachures et encre selon la lumière. Appliqué aux matériaux (`Materials/Toon/`). |
| `Shaders/ToonInput.hlsl` | Déclarations communes au shader toon (propriétés et passes). |
| `Shaders/Gravure.shader` | Post-process plein écran : contours à l'encre, hachures ancrées au monde, obscurité avec la distance, accents de couleur. Appliqué à toutes les caméras du jeu, sauf la vue Scène par défaut. |

Voir le détail dans `CLAUDE.md` (section « Rendu gravure »).

---

## Assets/Prefabs : un prefab par objet

Les prefabs se règlent dans l'inspecteur ; le code les instancie. Chaque prefab a sa page dans [`docs/prefabs/`](prefabs/README.md).

### Joueur

| Prefab | Rôle dans le jeu |
|---|---|
| `Player.prefab` | Le joueur : caméra à 1,6 m (FOV 75), lanterne, `PlayerController`. |

### Maze : le labyrinthe

| Prefab | Rôle dans le jeu |
|---|---|
| `Maze/Mur_01`, `Mur_03`, `Mur_04` | Pans de mur en pierre (variantes tirées au hasard). |
| `Maze/Sol` | Dalle de sol d'une case. |
| `Maze/Plafond` | Plafond d'une case (absent dehors). |
| `Maze/Torche` | Torche ornée sur plaque de pierre, incrustée dans le mur, avec sa lumière. |
| `Maze/Mur_Gris`, `Sol_Gris`, `Plafond_Gris` | Versions en blocs gris, de secours si le pack Synty manque. |

### Camp : décor du hub (Prefabs/Camp/)

Ces prefabs sont des pièces du décor Synty posées sur le camp à la surface.

| Groupe | Prefabs | Rôle dans le jeu |
|---|---|---|
| Entrée | `EntreeDuDonjon` | La grotte : c'est là qu'on descend (confirmation). |
| Marchands | `EtalCartographe`, `EtalSorciere` | Les étals des deux marchands. |
| Bâtiments et mobilier | `Tente`, `Cabane`, `Puits`, `Charrette`, `ChariotBrise`, `Sechoir`, `Caisses`, `Bois`, `Tombe`, `EpeeDansLaPierre`, `TorchePieu` | Décor qui bloque ou non le passage du camp. |
| Feu | `FeuDeCamp` | Feu de camp central. |
| Clôtures | `Cloture`, `Muret_01`, `Muret_02` | Limites du camp. |
| Arbres | `Pin_01`, `Pin_02`, `GrandPin_01`, `GrandPin_02`, `PinMaigre_01`, `PinMaigre_02`, `PinMort`, `ArbreMort_01`, `ArbreMort_02`, `BouleauMort`, `Souche` | Végétation, décor. |
| Relief | `Colline`, `Falaise_01`, `Falaise_02`, `Rochers_01`, `Rochers_02`, `Rochers_03` | Pentes et rochers qui cadrent le camp. |
| Sol et végétation | `SolDehors`, `Herbe`, `Fleurs`, `Touffe_01`, `Touffe_02`, `Touffe_03` | Sol et touffes de plantes. |

### Ennemis (Prefabs/Enemies/)

| Prefab | Rôle dans le jeu |
|---|---|
| `Slime.prefab` | Ennemi de base, rebondit et suit le joueur. |
| `Mimique.prefab` | Coffre qui mord, garni de la mimique. |
| `LoupGarou.prefab` | Boss du sous-sol 1. |
| `Louveteau.prefab` | Louveteau appelé par le loup-garou. |
| `GolemElementaire.prefab` | Boss du sous-sol 2. |
| `Slayer.prefab` | Boss du sous-sol 3. |

### Pièges et props (Prefabs/Traps, Props/)

| Prefab | Rôle dans le jeu |
|---|---|
| `Traps/DallePics.prefab` | Dalle à pics. |
| `Props/Coffre.prefab` | Coffre (butin or ou carte). |
| `Props/Escalier.prefab` | Escalier vers l'étage suivant. |
| `Props/Decor/Vase`, `Caisse` | Objets à briser des coins de salles (lâchent parfois de l'or). |
| `Props/Decor/Statue`, `Crane`, `OsPetits`, `Bougies` | Décor d'ambiance des salles et couloirs. |
| `Props/Decor/Fontaine` | Fontaine qui soigne (retirée pour le moment dans les tuiles). |
| `Props/Antre/Brasero`, `Trone`, `Cage`, `Os`, `Ossements`, `Chaines` | Décor de l'antre du boss (obstacles). |

### Effets de particules (Prefabs/FX/)

| Prefab | Rôle dans le jeu |
|---|---|
| `Bouffee` | Petit nuage de poussière (mort d'un monstre autre que le slime : mimique, louveteau). |
| `Poussiere` | Gros nuage de poussière (charge du boss dans un mur, mort du boss, sol qui s'effondre). |
| `Etourdi` | Étoiles du boss sonné. |
| `VaseBrise`, `CaisseBrisee` | Éclats de poussière d'une vase ou d'une caisse brisée. |

### Interface (Prefabs/UI/)

| Prefab | Rôle dans le jeu |
|---|---|
| `Hud` | Cartouche des PV, Tour / ATQ / DÉF, mission, messages. |
| `CarteDuDonjon` | Écran de carte (plateau et main). |
| `MonteeDeNiveau` | Écran des trois bienfaits à la montée de niveau. |
| `MenuPause` | Menu pause. |
| `EcranTitre` | Écran titre (nom du jeu et choix). |
| `Boutique` | Boutique du camp (cartographe et sorcière). |
| `Confirmation` | Demande oui / non gravée. |
| `Remontee` | Choix remonter / descendre en fin de sous-biome. |

### Audio (Prefabs/Audio/)

| Prefab | Rôle dans le jeu |
|---|---|
| `MusiqueDonjon` | Source audio de la musique du donjon (piste Musique, `DungeonMusic`, `MusicDirector`). |

### Resources (chargés par le code, sans les mettre dans une scène)

| Fichier | Rôle dans le jeu |
|---|---|
| `Resources/AnnonceSucces.prefab` | Annonce des succès débloqués (`AchievementToast`). |
| `Resources/Catalogue.asset` | Catalogue du camp (salles et améliorations, `HubCatalog`). |
| `Resources/Effets.asset` | Liste des effets de particules (`FxLibrary`). |
| `Resources/Mixage.mixer` | Mixer audio : Master, Musique, Effets. Les volumes sont réglés par les options. |

---

## Assets/Scenes : les scènes

| Scène | Rôle dans le jeu |
|---|---|
| `Menu.unity` | Scène 0 du build : menu titre, salle qui tourne, musique du menu. |
| `Camp.unity` | Scène 1 du build : le camp à la surface (hub). On y revient entre deux expéditions. |
| `Main.unity` | Scène 2 du build : le donjon jouable. |
| `Bosses/Boss_LoupGarou.unity`, `Boss_Golem.unity`, `Boss_Slayer.unity` | Scènes de test des boss : on arrive devant l'antre. |
| `Tests/Test_Labyrinthe.unity` | Plan figé du labyrinthe, repère des captures et des tests. |
| `Tests/Test_Donjon.unity` | Donjon de démonstration avec une salle de chaque sorte. |

Ordre du build : Menu → Camp → Main.

---

## Assets/Tests : tests automatiques

Commande : `unity command test run` (voir `CLAUDE.md`).

### EditMode (logique pure, sans Play mode)

| Fichier | Ce qu'il vérifie |
|---|---|
| `TileTests.cs` | Formes des tuiles, ouvertures, rotations, règles de pose du plateau, pioche. |
| `MissionTests.cs` | Tirage et avancement des objectifs d'étage. |
| `BossLairTests.cs` | Emplacement de l'antre du boss (jamais visité, relié au reste). |
| `ExplorationTests.cs` | Mémoire de l'étage (brouillard). |
| `AmbienceTests.cs` | Décor d'ambiance posé sur les cases libres. |
| `ExperienceTests.cs` | Paliers d'XP et bienfaits. |
| `GoldTests.cs` | Or de l'expédition et or gardé à la mort. |
| `HubCatalogTests.cs` | Catalogue du camp et paliers des améliorations. |
| `AchievementTests.cs` | Déblocage des succès. |
| `AdventureSynthTests.cs`, `SoundBankTests.cs` | Musique et sons synthétisés. |
| `KeyPromptsTests.cs` | Touches affichées selon l'appareil. |
| `LocTests.cs` | Les dictionnaires FR et EN ont les mêmes clés, et toute clé utilisée existe. |

### PlayMode (scène chargée, clavier simulé)

| Fichier | Ce qu'il vérifie |
|---|---|
| `PlayerMovementTests.cs` | Déplacement, rotation, bump contre un mur. |
| `CombatTests.cs` | Attaque, défense, dégâts, mort. |
| `SpawnerTests.cs` | Le contenu des tuiles apparaît comme annoncé. |
| `MissionTrackerTests.cs` | La mission avance en jeu. |
| `ExplorationTrackerTests.cs` | La mémoire de l'étage se remplit en jeu. |
| `MapScreenTests.cs` | Écran de carte : pose, rotation, pause. |
| `LevelUpTests.cs` | Montée de niveau et choix du bienfait. |
| `PauseScreenTests.cs` | Menu pause. |
| `MenuTests.cs` | Menu titre et options. |
| `ControlDeviceTests.cs` | Détection de l'appareil et touches affichées. |
| `CampTests.cs` | Camp : entrée du donjon, marchands. |
| `BossTests.cs`, `RivalBossTests.cs` | Boss : réveil, attaques, mort, escalier. |
| `MusicTests.cs` | Musique du donjon : couches selon la situation. |
| `SuspendSaveTests.cs` | Sauvegarde de suspension. |
| `TestsSetup.cs` | Préparation commune des tests PlayMode. |

Les `*.asmdef` (`Deckscent.Tests.EditMode`, `Deckscent.Tests.PlayMode`) séparent les deux familles.

---

## Docs

| Fichier | Sujet |
|---|---|
| `docs/gdd.md` | Game design document : règles et idées lointaines (§11). |
| `docs/todo.md` | Ordre des tâches à venir, cochées au fur et à mesure. |
| `docs/tour-par-tour.md` | Tour par tour : qui joue après le joueur, dégâts. |
| `docs/tuiles.md` | Tuiles, salles, pioche, contenus, règles de pose. |
| `docs/carte.md` | Écran de carte : commandes, brouillard, technique. |
| `docs/menu.md` | Menu, options, traduction, musique du menu. |
| `docs/niveaux.md` | Expérience, niveaux et bienfaits. |
| `docs/monstres/` | Un fichier par monstre (`slime.md`, `loup-garou.md`, `golem.md`, `slayer.md`, `mimique.md`). |
| `docs/pieges.md` | Dalle à pics. |
| `docs/coffres.md` | Coffres. |
| `docs/decor.md` | Décor des salles et couloirs, vases et caisses. |
| `docs/antre.md` | Antre du boss, escalier, étages. |
| `docs/mission.md` | Mission de l'étage. |
| `docs/remontee.md` | Remonter ou descendre en fin de sous-biome. |
| `docs/camp.md` | Le camp à la surface. |
| `docs/hub.md` | Marchands, salles à débloquer, améliorations. |
| `docs/or.md` | L'or, sa perte à la mort, sa mise à l'abri. |
| `docs/succes.md` | Les 17 succès. |
| `docs/sauvegarde.md` | Sauvegarde de suspension. |
| `docs/musique.md` | Musique du donjon, à couches. |
| `docs/sons.md` | Pistes du mixer, volumes, effets sonores. |
| `docs/effets.md` | Effets de particules et règles de choix. |
| `docs/prefabs/` | Doc générée des prefabs (ne pas éditer à la main). |
| `docs/images/` | Images des docs (planches, captures, menu). |

---

## Mise à jour

Ce document est à tenir à jour quand on ajoute, retire ou renomme un script, un prefab ou une scène. Les prefabs ont leur doc générée par *Deckscent > Documenter les prefabs*.
