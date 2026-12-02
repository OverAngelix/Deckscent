# Golem élémentaire (boss du sous-sol 2)

Code : `Assets/Scripts/Enemies/ElementalGolem.cs` (hérite de `Boss`), animation : `GolemRig.cs` (sur `BoneRig.cs`). Prefab : `Assets/Prefabs/Enemies/GolemElementaire.prefab` ([doc des prefabs](../prefabs/README.md)), construit par *Deckscent > Construire les prefabs des boss Rivals (golem, Slayer)* (`RivalBuilder.cs`). Il dort dans l'**antre** du **sous-sol 2 de chaque sous-biome** (sous-sols 2, 5, 8…), à la place du [loup-garou](loup-garou.md) ([antre.md](../antre.md)).

![Le golem soulève un rocher : la ligne visée passe au rouge](../images/golem_jeu.png)

## Modèle et animation

Modèle **POLYGON Fantasy Rivals** (`SM_Chr_BR_ElementalGolem_01`, riggé), à l'échelle 1,45 (≈ 2,7 m), sa **massue** (`SM_Wep_ElementalGolem_01`) dans la main droite (tenue réglée dans `RivalBuilder.GolemGrip…` : au repos, elle pend vers l'avant). Il la **range** (cachée) quand il soulève un rocher à deux mains, et la reprend après le jet (choix de l'utilisateur). Matériau toon `M_Toon_Rivaux` (atlas en gris, lueur propre 0,3). Sans le pack : un colosse de blocs gris.

Comme le loup-garou, **aucune animation dans le pack** : les poses sont **procédurales**, os par os, dans le repère du personnage (`BoneRig`, base commune au golem et au Slayer).

![Les dix poses du golem](../images/golem.png)

*Sommeil, Garde, Frapper, LeverPoings, Abattre, Soulever (rocher au-dessus de la tête), Jeter, Rugir, Touche, Mort.* Planche refaite par *Deckscent > Planche des boss (golem, Slayer)* (`BossPlate.cs`).

## Au tour par tour

Un colosse **lent** qui frappe **par zones**. Tout est **annoncé un tour à l'avance**, avec des **cases rouges** au sol (`Boss.MarkDanger`, matériau `M_Danger` : un rouge saturé qui sort du papier de la gravure), et il rougeoie (orange en fusion) pendant l'annonce.

1. **Endormi** à genoux comme une statue ; il se lève en **rugissant** quand le joueur entre dans l'antre ou le voit à 5 cases. Barre de vie, musique du boss.
2. Chaque tour éveillé, il tire son attaque :

   | Attaque | Poids | Dégâts | Comment |
   |---|---|---|---|
   | **Coup de massue** | 2 | 2 | à côté du joueur, tout de suite |
   | **Onde de choc** | 3 | 3 | joueur dans sa zone : il **lève les poings**, les 8 cases autour de lui passent au **rouge** ; au tour suivant il les abat : tout ce qui est encore sur le rouge est touché. S'écarter de deux cases |
   | **Jet de rocher** | 2 | 3 | joueur aligné à 2 cases ou plus, ligne dégagée (6 cases) : il **soulève un rocher**, la ligne passe au rouge ; au tour suivant il le jette tout droit, le rocher éclate sur le premier obstacle. Se décaler de la ligne suffit |

   À bout portant, le rocher devient une onde de choc.
3. **Lent** : il n'avance qu'**un tour sur deux**.
4. **Cœur en fusion** (2ᵉ phase, à la moitié de ses PV) : il rugit, reste rougeoyant, **avance à chaque tour**, et son onde de choc porte à **deux pas** (« Le cœur du golem entre en fusion ! »).

Le rugissement et l'onde de choc font ronfler les flammes proches (`Boss.Howled`, comme le hurlement du loup-garou). **Touché** : à peine un tressaillement. **Mort** : il bascule en avant, s'écrase dans la poussière et s'enfonce en éboulis ; l'escalier sort du sol.

## Sons

Synthétisés (`SoundBank`, provisoires comme le reste) : `GolemRoar` (rocailleux : une voix de pierre très grave, noyée dans un broyage de roche), `GolemSlam` (coup sourd énorme et cailloux), `RockThrow` (souffle de la massue ou d'un rocher), `Stairs` (raclement quand il lève les poings ou soulève le rocher), `Shatter` (le rocher qui éclate), pas lourds.

## Réglages (prefab `GolemElementaire`)

| Réglage | Défaut | Rôle |
|---|---|---|
| `Max Health` | 14 | PV à son sous-sol d'origine. |
| `Damage` / `Defense` | 2 / 1 | Coup de poing ; défense (les coups du joueur perdent 1). |
| `Slam Damage` / `Rock Damage` | 3 / 3 | Onde de choc, rocher. |
| `Rock Range` | 6 | Portée du jet (cases). |
| `Punch Weight` / `Slam Weight` / `Rock Weight` | 2 / 3 / 2 | Poids du tirage de l'attaque (massue, onde de choc, rocher). |
| `Native Floor` | 2 | Son sous-sol d'origine : plus bas, +2 PV par étage et +1 aux dégâts tous les 2. |
| `Move Time` | 0,55 s | Durée d'un pas (lourd). |
| `Molten Color` / `Molten Glow` | orange / 0,6 | Teinte et lueur des annonces et de la fusion. |

## Essayer

Scène **`Assets/Scenes/Bosses/Boss_Golem.unity`** : on arrive directement à quelques pas du golem endormi, dans son antre (`BossArena`, voir [antre.md](../antre.md)).

## Tests

`Assets/Tests/PlayMode/RivalBossTests.cs` : le golem au sous-sol 2 (et 5, renforcé), onde de choc annoncée esquivée puis portée, rocher esquivé hors de la ligne puis porté.
