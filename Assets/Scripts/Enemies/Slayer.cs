using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Deckscent
{
    /// <summary>
    /// Boss du sous-sol 3 d'un sous-biome : le Slayer (Synty POLYGON Fantasy Rivals),
    /// docs/monstres/slayer.md. Un bretteur **rapide** à la grande lame, qui varie ses coups ; tout
    /// ce qui fait mal est annoncé un tour à l'avance :
    /// - **Endormi** à genou, en méditation ; il se lève avec un cri quand le joueur entre dans
    ///   l'antre ou le voit.
    /// - **Taille** : à côté du joueur, tout de suite (<see cref="Enemy.Damage"/>).
    /// - **Moulinet** : il **arme** (buste tourné, cases rouges autour de lui), puis tourne sur
    ///   lui-même au tour suivant : tout ce qui est sur les cases rouges est touché.
    /// - **Bond** : joueur à 2 pas ou plus, il **se ramasse** (la case du joueur passe au rouge),
    ///   puis bondit dessus au tour suivant. Quitter la case suffit : il retombe dans le vide.
    /// - **Parade** : il se met **en garde haute** (message). Le frapper à ce moment, c'est se faire
    ///   parer et prendre une riposte : mieux vaut attendre un tour.
    /// - **Frénésie** (2ᵉ phase, à la moitié de ses PV) : un cri, il rougeoie ; il taille deux fois
    ///   de suite et son moulinet porte à deux pas.
    /// </summary>
    public class Slayer : Boss
    {
        enum State { Dormant, Awake, Winding, Crouched, Guard }
        enum Intent { None, Slash, Whirl, Leap, Guard }

        [Header("Coups")]
        [Tooltip("Dégâts du moulinet (avant la défense du joueur).")]
        [SerializeField, Range(0, 20)] int whirlDamage = 3;
        [Tooltip("Dégâts du bond, s'il retombe sur le joueur.")]
        [SerializeField, Range(0, 20)] int leapDamage = 4;
        [Tooltip("Dégâts de la riposte après une parade.")]
        [SerializeField, Range(0, 20)] int counterDamage = 3;
        [Tooltip("Portée du bond (en pas, murs contournés) : il bondit sur un joueur à 2 pas ou plus, jusqu'à cette distance.")]
        [SerializeField, Range(2, 6)] int leapRange = 4;

        [Header("Choix de l'attaque (poids)")]
        [Tooltip("Poids de la taille (à côté du joueur, sans annonce).")]
        [SerializeField, Min(0f)] float slashWeight = 3f;
        [Tooltip("Poids du moulinet (annoncé, cases rouges autour de lui).")]
        [SerializeField, Min(0f)] float whirlWeight = 2f;
        [Tooltip("Poids du bond (annoncé, la case du joueur en rouge).")]
        [SerializeField, Min(0f)] float leapWeight = 2f;
        [Tooltip("Poids de la parade (garde haute : le frapper, c'est prendre une riposte).")]
        [SerializeField, Min(0f)] float guardWeight = 1.5f;

        [Header("Animation")]
        [Tooltip("Les poses du modèle (SlayerRig).")]
        [SerializeField] SlayerRig rig;
        [Tooltip("Durée d'un pas (secondes) : vif.")]
        [SerializeField, Min(0.01f)] float moveTime = 0.22f;
        [Tooltip("Durée du bond (secondes).")]
        [SerializeField, Min(0.05f)] float leapTime = 0.45f;
        [Tooltip("Hauteur du bond (mètres).")]
        [SerializeField, Min(0f)] float leapHeight = 2.2f;
        [Tooltip("Couleur d'annonce et de frénésie (saturée : sort du papier).")]
        [SerializeField] Color furyColor = new Color(0.95f, 0.1f, 0.15f);
        [Tooltip("Lueur propre (Toon._Glow) quand il annonce un coup.")]
        [SerializeField, Range(0f, 1f)] float furyGlow = 0.55f;

        public override string NameKey => "boss.slayer";
        public override string WakeKey => "message.slayer_eveil";
        public override string DefeatKey => "message.slayer_vaincu";
        public override string LairKey => "message.antre_slayer";
        public override AudioClip LairCry => SoundBank.SlayerCry;
        public override float HeadHeight => 2.5f;
        public override bool IsAwake => _state != State.Dormant;
        /// <summary>Moulinet armé.</summary>
        public bool IsWinding => _state == State.Winding;
        /// <summary>Ramassé, prêt à bondir sur <see cref="LeapTarget"/>.</summary>
        public bool IsCrouched => _state == State.Crouched;
        /// <summary>En garde haute : le prochain coup est paré.</summary>
        public bool IsGuarding => _state == State.Guard;
        public bool IsFrenzied => _frenzy;
        public Vector2Int LeapTarget => _leapTarget;

        State _state = State.Dormant;
        Intent _intent;
        bool _frenzyPending, _frenzy;
        Vector2Int _leapTarget;
        readonly List<Vector2Int> _targets = new List<Vector2Int>();

        protected override void Awake()
        {
            base.Awake();
            if (rig == null)
                rig = GetComponentInChildren<SlayerRig>();
        }

        protected override void Start()
        {
            base.Start();
            rig?.SetPose(IsAwake ? SlayerRig.Pose.Garde : SlayerRig.Pose.Sommeil, 0.01f);
        }

        public override bool InPhaseTwo => _frenzy;

        protected override void RestorePhase(bool awake, bool phaseTwo)
        {
            _state = awake ? State.Awake : State.Dormant;
            _frenzy = phaseTwo;
            _frenzyPending = awake && !phaseTwo && Health <= MaxHealth / 2;
            ResetTint();
        }

        protected override void ScaleDamage(int bonus)
        {
            whirlDamage += bonus;
            leapDamage += bonus;
            counterDamage += bonus;
        }

        /// <summary>Change les poids du choix de l'attaque (tests, essais).</summary>
        public void SetAttackWeights(float slash, float whirl, float leap, float guard)
        {
            slashWeight = slash;
            whirlWeight = whirl;
            leapWeight = leap;
            guardWeight = guard;
        }

        void Update()
        {
            if (!Dying && (_state == State.Awake || _state == State.Guard))
                TurnTowardPlayer(8f);
        }

        Intent RollIntent(bool adjacent)
        {
            // Loin du joueur, ni taille ni parade : il avance ou bondit.
            var slash = adjacent ? slashWeight : 0f;
            var guard = adjacent ? guardWeight : 0f;
            var total = slash + whirlWeight + leapWeight + guard;
            if (total <= 0f)
                return adjacent ? Intent.Slash : Intent.None;
            var roll = UnityEngine.Random.value * total;
            if ((roll -= slash) < 0f)
                return Intent.Slash;
            if ((roll -= whirlWeight) < 0f)
                return Intent.Whirl;
            if ((roll -= leapWeight) < 0f)
                return Intent.Leap;
            return Intent.Guard;
        }

        List<Vector2Int> WhirlArea()
        {
            var cells = Around(Cell, 1, true);
            if (_frenzy)
                foreach (var c in Around(Cell, 2, false))
                    if (!cells.Contains(c))
                        cells.Add(c);
            return cells;
        }

        /// <summary>Le chemin du bond vers le joueur (2 pas ou plus, au plus `leapRange`), vide sinon.</summary>
        List<Vector2Int> LeapPath(PlayerController player)
        {
            var path = GridPath.Find(Maze, Cell, player.Cell, leapRange + 1);
            return path.Count >= 2 && path.Count <= leapRange ? path : new List<Vector2Int>();
        }

        public override Vector2Int? PlanMove(PlayerController player, ISet<Vector2Int> occupied)
        {
            if (Dying || _state != State.Awake || _frenzyPending || Maze == null || Adjacent(player))
                return null;
            _intent = RollIntent(false);
            if (_intent == Intent.Leap && LeapPath(player).Count > 0)
                return null; // il se ramasse au lieu d'avancer
            if (_intent == Intent.Whirl && WhirlArea().Contains(player.Cell))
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
            sounds?.Play(SoundBank.RandomStep(), 0.7f);
            yield return Animate(moveTime, t => transform.position = Vector3.Lerp(start, end, Smooth(t)));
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
                case State.Winding:
                    yield return Whirl(player);
                    yield break;
                case State.Crouched:
                    yield return Leap(player);
                    yield break;
                case State.Guard:
                    // Personne ne l'a frappé : il baisse sa garde (le joueur a gagné un tour).
                    _state = State.Awake;
                    rig?.SetPose(SlayerRig.Pose.Garde, 0.25f);
                    ResetTint();
                    yield break;
            }
            if (_frenzyPending)
            {
                yield return Frenzy();
                yield break;
            }
            var adjacent = Adjacent(player);
            var intent = _intent;
            _intent = Intent.None;
            if (adjacent || intent == Intent.None)
                intent = RollIntent(adjacent);
            switch (intent)
            {
                case Intent.Slash when adjacent:
                    yield return Slash(player);
                    if (_frenzy && !Dying && Adjacent(player))
                        yield return Slash(player);
                    break;
                case Intent.Guard when adjacent:
                    yield return Guard();
                    break;
                case Intent.Whirl when WhirlArea().Contains(player.Cell):
                    yield return Wind();
                    break;
                case Intent.Leap:
                    var path = LeapPath(player);
                    if (path.Count > 0)
                        yield return Crouch(player);
                    else if (adjacent)
                        yield return Slash(player);
                    break;
                default:
                    if (adjacent)
                        yield return Slash(player);
                    break;
            }
        }

        IEnumerator Wake()
        {
            _state = State.Awake;
            MarkAwake();
            yield return Cry(1.1f);
        }

        IEnumerator Cry(float duration)
        {
            rig?.SetPose(SlayerRig.Pose.Cri, 0.35f);
            sounds?.Play(SoundBank.SlayerCry, 1f);
            RaiseHowl(transform.position);
            yield return Wait(duration);
            rig?.SetPose(SlayerRig.Pose.Garde, 0.35f);
        }

        IEnumerator Frenzy()
        {
            _frenzyPending = false;
            _frenzy = true;
            Player?.Notify(Loc.T("message.slayer_frenesie"));
            SetTint(furyColor, furyGlow * 0.4f);
            yield return Cry(0.9f);
        }

        IEnumerator Slash(PlayerController player)
        {
            var dir = player.Cell - Cell;
            Face(Array.IndexOf(Grid.Dirs, dir));
            var start = transform.position;
            var end = start + WorldDir(dir) * 0.7f;
            rig?.SetPose(SlayerRig.Pose.Estoc, 0.08f);
            sounds?.Play(SoundBank.BladeSwish, 0.9f);
            yield return Animate(0.1f, t => transform.position = Vector3.Lerp(start, end, t));
            if (IsActive && player.Cell == Cell + dir)
                player.TakeDamage(damage);
            yield return Animate(0.2f, t => transform.position = Vector3.Lerp(end, start, Smooth(t)));
            rig?.SetPose(SlayerRig.Pose.Garde, 0.2f);
        }

        /// <summary>Annonce le moulinet : buste tourné, lame en arrière, cases rouges.</summary>
        IEnumerator Wind()
        {
            _state = State.Winding;
            _targets.Clear();
            _targets.AddRange(WhirlArea());
            MarkDanger(_targets);
            rig?.SetPose(SlayerRig.Pose.Armer, 0.3f);
            SetTint(furyColor, furyGlow);
            sounds?.Play(SoundBank.Growl, 0.5f);
            Player?.Notify(Loc.T("message.slayer_moulinet"));
            yield return Wait(0.35f);
        }

        IEnumerator Whirl(PlayerController player)
        {
            _state = State.Awake;
            rig?.SetPose(SlayerRig.Pose.Moulinet, 0.08f);
            sounds?.Play(SoundBank.BladeSwish, 1f);
            var from = transform.rotation;
            var hit = false;
            yield return Animate(0.5f, t =>
            {
                transform.rotation = from * Quaternion.Euler(0f, 360f * Smooth(t), 0f);
                if (!hit && t > 0.4f)
                {
                    hit = true;
                    sounds?.Play(SoundBank.BladeSwish, 0.7f);
                }
            });
            transform.rotation = from;
            if (IsActive && _targets.Contains(player.Cell))
                player.TakeDamage(whirlDamage);
            _targets.Clear();
            ClearDanger();
            ResetTint();
            yield return Wait(0.15f);
            rig?.SetPose(SlayerRig.Pose.Garde, 0.3f);
        }

        /// <summary>Annonce le bond : il se ramasse, la case du joueur passe au rouge.</summary>
        IEnumerator Crouch(PlayerController player)
        {
            _state = State.Crouched;
            _leapTarget = player.Cell;
            Face(DirToward(player.Cell - Cell));
            MarkDanger(new[] { _leapTarget });
            rig?.SetPose(SlayerRig.Pose.Ramasse, 0.3f);
            SetTint(furyColor, furyGlow);
            sounds?.Play(SoundBank.Growl, 0.45f);
            Player?.Notify(Loc.T("message.slayer_bond"));
            yield return Wait(0.35f);
        }

        /// <summary>Bondit sur la case marquée : le joueur y est encore, il prend le coup et le Slayer retombe juste devant ; sinon il atterrit dessus.</summary>
        IEnumerator Leap(PlayerController player)
        {
            _state = State.Awake;
            var target = _leapTarget;
            var hit = player.Cell == target;
            var path = GridPath.Find(Maze, Cell, target, leapRange + 3);
            var landing = Cell;
            if (!hit && !Blocked(target) && path.Count > 0 && path[path.Count - 1] == target)
                landing = target;
            else if (path.Count >= 2)
                landing = path[path.Count - 2];
            if (landing != Cell && (Blocked(landing) || landing == player.Cell))
                landing = Cell;
            var start = transform.position;
            var end = Maze.CellToWorld(landing);
            var aim = Maze.CellToWorld(target) - start;
            aim.y = 0f;
            if (aim.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(aim);
            Cell = landing;
            rig?.SetPose(SlayerRig.Pose.Bond, 0.12f);
            sounds?.Play(SoundBank.BladeSwish, 0.8f);
            yield return Animate(leapTime, t =>
            {
                transform.position = Vector3.Lerp(start, end, t) + Vector3.up * Mathf.Sin(t * Mathf.PI) * leapHeight;
                if (t > 0.6f && rig != null && rig.Current == SlayerRig.Pose.Bond)
                    rig.SetPose(SlayerRig.Pose.Abattre, 0.1f);
            });
            transform.position = end;
            sounds?.Play(SoundBank.GolemSlam, 0.55f);
            Fx.Play(Fx.Get(l => l.bigDust), Maze.CellToWorld(target));
            if (IsActive && hit && player.Cell == target)
                player.TakeDamage(leapDamage);
            ClearDanger();
            ResetTint();
            yield return Wait(0.35f);
            rig?.SetPose(SlayerRig.Pose.Garde, 0.3f);
        }

        IEnumerator Guard()
        {
            _state = State.Guard;
            rig?.SetPose(SlayerRig.Pose.Parade, 0.2f);
            sounds?.Play(SoundBank.Clang, 0.35f);
            Player?.Notify(Loc.T("message.slayer_garde"));
            yield return Wait(0.3f);
        }

        /// <summary>En garde haute, le coup est paré (aucun dégât) et il riposte aussitôt.</summary>
        protected override bool Parries(int amount)
        {
            if (_state != State.Guard || Dying)
                return false;
            _state = State.Awake;
            sounds?.Play(SoundBank.Clang, 1f);
            Player?.Notify(Loc.T("message.slayer_pare"));
            if (isActiveAndEnabled)
                StartCoroutine(Riposte());
            return true;
        }

        IEnumerator Riposte()
        {
            SetTint(Color.white, 0.9f);
            yield return Wait(0.12f);
            ResetTint();
            var player = Player;
            if (player == null || Dying)
                yield break;
            var dir = player.Cell - Cell;
            if (Array.IndexOf(Grid.Dirs, dir) < 0)
                yield break;
            var start = transform.position;
            var end = start + WorldDir(dir) * 0.7f;
            rig?.SetPose(SlayerRig.Pose.Estoc, 0.06f);
            sounds?.Play(SoundBank.BladeSwish, 1f);
            yield return Animate(0.08f, t => transform.position = Vector3.Lerp(start, end, t));
            if (IsActive)
                player.TakeDamage(counterDamage);
            yield return Animate(0.2f, t => transform.position = Vector3.Lerp(end, start, Smooth(t)));
            rig?.SetPose(SlayerRig.Pose.Garde, 0.2f);
        }

        void ResetTint()
        {
            if (_frenzy)
                SetTint(furyColor, furyGlow * 0.4f);
            else
                SetTint(Color.white, 0f, true);
        }

        protected override void OnHurt()
        {
            if (_state != State.Dormant && !_frenzy && Health <= MaxHealth / 2)
                _frenzyPending = true;
            if (isActiveAndEnabled)
                StartCoroutine(Flinch());
        }

        IEnumerator Flinch()
        {
            SetTint(Color.white, 0.8f);
            if (_state == State.Awake)
                rig?.SetPose(SlayerRig.Pose.Touche, 0.06f);
            yield return new WaitForSeconds(0.15f);
            if (Dying)
                yield break;
            if (_state == State.Winding || _state == State.Crouched)
                SetTint(furyColor, furyGlow);
            else
                ResetTint();
            if (_state == State.Awake)
                rig?.SetPose(SlayerRig.Pose.Garde, 0.2f);
        }

        protected override void OnDeath()
        {
            MarkDead();
            SetTint(Color.white, 0f, true);
            rig?.SetPose(SlayerRig.Pose.Mort, 0.25f);
            sounds?.Play(SoundBank.SlayerCry, 0.5f);
            StartCoroutine(Fall());
        }

        /// <summary>Il tombe à genoux, bascule sur le côté, puis s'efface.</summary>
        IEnumerator Fall()
        {
            var from = transform.rotation;
            var to = from * Quaternion.Euler(0f, 0f, 80f);
            var start = transform.position;
            yield return Animate(0.7f, t =>
            {
                transform.rotation = Quaternion.Slerp(from, to, t * t);
                transform.position = start + Vector3.down * 0.3f * t;
            });
            sounds?.Play(SoundBank.Clang, 0.6f);
            Fx.Play(Fx.Get(l => l.puff), transform.position);
            yield return new WaitForSeconds(1.2f);
            var low = transform.position;
            yield return Animate(1f, t => transform.position = low + Vector3.down * 1.2f * t);
            Destroy(gameObject);
        }
    }
}
