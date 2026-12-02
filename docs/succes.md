# Succès

Code : `Assets/Scripts/Progression/Achievements.cs` (la liste et les déclencheurs), `Assets/Scripts/UI/AchievementToast.cs` (l'annonce), panneau dans `MenuScreen`. Demande de l'utilisateur (2026-12-02) : une quinzaine de succès, dont les trois boss, la première remontée, la première mort, toutes les salles, toutes les améliorations, la première salle, la première amélioration, et 1 / 30 / 50 vases et caisses brisés ; le reste est au choix.

## Les 17 succès

| Succès | Comment |
|---|---|
| **Chasseur de lune** | Vaincre le loup-garou. |
| **Briseur de roche** | Vaincre le golem élémentaire. |
| **Plus fine lame** | Vaincre le Slayer. |
| **Retour à la lumière** | Remonter à la surface une première fois. |
| **Plus profond** | Descendre au sous-sol 4 (le premier du 2ᵉ sous-biome). |
| **Première chute** | Mourir une première fois (un abandon ne compte pas). |
| **Aguerri** | Atteindre le niveau 5 au cours d'une expédition. |
| **Pas dupe** | Vaincre une mimique. |
| **Exterminateur** | Tuer 100 monstres (toutes expéditions confondues). |
| **Maladroit** | Briser un vase ou une caisse. |
| **Vandale** | Briser 30 vases et caisses (toutes expéditions confondues). |
| **Fléau des potiers** | Briser 50 vases et caisses. |
| **Premier plan** | Acheter une salle chez le cartographe. |
| **Cartographe accompli** | Débloquer toutes les salles. |
| **Premier philtre** | Acheter une amélioration chez la sorcière. |
| **Au sommet de son art** | Acheter toutes les améliorations (tous les paliers). |
| **Bas de laine** | Mettre 500 pièces d'or à l'abri au camp (en tout : remontées et part gardée à la mort). |

## Où on les voit

![La liste des succès, depuis l'écran titre](images/succes.png)

- **Écran titre** : une 5ᵉ carte, **Succès** (une médaille, rouge dès le premier succès ; en pied, « 7 / 17 »). Elle ouvre la liste sur deux colonnes : médaille rouge et nom à l'encre une fois débloqué, pâli avec une étoile en pointillé sinon ; ce qu'il faut faire en italique, et l'avancement des succès à compteur (« 12 / 30 »). Échap ou Entrée ferment la liste.
- **Annonce** : quand un succès se débloque, une petite carte papier glisse en bas à droite (« Succès débloqué », la médaille, le nom, ce qu'on a fait), reste 4,5 s et repart. Partout (donjon, camp, menus), en temps réel : elle passe aussi en pause. Plusieurs d'un coup passent l'un après l'autre.

![L'annonce d'un succès](images/succes_annonce.png)

## Technique

- Les succès débloqués et les **compteurs** (`casses`, `monstres`, `or`) sont dans la progression (`progression.json`, avec l'or et les achats du camp : `Progression.HasAchievement`, `Progression.Counter`). Un succès ne se débloque qu'une fois.
- `Achievements` se branche tout seul au lancement sur les événements du jeu : `Enemy.Killed` (boss, mimique, monstres), `Breakable.Broken`, `Stairs.Ascended`, `Dungeon.FloorReached`, `PlayerController.AnyDied` et `AnyLevelUp`, `Progression.GoldBanked`, et `Progression.Changed` pour le camp (`CheckHub`, aussi au lancement : les achats faits avant les succès comptent).
- L'annonce est le prefab `Assets/Resources/AnnonceSucces.prefab` ([doc](prefabs/AnnonceSucces.md)), instancié au premier succès et gardé d'une scène à l'autre ; *Deckscent > Construire l'annonce des succès* le refait. L'écran titre a 5 cartes : *Deckscent > Construire la scène du menu*.
- Les tests ne touchent pas la vraie progression (fichier temporaire).

## Tests

`Assets/Tests/EditMode/AchievementTests.cs` (liste traduite, un seul déblocage, compteurs de casses et d'or, succès du camp) ; `MenuTests.LaCarteSuccesOuvreLaListeEtUnSuccesSAnnonce`.
