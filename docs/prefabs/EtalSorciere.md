# EtalSorciere

`Assets/Prefabs/Camp/EtalSorciere.prefab` · [← liste des prefabs](README.md)

Étal de la sorcière au camp : marmite sur trépied et fioles, et la sorcière (Fantasy Characters, posée par NpcPose). Avancer vers l'étal ouvre sa boutique : les améliorations permanentes. Voir docs/hub.md.

![EtalSorciere](images/EtalSorciere.png)

## Hiérarchie

```
EtalSorciere  [Merchant]
├─ Marmite
│  └─ Pièce
│     └─ SM_Prop_Camp_Fire_Tripod_01  [MeshFilter, MeshRenderer]
├─ Braises
│  └─ Pièce
│     └─ SM_Prop_Camp_Fireplace_01  [MeshFilter, MeshRenderer]
├─ Caisse
│  └─ Pièce
│     └─ SM_Prop_Camp_Crate_01  [MeshFilter, MeshRenderer]
├─ Fiole_01
│  └─ Pièce
│     └─ SM_Item_Potion_01  [MeshFilter, MeshRenderer]
├─ Fiole_02
│  └─ Pièce
│     └─ SM_Item_Potion_04  [MeshFilter, MeshRenderer]
├─ Flamme
│  └─ Forme  [MeshFilter, MeshRenderer]
├─ Lumière  [Light, TorchFlicker]
└─ Personnage  [NpcPose]
   ├─ Character_Female_Witch  [SkinnedMeshRenderer]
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

### EtalSorciere

- **Merchant**
  - `blocks` = oui — Coché : bloque la case. Décoché : décor de passage.
  - `kind` = Witch — Ce qu'il vend : les salles (cartographe) ou les améliorations (sorcière).

### EtalSorciere / Marmite

- **Transform**
  - position (0, 0, 0.35)

### EtalSorciere / Marmite / Pièce

- **Transform**
  - position (-0.086, 0.047, 0.084)
  - échelle (1.1, 1.1, 1.1)

### EtalSorciere / Marmite / Pièce / SM_Prop_Camp_Fire_Tripod_01

- **MeshFilter**
  - maillage `SM_Prop_Camp_Fire_Tripod_01` (`Assets/Synty/PolygonNatureBiomes/PNB_Meadow_Forest/Models/SM_Prop_Camp_Fire_Tripod_01.fbx`)
- **MeshRenderer**
  - matériaux `M_Toon_PolygonNatureBiomesMeadow_Mat_01` (Deckscent/Toon)

### EtalSorciere / Braises

- **Transform**
  - position (0, 0, 0.35)

### EtalSorciere / Braises / Pièce

- **Transform**
  - position (0.017, 0.024, 0.014)
  - échelle (0.9, 0.9, 0.9)

### EtalSorciere / Braises / Pièce / SM_Prop_Camp_Fireplace_01

- **MeshFilter**
  - maillage `SM_Prop_Camp_Fireplace_01` (`Assets/Synty/PolygonNatureBiomes/PNB_Meadow_Forest/Models/SM_Prop_Camp_Fireplace_01.fbx`)
- **MeshRenderer**
  - matériaux `M_Toon_PolygonNatureBiomesMeadow_Mat_01` (Deckscent/Toon)

### EtalSorciere / Caisse

- **Transform**
  - position (0.75, 0, 0.1)
  - rotation (0, 30, 0)°

### EtalSorciere / Caisse / Pièce / SM_Prop_Camp_Crate_01

- **MeshFilter**
  - maillage `SM_Prop_Camp_Crate_01` (`Assets/Synty/PolygonNatureBiomes/PNB_Meadow_Forest/Models/SM_Prop_Camp_Crate_01.fbx`)
- **MeshRenderer**
  - matériaux `M_Toon_PolygonNatureBiomesMeadow_Mat_01` (Deckscent/Toon)

### EtalSorciere / Fiole_01

- **Transform**
  - position (0.7, 0.54, 0.15)

### EtalSorciere / Fiole_01 / Pièce

- **Transform**
  - position (0, -0.001, 0)

### EtalSorciere / Fiole_01 / Pièce / SM_Item_Potion_01

- **MeshFilter**
  - maillage `SM_Item_Potion_01` (`Assets/Synty/PolygonDungeon/Models/SM_Item_Potion_01.fbx`)
- **MeshRenderer**
  - matériaux `M_Toon_PolygonDungeon_01` (Deckscent/Toon)

### EtalSorciere / Fiole_02

- **Transform**
  - position (0.85, 0.54, 0)
  - rotation (0, 40, 0)°

### EtalSorciere / Fiole_02 / Pièce / SM_Item_Potion_04

- **MeshFilter**
  - maillage `SM_Item_Potion_04` (`Assets/Synty/PolygonDungeon/Models/SM_Item_Potion_04.fbx`)
- **MeshRenderer**
  - matériaux `M_Toon_PolygonDungeon_01` (Deckscent/Toon)

### EtalSorciere / Flamme

- **Transform**
  - position (0, 0.25, 0.35)

### EtalSorciere / Flamme / Forme

- **Transform**
  - échelle (0.16, 0.256, 0.16)
- **MeshFilter**
  - maillage `Sphere` (`Library/unity default resources`)
- **MeshRenderer**
  - matériaux `M_Flamme` (Universal Render Pipeline/Unlit)
  - ombres portées : Off

### EtalSorciere / Lumière

- **Transform**
  - position (0, 0.5, 0.35)
- **Light**
  - Point, couleur (1, 0.97, 0.92), intensité 2, portée 5 m, ombres Hard
- **TorchFlicker**
  - `baseIntensity` = 2.5 — Intensité moyenne de la torche.
  - `flicker` = 0.35 — Amplitude du vacillement.
  - `howlReach` = 20 — Quand un loup-garou hurle à moins de cette distance (mètres), la flamme s'embrase un instant. 0 = jamais.

### EtalSorciere / Personnage

- **Transform**
  - position (0, 0, -0.75)
- **NpcPose**
  - `armSpread` = 0.18 — Écart des bras vers l'extérieur (0 = collés au corps).
  - `forearmForward` = 0.6 — Avant-bras portés vers l'avant (0 = bras tendus, 1 = coudes à angle droit).
  - `headTilt` = 8 — Tête penchée en avant, vers l'étal (degrés).
  - `breath` = 1.2 — Amplitude de la respiration (degrés de buste).
  - `breathPeriod` = 4 — Durée d'une respiration (secondes).

### EtalSorciere / Personnage / Character_Female_Witch

- **SkinnedMeshRenderer**

### EtalSorciere / Personnage / Root / Hips

- **Transform**
  - position (0, 0.876, 0)
  - rotation (0, 270, 278.593)°

### EtalSorciere / Personnage / Root / Hips / Spine_01

- **Transform**
  - position (-0.104, 0, 0)
  - rotation (0, 180, 191.441)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02

- **Transform**
  - position (-0.182, 0, 0)
  - rotation (0, 180, 191.248)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03

- **Transform**
  - position (-0.179, 0, 0)
  - rotation (0, 180, 192.756)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L

- **Transform**
  - position (-0.058, -0.042, -0.074)
  - rotation (61.688, 188.13, 279.96)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L

- **Transform**
  - position (-0.132, 0, 0)
  - rotation (0.343, 27.433, 4.072)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L

- **Transform**
  - position (-0.339, -0.001, -0.001)
  - rotation (0.385, 4.659, 355.283)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L

- **Transform**
  - position (-0.271, 0, 0)
  - rotation (0, 355.893, 0)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Finger_01

- **Transform**
  - position (-0.1, -0.001, -0.033)
  - rotation (0, 354.962, 6.486)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Finger_01 / Finger_02

- **Transform**
  - position (-0.042, 0, 0)
  - rotation (0.255, 2.24, 2.443)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Finger_01 / Finger_02 / Finger_03

- **Transform**
  - position (-0.035, 0, 0)
  - rotation (358.693, 351.643, 10.741)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Finger_01 / Finger_02 / Finger_03 / Finger_04

- **Transform**
  - position (-0.03, 0, 0)
  - rotation (3.744, 10.608, 340.778)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / IndexFinger_01

- **Transform**
  - position (-0.104, 0.004, 0.027)
  - rotation (0, 7.545, 0.489)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / IndexFinger_01 / IndexFinger_02

- **Transform**
  - position (-0.041, 0, 0)
  - rotation (359.989, 358.762, 11.287)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / IndexFinger_01 / IndexFinger_02 / IndexFinger_03

- **Transform**
  - position (-0.038, 0, 0)
  - rotation (359.378, 357.012, 6.554)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / IndexFinger_01 / IndexFinger_02 / IndexFinger_03 / IndexFinger_04

- **Transform**
  - position (-0.038, 0, 0)
  - rotation (358.978, 356.91, 341.715)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Thumb_01

- **Transform**
  - position (-0.035, -0.012, 0.045)
  - rotation (0, 32.283, 10.517)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Thumb_01 / Thumb_02

- **Transform**
  - position (-0.064, 0, 0)
  - rotation (357.417, 345.935, 16.732)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_L / Shoulder_L / Elbow_L / Hand_L / Thumb_01 / Thumb_02 / Thumb_03

- **Transform**
  - position (-0.057, 0, 0)
  - rotation (351.96, 343.855, 334.211)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R

- **Transform**
  - position (-0.058, -0.042, 0.074)
  - rotation (298.312, 171.87, 99.96)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R

- **Transform**
  - position (0.132, 0, 0)
  - rotation (0.343, 27.433, 4.072)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R

- **Transform**
  - position (0.339, 0.001, 0.001)
  - rotation (0.385, 4.659, 355.283)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R

- **Transform**
  - position (0.271, 0, 0)
  - rotation (0, 355.893, 0)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Finger_01 1

- **Transform**
  - position (0.1, 0.001, 0.033)
  - rotation (0, 354.962, 6.486)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Finger_01 1 / Finger_02 1

- **Transform**
  - position (0.042, 0, 0)
  - rotation (0.255, 2.24, 2.443)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Finger_01 1 / Finger_02 1 / Finger_03 1

- **Transform**
  - position (0.035, 0, 0)
  - rotation (358.693, 351.643, 10.741)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Finger_01 1 / Finger_02 1 / Finger_03 1 / Finger_04 1

- **Transform**
  - position (0.03, 0, 0)
  - rotation (3.744, 10.608, 340.778)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / IndexFinger_01 1

- **Transform**
  - position (0.104, -0.004, -0.027)
  - rotation (0, 7.545, 0.489)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / IndexFinger_01 1 / IndexFinger_02 1

- **Transform**
  - position (0.041, 0, 0)
  - rotation (359.989, 358.762, 11.287)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / IndexFinger_01 1 / IndexFinger_02 1 / IndexFinger_03 1

- **Transform**
  - position (0.038, 0, 0)
  - rotation (359.378, 357.012, 6.554)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / IndexFinger_01 1 / IndexFinger_02 1 / IndexFinger_03 1 / IndexFinger_04 1

- **Transform**
  - position (0.038, 0, 0)
  - rotation (358.978, 356.91, 341.715)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Thumb_01 1

- **Transform**
  - position (0.035, 0.012, -0.045)
  - rotation (0, 32.283, 10.517)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Thumb_01 1 / Thumb_02 1

- **Transform**
  - position (0.064, 0, 0)
  - rotation (357.417, 345.935, 16.732)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Clavicle_R / Shoulder_R / Elbow_R / Hand_R / Thumb_01 1 / Thumb_02 1 / Thumb_03 1

- **Transform**
  - position (0.057, 0, 0)
  - rotation (351.96, 343.855, 334.211)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Neck

- **Transform**
  - position (-0.112, 0, 0)
  - rotation (0, 0, 4.784)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Neck / Head

- **Transform**
  - position (-0.122, 0, 0)
  - rotation (80.86, 270, 0)°

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Neck / Head / Eyebrows

- **Transform**
  - position (0, 0.128, 0.123)

### EtalSorciere / Personnage / Root / Hips / Spine_01 / Spine_02 / Spine_03 / Neck / Head / Eyes

- **Transform**
  - position (0, 0.094, 0.123)

### EtalSorciere / Personnage / Root / Hips / UpperLeg_L

- **Transform**
  - position (0.041, -0.027, 0.099)
  - rotation (278.593, 90, 268.181)°

### EtalSorciere / Personnage / Root / Hips / UpperLeg_L / LowerLeg_L

- **Transform**
  - position (0.399, 0, 0)
  - rotation (80.14, 10.528, 8.153)°

### EtalSorciere / Personnage / Root / Hips / UpperLeg_L / LowerLeg_L / Ankle_L

- **Transform**
  - position (0.377, 0, 0)
  - rotation (350.317, 180.432, 118.765)°

### EtalSorciere / Personnage / Root / Hips / UpperLeg_L / LowerLeg_L / Ankle_L / Ball_L

- **Transform**
  - position (0.113, 0, 0)
  - rotation (0, 0, 328.67)°

### EtalSorciere / Personnage / Root / Hips / UpperLeg_L / LowerLeg_L / Ankle_L / Ball_L / Toes_L

- **Transform**
  - position (0.073, 0, 0)
  - rotation (0, 270, 0)°

### EtalSorciere / Personnage / Root / Hips / UpperLeg_R

- **Transform**
  - position (0.041, -0.027, -0.099)
  - rotation (81.407, 270, 88.181)°

### EtalSorciere / Personnage / Root / Hips / UpperLeg_R / LowerLeg_R

- **Transform**
  - position (-0.399, 0, 0)
  - rotation (80.14, 10.528, 8.153)°

### EtalSorciere / Personnage / Root / Hips / UpperLeg_R / LowerLeg_R / Ankle_R

- **Transform**
  - position (-0.377, 0, 0)
  - rotation (350.317, 180.432, 118.765)°

### EtalSorciere / Personnage / Root / Hips / UpperLeg_R / LowerLeg_R / Ankle_R / Ball_R

- **Transform**
  - position (-0.113, 0, 0)
  - rotation (0, 0, 328.67)°

### EtalSorciere / Personnage / Root / Hips / UpperLeg_R / LowerLeg_R / Ankle_R / Ball_R / Toes_R

- **Transform**
  - position (-0.073, 0, 0)
  - rotation (0, 270, 0)°
