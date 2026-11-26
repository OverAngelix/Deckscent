# EtalCartographe

`Assets/Prefabs/Camp/EtalCartographe.prefab` · [← liste des prefabs](README.md)

Étal du cartographe au camp : table, globe, livres et papiers (Dungeon Map), et le magicien (Fantasy Characters, posé par NpcPose). Avancer vers l'étal ouvre sa boutique : les salles à débloquer. Voir docs/hub.md.

![EtalCartographe](images/EtalCartographe.png)

## Hiérarchie

```
EtalCartographe  [Merchant]
├─ Table
│  └─ Pièce
│     └─ SM_Gen_Prop_Table_01  [MeshFilter, MeshRenderer]
├─ Globe
│  └─ Pièce
│     └─ SM_Prop_Globe_01  [MeshFilter, MeshRenderer]
├─ Livres
│  └─ Pièce
│     └─ SM_Prop_Book_Pile_01  [MeshFilter, MeshRenderer]
├─ Papiers
│  └─ Pièce
│     └─ SM_Prop_Papers_01  [MeshFilter, MeshRenderer]
├─ Bougie
│  └─ Pièce
│     └─ SM_Prop_Candle_01  [MeshFilter, MeshRenderer]
├─ Flamme
│  └─ Forme  [MeshFilter, MeshRenderer]
├─ Lumière  [Light, TorchFlicker]
└─ Personnage  [NpcPose]
   ├─ Character_Male_Wizard  [SkinnedMeshRenderer]
   └─ Root
      └─ Hips
         ├─ Spine_01
         │  └─ Spine_02
         │     └─ Spine_03
         │        ├─ Clavicle_L
         │        │  └─ Shoulder_L
         │        │     └─ Elbow_L
         │        │        └─ Hand_L
         │        │           ├─ Finger_01
         │        │           │  └─ Finger_02
         │        │           │     └─ Finger_03
         │        │           │        └─ Finger_04
         │        │           ├─ IndexFinger_01
         │        │           │  └─ IndexFinger_02
         │        │           │     └─ IndexFinger_03
         │        │           │        └─ IndexFinger_04
         │        │           └─ Thumb_01
         │        │              └─ Thumb_02
         │        │                 └─ Thumb_03
         │        ├─ Clavicle_R
         │        │  └─ Shoulder_R
         │        │     └─ Elbow_R
         │        │        └─ Hand_R
         │        │           ├─ Finger_01 1
         │        │           │  └─ Finger_02 1
         │        │           │     └─ Finger_03 1
         │        │           │        └─ Finger_04 1
         │        │           ├─ IndexFinger_01 1
         │        │           │  └─ IndexFinger_02 1
         │        │           │     └─ IndexFinger_03 1
         │        │           │        └─ IndexFinger_04 1
         │        │           └─ Thumb_01 1
         │        │              └─ Thumb_02 1
         │        │                 └─ Thumb_03 1
         │        └─ Neck
         │           └─ Head
         │              ├─ Eyebrows
         │              └─ Eyes
         ├─ UpperLeg_L
         │  └─ LowerLeg_L
         │     └─ Ankle_L
         │        └─ Ball_L
         │           └─ Toes_L
         └─ UpperLeg_R
            └─ LowerLeg_R
               └─ Ankle_R
                  └─ Ball_R
                     └─ Toes_R
```

## Contenu

### EtalCartographe

- **Merchant**
  - `blocks` = oui — Coché : bloque la case. Décoché : décor de passage.
  - `kind` = Cartographer — Ce qu'il vend : les salles (cartographe) ou les améliorations (sorcière).

### EtalCartographe / Table

- **Transform**
  - position (0, 0, 0.35)

### EtalCartographe / Table / Pièce

- **Transform**
  - position (0, 0, 0.1)

### EtalCartographe / Table / Pièce / SM_Gen_Prop_Table_01

- **MeshFilter**
  - maillage `SM_Gen_Prop_Table_01` (`Assets/Synty/PolygonGeneric/Models/SM_Gen_Prop_Table_01.fbx`)
