using UnityEngine;

namespace Deckscent
{
    /// <summary>
    /// Primitives de dessin « gravure » partagées par l'UI (écran de carte, menu) :
    /// cadres, filets, losanges, bandeaux, cartes à jouer, crânes, flamme, étoile, rose des vents.
    /// Elles dessinent sur une <see cref="InkCanvas"/> (et un <see cref="TextPool"/> pour le texte).
    /// </summary>
    public static class Engraving
    {
        /// <summary>Taille d'une carte de la main.</summary>
        public static readonly Vector2 CardSize = new Vector2(112f, 172f);
        /// <summary>Écart des hachures des murs dans le plan d'une carte.</summary>
        public const float CardHatch = 3f;

        public static Color Fade(Color ink, Color paper, float amount) => Color.Lerp(ink, paper, amount);

        public static void Diamond(InkCanvas c, Vector2 center, float r, Color color) =>
            c.Polygon(new[] { center + new Vector2(0, -r), center + new Vector2(r, 0), center + new Vector2(0, r), center + new Vector2(-r, 0) }, color);

        /// <summary>Double filet : trait épais à l'extérieur, fin à l'intérieur, à `gap` unités, losanges aux coins.</summary>
        public static void DoubleFrame(InkCanvas c, Rect r, float gap, Color ink)
        {
            var outer = new Rect(r.x - gap, r.y - gap, r.width + gap * 2f, r.height + gap * 2f);
            c.RectOutline(outer, ink, 2.5f);
            c.RectOutline(r, ink, 1f);
            foreach (var corner in Corners(r))
                Diamond(c, corner, gap * 0.9f, ink);
        }

        /// <summary>Filet horizontal avec un losange au milieu.</summary>
        public static void Rule(InkCanvas c, Vector2 start, float width, Color ink)
        {
            var mid = start + new Vector2(width * 0.5f, 0f);
            c.Line(start, mid - new Vector2(9f, 0f), ink);
            c.Line(mid + new Vector2(9f, 0f), start + new Vector2(width, 0f), ink);
            Diamond(c, mid, 4f, ink);
        }

        /// <summary>
        /// Cadre d'une carte : ombre portée (plus longue si la carte est soulevée), fond papier,
        /// bordure, filet intérieur à losanges. Renvoie le rectangle intérieur.
        /// </summary>
        public static Rect CardFrame(InkCanvas c, Rect r, Color paper, Color border, float borderWidth, Color accent, Color ink, float lift, float shadow = 0.22f)
        {
            c.Rect(new Rect(r.x + 3f, r.y + 3f + lift * 0.5f, r.width, r.height), new Color(ink.r, ink.g, ink.b, shadow));
            c.Rect(r, paper);
            c.RectOutline(r, border, borderWidth);
            var inner = new Rect(r.x + 6f, r.y + 6f, r.width - 12f, r.height - 12f);
            c.RectOutline(inner, accent, 1f);
            foreach (var corner in Corners(inner))
                Diamond(c, corner, 3.5f, accent);
            return inner;
        }

        /// <summary>Carré de l'illustration d'une carte (le plan de la tuile).</summary>
        public static Rect CardArtRect(Rect inner)
        {
            var cell = Mathf.Floor((inner.width - 26f) / 3f);
            return new Rect(Mathf.Floor(inner.center.x - cell * 1.5f), inner.y + 26f, cell * 3f, cell * 3f);
        }

        /// <summary>Bandeau du nom, sous l'illustration.</summary>
        public static Rect CardBandRect(Rect inner, Rect art) => new Rect(inner.x - 4f, art.yMax + 10f, inner.width + 8f, 20f);

