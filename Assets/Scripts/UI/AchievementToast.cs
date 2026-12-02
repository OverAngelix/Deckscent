using System.Collections.Generic;
using UnityEngine;

namespace Deckscent
{
    /// <summary>
    /// L'annonce d'un succès débloqué (docs/succes.md) : une petite carte papier gravée en bas à
    /// droite de l'écran, « Succès » et la médaille rouge, le nom et ce qu'on a fait. Elle glisse,
    /// reste quelques secondes, repart ; plusieurs succès d'un coup passent l'un après l'autre.
    /// Partout (donjon, camp, menu pause) : prefab Resources/AnnonceSucces, instancié au premier
    /// succès et gardé d'une scène à l'autre. Temps réel : elle passe aussi quand le jeu est en pause.
    /// </summary>
    public class AchievementToast : MonoBehaviour
    {
        [Tooltip("Toile d'encre de l'annonce.")]
        [SerializeField] InkCanvas ink;
        [Tooltip("Textes de l'annonce.")]
        [SerializeField] TextPool texts;
        [Tooltip("Durée d'affichage d'une annonce (secondes, temps réel), entrée et sortie comprises.")]
        [SerializeField, Min(1f)] float duration = 4.5f;
        [Tooltip("Durée de l'entrée et de la sortie (secondes).")]
        [SerializeField, Min(0.05f)] float slide = 0.35f;

        [Header("Style")]
        [SerializeField] Color paperColor = new Color(0.97f, 0.96f, 0.93f);
        [SerializeField] Color inkColor = new Color(0.06f, 0.06f, 0.07f);
        [SerializeField] Color accentColor = new Color(0.85f, 0.1f, 0.1f);

        static AchievementToast _instance;
        readonly Queue<Achievements.Def> _queue = new Queue<Achievements.Def>();
        Achievements.Def _current;
        float _age;

        /// <summary>L'annonce en cours (tests), ou null.</summary>
        public static Achievements.Def Current => _instance != null ? _instance._current : null;

        /// <summary>Annonce ce succès (après celles déjà en attente).</summary>
        public static void Show(Achievements.Def def)
        {
            if (def == null || !Application.isPlaying)
                return;
            if (_instance == null)
            {
                var prefab = Resources.Load<AchievementToast>("AnnonceSucces");
                if (prefab == null)
                {
                    Debug.LogWarning("Succès : prefab Resources/AnnonceSucces introuvable (Deckscent > Construire l'annonce des succès).");
                    return;
                }
                _instance = Instantiate(prefab);
                _instance.name = "AnnonceSucces";
                DontDestroyOnLoad(_instance.gameObject);
            }
            _instance._queue.Enqueue(def);
        }

        void Update()
        {
            if (_current == null)
            {
                if (_queue.Count == 0)
                {
                    Clear();
                    return;
                }
                _current = _queue.Dequeue();
                _age = 0f;
            }
            _age += Time.unscaledDeltaTime;
            if (_age >= duration)
            {
                _current = null;
                Clear();
                return;
            }
            Draw();
        }

        void Clear()
        {
            if (ink == null || texts == null)
                return;
            ink.Clear();
            ink.Commit();
            texts.Begin();
            texts.End();
        }

        void Draw()
        {
            if (ink == null || texts == null)
                return;
            ink.Clear();
            texts.Begin();
            var screen = ((RectTransform)transform).rect.size;
            var name = Loc.T(_current.NameKey);
            var desc = Loc.T(_current.DescKey);
            var w = Mathf.Clamp(Mathf.Max(TextPool.Width(name, 19, FontStyle.Bold), TextPool.Width(desc, 14, FontStyle.Italic)) + 110f, 300f, 520f);
            var h = 84f;
            // Glisse depuis la droite, repart vers la droite.
            var t = Mathf.Min(Mathf.Clamp01(_age / slide), Mathf.Clamp01((duration - _age) / slide));
            var ease = 0.5f - 0.5f * Mathf.Cos(Mathf.PI * t);
            var x = screen.x - 24f - w + (1f - ease) * (w + 40f);
            var box = new Rect(x, screen.y - 24f - h, w, h);
            ink.Rect(new Rect(box.x + 5f, box.y + 5f, box.width, box.height), new Color(inkColor.r, inkColor.g, inkColor.b, 0.6f));
            ink.Rect(box, paperColor);
            Engraving.DoubleFrame(ink, new Rect(box.x + 5f, box.y + 5f, box.width - 10f, box.height - 10f), 3f, inkColor);
            Engraving.Medal(ink, new Vector2(box.x + 44f, box.y + 34f), 17f, true, inkColor, paperColor, accentColor);
            var tx = box.x + 82f;
            var tw = box.width - 96f;
            texts.Label(Loc.T("succes.debloque").ToUpperInvariant(), tx, box.y + 11f, tw, 12, accentColor, TextAnchor.UpperLeft, FontStyle.Bold);
            texts.Label(name, tx, box.y + 26f, tw, 19, inkColor, TextAnchor.UpperLeft, FontStyle.Bold);
            texts.Label(desc, tx, box.y + 52f, tw, 14, Engraving.Fade(inkColor, paperColor, 0.3f), TextAnchor.UpperLeft, FontStyle.Italic);
            ink.Commit();
            texts.End();
        }
    }
}