- **MeshRenderer**
  - matériaux `M_Toon_Generic_01_A` (Deckscent/Toon)

### EtalCartographe / Globe

- **Transform**
  - position (-0.45, 0.75, 0.35)
  - rotation (0, 20, 0)°

### EtalCartographe / Globe / Pièce

- **Transform**
  - échelle (0.45, 0.45, 0.45)

### EtalCartographe / Globe / Pièce / SM_Prop_Globe_01

- **MeshFilter**
  - maillage `SM_Prop_Globe_01` (`Assets/Synty/PolygonDungeonMap/Models/SM_Prop_Globe_01.fbx`)
- **MeshRenderer**
  - matériaux `M_Toon_PolygonDungeon_01` (Deckscent/Toon)

### EtalCartographe / Livres

- **Transform**
  - position (0.5, 0.75, 0.25)
  - rotation (0, 345, 0)°

### EtalCartographe / Livres / Pièce

- **Transform**
  - échelle (0.6, 0.6, 0.6)

### EtalCartographe / Livres / Pièce / SM_Prop_Book_Pile_01

- **MeshFilter**
  - maillage `SM_Prop_Book_Pile_01` (`Assets/Synty/PolygonDungeonMap/Models/SM_Prop_Book_Pile_01.fbx`)
- **MeshRenderer**
  - matériaux `M_Toon_PolygonDungeon_01` (Deckscent/Toon)

### EtalCartographe / Papiers

- **Transform**
  - position (0.05, 0.75, 0.45)
  - rotation (0, 8, 0)°

### EtalCartographe / Papiers / Pièce

- **Transform**
  - échelle (0.8, 0.8, 0.8)

### EtalCartographe / Papiers / Pièce / SM_Prop_Papers_01

- **MeshFilter**
  - maillage `SM_Prop_Papers_01` (`Assets/Synty/PolygonDungeonMap/Models/SM_Prop_Papers_01.fbx`)
- **MeshRenderer**
  - matériaux `M_Toon_PolygonDungeon_01` (Deckscent/Toon)

### EtalCartographe / Bougie

- **Transform**
  - position (0.75, 0.75, 0.5)

### EtalCartographe / Bougie / Pièce / SM_Prop_Candle_01

- **MeshFilter**
  - maillage `SM_Prop_Candle_01` (`Assets/Synty/PolygonDungeon/Models/SM_Prop_Candle_01.fbx`)
- **MeshRenderer**
  - matériaux `M_Toon_PolygonDungeon_01` (Deckscent/Toon)

### EtalCartographe / Flamme

- **Transform**
  - position (0.75, 1.05, 0.5)

### EtalCartographe / Flamme / Forme

- **Transform**
  - échelle (0.07, 0.112, 0.07)
- **MeshFilter**
  - maillage `Sphere` (`Library/unity default resources`)
- **MeshRenderer**
  - matériaux `M_Flamme` (Universal Render Pipeline/Unlit)
  - ombres portées : Off

### EtalCartographe / Lumière

- **Transform**
  - position (0.75, 1.3, 0.5)
- **Light**
  - Point, couleur (1, 0.97, 0.92), intensité 1.6, portée 5 m, ombres Hard
- **TorchFlicker**
  - `baseIntensity` = 2.5 — Intensité moyenne de la torche.
  - `flicker` = 0.35 — Amplitude du vacillement.
  - `howlReach` = 20 — Quand un loup-garou hurle à moins de cette distance (mètres), la flamme s'embrase un instant. 0 = jamais.

### EtalCartographe / Personnage

- **Transform**
  - position (0, 0, -0.75)
- **NpcPose**
  - `armSpread` = 0.18 — Écart des bras vers l'extérieur (0 = collés au corps).
  - `forearmForward` = 0.6 — Avant-bras portés vers l'avant (0 = bras tendus, 1 = coudes à angle droit).
  - `headTilt` = 8 — Tête penchée en avant, vers l'étal (degrés).
  - `breath` = 1.2 — Amplitude de la respiration (degrés de buste).
  - `breathPeriod` = 4 — Durée d'une respiration (secondes).