        /// <summary>Bandeau à queues d'aronde, texte centré (rapetissé s'il est trop long).</summary>
        public static void Banner(InkCanvas c, TextPool texts, Rect r, string text, Color paper, Color ink, int size = 13)
        {
            const float notch = 6f;
            var m = r.center.y;
            var shape = new[]
            {
                new Vector2(r.xMin, r.yMin), new Vector2(r.xMax, r.yMin), new Vector2(r.xMax - notch, m),
                new Vector2(r.xMax, r.yMax), new Vector2(r.xMin, r.yMax), new Vector2(r.xMin + notch, m),
            };
            // Rempli en deux moitiés convexes (la forme a deux encoches).
            c.Polygon(new[] { shape[0], shape[1], shape[2], new Vector2(r.center.x, m), shape[5] }, paper);
            c.Polygon(new[] { shape[5], new Vector2(r.center.x, m), shape[2], shape[3], shape[4] }, paper);
            c.Polyline(shape, ink, 1.2f, true);
            var fit = size;
            while (fit > 8 && TextPool.Width(text, fit, FontStyle.Bold) > r.width - notch * 2f - 4f)
                fit--;
            texts.Label(text, r.xMin, r.yMin + (r.height - fit * 1.4f) * 0.5f, r.width, fit, ink, TextAnchor.MiddleCenter, FontStyle.Bold);
        }

        /// <summary>Crâne gravé (danger) : calotte, mâchoire, orbites. Plein = encre, sinon contour pâle.</summary>
        public static void Skull(InkCanvas c, Vector2 center, float s, bool filled, Color ink, Color paper)
        {
            var top = center + new Vector2(0f, -s * 0.12f);
            var jaw = new Rect(center.x - s * 0.26f, center.y + s * 0.12f, s * 0.52f, s * 0.3f);
            if (!filled)
            {
                var pale = Fade(ink, paper, 0.7f);
                c.Arc(top, s * 0.42f, Mathf.PI * 0.82f, Mathf.PI * 2.18f, pale, 1f);
                c.RectOutline(jaw, pale, 1f);
                return;
            }
            c.Circle(top, s * 0.42f, ink);
            c.Rect(jaw, ink);
            c.Circle(top + new Vector2(-s * 0.17f, s * 0.06f), s * 0.12f, paper, 10);
            c.Circle(top + new Vector2(s * 0.17f, s * 0.06f), s * 0.12f, paper, 10);
            for (var k = 1; k <= 3; k++)
            {
                var x = jaw.xMin + k * jaw.width / 4f;
                c.Line(new Vector2(x, jaw.yMin + 1f), new Vector2(x, jaw.yMax), paper);
            }
        }

        /// <summary>Flamme : une goutte pointée vers le haut, encre avec un cœur papier.</summary>
        public static void Flame(InkCanvas c, Vector2 center, float s, Color ink, Color paper)
        {
            Drop(c, center, s, ink);
            Drop(c, center + new Vector2(0f, s * 0.25f), s * 0.45f, paper);
        }

        static void Drop(InkCanvas c, Vector2 center, float s, Color color)
        {
            var pts = new Vector2[14];
            pts[0] = center + new Vector2(0f, -s);
            var body = center + new Vector2(0f, s * 0.3f);
            for (var k = 0; k < 13; k++)
            {
                var a = (-30f + k * 20f) * Mathf.Deg2Rad;
                pts[k + 1] = body + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * s * 0.55f;
            }
            c.Polygon(pts, color);
        }

