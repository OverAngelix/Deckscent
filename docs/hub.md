# Les marchands du camp

Ce qu'on achète au camp avec l'or ramené du donjon ([or.md](or.md), [remontee.md](remontee.md)). Décidé avec l'utilisateur le 2026-11-26 : **deux PNJ**, le cartographe et la sorcière, et le barème ci-dessous. Le camp lui-même : [camp.md](camp.md).

![Le cartographe à son étal](images/camp_cartographe.png)
![La sorcière à sa marmite](images/camp_sorciere.png)

## Le cartographe : les salles

À l'est du feu de camp, derrière sa table (globe, livres, papiers, une bougie). Au départ, la pioche ne donne que les couloirs, la **salle**, la **galerie** et la **salle en L**. Les 8 autres salles s'achètent une fois pour toutes et entrent dans le tirage de la pioche (qui reste illimitée) :

| Salle | Prix |
|---|---|
| Longue galerie, salle en T, salle en Z | 40 or |
| Salle en U, salle en croix | 60 or |
| Grande salle | 90 or |
| Salle à piliers | 120 or |
| Crypte | 150 or |

![La boutique du cartographe](images/boutique_cartographe.png)

## La sorcière : les améliorations permanentes

À l'ouest du feu, derrière sa marmite. Chaque amélioration s'achète **par paliers**, de plus en plus chers, et vaut pour toutes les expéditions suivantes :

| Amélioration | Par palier | Paliers (prix) |
|---|---|---|
| Vie | +2 PV max | 30, 60, 100, 150, 220 |
| Attaque | +1 ATQ | 80, 160, 280 |
| Défense | +1 DÉF | 80, 160, 280 |
| Main | +1 carte en main (et en main au plus) | 120, 250 |

![La boutique de la sorcière](images/boutique_sorciere.png)

## L'écran

Avancer vers l'étal (ou Interact) ouvre la boutique : le jeu se met en pause. En haut, le marchand, sa phrase et l'**or du camp**. Les articles sont des cartes gravées : les salles avec leur plan, comme les cartes à poser ; les améliorations avec leur icône, leur gain et un losange plein par palier acheté. Un article trop cher est voilé de hachures, son prix en rouge ; un article acquis est marqué « Acquise » ou « Au maximum ».

Commandes : flèches / ZQSD, stick, croix ou souris pour choisir ; Entrée / bouton du bas ou clic pour acheter ; Échap / bouton droit pour fermer.

## Technique

- `HubCatalog` (asset `Resources/Catalogue`, réglable dans l'inspecteur) : salles à vendre et prix, améliorations, gains et paliers. `IsRoomAvailable`, `Bonus`, `NextPrice`, `BuyRoom`, `BuyUpgrade`.
- `Progression` (JSON) garde l'or du camp, les salles débloquées et le palier de chaque amélioration.
- La pioche (`TileDeck`) reçoit le filtre des salles et les cartes en plus (`Dungeon`, en jeu, hors donjon de démo qui montre toutes les salles). Le joueur ajoute les bonus à ses PV, ATQ et DÉF de départ (`PlayerController.Awake`).
- Étals (`Prefabs/Camp/EtalCartographe`, `EtalSorciere`) : `Merchant` (case bloquée, Interact → `ShopScreen`), personnage Synty de Fantasy Characters sans Animator, posé par `NpcPose` (bras le long du corps, respiration : pas d'animation dans les packs), petite flamme blanche et sa lumière. Boutique : `ShopScreen`, prefab `UI/Boutique`. Tout est construit par *Deckscent > Construire le camp*.
- Tests : `HubCatalogTests` (EditMode), `CampTests.LeCartographeVendLesSallesContreLOrDuCamp`, `CampTests.LesAmeliorationsDeLaSorcierePartentAvecLeJoueur`.
