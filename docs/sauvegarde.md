# Sauvegarde de suspension

Code : `Assets/Scripts/Save/SuspendSave.cs` (`SuspendSave`, `SuspendSaveKeeper`, `EntityRecord`). Tâche 11 de la [todo](todo.md).

Sauvegarde **roguelike** : on la fait en quittant, on reprend l'expédition depuis l'écran titre, et la sauvegarde est **effacée dès qu'on la charge**. Pas de retour en arrière : mourir après une reprise, c'est mourir.

## Quand

| Moment | Ce qui se passe |
|---|---|
| Menu pause, **Sauvegarder et quitter** | L'expédition est écrite, puis retour à l'écran titre. |
| Menu pause, **Quitter le jeu** ; fermer la fenêtre (Alt+F4) ; fin du Play mode | L'expédition est écrite avant de quitter. |
| Écran titre | Tant qu'une expédition attend, la carte **Descendre** devient **Reprendre** (« partie en cours ») : elle mène droit au donjon, sans passer par le camp. |
| Reprendre | Le fichier est lu puis **effacé**, l'étage revient tel quel (« Expédition reprise : sous-sol 2 »). |
| Menu pause, **Abandonner** | Comme la mort (or réglé, bilan), écran « Abandon de la partie », puis retour au camp. Pas de sauvegarde. |
| Menu pause, **Retour au menu** ; Recommencer | Abandon, comme avant : pas de sauvegarde, l'or compte comme à la mort ([or.md](or.md)). |
| Mort, remontée | Rien à sauvegarder (l'expédition est finie). |

Seule la **scène de jeu** (`Main`) sauvegarde : dans les scènes de test (`Test_Donjon`, `Bosses/…`), la ligne du menu pause est grisée et quitter ne garde rien. Si une nouvelle expédition part alors qu'une autre était suspendue, celle-ci est abandonnée (or compté comme à la mort).

L'or porté part avec la sauvegarde : sauvegarder et quitter ne le règle pas comme un abandon.

## Ce qui est gardé

Un seul fichier JSON, `expedition.json`, à côté de `progression.json` (`Application.persistentDataPath`, dossier `MoonFeather/Deckscent`).

- **Étage** : son numéro, le plateau tel qu'il est (chaque tuile avec sa forme, ses emplacements et ses portes déjà tournés, sa torche, son contenu ; l'antre du boss si elle est posée), la **main**, le compte des salles posées, la **mémoire du brouillard** (cases vues, emplacements visités).
- **Mission** : ses objectifs et leur avancement, et son suivi (tour de début d'étage, salles visitées et comptées, antre en attente de place).
- **Joueur** : case, orientation, tour, PV et PV max, ATQ, DÉF (améliorations du camp et niveaux compris), niveau, XP et bienfaits pas encore choisis, lanterne.
- **Expédition** : or porté, bilan (monstres, coffres, boss, dégâts, et le bilan du sous-sol en cours).
- **Tout ce qui vit sur les cases**, dans l'ordre où ça joue (`Spawner.Snapshot`) : monstres avec leurs PV (sorte de slime, mimique démasquée ou non, louveteaux), le **boss** (PV, éveillé ou endormi, 2ᵉ phase commencée ou non), coffres pas encore ouverts (et le coffre du boss), dalles à pics (cycle, franchie ou non), vases et caisses pas encore brisés, décor d'ambiance et décor de l'antre **à leur place exacte** (calés contre leur mur, un peu tournés), escalier. Chaque élément reste rattaché à sa tuile : une salle à moitié nettoyée compte toujours pour la mission quand on finit le travail.

Ce qui est **perdu** : une attaque annoncée en cours (cases rouges, charge, coup armé) ; le boss reprend en garde. Le hasard repart à neuf : les prochaines cartes piochées ne sont pas celles qui seraient venues.

## Technique

- `SuspendSave.Capture()` photographie la scène ; `Save` / `SaveAndSuspend` écrivent (`CanSave` : scène de jeu, joueur vivant, pas en train de remonter).
- `BeginResume()` lit et efface ; la donnée attend dans `SuspendSave.Pending`. Au chargement d'une scène avec un donjon, `SuspendSave` pose un objet « Sauvegarde » (`SuspendSaveKeeper`, ordre d'exécution 1000) : après le `Start` de tout le monde, il appelle `SuspendSave.Apply`, qui reprend dans l'ordre le donjon (`Dungeon.Restore` : plateau via `DungeonBoard.Restore`, cartes via `TileCard.Restore`, main via `TileDeck.RestoreHand`, mission via `Mission.Restore`, brouillard via `Exploration.Restore`), le contenu (`Spawner.Restore` ; pendant `Dungeon.Restore`, `Dungeon.Restoring` empêche le Spawner de remplir les tuiles), le joueur (`PlayerController.Restore`), l'or, le bilan et le suivi de la mission. Le même objet sauvegarde à la fermeture du jeu (`OnApplicationQuit`).
- Les boss reprennent leur état par `Boss.RestoreState` (chacun : `RestorePhase`) ; les dalles par `SpikeTrap.Restore`, les mimiques par `Mimic.RestoreRevealed`, les PV par `Enemy.RestoreHealth`. Le Spawner donne à chaque objet sa sorte (`GridEntity.SaveKind`) pour savoir quel prefab remettre.

## Tests

`Assets/Tests/PlayMode/SuspendSaveTests.cs` : un étage en cours (sous-sol 2, antre, golem éveillé et blessé, slime blessé, joueur blessé, or, mission entamée) sauvegardé puis repris dans une scène neuve revient à l'identique, et la sauvegarde est effacée à la reprise ; hors de la scène de jeu, rien n'est sauvegardé.
