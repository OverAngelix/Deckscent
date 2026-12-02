using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Deckscent
{
    /// <summary>
    /// Ce qu'ont en commun les boss de fin d'étage (docs/antre.md) : le loup-garou (sous-sol 1 d'un
    /// sous-biome), le golem élémentaire (2) et le Slayer (3). Ils dorment dans l'antre posée par le
    /// jeu, se réveillent quand le joueur entre ou les voit, passent la musique en mode boss, ont
    /// leur barre de vie au HUD (<see cref="Current"/>, <see cref="NameKey"/>) et ouvrent l'escalier
    /// en mourant (<see cref="Spawner"/>).
    ///
    /// Règle commune : **toute attaque forte est annoncée un tour à l'avance** (pose, son, message,
    /// et souvent des **cases rouges** au sol, <see cref="MarkDanger"/>) ; le joueur a toujours une
    /// chance de s'en écarter.
    /// </summary>
    public abstract class Boss : Enemy
    {
        [Header("Boss")]
        [Tooltip("Il se réveille quand le joueur entre dans l'antre, ou le voit à moins de tant de cases (ligne droite, sans mur).")]
        [SerializeField, Range(1, 12)] protected int wakeRange = 5;
        [Tooltip("Distance de poursuite (en pas, murs contournés).")]
        [SerializeField, Range(1, 60)] protected int chaseRange = 40;
        [Tooltip("Sous-sol du sous-biome où il apparaît (1, 2 ou 3) : plus bas, il est renforcé.")]
        [SerializeField, Range(1, 3)] protected int nativeFloor = 1;
        [Tooltip("Rendus teintés quand il annonce une attaque (couleur d'accent) ou est touché (flash blanc).")]
        [SerializeField] protected Renderer[] tinted;
        [Tooltip("Ses cris et ses coups (piste Effets, en 3D). Vide : cherché sur le boss.")]
        [SerializeField] protected SoundEmitter sounds;
        [Tooltip("Matériau des cases rouges qui annoncent une attaque (couleur saturée : elle sort du papier).")]
        [SerializeField] Material dangerMaterial;

        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly int Glow = Shader.PropertyToID("_Glow");

        /// <summary>Le boss éveillé en cours de combat (barre de vie du HUD), null sinon.</summary>
        public static Boss Current { get; protected set; }

        /// <summary>Un boss hurle, rugit ou frappe le sol (position) : les flammes proches s'embrasent (<see cref="TorchFlicker"/>).</summary>
        public static event Action<Vector3> Howled;

        protected static void RaiseHowl(Vector3 position) => Howled?.Invoke(position);

        /// <summary>Le boss vient de se réveiller.</summary>
        public event Action<Boss> Woke;

        /// <summary>Cases de son antre (pour le réveil). Données par le Spawner.</summary>
        public HashSet<Vector2Int> Lair { get; set; }

        /// <summary>Code clé de son nom, sur sa barre de vie (Loc).</summary>
        public abstract string NameKey { get; }
        /// <summary>Codes clés de ses messages de réveil et de défaite (Loc).</summary>
        public virtual string WakeKey => "message.boss_eveil";
        public virtual string DefeatKey => "message.boss_vaincu";
        /// <summary>Message quand le jeu pose son antre (mission remplie).</summary>
        public virtual string LairKey => "message.antre";
        /// <summary>Son cri qui monte des profondeurs quand son antre apparaît (entendu partout).</summary>
        public virtual AudioClip LairCry => SoundBank.Howl;
        /// <summary>Hauteur de sa tête (mètres) : les chiffres de dégâts s'affichent au-dessus.</summary>
        public virtual float HeadHeight => 2.6f;
        public virtual bool IsAwake => _woke;
        public override bool Threatens => IsActive && IsAwake;

        protected PlayerController Player { get; private set; }
        protected MusicDirector Music { get; private set; }
        protected bool Dying { get; set; }

        bool _woke;
        MaterialPropertyBlock _block;
        GameObject _stars;
        readonly List<GameObject> _marks = new List<GameObject>();

        protected override void Awake()
        {
            base.Awake();
            if (sounds == null)
                sounds = GetComponentInChildren<SoundEmitter>();
        }

        protected virtual void Start()
        {
            Player = FindAnyObjectByType<PlayerController>();
            Music = FindAnyObjectByType<MusicDirector>();
            // Repris éveillé d'une sauvegarde : la musique du boss reprend aussi.
            if (_woke && !Dying && Music != null)
                Music.BossMode = true;
        }

        // --- Sauvegarde de suspension (docs/sauvegarde.md) --------------------------------

        /// <summary>Sa 2ᵉ phase est commencée (louveteaux appelés, cœur en fusion, frénésie).</summary>
        public virtual bool InPhaseTwo => false;

        /// <summary>
        /// Reprise d'une sauvegarde, juste après son apparition : éveillé ou non, 2ᵉ phase ou non,
        /// sans cri ni message. Une attaque annoncée au moment de la sauvegarde est perdue : il
        /// reprend en garde.
        /// </summary>
        public void RestoreState(int health, bool awake, bool phaseTwo)
        {
            Health = Mathf.Clamp(health, 1, maxHealth);
            if (awake)
            {
                _woke = true;
                Current = this;
            }
            RestorePhase(awake, phaseTwo);
        }

        protected virtual void RestorePhase(bool awake, bool phaseTwo) { }

        protected virtual void OnDestroy()
        {
            if (Current == this)
                Current = null;
            ClearDanger();
        }

        /// <summary>
        /// Renforce le boss plus bas que son sous-sol d'origine (sous-biome suivant…) : +2 PV par
        /// étage de plus, +1 dégât tous les 2 étages (<see cref="ScaleDamage"/> pour ses autres coups).
        /// </summary>
        public override void ScaleForFloor(int floor)
        {
            var extra = Mathf.Max(0, floor - nativeFloor);
            maxHealth += extra * 2;
            damage += extra / 2;
            ScaleDamage(extra / 2);
            Health = maxHealth;
        }

        /// <summary>Ajoute `bonus` à ses autres coups (coup chargé, charge, onde de choc…).</summary>
        protected virtual void ScaleDamage(int bonus) { }

        /// <summary>Premier réveil : barre de vie, musique du boss, message. À appeler par le boss.</summary>
        protected void MarkAwake()
        {
            if (_woke)
                return;
            _woke = true;
            Current = this;
            if (Music != null)
                Music.BossMode = true;
            Woke?.Invoke(this);
            Player?.Notify(Loc.T(WakeKey));
        }

        /// <summary>À sa mort : la barre de vie et la musique du boss s'en vont, les cases rouges aussi.</summary>
        protected void MarkDead()
        {
            Dying = true;
            StopStars();
            ClearDanger();
            if (Current == this)
                Current = null;
            if (Music != null)
                Music.BossMode = false;
        }

        // --- Ce qu'il voit ---------------------------------------------------------------

        protected bool Adjacent(PlayerController player)
        {
            var dir = Array.IndexOf(Grid.Dirs, player.Cell - Cell);
            return dir >= 0 && Maze.CanStep(Cell, dir);
        }

        /// <summary>Le joueur est-il dans son antre, ou en vue à portée de réveil ?</summary>
        protected bool Notices(PlayerController player)
        {
            if (Lair != null && Lair.Contains(player.Cell))
                return true;
            return LineTo(player.Cell, wakeRange) >= 0;
        }

        /// <summary>
        /// Direction (indice de <see cref="Grid.Dirs"/>) d'une ligne droite dégagée jusqu'à `target`
        /// en au plus `range` cases (murs fins compris ; un autre objet bloquant coupe la ligne). -1 sinon.
        /// </summary>
        protected int LineTo(Vector2Int target, int range)
        {
            var delta = target - Cell;
            if ((delta.x != 0) == (delta.y != 0))
                return -1;
            var distance = Mathf.Abs(delta.x + delta.y);
            if (distance > range)
                return -1;
            var dir = Array.IndexOf(Grid.Dirs, new Vector2Int(Math.Sign(delta.x), Math.Sign(delta.y)));
            var c = Cell;
            for (var i = 0; i < distance; i++)
            {
                if (!Maze.CanStep(c, dir))
                    return -1;
                c += Grid.Dirs[dir];
                if (c != target && Blocked(c))
                    return -1;
            }
            return dir;
        }

        /// <summary>Un objet bloquant (autre que le joueur) occupe-t-il la case ?</summary>
        protected static bool Blocked(Vector2Int cell)
        {
            foreach (var e in GridEntity.All)
                if (e.IsActive && e.BlocksPlayer && e.Cell == cell)
                    return true;
            return false;
        }

        /// <summary>
        /// Cases à au plus `steps` pas de `from` (murs fins compris), sans `from` lui-même : la zone
        /// d'une onde de choc ou d'un moulinet. `diagonals` : les coins aussi (s'ils sont joignables
        /// en deux pas, sans traverser de mur).
        /// </summary>
        protected List<Vector2Int> Around(Vector2Int from, int steps, bool diagonals)
        {
            var dist = new Dictionary<Vector2Int, int> { [from] = 0 };
            var queue = new Queue<Vector2Int>();
            queue.Enqueue(from);
            while (queue.Count > 0)
            {
                var c = queue.Dequeue();
                if (dist[c] >= steps)
                    continue;
                for (var d = 0; d < Grid.Dirs.Length; d++)
                {
                    var n = c + Grid.Dirs[d];
                    if (!Maze.CanStep(c, d) || dist.ContainsKey(n))
                        continue;
                    dist[n] = dist[c] + 1;
                    queue.Enqueue(n);
                }
            }
            var cells = new List<Vector2Int>();
            foreach (var kv in dist)
                if (kv.Key != from)
                    cells.Add(kv.Key);
            if (diagonals && steps == 1)
            {
                // Les coins : joignables en deux pas (par l'un des deux côtés).
                foreach (var dx in new[] { -1, 1 })
                    foreach (var dy in new[] { -1, 1 })
                    {
                        var corner = from + new Vector2Int(dx, dy);
                        var viaX = from + new Vector2Int(dx, 0);
                        var viaY = from + new Vector2Int(0, dy);
                        var dX = Array.IndexOf(Grid.Dirs, new Vector2Int(dx, 0));
                        var dY = Array.IndexOf(Grid.Dirs, new Vector2Int(0, dy));
                        var ok = (Maze.CanStep(from, dX) && Maze.CanStep(viaX, dY)) || (Maze.CanStep(from, dY) && Maze.CanStep(viaY, dX));
                        if (ok && !cells.Contains(corner))
                            cells.Add(corner);
                    }
            }
            return cells;
        }

        // --- Cases rouges ----------------------------------------------------------------

        /// <summary>
        /// Annonce une attaque sur ces cases : un cadre rouge au sol sur chacune, jusqu'à
        /// <see cref="ClearDanger"/>. Le rouge saturé sort du papier dans le rendu gravure.
        /// </summary>
        protected void MarkDanger(IEnumerable<Vector2Int> cells)
        {
            ClearDanger();
            if (Maze == null)
                return;
            var size = Maze.CellSize * 0.86f;
            foreach (var cell in cells)
            {
                var mark = new GameObject($"Danger_{cell.x}_{cell.y}");
                mark.transform.position = Maze.CellToWorld(cell) + Vector3.up * 0.04f;
                // Quatre bandes (un cadre) et une croix au milieu : la case se lit de loin.
                const float band = 0.12f;
                Bar(mark.transform, new Vector3(0f, 0f, size * 0.5f), new Vector3(size, band));
                Bar(mark.transform, new Vector3(0f, 0f, -size * 0.5f), new Vector3(size, band));
                Bar(mark.transform, new Vector3(size * 0.5f, 0f, 0f), new Vector3(band, size));
                Bar(mark.transform, new Vector3(-size * 0.5f, 0f, 0f), new Vector3(band, size));
                Bar(mark.transform, Vector3.zero, new Vector3(size * 0.7f, band), 45f);
                Bar(mark.transform, Vector3.zero, new Vector3(size * 0.7f, band), -45f);
                _marks.Add(mark);
            }
        }

        void Bar(Transform parent, Vector3 position, Vector3 size, float yaw = 0f)
        {
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(quad.GetComponent<Collider>());
            quad.transform.SetParent(parent, false);
            quad.transform.localPosition = position;
            quad.transform.localRotation = Quaternion.Euler(90f, yaw, 0f);
            quad.transform.localScale = new Vector3(size.x, size.y, 1f);
            var r = quad.GetComponent<MeshRenderer>();
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            if (dangerMaterial != null)
                r.sharedMaterial = dangerMaterial;
        }

        /// <summary>Les cases rouges annoncées, vides si aucune (tests).</summary>
        public int DangerCount => _marks.Count;

        protected void ClearDanger()
        {
            foreach (var mark in _marks)
                if (mark != null)
                    Destroy(mark);
            _marks.Clear();
        }

        // --- Teinte et étoiles ------------------------------------------------------------

        /// <summary>Teinte (accent, flash blanc) et lueur des rendus. `reset` : retour aux couleurs du matériau.</summary>
        protected void SetTint(Color color, float glow, bool reset = false)
        {
            if (tinted == null)
                return;
            _block ??= new MaterialPropertyBlock();
            foreach (var r in tinted)
            {
                if (r == null)
                    continue;
                if (reset)
                {
                    r.SetPropertyBlock(null);
                    continue;
                }
                r.GetPropertyBlock(_block);
                _block.SetColor(BaseColor, color);
                _block.SetFloat(Glow, glow);
                r.SetPropertyBlock(_block);
            }
        }

        /// <summary>Des étoiles tournent au-dessus de sa tête (sonné).</summary>
        protected void ShowStars()
        {
            StopStars();
            _stars = Fx.Play(Fx.Get(l => l.stunned), transform.position + Vector3.up * (HeadHeight + 0.3f), Quaternion.identity, null, transform);
        }

        protected void StopStars()
        {
            if (_stars != null)
                Destroy(_stars);
            _stars = null;
        }

        /// <summary>Se tourne tout de suite vers une direction de grille.</summary>
        protected void Face(int dir) => transform.rotation = Quaternion.Euler(0f, Grid.Yaw(dir), 0f);

        /// <summary>Se tourne doucement vers le joueur (à appeler chaque image quand il est éveillé).</summary>
        protected void TurnTowardPlayer(float speed = 5f)
        {
            if (Player == null)
                return;
            var to = Player.transform.position - transform.position;
            to.y = 0f;
            if (to.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), Mathf.Min(1f, speed * Time.deltaTime));
        }

        /// <summary>Direction de grille (indice) la plus proche de `delta` (case visée − la sienne).</summary>
        protected static int DirToward(Vector2Int delta)
        {
            if (delta == Vector2Int.zero)
                return 0;
            var d = Mathf.Abs(delta.x) >= Mathf.Abs(delta.y) ? new Vector2Int(Math.Sign(delta.x), 0) : new Vector2Int(0, Math.Sign(delta.y));
            return Array.IndexOf(Grid.Dirs, d);
        }

        /// <summary>Petite pause d'animation (en temps du jeu).</summary>
        protected static IEnumerator Wait(float seconds) => Animate(seconds, _ => { });
    }
}
