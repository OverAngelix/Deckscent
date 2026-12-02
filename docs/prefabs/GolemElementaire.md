# GolemElementaire

`Assets/Prefabs/Enemies/GolemElementaire.prefab` · [← liste des prefabs](README.md)

Boss du sous-sol 2 de chaque sous-biome : golem élémentaire (Synty POLYGON Fantasy Rivals `SM_Chr_BR_ElementalGolem_01`, riggé, ou secours en blocs), animé os par os par `GolemRig`. Lent ; coup de poing, onde de choc et jet de rocher annoncés par des cases rouges, cœur en fusion à la moitié des PV. Construit par *Deckscent > Construire les prefabs des boss Rivals*. Voir docs/monstres/golem.md.

![GolemElementaire](images/GolemElementaire.png)

## Hiérarchie

```
GolemElementaire  [ElementalGolem, AudioSource, SoundEmitter]
├─ Modèle  [DecorFallback, GolemRig]
│  ├─ SM_Chr_BR_ElementalGolem_01
│  │  ├─ Character_ElementalGolem_01  [SkinnedMeshRenderer]
│  │  └─ Root
│  │     └─ Hips
│  │        ├─ Spine_01
│  │        │  └─ Spine_02
│  │        │     └─ Spine_03
│  │        │        ├─ Clavicle_L
│  │        │        │  └─ Shoulder_L
│  │        │        │     └─ Elbow_L
│  │        │        │        └─ Hand_L
│  │        │        │           ├─ Finger_01
│  │        │        │           │  └─ Finger_02
│  │        │        │           │     └─ Finger_03
│  │        │        │           │        └─ Finger_04
│  │        │        │           ├─ IndexFinger_01
│  │        │        │           │  └─ IndexFinger_02
│  │        │        │           │     └─ IndexFinger_03
│  │        │        │           │        └─ IndexFinger_04
│  │        │        │           └─ Thumb_01
│  │        │        │              └─ Thumb_02
│  │        │        │                 └─ Thumb_03
│  │        │        ├─ Clavicle_R
│  │        │        │  └─ Shoulder_R
│  │        │        │     └─ Elbow_R
│  │        │        │        └─ Hand_R
│  │        │        │           ├─ Finger_01 1
│  │        │        │           │  └─ Finger_02 1
│  │        │        │           │     └─ Finger_03 1
│  │        │        │           │        └─ Finger_04 1
│  │        │        │           ├─ IndexFinger_01 1
│  │        │        │           │  └─ IndexFinger_02 1
│  │        │        │           │     └─ IndexFinger_03 1
│  │        │        │           │        └─ IndexFinger_04 1
│  │        │        │           ├─ Thumb_01 1
│  │        │        │           │  └─ Thumb_02 1
│  │        │        │           │     └─ Thumb_03 1
│  │        │        │           └─ Arme  [MeshFilter, MeshRenderer]
│  │        │        └─ Neck
│  │        │           └─ Head
│  │        │              ├─ Eyebrows
│  │        │              └─ Eyes
│  │        ├─ UpperLeg_L
│  │        │  └─ LowerLeg_L
│  │        │     └─ Ankle_L
│  │        │        └─ Ball_L
│  │        │           └─ Toes_L
│  │        └─ UpperLeg_R
│  │           └─ LowerLeg_R
│  │              └─ Ankle_R
│  │                 └─ Ball_R
│  │                    └─ Toes_R
│  └─ Secours
│     ├─ Corps
│     │  ├─ Torse  [MeshFilter, MeshRenderer]
│     │  ├─ Tête  [MeshFilter, MeshRenderer]
│     │  ├─ Bras  [MeshFilter, MeshRenderer]
│     │  ├─ Poing  [MeshFilter, MeshRenderer]
│     │  ├─ Bras  [MeshFilter, MeshRenderer]
│     │  └─ Poing  [MeshFilter, MeshRenderer]
│     ├─ Jambe  [MeshFilter, MeshRenderer]
│     └─ Jambe  [MeshFilter, MeshRenderer]
└─ Rocher  [DecorFallback]
   ├─ Décor
   │  └─ Pièce
   │     └─ SM_Env_RockPile_Rounded_01  [MeshFilter, MeshRenderer]
   └─ Secours
      └─ Bloc  [MeshFilter, MeshRenderer]
```

