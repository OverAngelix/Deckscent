# Slayer (boss du sous-sol 3)

Code : `Assets/Scripts/Enemies/Slayer.cs` (hérite de `Boss`), animation : `SlayerRig.cs` (sur `BoneRig.cs`). Prefab : `Assets/Prefabs/Enemies/Slayer.prefab` ([doc des prefabs](../prefabs/README.md)), construit par *Deckscent > Construire les prefabs des boss Rivals (golem, Slayer)* (`RivalBuilder.cs`). Il dort dans l'**antre** du **sous-sol 3 de chaque sous-biome** (sous-sols 3, 6, 9…), juste avant le choix remonter / descendre ([remontee.md](../remontee.md)).

![Le Slayer se ramasse pour bondir (la case du joueur, sous lui, est marquée)](../images/slayer_jeu.png)

## Modèle et animation

Modèle **POLYGON Fantasy Rivals** (`SM_Chr_BR_Slayer_01`, riggé), à l'échelle 1,2 (≈ 2,2 m), sa grande lame (`SM_Wep_Slayer_01`) dans la main droite (tenue réglée dans `RivalBuilder.SlayerGrip…`). Matériau toon `M_Toon_Rivaux`. Sans le pack : un corps élancé et une longue lame en formes simples.

Poses **procédurales** (`BoneRig`), comme le loup-garou et le golem.

![Les douze poses du Slayer](../images/slayer.png)

*Sommeil (à genou, en méditation), Garde, Estoc, Armer, Moulinet, Ramasse, Bond, Abattre, Parade, Cri, Touche, Mort.*

## Au tour par tour

Un bretteur **rapide** (il avance à chaque tour, pas vifs) qui **varie ses coups**. Tout ce qui fait mal est annoncé un tour à l'avance, avec des **cases rouges** et une teinte rouge.

1. **Endormi** à genou ; il se relève avec un **cri de guerre** quand le joueur entre dans l'antre ou le voit à 5 cases.
2. Chaque tour éveillé, il tire son attaque :

   | Attaque | Poids | Dégâts | Comment |
   |---|---|---|---|
   | **Taille** | 3 | 2 | à côté du joueur, tout de suite (un estoc) |
   | **Moulinet** | 2 | 3 | joueur dans sa zone : il **arme** (buste tourné, lame en arrière), les 8 cases autour de lui passent au rouge ; au tour suivant il **tourne sur lui-même** : tout ce qui est sur le rouge est touché |
   | **Bond** | 2 | 4 | joueur à 2 à 4 pas (murs contournés) : il **se ramasse**, **la case du joueur** passe au rouge ; au tour suivant il **bondit** dessus. Quitter la case suffit : il retombe dans le vide (et s'y trouve) |
   | **Parade** | 1,5 | 3 | à côté du joueur : il se met **en garde haute** (« Le Slayer se met en garde »). Le frapper à ce moment : **paré** (aucun dégât, choc de lames) et **riposte** aussitôt. Mieux vaut attendre un tour ; sans coup reçu, il baisse sa garde |

   Loin du joueur, ni taille ni parade : il avance ou bondit.
3. **Frénésie** (2ᵉ phase, à la moitié de ses PV) : un cri, il reste teinté de rouge ; il **taille deux fois** de suite et son moulinet porte à **deux pas**.

**Mort** : il tombe à genoux, bascule sur le côté, et s'efface ; l'escalier sort du sol.

## Sons

Synthétisés (`SoundBank`) : `SlayerCry` (un grognement d'homme, grave et râpeux), `BladeSwish` (lame qui fend l'air), `Clang` (parade : métal qui sonne), `Growl` (annonces), `GolemSlam` atténué (réception du bond).

## Réglages (prefab `Slayer`)

| Réglage | Défaut | Rôle |
|---|---|---|
| `Max Health` | 16 | PV à son sous-sol d'origine. |
| `Damage` / `Defense` | 2 / 1 | Taille ; défense. |
| `Whirl Damage` / `Leap Damage` / `Counter Damage` | 3 / 4 / 3 | Moulinet, bond, riposte. |
| `Leap Range` | 4 | Portée du bond (pas). |
| `Slash Weight` / `Whirl Weight` / `Leap Weight` / `Guard Weight` | 3 / 2 / 2 / 1,5 | Poids du tirage de l'attaque. |
| `Native Floor` | 3 | Son sous-sol d'origine. |
| `Move Time` / `Leap Time` / `Leap Height` | 0,22 s / 0,45 s / 2,2 m | Pas, bond. |
| `Fury Color` / `Fury Glow` | rouge / 0,55 | Teinte et lueur des annonces et de la frénésie. |

## Essayer

Scène **`Assets/Scenes/Bosses/Boss_Slayer.unity`** : on arrive directement à quelques pas du Slayer, dans son antre (`BossArena`, voir [antre.md](../antre.md)).

## Tests

`Assets/Tests/PlayMode/RivalBossTests.cs` : le Slayer au sous-sol 3, bond annoncé sur la case du joueur et esquivé, parade et riposte, moulinet annoncé puis porté.
