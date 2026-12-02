using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Deckscent
{
    /// <summary>
    /// Boss du sous-sol 2 d'un sous-biome : le golem élémentaire (Synty POLYGON Fantasy Rivals),
    /// docs/monstres/golem.md. Un colosse de pierre **lent** qui frappe par **zones** ; tout ce qui
    /// fait mal est annoncé un tour à l'avance, avec des **cases rouges** au sol :
    /// - **Endormi** à genoux comme une statue ; il se lève en rugissant quand le joueur entre dans
    ///   l'antre ou le voit.
    /// - **Lent** : il n'avance qu'un tour sur deux (2ᵉ phase : à chaque tour).
    /// - **Coup de poing** : à côté du joueur, tout de suite (<see cref="Enemy.Damage"/>).
    /// - **Onde de choc** : il **lève les poings** (cases rouges autour de lui), puis les abat au
    ///   tour suivant : tout ce qui est sur les cases rouges est touché. S'écarter de deux cases.
    /// - **Jet de rocher** : joueur aligné à 2 cases ou plus, ligne dégagée : il **soulève un rocher**
    ///   (la ligne passe au rouge), puis le jette au tour suivant tout droit ; le rocher éclate sur
    ///   le premier obstacle. Se décaler de la ligne suffit.
    /// - **Cœur en fusion** (2ᵉ phase, à la moitié de ses PV) : il rugit, rougeoie, avance à chaque
    ///   tour, et son onde de choc s'élargit (deux pas autour de lui).
    /// </summary>
    public class ElementalGolem : Boss
    {
        enum State { Dormant, Awake, Raised, Holding }
        enum Intent { None, Punch, Slam, Rock }

        [Header("Coups")]
        [Tooltip("Dégâts de l'onde de choc (avant la défense du joueur).")]
        [SerializeField, Range(0, 20)] int slamDamage = 3;
        [Tooltip("Dégâts du rocher jeté.")]
        [SerializeField, Range(0, 20)] int rockDamage = 3;
        [Tooltip("Portée du jet de rocher (cases). Il ne jette qu'à partir de 2 cases.")]
        [SerializeField, Range(2, 10)] int rockRange = 6;

        [Header("Choix de l'attaque (poids)")]
        [Tooltip("Poids du coup de poing (à côté du joueur, sans annonce).")]
        [SerializeField, Min(0f)] float punchWeight = 2f;
        [Tooltip("Poids de l'onde de choc (annoncée, cases rouges autour de lui).")]
        [SerializeField, Min(0f)] float slamWeight = 3f;
        [Tooltip("Poids du jet de rocher (annoncé, joueur aligné).")]
        [SerializeField, Min(0f)] float rockWeight = 2f;

        [Header("Animation")]
        [Tooltip("Les poses du modèle (GolemRig).")]
        [SerializeField] GolemRig rig;
        [Tooltip("Le rocher qu'il tient au-dessus de sa tête avant de le jeter (caché le reste du temps).")]
        [SerializeField] Transform heldRock;
        [Tooltip("Sa massue, dans la main droite : il la lâche (cachée) quand il soulève un rocher, la reprend après le jet.")]
        [SerializeField] Transform weapon;
        [Tooltip("Durée d'un pas (secondes) : lourd et lent.")]
        [SerializeField, Min(0.01f)] float moveTime = 0.55f;
        [Tooltip("Vitesse du rocher jeté (cases par seconde).")]
        [SerializeField, Min(1f)] float rockSpeed = 14f;
        [Tooltip("Couleur de la fusion : quand il annonce un coup et en 2ᵉ phase (saturée : sort du papier).")]
        [SerializeField] Color moltenColor = new Color(1f, 0.42f, 0.05f);
        [Tooltip("Lueur propre (Toon._Glow) quand il annonce un coup.")]
        [SerializeField, Range(0f, 1f)] float moltenGlow = 0.6f;

        public override string NameKey => "boss.golem";
        public override string WakeKey => "message.golem_eveil";
        public override string DefeatKey => "message.golem_vaincu";
        public override string LairKey => "message.antre_golem";
        public override AudioClip LairCry => SoundBank.GolemRoar;
        public override float HeadHeight => 2.9f;
        public override bool IsAwake => _state != State.Dormant;
        /// <summary>Onde de choc annoncée (poings levés).</summary>
        public bool IsRaised => _state == State.Raised;
        /// <summary>Rocher soulevé, prêt à partir.</summary>
        public bool IsHolding => _state == State.Holding;
        public bool IsMolten => _molten;

        State _state = State.Dormant;
        Intent _intent;
        bool _moltenPending, _molten;
        int _tick, _throwDir = -1;
        readonly List<Vector2Int> _targets = new List<Vector2Int>();

        protected override void Awake()
        {
            base.Awake();
            if (rig == null)
                rig = GetComponentInChildren<GolemRig>();
            if (heldRock != null)
                heldRock.gameObject.SetActive(false);
        }

        protected override void Start()
        {
            base.Start();
            rig?.SetPose(IsAwake ? GolemRig.Pose.Garde : GolemRig.Pose.Sommeil, 0.01f);
        }

        public override bool InPhaseTwo => _molten;

        protected override void RestorePhase(bool awake, bool phaseTwo)
        {
            _state = awake ? State.Awake : State.Dormant;
            _molten = phaseTwo;
            _moltenPending = awake && !phaseTwo && Health <= MaxHealth / 2;
            ResetTint();
        }

        protected override void ScaleDamage(int bonus)
        {
            slamDamage += bonus;
            rockDamage += bonus;
        }

        /// <summary>Change les poids du choix de l'attaque (tests, essais).</summary>
        public void SetAttackWeights(float punch, float slam, float rock)
        {
            punchWeight = punch;
            slamWeight = slam;
            rockWeight = rock;
        }

        void Update()
        {
            if (!Dying && _state != State.Dormant && _state != State.Holding)
                TurnTowardPlayer(3f);
        }

        Intent RollIntent()
        {
            var total = punchWeight + slamWeight + rockWeight;
            if (total <= 0f)
                return Intent.Punch;
            var roll = UnityEngine.Random.value * total;
            if (roll < punchWeight)
                return Intent.Punch;
            return roll < punchWeight + slamWeight ? Intent.Slam : Intent.Rock;
        }

        /// <summary>Cases de l'onde de choc autour de `from` : les 8 voisines, deux pas en 2ᵉ phase.</summary>
        List<Vector2Int> SlamArea(Vector2Int from)
        {
            var cells = Around(from, 1, true);
            if (_molten)
                foreach (var c in Around(from, 2, false))
                    if (!cells.Contains(c))
                        cells.Add(c);
            return cells;
        }

        int RockLine(PlayerController player)
        {
            var delta = player.Cell - Cell;
            return Mathf.Abs(delta.x) + Mathf.Abs(delta.y) >= 2 ? LineTo(player.Cell, rockRange) : -1;
        }

        public override Vector2Int? PlanMove(PlayerController player, ISet<Vector2Int> occupied)
        {
            if (Dying || _state != State.Awake || _moltenPending || Maze == null || Adjacent(player))
                return null;
            _intent = RollIntent();
            if (_intent == Intent.Rock && RockLine(player) >= 0)
                return null; // il soulève un rocher au lieu d'avancer
            if (_intent == Intent.Slam && SlamArea(Cell).Contains(player.Cell))
                return null;
            // Lent : un tour sur deux, il reprend son souffle (en fusion, il avance à chaque tour).
            if (!_molten && _tick++ % 2 == 1)
                return null;
            var path = GridPath.Find(Maze, Cell, player.Cell, chaseRange, occupied);
            if (path.Count < 2)
                path = GridPath.Find(Maze, Cell, player.Cell, chaseRange);
            return path.Count >= 2 && !occupied.Contains(path[0]) ? path[0] : (Vector2Int?)null;
        }

        public override IEnumerator Move(Vector2Int cell)
        {
            Cell = cell;
            var start = transform.position;
            var end = Maze.CellToWorld(cell);
            sounds?.Play(SoundBank.RandomStep(), 1f);
            yield return Animate(moveTime, t => transform.position = Vector3.Lerp(start, end, Smooth(t)));
            // Un pas lourd : la poussière se soulève.
            Fx.Play(Fx.Get(l => l.puff), end);
        }

        public override IEnumerator TakeTurn(PlayerController player)
        {
            if (Dying || Maze == null)
                yield break;
            switch (_state)
            {
                case State.Dormant:
                    if (Notices(player))
                        yield return Wake();
                    yield break;
                case State.Raised:
                    yield return Slam(player);
                    yield break;
                case State.Holding:
                    yield return Throw(player);
                    yield break;
            }
            var intent = _intent != Intent.None ? _intent : RollIntent();
            _intent = Intent.None;
            if (_moltenPending)
            {
                yield return Meltdown();
                yield break;
            }
            if (Adjacent(player))
            {
                if (intent == Intent.Punch)
                    yield return Punch(player);
                else
                    yield return Raise(); // le rocher ne se jette pas à bout portant : l'onde de choc à la place
                yield break;
            }
            if (intent == Intent.Rock)
            {
                var dir = RockLine(player);
                if (dir >= 0)
                    yield return Lift(dir);
            }
            else if (intent == Intent.Slam && SlamArea(Cell).Contains(player.Cell))
                yield return Raise();
        }

        IEnumerator Wake()
        {
            _state = State.Awake;
            MarkAwake();
            yield return Roar(1.3f);
        }

        IEnumerator Roar(float duration)
        {
            rig?.SetPose(GolemRig.Pose.Rugir, 0.5f);
            sounds?.Play(SoundBank.GolemRoar, 1f);
            Fx.Play(Fx.Get(l => l.bigDust), transform.position);
            yield return Wait(duration);
            rig?.SetPose(GolemRig.Pose.Garde, 0.5f);
        }

        IEnumerator Meltdown()
        {
            _moltenPending = false;
            _molten = true;
            Player?.Notify(Loc.T("message.golem_fusion"));
            SetTint(moltenColor, moltenGlow * 0.5f);
            yield return Roar(1.1f);
        }

        IEnumerator Punch(PlayerController player)
        {
            var dir = player.Cell - Cell;
            Face(Array.IndexOf(Grid.Dirs, dir));
            var start = transform.position;
            var end = start + WorldDir(dir) * 0.6f;
            rig?.SetPose(GolemRig.Pose.Frapper, 0.15f);
            sounds?.Play(SoundBank.RockThrow, 0.8f);
            yield return Animate(0.18f, t => transform.position = Vector3.Lerp(start, end, t));
            if (IsActive && player.Cell == Cell + dir)
                player.TakeDamage(damage);
            yield return Animate(0.3f, t => transform.position = Vector3.Lerp(end, start, Smooth(t)));
            rig?.SetPose(GolemRig.Pose.Garde, 0.35f);
        }

        /// <summary>Annonce l'onde de choc : poings levés, cases rouges, grondement.</summary>
        IEnumerator Raise()
        {
            _state = State.Raised;
            _targets.Clear();
            _targets.AddRange(SlamArea(Cell));
            MarkDanger(_targets);
            rig?.SetPose(GolemRig.Pose.LeverPoings, 0.35f);
            SetTint(moltenColor, moltenGlow);
            sounds?.Play(SoundBank.Stairs, 0.8f);
            Player?.Notify(Loc.T("message.golem_poings"));
            yield return Wait(0.4f);
        }

        IEnumerator Slam(PlayerController player)
        {
            _state = State.Awake;
            rig?.SetPose(GolemRig.Pose.Abattre, 0.1f);
            yield return Wait(0.12f);
            sounds?.Play(SoundBank.GolemSlam, 1f);
            Fx.Play(Fx.Get(l => l.bigDust), transform.position);
            foreach (var c in _targets)
                if (UnityEngine.Random.value < 0.5f)
                    Fx.Play(Fx.Get(l => l.puff), Maze.CellToWorld(c));
            RaiseHowl(transform.position);
            if (IsActive && _targets.Contains(player.Cell))
                player.TakeDamage(slamDamage);
            _targets.Clear();
            ClearDanger();
            ResetTint();
            yield return Wait(0.5f);
            rig?.SetPose(GolemRig.Pose.Garde, 0.5f);
        }

        /// <summary>Annonce le jet : un rocher au-dessus de la tête, la ligne visée en rouge.</summary>
        IEnumerator Lift(int dir)
        {
            _state = State.Holding;
            _throwDir = dir;
            Face(dir);
            _targets.Clear();
            var c = Cell;
            for (var i = 0; i < rockRange + 4 && Maze.CanStep(c, dir); i++)
            {
                c += Grid.Dirs[dir];
                _targets.Add(c);
                if (Blocked(c))
                    break;
            }
            MarkDanger(_targets);
            rig?.SetPose(GolemRig.Pose.Soulever, 0.4f);
            if (heldRock != null)
                heldRock.gameObject.SetActive(true);
            ShowWeapon(false);
            SetTint(moltenColor, moltenGlow);
            sounds?.Play(SoundBank.Stairs, 0.7f);
            Player?.Notify(Loc.T("message.golem_rocher"));
            yield return Wait(0.45f);
        }

        /// <summary>Jette le rocher tout droit : il touche le joueur s'il est resté sur la ligne, sinon éclate au premier obstacle.</summary>
        IEnumerator Throw(PlayerController player)
        {
            _state = State.Awake;
            var dir = _throwDir;
            _throwDir = -1;
            rig?.SetPose(GolemRig.Pose.Jeter, 0.1f);
            sounds?.Play(SoundBank.RockThrow, 1f);
            // Le rocher part de ses mains : une copie vole, celle des mains disparaît.
            var from = heldRock != null ? heldRock.position : transform.position + Vector3.up * 2.5f;
            GameObject flying = null;
            if (heldRock != null)
            {
                flying = Instantiate(heldRock.gameObject, from, heldRock.rotation);
                heldRock.gameObject.SetActive(false);
            }
            // Jusqu'où : le joueur s'il est sur la ligne, sinon le dernier pas libre.
            var c = Cell;
            var hit = false;
            for (var i = 0; i < rockRange + 4 && Maze.CanStep(c, dir); i++)
            {
                var next = c + Grid.Dirs[dir];
                c = next;
                if (next == player.Cell)
                {
                    hit = true;
                    break;
                }
                if (Blocked(next))
                    break;
            }
            var to = Maze.CellToWorld(c) + Vector3.up * 1.1f;
            var distance = Vector3.Distance(from, to);
            if (flying != null)
                yield return Animate(Mathf.Max(0.08f, distance / (rockSpeed * Maze.CellSize)), t =>
                {
                    flying.transform.position = Vector3.Lerp(from, to, t) + Vector3.up * Mathf.Sin(t * Mathf.PI) * 0.6f;
                    flying.transform.Rotate(400f * Time.deltaTime, 0f, 0f, Space.Self);
                });
            if (flying != null)
                Destroy(flying);
            sounds?.Play(SoundBank.Shatter, 1f);
            Fx.Play(Fx.Get(l => l.bigDust), to - Vector3.up * 1.1f);
            if (IsActive && hit && player.Cell == c)
                player.TakeDamage(rockDamage);
            _targets.Clear();
            ClearDanger();
            ResetTint();
            yield return Wait(0.3f);
            ShowWeapon(true);
            rig?.SetPose(GolemRig.Pose.Garde, 0.45f);
        }

        /// <summary>La massue : rangée pendant qu'il tient le rocher à deux mains.</summary>
        void ShowWeapon(bool show)
        {
            if (weapon != null)
                weapon.gameObject.SetActive(show);
        }

        void ResetTint()
        {
            if (_molten)
                SetTint(moltenColor, moltenGlow * 0.5f);
            else
                SetTint(Color.white, 0f, true);
        }

        protected override void OnHurt()
        {
            if (_state != State.Dormant && !_molten && Health <= MaxHealth / 2)
                _moltenPending = true;
            if (isActiveAndEnabled)
                StartCoroutine(Flinch());
        }

        IEnumerator Flinch()
        {
            var keep = rig != null ? rig.Current : GolemRig.Pose.Garde;
            SetTint(Color.white, 0.8f);
            // Un colosse ne recule presque pas : un simple tressaillement, sauf en pleine annonce.
            if (_state == State.Awake)
                rig?.SetPose(GolemRig.Pose.Touche, 0.08f);
            yield return new WaitForSeconds(0.15f);
            if (Dying)
                yield break;
            if (_state == State.Raised || _state == State.Holding)
                SetTint(moltenColor, moltenGlow);
            else
                ResetTint();
            if (_state == State.Awake)
                rig?.SetPose(keep == GolemRig.Pose.Touche ? GolemRig.Pose.Garde : keep, 0.25f);
        }

        protected override void OnDeath()
        {
            MarkDead();
            if (heldRock != null)
                heldRock.gameObject.SetActive(false);
            SetTint(Color.white, 0f, true);
            rig?.SetPose(GolemRig.Pose.Mort, 0.3f);
            sounds?.Play(SoundBank.GolemRoar, 0.6f);
            StartCoroutine(Crumble());
        }

        /// <summary>Il bascule en avant, s'écrase dans un nuage de poussière et s'enfonce en éboulis.</summary>
        IEnumerator Crumble()
        {
            var from = transform.rotation;
            var to = from * Quaternion.Euler(70f, 0f, 0f);
            yield return Animate(0.8f, t => transform.rotation = Quaternion.Slerp(from, to, t * t));
            sounds?.Play(SoundBank.GolemSlam, 0.8f);
            Fx.Play(Fx.Get(l => l.bigDust), transform.position + transform.forward * 1.2f);
            yield return new WaitForSeconds(0.6f);
            sounds?.Play(SoundBank.Shatter, 0.8f);
            var start = transform.position;
            yield return Animate(1.2f, t => transform.position = start + Vector3.down * 1.6f * t);
            Destroy(gameObject);
        }
    }
}