### EtalCartographe / Personnage / Character_Male_Wizard

- **SkinnedMeshRenderer**

### EtalCartographe / Personnage / Root / Hips

- **Transform**
  - position (0, 0.876, 0)
  - rotation (0, 270, 278.593)°

### EtalCartographe / Personnage / Root / Hips / Spine_01

- **Transform**
  - position (-0.104, 0, 0)
  - rotation (0, 180, 191.441)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02

- **Transform**
  - position (-0.182, 0, 0)
  - rotation (0, 180, 191.248)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03

- **Transform**
  - position (-0.179, 0, 0)
  - rotation (0, 180, 192.756)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L

- **Transform**
  - position (-0.058, -0.042, -0.074)
  - rotation (61.688, 188.13, 279.96)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L

- **Transform**
  - position (-0.132, 0, 0)
  - rotation (0.343, 27.433, 4.072)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L

- **Transform**
  - position (-0.339, -0.001, -0.001)
  - rotation (0.385, 4.659, 355.283)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L

- **Transform**
  - position (-0.271, 0, 0)
  - rotation (0, 355.893, 0)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Finger_01

- **Transform**
  - position (-0.1, -0.001, -0.033)
  - rotation (0, 354.962, 6.486)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Finger_01 / Finger_02

- **Transform**
  - position (-0.042, 0, 0)
  - rotation (0.255, 2.24, 2.443)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Finger_01 / Finger_02 / Finger_03

- **Transform**
  - position (-0.035, 0, 0)
  - rotation (358.693, 351.643, 10.741)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Finger_01 / Finger_02 / Finger_03 / Finger_04

- **Transform**
  - position (-0.03, 0, 0)
  - rotation (3.744, 10.608, 340.778)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / IndexFinger_01

- **Transform**
  - position (-0.104, 0.004, 0.027)
  - rotation (0, 7.545, 0.489)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / IndexFinger_01 / IndexFinger_02

- **Transform**
  - position (-0.041, 0, 0)
  - rotation (359.989, 358.762, 11.287)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / IndexFinger_01 / IndexFinger_02 / IndexFinger_03

- **Transform**
  - position (-0.038, 0, 0)
  - rotation (359.378, 357.012, 6.554)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / IndexFinger_01 / IndexFinger_02 / IndexFinger_03 / IndexFinger_04

- **Transform**
  - position (-0.038, 0, 0)
  - rotation (358.978, 356.91, 341.715)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Thumb_01

- **Transform**
  - position (-0.035, -0.012, 0.045)
  - rotation (0, 32.283, 10.517)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Thumb_01 / Thumb_02

- **Transform**
  - position (-0.064, 0, 0)
  - rotation (357.417, 345.935, 16.732)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Thumb_01 / Thumb_02 / Thumb_03

- **Transform**
  - position (-0.057, 0, 0)
  - rotation (351.96, 343.855, 334.211)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R

- **Transform**
  - position (-0.058, -0.042, 0.074)
  - rotation (298.312, 171.87, 99.96)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R

- **Transform**
  - position (0.132, 0, 0)
  - rotation (0.343, 27.433, 4.072)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R

- **Transform**
  - position (0.339, 0.001, 0.001)
  - rotation (0.385, 4.659, 355.283)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R

- **Transform**
  - position (0.271, 0, 0)
  - rotation (0, 355.893, 0)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Finger_01 1

- **Transform**
  - position (0.1, 0.001, 0.033)
  - rotation (0, 354.962, 6.486)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Finger_01 1 / Finger_02 1

- **Transform**
  - position (0.042, 0, 0)
  - rotation (0.255, 2.24, 2.443)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Finger_01 1 / Finger_02 1 / Finger_03 1

- **Transform**
  - position (0.035, 0, 0)
  - rotation (358.693, 351.643, 10.741)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Finger_01 1 / Finger_02 1 / Finger_03 1 / Finger_04 1