        /// <summary>Épée (ATQ), écu (DÉF) ou cœur (vie), gravés à la plume (écran de niveau, sorcière du camp).</summary>
        public static void BonusIcon(InkCanvas ink, LevelBonus bonus, Vector2 c, float s, Color color, Color paperColor)
        {
            switch (bonus)
            {
                case LevelBonus.Attack:
                    // Épée droite, pointe en haut : pointe, lame à gouttière, garde à losanges, poignée filetée, pommeau.
                    // (Polygones dans le sens des aiguilles d'une montre à l'écran, sinon ils ne sont pas tracés.)
                    var bladeW = s * 0.36f;
                    var tipY = c.y - s * 1.05f;
                    var tipBase = c.y - s * 0.72f;
                    var guardY = c.y + s * 0.42f;
                    ink.Triangle(new Vector2(c.x, tipY), new Vector2(c.x + bladeW * 0.5f, tipBase), new Vector2(c.x - bladeW * 0.5f, tipBase), color);
                    ink.Rect(new Rect(c.x - bladeW * 0.5f, tipBase - 0.5f, bladeW, guardY - tipBase + 0.5f), color);
                    ink.Line(new Vector2(c.x, tipBase + s * 0.05f), new Vector2(c.x, guardY - s * 0.08f), paperColor, 1.2f);
                    var guardW = s * 1.15f;
                    ink.Rect(new Rect(c.x - guardW * 0.5f, guardY, guardW, s * 0.13f), color);
                    Engraving.Diamond(ink, new Vector2(c.x - guardW * 0.5f, guardY + s * 0.065f), s * 0.12f, color);
                    Engraving.Diamond(ink, new Vector2(c.x + guardW * 0.5f, guardY + s * 0.065f), s * 0.12f, color);
                    var gripTop = guardY + s * 0.13f;
                    var gripH = s * 0.4f;
                    var grip = new Rect(c.x - s * 0.1f, gripTop, s * 0.2f, gripH);
                    ink.Rect(grip, color);
                    for (var k = 1; k < 4; k++)
                        ink.Line(new Vector2(grip.x, gripTop + gripH * k / 4f), new Vector2(grip.xMax, gripTop + gripH * k / 4f), paperColor, 1f);
                    ink.Circle(new Vector2(c.x, gripTop + gripH + s * 0.1f), s * 0.13f, color);
                    break;
                case LevelBonus.Defense:
                    // Écu : haut droit, pointe en bas, bande au milieu.
                    var shield = new[]
                    {
                        c + new Vector2(-s * 0.7f, -s * 0.75f), c + new Vector2(s * 0.7f, -s * 0.75f),
                        c + new Vector2(s * 0.7f, s * 0.05f), c + new Vector2(0f, s * 0.85f), c + new Vector2(-s * 0.7f, s * 0.05f),
                    };
                    ink.HatchPolygon(shield, 4f, color, 1f);
                    ink.Polyline(shield, color, 2.5f, true);
                    ink.Line(c + new Vector2(0f, -s * 0.75f), c + new Vector2(0f, s * 0.85f), color, 2f);
                    break;
                default:
                    // Cœur : deux lobes et une pointe.
                    var lobe = s * 0.38f;
                    ink.Circle(c + new Vector2(-lobe * 0.95f, -s * 0.2f), lobe, color);
                    ink.Circle(c + new Vector2(lobe * 0.95f, -s * 0.2f), lobe, color);
                    ink.Polygon(new[]
                    {
                        c + new Vector2(-lobe * 1.9f, -s * 0.08f), c + new Vector2(lobe * 1.9f, -s * 0.08f), c + new Vector2(0f, s * 0.8f),
                    }, color);
                    break;
            }
        }

        /// <summary>Deux cartes gravées l'une sur l'autre (la main, chez la sorcière).</summary>
        public static void HandIcon(InkCanvas ink, Vector2 c, float s, Color color, Color paperColor)
        {
            var size = new Vector2(s * 0.95f, s * 1.4f);
            var back = new Rect(c.x - size.x * 0.85f, c.y - size.y * 0.6f, size.x, size.y);
            var front = new Rect(c.x - size.x * 0.15f, c.y - size.y * 0.4f, size.x, size.y);
            ink.Rect(back, paperColor);
            ink.Hatch(back, 3f, color, 1f);
            ink.RectOutline(back, color, 2f);
            ink.Rect(front, paperColor);
            ink.RectOutline(front, color, 2.5f);
            Diamond(ink, front.center, s * 0.22f, color);
        }

        /// <summary>Pièce d'or : disque doré cerné d'encre, un filet intérieur et un reflet.</summary>
        public static void Coin(InkCanvas c, Vector2 center, float r, Color gold, Color ink)
        {
            c.Circle(center, r, gold);
            c.Arc(center, r, 0f, Mathf.PI * 2f, ink, 1.5f, 24);
            c.Arc(center, r * 0.62f, 0f, Mathf.PI * 2f, ink, 1f, 18);
            c.Arc(center, r * 0.62f, Mathf.PI * 1.05f, Mathf.PI * 1.45f, ink, 2f, 6);
        }

