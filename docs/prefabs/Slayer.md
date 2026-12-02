# Slayer

`Assets/Prefabs/Enemies/Slayer.prefab` · [← liste des prefabs](README.md)

Boss du sous-sol 3 de chaque sous-biome : le Slayer (Synty POLYGON Fantasy Rivals `SM_Chr_BR_Slayer_01` et sa lame, riggé, ou secours en formes simples), animé os par os par `SlayerRig`. Vif ; taille, moulinet et bond annoncés par des cases rouges, parade et riposte, frénésie à la moitié des PV. Construit par *Deckscent > Construire les prefabs des boss Rivals*. Voir docs/monstres/slayer.md.

![Slayer](images/Slayer.png)

## Hiérarchie

```
Slayer  [Slayer, AudioSource, SoundEmitter]
└─ Modèle  [DecorFallback, SlayerRig]
   ├─ SM_Chr_BR_Slayer_01
   │  ├─ Character_Slayer_01  [SkinnedMeshRenderer]
   │  └─ Root
   │     └─ Hips
   │        ├─ Spine_01
   │        │  └─ Spine_02
   │        │     └─ Spine_03
   │        │        ├─ Clavicle_L
   │        │        │  └─ Shoulder_L
   │        │        │     └─ Elbow_L
   │        │        │        └─ Hand_L
   │        │        │           ├─ Finger_01
   │        │        │           │  └─ Finger_02
   │        │        │           │     └─ Finger_03
   │        │        │           │        └─ Finger_04
   │        │        │           ├─ IndexFinger_01
   │        │        │           │  └─ IndexFinger_02
   │        │        │           │     └─ IndexFinger_03
   │        │        │           │        └─ IndexFinger_04
   │        │        │           └─ Thumb_01
   │        │        │              └─ Thumb_02
   │        │        │                 └─ Thumb_03
   │        │        ├─ Clavicle_R
   │        │        │  └─ Shoulder_R
   │        │        │     └─ Elbow_R
   │        │        │        └─ Hand_R
   │        │        │           ├─ Finger_01 1
   │        │        │           │  └─ Finger_02 1
   │        │        │           │     └─ Finger_03 1
   │        │        │           │        └─ Finger_04 1
   │        │        │           ├─ IndexFinger_01 1
   │        │        │           │  └─ IndexFinger_02 1
   │        │        │           │     └─ IndexFinger_03 1
   │        │        │           │        └─ IndexFinger_04 1
   │        │        │           ├─ Thumb_01 1
   │        │        │           │  └─ Thumb_02 1
   │        │        │           │     └─ Thumb_03 1
   │        │        │           └─ Arme  [MeshFilter, MeshRenderer]
   │        │        └─ Neck
   │        │           └─ Head
   │        │              ├─ Eyebrows
   │        │              └─ Eyes
   │        ├─ UpperLeg_L
   │        │  └─ LowerLeg_L
   │        │     └─ Ankle_L
   │        │        └─ Ball_L
   │        │           └─ Toes_L
   │        └─ UpperLeg_R
   │           └─ LowerLeg_R
   │              └─ Ankle_R
   │                 └─ Ball_R
   │                    └─ Toes_R
   └─ Secours
      ├─ Corps
      │  ├─ Buste  [MeshFilter, MeshRenderer]
      │  ├─ Tête  [MeshFilter, MeshRenderer]
      │  └─ Lame  [MeshFilter, MeshRenderer]
      ├─ Jambe  [MeshFilter, MeshRenderer]
      └─ Jambe  [MeshFilter, MeshRenderer]
```

## Contenu

### Slayer