## Contenu

### GolemElementaire

- **ElementalGolem**
  - `maxHealth` = 14 — Points de vie au départ.
  - `damage` = 2 — Dégâts infligés au joueur par attaque, avant sa défense.
  - `defense` = 1 — Retirée des dégâts reçus. Un coup fait toujours au moins 1.
  - `wakeRange` = 5 — Il se réveille quand le joueur entre dans l'antre, ou le voit à moins de tant de cases (ligne droite, sans mur).
  - `chaseRange` = 40 — Distance de poursuite (en pas, murs contournés).
  - `nativeFloor` = 2 — Sous-sol du sous-biome où il apparaît (1, 2 ou 3) : plus bas, il est renforcé.
  - `tinted` = liste de 10 — Rendus teintés quand il annonce une attaque (couleur d'accent) ou est touché (flash blanc).
  - `sounds` = `GolemElementaire` — Ses cris et ses coups (piste Effets, en 3D). Vide : cherché sur le boss.
  - `dangerMaterial` = `M_Danger` — Matériau des cases rouges qui annoncent une attaque (couleur saturée : elle sort du papier).
  - `slamDamage` = 3 — Dégâts de l'onde de choc (avant la défense du joueur).
  - `rockDamage` = 3 — Dégâts du rocher jeté.
  - `rockRange` = 6 — Portée du jet de rocher (cases). Il ne jette qu'à partir de 2 cases.
  - `punchWeight` = 2 — Poids du coup de poing (à côté du joueur, sans annonce).
  - `slamWeight` = 3 — Poids de l'onde de choc (annoncée, cases rouges autour de lui).
  - `rockWeight` = 2 — Poids du jet de rocher (annoncé, joueur aligné).
  - `rig` = `Modèle` — Les poses du modèle (GolemRig).
  - `heldRock` = `Rocher` — Le rocher qu'il tient au-dessus de sa tête avant de le jeter (caché le reste du temps).
  - `weapon` = `Arme` — Sa massue, dans la main droite : il la lâche (cachée) quand il soulève un rocher, la reprend après le jet.
  - `moveTime` = 0.55 — Durée d'un pas (secondes) : lourd et lent.
  - `rockSpeed` = 14 — Vitesse du rocher jeté (cases par seconde).
  - `moltenColor` = (1, 0.42, 0.05) — Couleur de la fusion : quand il annonce un coup et en 2ᵉ phase (saturée : sort du papier).
  - `moltenGlow` = 0.6 — Lueur propre (Toon._Glow) quand il annonce un coup.
- **AudioSource**
- **SoundEmitter**
  - `pitchJitter` = 0.08 — Variation de hauteur au hasard, en plus ou en moins (0,08 = ±8 %).

### GolemElementaire / Modèle

- **DecorFallback**
  - `decor` = `SM_Chr_BR_ElementalGolem_01` — La pièce Synty (enfant).
  - `fallback` = `Secours` — La version en formes simples, affichée si le décor n'a pas ses maillages.
  - `forceFallback` = non — Coché : toujours le secours, même si le décor est là (pour comparer).
- **GolemRig**
  - `skeleton` = `SM_Chr_BR_ElementalGolem_01` — Racine du squelette du modèle Synty. Vide : secours en formes simples.
  - `fallbackBody` = `Corps` — Corps du secours en formes simples, penché selon la pose quand le modèle manque.
  - `blendTime` = 0.2 — Durée d'un passage de pose par défaut (secondes).
  - `breathing` = 2 — Amplitude de la respiration (degrés de buste).
  - `breathRate` = 0.4 — Respirations par seconde.

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01

- **Transform**
  - échelle (1.45, 1.45, 1.45)

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Character_ElementalGolem_01

- **SkinnedMeshRenderer**

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips

- **Transform**
  - position (0, 0.876, 0)
  - rotation (0, 0, 19.308)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01

- **Transform**
  - position (0.034, 0.097, -0.016)
  - rotation (19.308, 90, 272.849)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02

- **Transform**
  - position (-0.182, 0, 0)
  - rotation (0, 180, 191.248)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03

- **Transform**
  - position (-0.179, 0, 0)
  - rotation (0, 180, 204.02)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L

- **Transform**
  - position (-0.077, -0.002, -0.167)
  - rotation (72.589, 243.068, 340.44)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L

- **Transform**
  - position (-0.161, 0, 0)
  - rotation (0.652, 5.918, 353.732)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L

- **Transform**
  - position (-0.457, 0, 0)
  - rotation (0, 6.768, 0)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L

- **Transform**
  - position (-0.329, 0, 0)
  - rotation (0, 47.116, 15.609)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Finger_01

- **Transform**
  - position (-0.052, 0.012, -0.149)
  - rotation (346.945, 303.904, 0.18)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Finger_01 / Finger_02

- **Transform**
  - position (-0.064, 0, 0)
  - rotation (0.345, 2.228, 3.28)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Finger_01 / Finger_02 / Finger_03

- **Transform**
  - position (-0.053, 0, 0)
  - rotation (358.235, 351.726, 13.903)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Finger_01 / Finger_02 / Finger_03 / Finger_04

- **Transform**
  - position (-0.047, 0, 0)
  - rotation (4.878, 10.141, 334.572)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / IndexFinger_01

- **Transform**
  - position (-0.121, 0.042, -0.098)
  - rotation (349.128, 316.573, 349.397)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / IndexFinger_01 / IndexFinger_02

- **Transform**
  - position (-0.061, 0, 0)
  - rotation (359.986, 358.762, 15.202)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / IndexFinger_01 / IndexFinger_02 / IndexFinger_03

- **Transform**
  - position (-0.058, 0, 0)
  - rotation (359.166, 357.064, 8.444)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / IndexFinger_01 / IndexFinger_02 / IndexFinger_03 / IndexFinger_04

- **Transform**
  - position (-0.059, 0, 0)
  - rotation (358.662, 357.033, 335.744)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Thumb_01

- **Transform**
  - position (-0.089, 0, 0)
  - rotation (354.779, 340.911, 359.475)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Thumb_01 / Thumb_02

- **Transform**
  - position (-0.097, 0, 0)
  - rotation (356.526, 346.125, 20.928)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Thumb_01 / Thumb_02 / Thumb_03

- **Transform**
  - position (-0.092, 0, 0)
  - rotation (349.872, 345.056, 326.621)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R

- **Transform**
  - position (-0.077, -0.002, 0.167)
  - rotation (287.411, 116.932, 160.44)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R

- **Transform**
  - position (0.161, 0, 0)
  - rotation (0.652, 5.918, 353.732)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R

- **Transform**
  - position (0.457, 0, 0)
  - rotation (0, 6.768, 0)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R

- **Transform**
  - position (0.329, 0, 0)
  - rotation (0, 47.116, 15.609)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Finger_01 1

- **Transform**
  - position (0.052, -0.012, 0.149)
  - rotation (346.945, 303.904, 0.18)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Finger_01 1 / Finger_02 1

- **Transform**
  - position (0.064, 0, 0)
  - rotation (0.345, 2.228, 3.28)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Finger_01 1 / Finger_02 1 / Finger_03 1

- **Transform**
  - position (0.053, 0, 0)
  - rotation (358.235, 351.726, 13.903)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Finger_01 1 / Finger_02 1 / Finger_03 1 / Finger_04 1

- **Transform**
  - position (0.047, 0, 0)
  - rotation (4.878, 10.141, 334.572)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / IndexFinger_01 1

- **Transform**
  - position (0.121, -0.042, 0.098)
  - rotation (349.128, 316.573, 349.397)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / IndexFinger_01 1 / IndexFinger_02 1

- **Transform**
  - position (0.061, 0, 0)
  - rotation (359.986, 358.762, 15.202)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / IndexFinger_01 1 / IndexFinger_02 1 / IndexFinger_03 1

- **Transform**
  - position (0.058, 0, 0)
  - rotation (359.166, 357.064, 8.444)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / IndexFinger_01 1 / IndexFinger_02 1 / IndexFinger_03 1 / IndexFinger_04 1

- **Transform**
  - position (0.059, 0, 0)
  - rotation (358.662, 357.033, 335.744)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Thumb_01 1

- **Transform**
  - position (0.089, 0, 0)
  - rotation (354.779, 340.911, 359.475)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Thumb_01 1 / Thumb_02 1

- **Transform**
  - position (0.097, 0, 0)
  - rotation (356.526, 346.125, 20.928)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Thumb_01 1 / Thumb_02 1 / Thumb_03 1

- **Transform**
  - position (0.092, 0, 0)
  - rotation (349.872, 345.056, 326.621)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Arme

- **Transform**
  - position (0.088, 0.006, 0.074)
  - rotation (74.4, 270, 187)°
- **MeshFilter**
  - maillage `SM_Wep_ElementalGolem_01` (`Assets/Synty/PolygonFantasyRivals/Models/SM_Wep_ElementalGolem_01.fbx`)
- **MeshRenderer**
  - matériaux `M_Toon_Rivaux` (Deckscent/Toon)

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Neck

- **Transform**
  - position (-0.181, 0.017, 0)
  - rotation (0, 0, 36)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Neck / Head

- **Transform**
  - position (-0.083, 0.036, 0)
  - rotation (0, 0, 12.579)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Neck / Head / Eyebrows

- **Transform**
  - position (-0.2, 0.022, 0)
  - rotation (0, 180, 252.599)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Neck / Head / Eyes

- **Transform**
  - position (-0.185, 0.011, 0)
  - rotation (25.801, 270, 0)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / UpperLeg_L

- **Transform**
  - position (-0.131, 0, 0)
  - rotation (347.748, 321.697, 68.47)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / UpperLeg_L / LowerLeg_L

- **Transform**
  - position (-0.378, 0, 0)

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / UpperLeg_L / LowerLeg_L / Ankle_L

- **Transform**
  - position (-0.378, 0, 0)
  - rotation (49.637, 172.307, 107.257)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / UpperLeg_L / LowerLeg_L / Ankle_L / Ball_L

- **Transform**
  - position (-0.129, 0, 0)
  - rotation (0, 0, 332.691)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / UpperLeg_L / LowerLeg_L / Ankle_L / Ball_L / Toes_L

- **Transform**
  - position (-0.073, 0, 0)
  - rotation (0, 270, 0)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / UpperLeg_R

- **Transform**
  - position (0.102, -0.082, 0)
  - rotation (347.748, 218.303, 278.548)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / UpperLeg_R / LowerLeg_R

- **Transform**
  - position (0.378, 0, 0)

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / UpperLeg_R / LowerLeg_R / Ankle_R

- **Transform**
  - position (0.378, 0, 0)
  - rotation (49.637, 172.307, 107.257)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / UpperLeg_R / LowerLeg_R / Ankle_R / Ball_R

- **Transform**
  - position (0.129, 0, 0)
  - rotation (0, 0, 332.691)°

### GolemElementaire / Modèle / SM_Chr_BR_ElementalGolem_01 / Root / Hips / UpperLeg_R / LowerLeg_R / Ankle_R / Ball_R / Toes_R

- **Transform**
  - position (0.073, 0, 0)
  - rotation (0, 270, 0)°

### GolemElementaire / Modèle / Secours

- **Transform**
  - échelle (1.45, 1.45, 1.45)

### GolemElementaire / Modèle / Secours / Corps

- **Transform**
  - position (0, 1, 0)

### GolemElementaire / Modèle / Secours / Corps / Torse

- **Transform**
  - position (0, 0.6, 0)
  - échelle (1.3, 1, 0.8)
- **MeshFilter**
  - maillage `Cube` (`Library/unity default resources`)
- **MeshRenderer**
  - matériaux `M_Toon_Gris_Golem` (Deckscent/Toon)

### GolemElementaire / Modèle / Secours / Corps / Tête

- **Transform**
  - position (0, 1.3, 0.15)
  - échelle (0.45, 0.4, 0.45)
- **MeshFilter**
  - maillage `Cube` (`Library/unity default resources`)
- **MeshRenderer**
  - matériaux `M_Toon_Gris_Golem` (Deckscent/Toon)

### GolemElementaire / Modèle / Secours / Corps / Bras

- **Transform**
  - position (-0.85, 0.3, 0.1)
  - échelle (0.4, 1, 0.4)
- **MeshFilter**
  - maillage `Cube` (`Library/unity default resources`)
- **MeshRenderer**
  - matériaux `M_Toon_Gris_Golem` (Deckscent/Toon)

### GolemElementaire / Modèle / Secours / Corps / Poing

- **Transform**
  - position (-0.9, -0.3, 0.15)
  - échelle (0.55, 0.5, 0.55)
- **MeshFilter**
  - maillage `Cube` (`Library/unity default resources`)
- **MeshRenderer**
  - matériaux `M_Toon_Gris_Golem` (Deckscent/Toon)

### GolemElementaire / Modèle / Secours / Corps / Bras

- **Transform**
  - position (0.85, 0.3, 0.1)
  - échelle (0.4, 1, 0.4)
- **MeshFilter**
  - maillage `Cube` (`Library/unity default resources`)
- **MeshRenderer**
  - matériaux `M_Toon_Gris_Golem` (Deckscent/Toon)

### GolemElementaire / Modèle / Secours / Corps / Poing

- **Transform**
  - position (0.9, -0.3, 0.15)
  - échelle (0.55, 0.5, 0.55)
- **MeshFilter**
  - maillage `Cube` (`Library/unity default resources`)
- **MeshRenderer**
  - matériaux `M_Toon_Gris_Golem` (Deckscent/Toon)

### GolemElementaire / Modèle / Secours / Jambe

- **Transform**
  - position (-0.35, 0.5, 0)
  - échelle (0.45, 1, 0.5)
- **MeshFilter**
  - maillage `Cube` (`Library/unity default resources`)
- **MeshRenderer**
  - matériaux `M_Toon_Gris_Golem` (Deckscent/Toon)

### GolemElementaire / Modèle / Secours / Jambe

- **Transform**
  - position (0.35, 0.5, 0)
  - échelle (0.45, 1, 0.5)
- **MeshFilter**
  - maillage `Cube` (`Library/unity default resources`)
- **MeshRenderer**
  - matériaux `M_Toon_Gris_Golem` (Deckscent/Toon)

### GolemElementaire / Rocher

- **Transform**
  - position (0, 3.05, 0.1)
- **DecorFallback**
  - `decor` = `Décor` — La pièce Synty (enfant).
  - `fallback` = `Secours` — La version en formes simples, affichée si le décor n'a pas ses maillages.
  - `forceFallback` = non — Coché : toujours le secours, même si le décor est là (pour comparer).

### GolemElementaire / Rocher / Décor

- **Transform**
  - position (0, -0.4, 0)

### GolemElementaire / Rocher / Décor / Pièce

- **Transform**
  - échelle (0.5, 0.5, 0.5)

### GolemElementaire / Rocher / Décor / Pièce / SM_Env_RockPile_Rounded_01

- **MeshFilter**
  - maillage `SM_Env_RockPile_Rounded_01` (`Assets/Synty/PolygonDungeon/Models/SM_Env_RockPile_Rounded_01.fbx`)
- **MeshRenderer**
  - matériaux `M_Toon_PolygonDungeon_Lueur` (Deckscent/Toon)
  - ombres portées : Off

### GolemElementaire / Rocher / Secours

- **Transform**
  - position (0, -0.4, 0)

### GolemElementaire / Rocher / Secours / Bloc

- **Transform**
  - position (0, 0.4, 0)
  - échelle (1, 0.8, 0.9)
- **MeshFilter**
  - maillage `Sphere` (`Library/unity default resources`)
- **MeshRenderer**
  - matériaux `M_Toon_Gris_Golem` (Deckscent/Toon)
  - ombres portées : Off
