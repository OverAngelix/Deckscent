using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Deckscent
{
    /// <summary>
    /// Boutique du camp, dessinée en gravure (docs/hub.md) : celle du **cartographe** (les salles
    /// verrouillées, en cartes à poser) ou celle de la **sorcière** (les améliorations permanentes,
    /// par paliers). Le jeu se met en pause ; on paie avec l'or du camp (<see cref="Progression"/>),
    /// prix et paliers dans le <see cref="HubCatalog"/>.
    ///
    /// Commandes (map « UI » d'InputSystem_Actions, plus la souris) :
    ///   flèches / ZQSD, stick, croix, souris : choisir ; Entrée / bouton du bas, clic : acheter ;
    ///   Échap / bouton droit : fermer
    /// </summary>
    public class ShopScreen : MonoBehaviour
    {
        public enum Kind { Cartographer, Witch }

        [SerializeField] InkCanvas ink;
        [SerializeField] TextPool texts;

        [Header("Actions (InputSystem_Actions)")]
        [SerializeField] InputActionReference navigate;
        [SerializeField] InputActionReference submit;
        [SerializeField] InputActionReference cancel;

        [Header("Réglages")]
        [Tooltip("Délai (secondes, temps réel) avant d'accepter une touche : celle qui a fait parler au PNJ n'achète pas à l'aveugle.")]
        [SerializeField, Range(0f, 1.5f)] float acceptDelay = 0.35f;

        [Header("Style")]
        [SerializeField] Color paperColor = new Color(0.97f, 0.96f, 0.93f);
        [SerializeField] Color inkColor = new Color(0.06f, 0.06f, 0.07f);
        [Tooltip("Rouge d'accent : carte choisie.")]
        [SerializeField] Color accentColor = new Color(0.85f, 0.1f, 0.1f);
        [Tooltip("L'or de la pièce gravée (or du camp).")]
        [SerializeField] Color goldColor = new Color(0.9f, 0.68f, 0.12f);
        [Tooltip("Vert d'un achat réussi.")]
        [SerializeField] Color okColor = new Color(0.15f, 0.6f, 0.25f);

        static readonly Vector2 UpgradeCard = new Vector2(150f, 214f);
        const float Gap = 18f;
        const int RoomsPerRow = 4;

        /// <summary>Vrai tant qu'une boutique est ouverte.</summary>
        public static bool IsShown { get; private set; }

        public bool IsOpen { get; private set; }
        public Kind Current { get; private set; }
        public int Selected { get; private set; }
        /// <summary>Nombre d'articles de la boutique ouverte.</summary>
        public int Count => Current == Kind.Cartographer ? Catalog.rooms.Count : Catalog.upgrades.Count;

        HubCatalog Catalog => HubCatalog.Current;

        Canvas _canvas;
        RectTransform _root;
        InputAction _navigate, _submit, _cancel;
        readonly List<Rect> _cards = new List<Rect>();
        float _openedAt;
        Vector2Int _held;
        Vector2 _lastMouse;
        string _message = "";
        bool _messageOk;
        float _messageAt;

        void Awake()
        {
            _canvas = GetComponent<Canvas>();
            _root = (RectTransform)transform;
            _navigate = navigate != null ? navigate.action : InputSystem.actions?.FindAction("UI/Navigate");
            _submit = submit != null ? submit.action : InputSystem.actions?.FindAction("UI/Submit");
            _cancel = cancel != null ? cancel.action : InputSystem.actions?.FindAction("UI/Cancel");
            SetOpen(false);
        }

        void OnEnable()
        {
            ControlDevice.Listen();
            GameSettings.Changed += Redraw;
            ControlDevice.Changed += Redraw;
        }

        void OnDisable()
        {
            GameSettings.Changed -= Redraw;
            ControlDevice.Changed -= Redraw;
            if (IsOpen)
                SetOpen(false);
        }

        void OnDestroy()
        {
            if (IsOpen)
                IsShown = false;
        }

        public void Open(Kind kind)
        {
            Current = kind;
            Selected = 0;
            _message = "";
            SetOpen(true);
        }

        public void Close()
        {
            if (IsOpen)
                SetOpen(false);
        }

        void SetOpen(bool open)
        {
            IsOpen = open;
            IsShown = open;
            if (_canvas != null)
                _canvas.enabled = open;
            if (open)
            {
                _openedAt = Time.unscaledTime;
                _held = Vector2Int.zero;
                _navigate?.Enable();
                _submit?.Enable();
                _cancel?.Enable();
                if (Mouse.current != null)
                    _lastMouse = Mouse.current.position.ReadValue();
                Redraw();
            }
            Time.timeScale = open ? 0f : 1f;
        }

        /// <summary>Achète l'article n° `index` de la boutique ouverte. Vrai si acheté.</summary>
        public bool Buy(int index)
        {
            if (!IsOpen || index < 0 || index >= Count)
                return false;
            Selected = index;
            bool ok;
            string name;
            if (Current == Kind.Cartographer)
            {
                var offer = Catalog.rooms[index];
                name = new TileCard(offer.shape, 0, false).DisplayName;
                if (Progression.IsRoomUnlocked(offer.shape))
                    return Say(Loc.T("boutique.deja"), false);
                ok = Catalog.BuyRoom(offer.shape);
            }
            else
            {
                var offer = Catalog.upgrades[index];
                name = Loc.T(UpgradeKey(offer.kind));
                if (Catalog.NextPrice(offer.kind) < 0)
                    return Say(Loc.T("boutique.max"), false);
                ok = Catalog.BuyUpgrade(offer.kind);
            }
            return Say(ok ? Loc.F("boutique.achete", name) : Loc.T("boutique.trop_cher"), ok);
        }

        bool Say(string text, bool ok)
        {
            _message = text;
            _messageOk = ok;
            _messageAt = Time.unscaledTime;
            Redraw();
            return ok;
        }

        // --- Entrées -----------------------------------------------------------------------

        void Update()
        {
            if (!IsOpen)
                return;
            if (Time.unscaledTime - _openedAt >= acceptDelay)
            {
                HandleMouse();
                if (IsOpen)
                    HandleKeys();
            }
            if (IsOpen)
                Redraw();
        }

        int Columns => Current == Kind.Cartographer ? RoomsPerRow : Count;

        void HandleKeys()
        {
            if (_cancel != null && _cancel.WasPressedThisFrame())
            {
                Close();
                return;
            }
            var v = _navigate != null ? _navigate.ReadValue<Vector2>() : Vector2.zero;
            var step = new Vector2Int(Mathf.Abs(v.x) > 0.5f ? (int)Mathf.Sign(v.x) : 0, Mathf.Abs(v.y) > 0.5f ? -(int)Mathf.Sign(v.y) : 0);
            if (step != Vector2Int.zero && step != _held)
            {
                var cols = Columns;
                var x = Selected % cols + step.x;
                var y = Selected / cols + step.y;
                var rows = (Count + cols - 1) / cols;
                x = (x + cols) % cols;
                y = (y + rows) % rows;
                Selected = Mathf.Clamp(y * cols + x, 0, Count - 1);
            }
            _held = step;
            if (_submit != null && _submit.WasPressedThisFrame())
                Buy(Selected);
        }

        void HandleMouse()
        {
            var mouse = Mouse.current;
            if (mouse == null)
                return;
            var screenPos = mouse.position.ReadValue();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_root, screenPos, null, out var local);
            var r = _root.rect;
            var pos = new Vector2(local.x - r.xMin, r.yMax - local.y);
            var moved = (screenPos - _lastMouse).sqrMagnitude > 0.5f;
            _lastMouse = screenPos;
            var hit = _cards.FindIndex(c => c.Contains(pos));
            if (hit < 0)
                return;
            if (moved)
                Selected = hit;
            if (mouse.leftButton.wasPressedThisFrame)
                Buy(hit);
        }

        // --- Dessin ------------------------------------------------------------------------

        void Redraw()
        {
            if (ink == null || texts == null)
                return;
            ink.Clear();
            texts.Begin();
            if (IsOpen)
                Draw(_root.rect.size);
            ink.Commit();
            texts.End();
        }

        void Draw(Vector2 screen)
        {
            ink.Rect(new Rect(Vector2.zero, screen), OptionsPanel.WithAlpha(inkColor, 0.6f));
            var rooms = Current == Kind.Cartographer;
            var cardSize = rooms ? Engraving.CardSize : UpgradeCard;
            var cols = Columns;
            var rowsCount = (Count + cols - 1) / cols;
            var cardsW = cols * cardSize.x + (cols - 1) * Gap;
            var cardsH = rowsCount * cardSize.y + (rowsCount - 1) * Gap;
            var size = new Vector2(Mathf.Max(560f, cardsW + 80f), cardsH + 190f);
            var box = new Rect((screen - size) * 0.5f, size);
            ink.Rect(new Rect(box.x + 6f, box.y + 6f, box.width, box.height), inkColor);
            ink.Rect(box, paperColor);
            Engraving.DoubleFrame(ink, OptionsPanel.Shrink(box, 14f), 5f, inkColor);

            // En-tête : qui vend, sa phrase, l'or du camp à droite.
            var title = Loc.T(rooms ? "boutique.cartographe" : "boutique.sorciere").ToUpperInvariant();
            texts.Label(title, box.x + 34f, box.y + 26f, box.width, 24, inkColor, TextAnchor.UpperLeft, FontStyle.Bold);
            texts.Label(Loc.T(rooms ? "boutique.cartographe_texte" : "boutique.sorciere_texte"), box.x + 34f, box.y + 58f, box.width - 68f, 14,
                Engraving.Fade(inkColor, paperColor, 0.3f), TextAnchor.UpperLeft, FontStyle.Italic);
            var gold = Loc.F("boutique.or_camp", Progression.Gold);
            var goldW = TextPool.Width(gold, 17, FontStyle.Bold);
            texts.Label(gold, box.xMax - 34f - goldW, box.y + 30f, goldW + 4f, 17, inkColor, TextAnchor.UpperLeft, FontStyle.Bold);
            Engraving.Coin(ink, new Vector2(box.xMax - 34f - goldW - 14f, box.y + 39f), 8f, goldColor, inkColor);
            Engraving.Rule(ink, new Vector2(box.x + 30f, box.y + 84f), box.width - 60f, inkColor);

            _cards.Clear();
            var top = box.y + 104f;
            var left = box.center.x - cardsW * 0.5f;
            for (var i = 0; i < Count; i++)
            {
                var active = i == Selected;
                var lift = active ? 6f : 0f;
                var cell = new Vector2(i % cols, i / cols);
                var rect = new Rect(left + cell.x * (cardSize.x + Gap), top + cell.y * (cardSize.y + Gap) - lift, cardSize.x, cardSize.y);
                _cards.Add(new Rect(rect.x, rect.y + lift - 6f, rect.width, rect.height + 6f));
                if (rooms)
                    DrawRoom(rect, Catalog.rooms[i], active, lift);
                else
                    DrawUpgrade(rect, Catalog.upgrades[i], active, lift);
            }

            // Dernier message (achat, refus), puis l'aide.
            if (_message != "" && Time.unscaledTime - _messageAt < 3f)
                texts.Label(_message, box.x, box.yMax - 70f, box.width, 15, _messageOk ? okColor : accentColor, TextAnchor.UpperCenter, FontStyle.Italic);
            KeyPrompts.DrawHints(ink, texts, new[]
            {
                new Hint(KeyPrompts.Navigate(PromptAxis.Horizontal), "aide.choisir"),
                new Hint(KeyPrompts.Confirm(), "aide.acheter"),
                new Hint(KeyPrompts.Back(), "aide.fermer"),
            }, box.x, box.yMax - 44f, box.width, 13, inkColor, OptionsPanel.WithAlpha(inkColor, 0.6f), paperColor);
        }

        /// <summary>Une salle à vendre : la carte à poser (plan, nom), le prix ou « Acquise ».</summary>
        void DrawRoom(Rect r, HubCatalog.RoomOffer offer, bool active, float lift)
        {
            var owned = Progression.IsRoomUnlocked(offer.shape);
            var affordable = Progression.Gold >= offer.price;
            var border = active ? accentColor : inkColor;
            var inner = Engraving.CardFrame(ink, r, paperColor, border, active ? 3f : 1.5f, border, inkColor, lift);
            var card = new TileCard(offer.shape, 0, false);

            // Le plan, comme sur les cartes à poser : roche hachurée, sol papier, contours et murs
            // fins (piliers d'une salle à piliers ou d'une crypte).
            var area = Engraving.CardArtRect(inner);
            var rows = card.FullRows();
            var grid = new Vector2(rows[0].Length, rows.Length);
            var cell = Mathf.Floor(Mathf.Min(area.width / grid.x, area.height / grid.y));
            var origin = new Vector2(Mathf.Floor(area.center.x - grid.x * cell * 0.5f), Mathf.Floor(area.center.y - grid.y * cell * 0.5f));
            for (var y = 0; y < rows.Length; y++)
                for (var x = 0; x < rows[y].Length; x++)
                {
                    var ch = rows[y][x];
                    if (ch == ' ')
                        continue;
                    var cr = new Rect(origin + new Vector2(x, y) * cell, Vector2.one * cell);
                    ink.Rect(cr, paperColor);
                    if (ch == '#')
                        ink.Hatch(cr, Engraving.CardHatch, inkColor);
                }
            for (var y = 0; y < rows.Length; y++)
                for (var x = 0; x < rows[y].Length; x++)
                {
                    var ch = rows[y][x];
                    if (ch == '#' || ch == ' ')
                        continue;
                    for (var d = 0; d < 4; d++)
                    {
                        var n = new Vector2Int(x, y) + Steps[d];
                        var wall = n.y >= 0 && n.y < rows.Length && n.x >= 0 && n.x < rows[n.y].Length && rows[n.y][n.x] == '#';
                        if (wall)
                            Edge(origin, cell, new Vector2Int(x, y), d);
                    }
                }
            var b = card.Bounds();
            foreach (var slot in card.Slots)
                foreach (var (c, dir) in card.EdgeWalls(slot))
                    Edge(origin, cell, (slot - b.position) * 3 + c, System.Array.IndexOf(TileCard.Dirs, dir));
            var band = Engraving.CardBandRect(inner, area);
            Engraving.Banner(ink, texts, band, card.DisplayName.ToUpperInvariant(), paperColor, inkColor);

            var footY = band.yMax + 8f;
            if (owned)
                texts.Label(Loc.T("boutique.acquise").ToUpperInvariant(), inner.x, footY, inner.width, 13, okColor, TextAnchor.UpperCenter, FontStyle.Bold);
            else
                DrawPrice(new Vector2(inner.center.x, footY), offer.price, affordable);
            if (!owned && !affordable)
                ink.Hatch(inner, 5f, OptionsPanel.WithAlpha(inkColor, 0.18f));
        }

        static readonly Vector2Int[] Steps = { new Vector2Int(0, -1), new Vector2Int(1, 0), new Vector2Int(0, 1), new Vector2Int(-1, 0) };

        /// <summary>Trait d'encre sur le bord `dir` (0 nord, 1 est, 2 sud, 3 ouest) de la case `c` du plan.</summary>
        void Edge(Vector2 origin, float cell, Vector2Int c, int dir)
        {
            var a = origin + (Vector2)c * cell;
            var (from, to) = dir switch
            {
                0 => (a, a + new Vector2(cell, 0f)),
                1 => (a + new Vector2(cell, 0f), a + new Vector2(cell, cell)),
                2 => (a + new Vector2(0f, cell), a + new Vector2(cell, cell)),
                _ => (a, a + new Vector2(0f, cell)),
            };
            ink.Line(from, to, inkColor, 1.5f, true);
        }

        /// <summary>Une amélioration : l'icône, le nom, le gain, les paliers (losanges), le prix ou « Au maximum ».</summary>
        void DrawUpgrade(Rect r, HubCatalog.UpgradeOffer offer, bool active, float lift)
        {
            var level = Progression.UpgradeLevel(offer.kind);
            var price = Catalog.NextPrice(offer.kind);
            var affordable = price >= 0 && Progression.Gold >= price;
            var border = active ? accentColor : inkColor;
            var inner = Engraving.CardFrame(ink, r, paperColor, border, active ? 3f : 1.5f, border, inkColor, lift);

            var iconColor = active || offer.kind == PermanentUpgrade.Health ? accentColor : inkColor;
            var c = new Vector2(inner.center.x, inner.y + 50f);
            if (offer.kind == PermanentUpgrade.Hand)
                Engraving.HandIcon(ink, c, 24f, iconColor, paperColor);
            else
                Engraving.BonusIcon(ink, offer.kind == PermanentUpgrade.Attack ? LevelBonus.Attack : offer.kind == PermanentUpgrade.Defense ? LevelBonus.Defense : LevelBonus.Health,
                    c, 26f, iconColor, paperColor);

            var band = new Rect(inner.x - 4f, inner.y + 92f, inner.width + 8f, 22f);
            Engraving.Banner(ink, texts, band, Loc.T(UpgradeKey(offer.kind)), paperColor, inkColor, 13);
            texts.Label(Loc.F(UpgradeKey(offer.kind) + "_detail", offer.gain), inner.x, band.yMax + 8f, inner.width, 14, inkColor, TextAnchor.UpperCenter, FontStyle.Bold);

            // Paliers : un losange plein par palier acheté.
            var n = offer.MaxLevel;
            var x0 = inner.center.x - (n - 1) * 9f;
            for (var i = 0; i < n; i++)
            {
                var p = new Vector2(x0 + i * 18f, band.yMax + 40f);
                if (i < level)
                    Engraving.Diamond(ink, p, 5f, inkColor);
                else
                {
                    Engraving.Diamond(ink, p, 5f, inkColor);
                    Engraving.Diamond(ink, p, 3.4f, paperColor);
                }
            }

            var footY = band.yMax + 58f;
            if (price < 0)
                texts.Label(Loc.T("boutique.max").ToUpperInvariant(), inner.x, footY, inner.width, 13, okColor, TextAnchor.UpperCenter, FontStyle.Bold);
            else
                DrawPrice(new Vector2(inner.center.x, footY), price, affordable);
            if (price >= 0 && !affordable)
                ink.Hatch(inner, 5f, OptionsPanel.WithAlpha(inkColor, 0.18f));
        }

        /// <summary>Pièce gravée et prix, centrés ; en rouge si l'or du camp ne suffit pas.</summary>
        void DrawPrice(Vector2 topCenter, int price, bool affordable)
        {
            var text = Loc.F("boutique.prix", price);
            var w = TextPool.Width(text, 14, FontStyle.Bold) + 18f;
            var x = topCenter.x - w * 0.5f;
            Engraving.Coin(ink, new Vector2(x + 6f, topCenter.y + 8f), 6f, goldColor, inkColor);
            texts.Label(text, x + 16f, topCenter.y, w, 14, affordable ? inkColor : accentColor, TextAnchor.UpperLeft, FontStyle.Bold);
        }

        static string UpgradeKey(PermanentUpgrade kind) => kind switch
        {
            PermanentUpgrade.Health => "amelioration.vie",
            PermanentUpgrade.Attack => "amelioration.attaque",
            PermanentUpgrade.Defense => "amelioration.defense",
            _ => "amelioration.main",
        };
    }
}
