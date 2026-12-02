# AnnonceSucces

`Assets/Resources/AnnonceSucces.prefab` · [← liste des prefabs](README.md)

Annonce d'un succès débloqué (`AchievementToast`) : petite carte papier gravée en bas à droite, médaille rouge, nom et description ; glisse, reste 4,5 s, repart, en temps réel. Dans Resources, instanciée au premier succès et gardée d'une scène à l'autre. Construite par *Deckscent > Construire l'annonce des succès*. Voir docs/succes.md.

*Pas d'image : ce prefab n'a rien de visible (caméra, lumières, scripts).*

## Hiérarchie

```
AnnonceSucces  [Canvas, CanvasScaler, AchievementToast]
├─ Encre  [CanvasRenderer, InkCanvas]
└─ Textes  [TextPool]
```

## Contenu

### AnnonceSucces

- **RectTransform**
  - échelle (0, 0, 0)
- **Canvas**
- **CanvasScaler**
- **AchievementToast**
  - `ink` = `Encre` — Toile d'encre de l'annonce.
  - `texts` = `Textes` — Textes de l'annonce.
  - `duration` = 4.5 — Durée d'affichage d'une annonce (secondes, temps réel), entrée et sortie comprises.
  - `slide` = 0.35 — Durée de l'entrée et de la sortie (secondes).
  - `paperColor` = (0.97, 0.96, 0.93)
  - `inkColor` = (0.06, 0.06, 0.07)
  - `accentColor` = (0.85, 0.1, 0.1)

### AnnonceSucces / Encre

- **CanvasRenderer**
- **InkCanvas**
  - `m_Material` = (vide)
  - `m_Color` = (1, 1, 1)
  - `m_RaycastTarget` = non
  - `m_Maskable` = oui

### AnnonceSucces / Textes

- **TextPool**