- **Transform**
  - position (0.03, 0, 0)
  - rotation (3.744, 10.608, 340.778)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / IndexFinger_01 1

- **Transform**
  - position (0.104, -0.004, -0.027)
  - rotation (0, 7.545, 0.489)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / IndexFinger_01 1 / IndexFinger_02 1

- **Transform**
  - position (0.041, 0, 0)
  - rotation (359.989, 358.762, 11.287)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / IndexFinger_01 1 / IndexFinger_02 1 / IndexFinger_03 1

- **Transform**
  - position (0.038, 0, 0)
  - rotation (359.378, 357.012, 6.554)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / IndexFinger_01 1 / IndexFinger_02 1 / IndexFinger_03 1 / IndexFinger_04 1

- **Transform**
  - position (0.038, 0, 0)
  - rotation (358.978, 356.91, 341.715)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Thumb_01 1

- **Transform**
  - position (0.035, 0.012, -0.045)
  - rotation (0, 32.283, 10.517)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Thumb_01 1 / Thumb_02 1

- **Transform**
  - position (0.064, 0, 0)
  - rotation (357.417, 345.935, 16.732)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Thumb_01 1 / Thumb_02 1 / Thumb_03 1

- **Transform**
  - position (0.057, 0, 0)
  - rotation (351.96, 343.855, 334.211)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Neck

- **Transform**
  - position (-0.112, 0, 0)
  - rotation (0, 0, 4.784)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Neck / Head

- **Transform**
  - position (-0.122, 0, 0)
  - rotation (80.86, 270, 0)°

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Neck / Head / Eyebrows

- **Transform**
  - position (0, 0.128, 0.123)

### EtalCartographe / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Neck / Head / Eyes

- **Transform**
  - position (0, 0.094, 0.123)

### EtalCartographe / Personnage / Root / Hips / UpperLeg_L

- **Transform**
  - position (0.041, -0.027, 0.099)
  - rotation (278.593, 90, 268.181)°

### EtalCartographe / Personnage / Root / Hips / UpperLeg_L / LowerLeg_L

- **Transform**
  - position (0.399, 0, 0)
  - rotation (80.14, 10.528, 8.153)°

### EtalCartographe / Personnage / Root / Hips / UpperLeg_L / LowerLeg_L / Ankle_L

- **Transform**
  - position (0.377, 0, 0)
  - rotation (350.317, 180.432, 118.765)°

### EtalCartographe / Personnage / Root / Hips / UpperLeg_L / LowerLeg_L / Ankle_L / Ball_L

- **Transform**
  - position (0.113, 0, 0)
  - rotation (0, 0, 328.67)°

### EtalCartographe / Personnage / Root / Hips / UpperLeg_L / LowerLeg_L / Ankle_L / Ball_L / Toes_L

- **Transform**
  - position (0.073, 0, 0)
  - rotation (0, 270, 0)°

### EtalCartographe / Personnage / Root / Hips / UpperLeg_R

- **Transform**
  - position (0.041, -0.027, -0.099)
  - rotation (81.407, 270, 88.181)°

### EtalCartographe / Personnage / Root / Hips / UpperLeg_R / LowerLeg_R

- **Transform**
  - position (-0.399, 0, 0)
  - rotation (80.14, 10.528, 8.153)°

### EtalCartographe / Personnage / Root / Hips / UpperLeg_R / LowerLeg_R / Ankle_R

- **Transform**
  - position (-0.377, 0, 0)
  - rotation (350.317, 180.432, 118.765)°

### EtalCartographe / Personnage / Root / Hips / UpperLeg_R / LowerLeg_R / Ankle_R / Ball_R

- **Transform**
  - position (-0.113, 0, 0)
  - rotation (0, 0, 328.67)°

### EtalCartographe / Personnage / Root / Hips / UpperLeg_R / LowerLeg_R / Ankle_R / Ball_R / Toes_R

- **Transform**
  - position (-0.073, 0, 0)
  - rotation (0, 270, 0)°