        /// <summary>
        /// Médaille d'un succès (y vers le bas) : deux rubans hachurés, le disque cerné de deux filets
        /// et une étoile à cinq branches, rouge si le succès est débloqué, en pointillé sinon.
        /// </summary>
        public static void Medal(InkCanvas c, Vector2 center, float r, bool unlocked, Color ink, Color paper, Color accent)
        {
            foreach (var side in new[] { -1f, 1f })
            {
                var ribbon = new[]
                {
                    center + new Vector2(side * r * 0.25f, 0f), center + new Vector2(side * r * 0.85f, r * 1.55f),
                    center + new Vector2(side * r * 0.5f, r * 1.3f), center + new Vector2(side * r * 0.2f, r * 1.6f),
                    center + new Vector2(side * r * -0.15f, r * 0.2f),
                };
                c.Polygon(ribbon, paper);
                c.HatchPolygon(ribbon, 3f, unlocked ? accent : ink, 1f);
                c.Polyline(ribbon, ink, 1.2f, true);
            }
            c.Circle(center, r, paper, 28);
            c.Arc(center, r, 0f, Mathf.PI * 2f, ink, 1.6f, 28);
            c.Arc(center, r * 0.78f, 0f, Mathf.PI * 2f, ink, 0.8f, 24);
            var star = new Vector2[10];
            for (var k = 0; k < 10; k++)
            {
                var a = -Mathf.PI / 2f + k * Mathf.PI / 5f;
                star[k] = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r * (k % 2 == 0 ? 0.6f : 0.25f);
            }
            if (unlocked)
            {
                c.Polygon(star, accent);
                c.Polyline(star, ink, 1f, true);
            }
            else
                for (var k = 0; k < 10; k++)
                    c.DashedLine(star[k], star[(k + 1) % 10], Fade(ink, paper, 0.5f), 1f, 2f);
        }

        /// <summary>Étoile à 4 branches (repère du départ).</summary>
        public static void Star(InkCanvas c, Vector2 center, float r, Color color)
        {
            for (var k = 0; k < 4; k++)
            {
                var a = k * Mathf.PI / 2f - Mathf.PI / 2f;
                var tip = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                var side = new Vector2(Mathf.Cos(a + Mathf.PI / 2f), Mathf.Sin(a + Mathf.PI / 2f)) * r * 0.3f;
                c.Triangle(center + side, tip, center - side, color);
            }
        }

        /// <summary>Rose des vents : étoile à 8 branches mi-encre mi-papier, et le N.</summary>
        public static void Compass(InkCanvas c, TextPool texts, Vector2 center, float r, Color ink, Color paper)
        {
            c.Arc(center, r * 0.72f, 0f, Mathf.PI * 2f, ink, 1f, 32);
            for (var k = 0; k < 8; k++)
            {
                var a = k * Mathf.PI / 4f - Mathf.PI / 2f;
                var length = k % 2 == 0 ? r : r * 0.55f;
                var tip = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * length;
                var side = new Vector2(Mathf.Cos(a + Mathf.PI / 2f), Mathf.Sin(a + Mathf.PI / 2f)) * r * 0.13f;
                c.Triangle(center, center + side, tip, ink);
                c.Triangle(center, tip, center - side, paper);
                c.Polyline(new[] { center + side, tip, center - side }, ink, 1f, false);
            }
            texts.Label("N", center.x - 20f, center.y - r - 18f, 40f, 12, ink, TextAnchor.UpperCenter, FontStyle.Bold);
        }

        static Vector2[] Corners(Rect r) =>
            new[] { new Vector2(r.xMin, r.yMin), new Vector2(r.xMax, r.yMin), new Vector2(r.xMax, r.yMax), new Vector2(r.xMin, r.yMax) };
    }
}