- **Slayer**
  - `maxHealth` = 16 — Points de vie au départ.
  - `damage` = 2 — Dégâts infligés au joueur par attaque, avant sa défense.
  - `defense` = 1 — Retirée des dégâts reçus. Un coup fait toujours au moins 1.
  - `wakeRange` = 5 — Il se réveille quand le joueur entre dans l'antre, ou le voit à moins de tant de cases (ligne droite, sans mur).
  - `chaseRange` = 40 — Distance de poursuite (en pas, murs contournés).
  - `nativeFloor` = 3 — Sous-sol du sous-biome où il apparaît (1, 2 ou 3) : plus bas, il est renforcé.
  - `tinted` = liste de 7 — Rendus teintés quand il annonce une attaque (couleur d'accent) ou est touché (flash blanc).
  - `sounds` = `Slayer` — Ses cris et ses coups (piste Effets, en 3D). Vide : cherché sur le boss.
  - `dangerMaterial` = `M_Danger` — Matériau des cases rouges qui annoncent une attaque (couleur saturée : elle sort du papier).
  - `whirlDamage` = 3 — Dégâts du moulinet (avant la défense du joueur).
  - `leapDamage` = 4 — Dégâts du bond, s'il retombe sur le joueur.
  - `counterDamage` = 3 — Dégâts de la riposte après une parade.
  - `leapRange` = 4 — Portée du bond (en pas, murs contournés) : il bondit sur un joueur à 2 pas ou plus, jusqu'à cette distance.
  - `slashWeight` = 3 — Poids de la taille (à côté du joueur, sans annonce).
  - `whirlWeight` = 2 — Poids du moulinet (annoncé, cases rouges autour de lui).
  - `leapWeight` = 2 — Poids du bond (annoncé, la case du joueur en rouge).
  - `guardWeight` = 1.5 — Poids de la parade (garde haute : le frapper, c'est prendre une riposte).
  - `rig` = `Modèle` — Les poses du modèle (SlayerRig).
  - `moveTime` = 0.22 — Durée d'un pas (secondes) : vif.
  - `leapTime` = 0.45 — Durée du bond (secondes).
  - `leapHeight` = 2.2 — Hauteur du bond (mètres).
  - `furyColor` = (0.95, 0.1, 0.15) — Couleur d'annonce et de frénésie (saturée : sort du papier).
  - `furyGlow` = 0.55 — Lueur propre (Toon._Glow) quand il annonce un coup.
- **AudioSource**
- **SoundEmitter**
  - `pitchJitter` = 0.08 — Variation de hauteur au hasard, en plus ou en moins (0,08 = ±8 %).

### Slayer / Modèle

- **DecorFallback**
  - `decor` = `SM_Chr_BR_Slayer_01` — La pièce Synty (enfant).
  - `fallback` = `Secours` — La version en formes simples, affichée si le décor n'a pas ses maillages.
  - `forceFallback` = non — Coché : toujours le secours, même si le décor est là (pour comparer).
- **SlayerRig**
  - `skeleton` = `SM_Chr_BR_Slayer_01` — Racine du squelette du modèle Synty. Vide : secours en formes simples.
  - `fallbackBody` = `Corps` — Corps du secours en formes simples, penché selon la pose quand le modèle manque.
  - `blendTime` = 0.2 — Durée d'un passage de pose par défaut (secondes).
  - `breathing` = 2 — Amplitude de la respiration (degrés de buste).
  - `breathRate` = 0.4 — Respirations par seconde.

### Slayer / Modèle / SM_Chr_BR_Slayer_01

- **Transform**
  - échelle (1.2, 1.2, 1.2)

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Character_Slayer_01

- **SkinnedMeshRenderer**

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips

- **Transform**
  - position (0, 0.876, 0)
  - rotation (0, 0, 19.308)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01

- **Transform**
  - position (0.034, 0.097, -0.016)
  - rotation (19.308, 90, 272.849)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02

- **Transform**
  - position (-0.182, 0, 0)
  - rotation (0, 180, 191.248)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03

- **Transform**
  - position (-0.179, 0, 0)
  - rotation (0, 180, 204.02)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L

- **Transform**
  - position (-0.077, -0.002, -0.167)
  - rotation (72.589, 243.068, 340.44)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L

- **Transform**
  - position (-0.161, 0, 0)
  - rotation (0.652, 5.918, 353.732)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L

- **Transform**
  - position (-0.457, 0, 0)
  - rotation (0, 6.768, 0)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L

- **Transform**
  - position (-0.329, 0, 0)
  - rotation (0, 47.116, 15.609)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Finger_01

- **Transform**
  - position (-0.052, 0.012, -0.149)
  - rotation (346.945, 303.904, 0.18)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Finger_01 / Finger_02

- **Transform**
  - position (-0.064, 0, 0)
  - rotation (0.345, 2.228, 3.28)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Finger_01 / Finger_02 / Finger_03

- **Transform**
  - position (-0.053, 0, 0)
  - rotation (358.235, 351.726, 13.903)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Finger_01 / Finger_02 / Finger_03 / Finger_04

- **Transform**
  - position (-0.047, 0, 0)
  - rotation (4.878, 10.141, 334.572)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / IndexFinger_01

- **Transform**
  - position (-0.121, 0.042, -0.098)
  - rotation (349.128, 316.573, 349.397)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / IndexFinger_01 / IndexFinger_02

- **Transform**
  - position (-0.061, 0, 0)
  - rotation (359.986, 358.762, 15.202)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / IndexFinger_01 / IndexFinger_02 / IndexFinger_03

- **Transform**
  - position (-0.058, 0, 0)
  - rotation (359.166, 357.064, 8.444)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / IndexFinger_01 / IndexFinger_02 / IndexFinger_03 / IndexFinger_04

- **Transform**
  - position (-0.059, 0, 0)
  - rotation (358.662, 357.033, 335.744)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Thumb_01

- **Transform**
  - position (-0.089, 0, 0)
  - rotation (354.779, 340.911, 359.475)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Thumb_01 / Thumb_02

- **Transform**
  - position (-0.097, 0, 0)
  - rotation (356.526, 346.125, 20.928)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Thumb_01 / Thumb_02 / Thumb_03

- **Transform**
  - position (-0.092, 0, 0)
  - rotation (349.872, 345.056, 326.621)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R

- **Transform**
  - position (-0.077, -0.002, 0.167)
  - rotation (287.411, 116.932, 160.44)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R

- **Transform**
  - position (0.161, 0, 0)
  - rotation (0.652, 5.918, 353.732)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R

- **Transform**
  - position (0.457, 0, 0)
  - rotation (0, 6.768, 0)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R

- **Transform**
  - position (0.329, 0, 0)
  - rotation (0, 47.116, 15.609)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Finger_01 1

- **Transform**
  - position (0.052, -0.012, 0.149)
  - rotation (346.945, 303.904, 0.18)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Finger_01 1 / Finger_02 1

- **Transform**
  - position (0.064, 0, 0)
  - rotation (0.345, 2.228, 3.28)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Finger_01 1 / Finger_02 1 / Finger_03 1

- **Transform**
  - position (0.053, 0, 0)
  - rotation (358.235, 351.726, 13.903)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Finger_01 1 / Finger_02 1 / Finger_03 1 / Finger_04 1

- **Transform**
  - position (0.047, 0, 0)
  - rotation (4.878, 10.141, 334.572)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / IndexFinger_01 1

- **Transform**
  - position (0.121, -0.042, 0.098)
  - rotation (349.128, 316.573, 349.397)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / IndexFinger_01 1 / IndexFinger_02 1

- **Transform**
  - position (0.061, 0, 0)
  - rotation (359.986, 358.762, 15.202)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / IndexFinger_01 1 / IndexFinger_02 1 / IndexFinger_03 1

- **Transform**
  - position (0.058, 0, 0)
  - rotation (359.166, 357.064, 8.444)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / IndexFinger_01 1 / IndexFinger_02 1 / IndexFinger_03 1 / IndexFinger_04 1

- **Transform**
  - position (0.059, 0, 0)
  - rotation (358.662, 357.033, 335.744)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Thumb_01 1

- **Transform**
  - position (0.089, 0, 0)
  - rotation (354.779, 340.911, 359.475)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Thumb_01 1 / Thumb_02 1

- **Transform**
  - position (0.097, 0, 0)
  - rotation (356.526, 346.125, 20.928)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Thumb_01 1 / Thumb_02 1 / Thumb_03 1

- **Transform**
  - position (0.092, 0, 0)
  - rotation (349.872, 345.056, 326.621)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Arme

- **Transform**
  - position (0.076, 0.019, 0.087)
  - rotation (74.4, 270, 142)°
- **MeshFilter**
  - maillage `SM_Wep_Slayer_01` (`Assets/Synty/PolygonFantasyRivals/Models/SM_Wep_Slayer_01.fbx`)
- **MeshRenderer**
  - matériaux `M_Toon_Rivaux` (Deckscent/Toon)

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Neck

- **Transform**
  - position (-0.181, 0.017, 0)
  - rotation (0, 0, 36)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Neck / Head

- **Transform**
  - position (-0.083, 0.036, 0)
  - rotation (0, 0, 12.579)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Neck / Head / Eyebrows

- **Transform**
  - position (-0.2, 0.022, 0)
  - rotation (0, 180, 252.599)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Neck / Head / Eyes

- **Transform**
  - position (-0.185, 0.011, 0)
  - rotation (25.801, 270, 0)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / UpperLeg_L

- **Transform**
  - position (-0.131, 0, 0)
  - rotation (347.748, 321.697, 68.47)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / UpperLeg_L / LowerLeg_L

- **Transform**
  - position (-0.378, 0, 0)

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / UpperLeg_L / LowerLeg_L / Ankle_L

- **Transform**
  - position (-0.378, 0, 0)
  - rotation (49.637, 172.307, 107.257)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / UpperLeg_L / LowerLeg_L / Ankle_L / Ball_L

- **Transform**
  - position (-0.129, 0, 0)
  - rotation (0, 0, 332.691)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / UpperLeg_L / LowerLeg_L / Ankle_L / Ball_L / Toes_L

- **Transform**
  - position (-0.073, 0, 0)
  - rotation (0, 270, 0)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / UpperLeg_R

- **Transform**
  - position (0.102, -0.082, 0)
  - rotation (347.748, 218.303, 278.548)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / UpperLeg_R / LowerLeg_R

- **Transform**
  - position (0.378, 0, 0)

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / UpperLeg_R / LowerLeg_R / Ankle_R

- **Transform**
  - position (0.378, 0, 0)
  - rotation (49.637, 172.307, 107.257)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / UpperLeg_R / LowerLeg_R / Ankle_R / Ball_R

- **Transform**
  - position (0.129, 0, 0)
  - rotation (0, 0, 332.691)°

### Slayer / Modèle / SM_Chr_BR_Slayer_01 / Root / Hips / UpperLeg_R / LowerLeg_R / Ankle_R / Ball_R / Toes_R

- **Transform**
  - position (0.073, 0, 0)
  - rotation (0, 270, 0)°

### Slayer / Modèle / Secours

- **Transform**
  - échelle (1.2, 1.2, 1.2)

### Slayer / Modèle / Secours / Corps

- **Transform**
  - position (0, 1, 0)

### Slayer / Modèle / Secours / Corps / Buste

- **Transform**
  - position (0, 0.45, 0)
  - échelle (0.6, 0.5, 0.4)
- **MeshFilter**
  - maillage `Capsule` (`Library/unity default resources`)
- **MeshRenderer**
  - matériaux `M_Toon_Gris_Slayer` (Deckscent/Toon)

### Slayer / Modèle / Secours / Corps / Tête

- **Transform**
  - position (0, 1.05, 0)
  - échelle (0.3, 0.3, 0.3)
- **MeshFilter**
  - maillage `Sphere` (`Library/unity default resources`)
- **MeshRenderer**
  - matériaux `M_Toon_Gris_Slayer` (Deckscent/Toon)

### Slayer / Modèle / Secours / Corps / Lame

- **Transform**
  - position (0.45, 0.5, 0.5)
  - échelle (0.06, 0.08, 1.6)
- **MeshFilter**
  - maillage `Cube` (`Library/unity default resources`)
- **MeshRenderer**
  - matériaux `M_Toon_Gris_Slayer` (Deckscent/Toon)

### Slayer / Modèle / Secours / Jambe

- **Transform**
  - position (-0.15, 0.5, 0)
  - échelle (0.2, 0.5, 0.2)
- **MeshFilter**
  - maillage `Capsule` (`Library/unity default resources`)
- **MeshRenderer**
  - matériaux `M_Toon_Gris_Slayer` (Deckscent/Toon)

### Slayer / Modèle / Secours / Jambe

- **Transform**
  - position (0.15, 0.5, 0)
  - échelle (0.2, 0.5, 0.2)
- **MeshFilter**
  - maillage `Capsule` (`Library/unity default resources`)
- **MeshRenderer**
  - matériaux `M_Toon_Gris_Slayer` (Deckscent/Toon)
