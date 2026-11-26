# Boutique

`Assets/Prefabs/UI/Boutique.prefab` · [← liste des prefabs](README.md)

Boutique gravée du camp (ShopScreen) : cartes des salles chez le cartographe, améliorations par paliers chez la sorcière, or du camp en haut à droite. Met le jeu en pause. Construit par *Deckscent > Construire le camp*. Voir docs/hub.md.

*Pas d'image : ce prefab n'a rien de visible (caméra, lumières, scripts).*

## Hiérarchie

```
Boutique  [Canvas, CanvasScaler, ShopScreen]
├─ Encre  [CanvasRenderer, InkCanvas]
└─ Textes  [TextPool]
```

## Contenu

### Boutique

- **RectTransform**
  - échelle (0, 0, 0)
- **Canvas**
- **CanvasScaler**
- **ShopScreen**
  - `ink` = `Encre`
  - `texts` = `Textes`
  - `navigate` = `UI/Navigate`
  - `submit` = `UI/Submit`
  - `cancel` = `UI/Cancel`
  - `acceptDelay` = 0.35 — Délai (secondes, temps réel) avant d'accepter une touche : celle qui a fait parler au PNJ n'achète pas à l'aveugle.
  - `paperColor` = (0.97, 0.96, 0.93)
  - `inkColor` = (0.06, 0.06, 0.07)
  - `accentColor` = (0.85, 0.1, 0.1) — Rouge d'accent : carte choisie.
  - `goldColor` = (0.9, 0.68, 0.12) — L'or de la pièce gravée (or du camp).
  - `okColor` = (0.15, 0.6, 0.25) — Vert d'un achat réussi.

### Boutique / Encre

- **CanvasRenderer**
- **InkCanvas**
  - `m_Material` = (vide)
  - `m_Color` = (1, 1, 1)
  - `m_RaycastTarget` = non
  - `m_Maskable` = oui

### Boutique / Textes

- **TextPool**
