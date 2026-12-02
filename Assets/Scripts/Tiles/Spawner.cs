using System.Collections.Generic;
using UnityEngine;

namespace Deckscent
{
    /// <summary>
    /// Fait apparaître le contenu des tuiles posées, tel que la carte l'annonçait
    /// (<see cref="TileCard.Content"/>, tiré par la pioche) : un élément au plus pour un couloir,
    /// plusieurs pour une salle (<see cref="TileCard.SpawnList"/>). Éléments : slime (« monstre »),
    /// dalle à pics (« piege »), coffre (« tresor »), loup-garou (« boss », dans l'antre posée par le
    /// jeu, avec son décor : <see cref="LairDecor.Layout"/>). Les tuiles du départ et les cartes
    /// « vide » restent vides. Les ennemis sont renforcés selon l'étage (<see cref="Enemy.ScaleForFloor"/>).
    ///
    /// Le boss vaincu laisse l'**escalier** (<see cref="Stairs"/>) ; ses louveteaux fuient. Une tuile
    /// remplacée par l'antre perd son contenu.
    ///
    /// Chaque élément est une instance de son prefab, enfant de cet objet. Le placement dans la
    /// tuile (quelle case de sol), la sorte de slime et le décalage des dalles sont tirés avec un
    /// générateur à part : le tirage des cartes n'en dépend pas.
    ///
    /// Chaque élément est rattaché à sa tuile (<see cref="TileContents"/>) : la tuile est
    /// nettoyée quand tous ses monstres sont morts et ses coffres ouverts (<see cref="TileCleared"/>,
    /// pour la mission de l'étage). Les dalles n'en font pas partie : les franchir est un objectif
    /// à part, il serait pénible de devoir passer sur toutes.
    ///
    /// En jeu seulement. Aucun ennemi ni piège n'est posé à la main dans la scène de jeu.
    /// </summary>
    public class Spawner : MonoBehaviour
    {
        [Tooltip("Le donjon dont on suit les poses. Vide : cherché dans la scène.")]
        [SerializeField] Dungeon dungeon;

        [Header("Prefabs")]
        [Tooltip("« monstre » : un slime (vert, rouge ou bleu, à chances égales).")]
        [SerializeField] Slime slimePrefab;
        [Tooltip("« piege » : une dalle à pics.")]
        [SerializeField] SpikeTrap spikeTrapPrefab;
        [Tooltip("« tresor » : un coffre.")]
        [SerializeField] Chest chestPrefab;
        [Tooltip("Boss du sous-sol 1 de chaque sous-biome : le loup-garou, dans son antre.")]
        [SerializeField] Werewolf werewolfPrefab;
        [Tooltip("Boss du sous-sol 2 : le golem élémentaire.")]
        [SerializeField] ElementalGolem golemPrefab;
        [Tooltip("Boss du sous-sol 3 : le Slayer.")]
        [SerializeField] Slayer slayerPrefab;
        [Tooltip("Louveteau appelé par le loup-garou à la moitié de ses PV.")]
        [SerializeField] WolfCub cubPrefab;
        [Tooltip("L'escalier vers l'étage suivant, laissé par le boss vaincu.")]
        [SerializeField] Stairs stairsPrefab;

        [Tooltip("Mimique : un monstre qui se fait passer pour un coffre.")]
        [SerializeField] Mimic mimicPrefab;
        [Tooltip("Chance qu'un coffre de salle soit une mimique.")]
        [SerializeField, Range(0f, 1f)] float mimicChance = 0.15f;
        [Tooltip("« sanctuaire » : une fontaine qui soigne, dans un couloir.")]
        [SerializeField] Shrine shrinePrefab;

        [Header("Décor d'ambiance (salles et couloirs, voir Ambience)")]
        [Tooltip("Décoché : pas de décor d'ambiance (tests, essais).")]
        [SerializeField] bool ambience = true;
        [Tooltip("Vase à briser (coins des salles).")]
        [SerializeField] Breakable vasePrefab;
        [Tooltip("Caisse à briser (coins des salles).")]
        [SerializeField] Breakable caissePrefab;
        [Tooltip("Statue (coins des salles, bloque).")]
        [SerializeField] LairDecor statuePrefab;
        [Tooltip("Bougies au pied d'un mur (de passage).")]
        [SerializeField] LairDecor bougiesPrefab;
        [Tooltip("Crâne au pied d'un mur (de passage).")]
        [SerializeField] LairDecor cranePrefab;
        [Tooltip("Quelques os au pied d'un mur (de passage).")]
        [SerializeField] LairDecor osPetitsPrefab;

        [Header("Décor de l'antre")]
        [Tooltip("Brasero (coins de l'antre, avec sa lumière).")]
        [SerializeField] LairDecor braseroPrefab;
        [Tooltip("Trône du loup-garou (contre le mur le plus loin des portes).")]
        [SerializeField] LairDecor tronePrefab;
        [Tooltip("Cage de torture (le long des murs des grandes antres).")]
        [SerializeField] LairDecor cagePrefab;
        [Tooltip("Tas d'os (le long des murs des grandes antres).")]
        [SerializeField] LairDecor osPrefab;
        [Tooltip("Ossements épars au sol (décor de passage, ne bloque pas).")]
        [SerializeField] LairDecor ossementsPrefab;
        [Tooltip("Chaînes qui pendent du plafond (décor de passage, ne bloque pas).")]
        [SerializeField] LairDecor chainesPrefab;

        [Header("Réglages")]
        [Tooltip("Décoché : plus rien n'apparaît (tests, essais).")]
        [SerializeField] bool spawnOnPlace = true;
        [Tooltip("Graine du placement. 0 = différent à chaque partie.")]
        [SerializeField] int seed;

        /// <summary>Un élément vient d'apparaître.</summary>
        public event System.Action<GridEntity> Spawned;
        /// <summary>Un élément est réglé : monstre tué, coffre ouvert, dalle franchie.</summary>
        public event System.Action<GridEntity> ElementCleared;
        /// <summary>Tout le contenu d'une tuile est réglé.</summary>
        public event System.Action<TileContents> TileCleared;

        /// <summary>Ce qui est apparu sur une carte posée.</summary>
        public class TileContents
        {
            public Vector2Int Origin;
            public TileCard Card;
            public readonly List<GridEntity> Elements = new List<GridEntity>();
            public readonly HashSet<GridEntity> Cleared = new HashSet<GridEntity>();

            /// <summary>Monstres morts et coffres ouverts (les dalles ne comptent pas).</summary>
            public bool IsCleared => Elements.TrueForAll(e => e is SpikeTrap || e is Shrine || Cleared.Contains(e));
        }

        readonly Dictionary<TileCard, TileContents> _contents = new Dictionary<TileCard, TileContents>();

        /// <summary>Le contenu apparu sur cette carte (null si elle n'a rien fait apparaître).</summary>
        public TileContents ContentsOf(TileCard card) => card != null && _contents.TryGetValue(card, out var c) ? c : null;

        public bool SpawnOnPlace { get => spawnOnPlace; set => spawnOnPlace = value; }
        public bool Ambience { get => ambience; set => ambience = value; }

        /// <summary>Décor d'ambiance posé sur chaque carte (retiré avec elle si l'antre la remplace).</summary>
        readonly Dictionary<TileCard, List<GameObject>> _ambience = new Dictionary<TileCard, List<GameObject>>();

        DungeonBoard _board;
        System.Random _rng;

        void Awake()
        {
            _rng = seed != 0 ? new System.Random(seed) : new System.Random();
            if (dungeon == null)
                dungeon = FindAnyObjectByType<Dungeon>();
        }

        void Start()
        {
            if (dungeon == null)
                return;
            dungeon.GameStarted += OnGameStarted;
            OnGameStarted();
        }

        void OnDestroy()
        {
            if (dungeon != null)
                dungeon.GameStarted -= OnGameStarted;
            Unbind();
        }

        void Unbind()
        {
            if (_board == null)
                return;
            _board.TilePlaced -= OnTilePlaced;
            _board.TileRemoved -= OnTileRemoved;
        }

        int Floor => dungeon != null ? dungeon.Floor : 1;

        /// <summary>Nouveau plateau : on vide, on suit ses poses, et on remplit les tuiles déjà là (donjon de démo).</summary>
        void OnGameStarted()
        {
            Clear();
            Unbind();
            _board = dungeon.Board;
            if (_board == null)
                return;
            _board.TilePlaced += OnTilePlaced;
            _board.TileRemoved += OnTileRemoved;
            // Étage repris d'une sauvegarde : rien n'apparaît, Restore remet ce qui y vivait.
            if (!spawnOnPlace || dungeon.Restoring)
                return;
            var seen = new HashSet<TileCard>();
            foreach (var pos in new List<Vector2Int>(_board.TilePositions))
            {
                var card = _board.GetTile(pos);
                if (seen.Add(card))
                    SpawnCard(_board.TileOrigin(pos), card);
            }
        }

        void OnTilePlaced(Vector2Int pos, TileCard card)
        {
            if (spawnOnPlace)
                SpawnCard(pos, card);
        }

        /// <summary>Une tuile inexplorée est remplacée par l'antre du boss : son contenu disparaît avec elle.</summary>
        void OnTileRemoved(Vector2Int pos, TileCard card)
        {
            if (_ambience.TryGetValue(card, out var decor))
            {
                _ambience.Remove(card);
                foreach (var go in decor)
                    if (go != null)
                        Destroy(go);
            }
            if (!_contents.TryGetValue(card, out var contents))
                return;
            _contents.Remove(card);
            foreach (var e in contents.Elements)
                if (e != null)
                    Destroy(e.gameObject);
        }

        /// <summary>Retire tout ce qui est apparu.</summary>
        public void Clear()
        {
            _contents.Clear();
            _ambience.Clear();
            _cubs.Clear();
            for (var i = transform.childCount - 1; i >= 0; i--)
                Destroy(transform.GetChild(i).gameObject);
        }

        /// <summary>
        /// Fait apparaître le contenu d'une carte posée en `pos` : un élément par case de sol, cases
        /// tirées au hasard (jamais sur une porte de salle). Les dalles d'une même tuile ne sortent
        /// pas au même tour. Renvoie les objets créés.
        /// </summary>
        public List<GridEntity> SpawnCard(Vector2Int pos, TileCard card)
        {
            var created = new List<GridEntity>();
            if (card.IsBossLair && _board != null)
                return SpawnLair(pos, card);
            var elements = card.SpawnList();
            if (_board == null)
                return created;
            if (elements.Length == 0)
            {
                SpawnAmbience(pos, card);
                return created;
            }
            var cells = _board.TileFloorCells(pos);
            for (var i = cells.Count - 1; i > 0; i--)
            {
                var j = _rng.Next(i + 1);
                (cells[i], cells[j]) = (cells[j], cells[i]);
            }
            var trapPhase = _rng.Next(3);
            var contents = new TileContents { Origin = pos, Card = card };
            for (var i = 0; i < Mathf.Min(elements.Length, cells.Count); i++)
            {
                // Dans une salle, un coffre sur quelques-uns est une mimique.
                var element = card.IsRoom && elements[i] == "tresor" && mimicPrefab != null && _rng.NextDouble() < mimicChance ? "mimique" : elements[i];
                var entity = SpawnElement(element, cells[i]);
                if (entity == null)
                    continue;
                if (entity is SpikeTrap trap)
                    trap.PhaseOffset = trapPhase++ % trap.Period;
                created.Add(entity);
                Attach(contents, entity);
            }
            if (contents.Elements.Count > 0)
                _contents[card] = contents;
            SpawnAmbience(pos, card);
            return created;
        }

        /// <summary>
        /// Le décor d'ambiance d'une carte (<see cref="Deckscent.Ambience.Layout"/>), sur les cases
        /// restées libres : ni contenu, ni joueur, ni portes de salle. Pas dans l'antre (elle a le sien).
        /// </summary>
        void SpawnAmbience(Vector2Int pos, TileCard card)
        {
            if (!ambience || card.IsBossLair || _board == null)
                return;
            var maze = dungeon != null ? dungeon.Maze : FindAnyObjectByType<Maze>();
            if (maze == null)
                return;
            var cells = _board.TileFloorCells(pos);
            var taken = new HashSet<Vector2Int>();
            foreach (var e in GridEntity.All)
                taken.Add(e.Cell);
            taken.Add(maze.StartCell);
            var player = FindAnyObjectByType<PlayerController>();
            if (player != null)
                taken.Add(player.Cell);
            var list = new List<GameObject>();
            foreach (var piece in Deckscent.Ambience.Layout(cells, card.IsRoom, maze.CanStep, taken, _rng))
            {
                GridEntity entity = piece.Kind switch
                {
                    "vase" => Spawn(vasePrefab, piece.Cell, "Vase"),
                    "caisse" => Spawn(caissePrefab, piece.Cell, "Caisse"),
                    "statue" => Spawn(statuePrefab, piece.Cell, "Statue"),
                    "bougies" => Spawn(bougiesPrefab, piece.Cell, "Bougies"),
                    "crane" => Spawn(cranePrefab, piece.Cell, "Crâne"),
                    _ => Spawn(osPetitsPrefab, piece.Cell, "Os"),
                };
                if (entity == null)
                    continue;
                if (entity is Breakable breakable)
                    breakable.Deck = dungeon != null ? dungeon.Deck : null;
                Lean(entity.transform, piece, maze.CellSize);
                list.Add(entity.gameObject);
            }
            if (list.Count > 0)
                _ambience[card] = list;
        }

        /// <summary>Calé contre son mur (ou dans l'angle de ses deux murs), un peu tourné au hasard.</summary>
        void Lean(Transform t, Deckscent.Ambience.Piece piece, float cellSize)
        {
            if (piece.Wall < 0)
                return;
            var back = Grid.ToWorldDir(Grid.Dirs[piece.Wall]);
            if (piece.Wall2 >= 0)
                back += Grid.ToWorldDir(Grid.Dirs[piece.Wall2]);
            var gap = piece.Blocks ? 0.7f : 0.45f;
            var outward = Grid.ToWorldDir(Grid.Dirs[piece.Wall]);
            t.rotation = Quaternion.LookRotation(-outward) * Quaternion.Euler(0f, (float)(_rng.NextDouble() * 40.0 - 20.0), 0f);
            t.position += back * (cellSize * 0.5f - gap);
        }

        /// <summary>Rattache un élément à sa tuile et suit sa fin (mort, ouverture, franchissement).</summary>
        void Attach(TileContents contents, GridEntity entity)
        {
            contents.Elements.Add(entity);
            void Done(GridEntity e)
            {
                var wasCleared = contents.IsCleared;
                if (!contents.Cleared.Add(e))
                    return;
                ElementCleared?.Invoke(e);
                if (!wasCleared && contents.IsCleared)
                    TileCleared?.Invoke(contents);
            }
            switch (entity)
            {
                case Enemy enemy: enemy.Died += e => Done(e); break;
                case Chest chest: chest.Cleared += c => Done(c); break;
                case SpikeTrap trap: trap.Cleared += t => Done(t); break;
            }
        }

        // --- Antre du boss ------------------------------------------------------------------

        /// <summary>
        /// L'antre du boss : le décor le long des murs (braseros, trône, cages, os), puis le
        /// loup-garou endormi devant son trône. Renvoie tout ce qui est apparu.
        /// </summary>
        List<GridEntity> SpawnLair(Vector2Int pos, TileCard card)
        {
            var created = new List<GridEntity>();
            var doors = new HashSet<Vector2Int>();
            var cells = LairCells(pos, card, doors);
            var contents = new TileContents { Origin = pos, Card = card };
            var layout = LairDecor.Layout(cells, doors.Contains, _rng, out var bossCell);
            var cellSet = new HashSet<Vector2Int>(cells);
            foreach (var (cell, kind) in layout)
            {
                var prefab = kind switch
                {
                    "brasero" => braseroPrefab,
                    "trone" => tronePrefab,
                    "cage" => cagePrefab,
                    "os" => osPrefab,
                    "chaines" => chainesPrefab,
                    _ => ossementsPrefab,
                };
                var decor = Spawn(prefab, cell, "Décor_" + kind);
                if (decor == null)
                    continue;
                PlaceAgainstWall(decor.transform, cell, kind, bossCell, cellSet);
                created.Add(decor);
            }
            var boss = SpawnBoss(bossCell);
            if (boss != null)
            {
                boss.Lair = new HashSet<Vector2Int>(cells);
                boss.Died += OnBossDied;
                // Il dort tourné vers le centre, dos au trône.
                var center = cells[cells.Count / 2];
                var to = (Vector2)(center - bossCell);
                if (to.sqrMagnitude > 0f)
                    boss.transform.rotation = Quaternion.LookRotation(new Vector3(to.x, 0f, -to.y));
                created.Add(boss);
                Attach(contents, boss);
            }
            _contents[card] = contents;
            return created;
        }

        /// <summary>
        /// Une pièce du décor au bord de l'antre tourne le dos au mur et s'y colle (le trône ne flotte
        /// pas au milieu de sa case) ; dans un coin, elle se cale dans l'angle. Les ossements épars,
        /// au milieu, regardent le boss.
        /// </summary>
        void PlaceAgainstWall(Transform decor, Vector2Int cell, string kind, Vector2Int bossCell, HashSet<Vector2Int> lair)
        {
            var wall = Vector2Int.zero;
            foreach (var d in Grid.Dirs)
                if (!lair.Contains(cell + d))
                    wall += d;
            var cellSize = dungeon != null && dungeon.Maze != null ? dungeon.Maze.CellSize : 3f;
            if (kind == "chaines")
            {
                decor.rotation = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);
                return;
            }
            if (wall == Vector2Int.zero || kind == "ossements")
            {
                var to = (Vector2)(bossCell - cell);
                if (to.sqrMagnitude > 0f)
                    decor.rotation = Quaternion.LookRotation(new Vector3(to.x, 0f, -to.y));
                return;
            }
            var back = new Vector3(wall.x, 0f, -wall.y);
            decor.rotation = Quaternion.LookRotation(-back.normalized);
            // Jusqu'au mur, moins la moitié de la profondeur de la pièce (≈ 1 m pour le trône).
            var gap = kind == "trone" ? 0.55f : kind == "brasero" ? 0.75f : 0.7f;
            decor.position += Vector3.Scale(back, new Vector3(1f, 0f, 1f)) * (cellSize * 0.5f - gap);
        }

        readonly List<WolfCub> _cubs = new List<WolfCub>();

        /// <summary>2ᵉ phase : des louveteaux sur les cases libres les plus proches du boss.</summary>
        void OnCallsCubs(Werewolf boss, int count)
        {
            var maze = boss.Maze;
            var player = FindAnyObjectByType<PlayerController>();
            var taken = new HashSet<Vector2Int>();
            foreach (var e in GridEntity.All)
                if (e.IsActive && e.BlocksPlayer)
                    taken.Add(e.Cell);
            if (player != null)
                taken.Add(player.Cell);
            // Largeur d'abord autour du boss : les cases libres les plus proches.
            var frontier = new Queue<Vector2Int>();
            var seen = new HashSet<Vector2Int> { boss.Cell };
            frontier.Enqueue(boss.Cell);
            while (frontier.Count > 0 && count > 0)
            {
                var c = frontier.Dequeue();
                for (var d = 0; d < Grid.Dirs.Length; d++)
                {
                    var n = c + Grid.Dirs[d];
                    if (!maze.CanStep(c, d) || !seen.Add(n) || (boss.Lair != null && !boss.Lair.Contains(n)))
                        continue;
                    frontier.Enqueue(n);
                    if (taken.Contains(n) || count <= 0)
                        continue;
                    var cub = Spawn(cubPrefab, n, "Louveteau");
                    if (cub == null)
                        return;
                    cub.ScaleForFloor(Floor);
                    taken.Add(n);
                    _cubs.Add(cub);
                    count--;
                }
            }
        }

        /// <summary>Le boss est vaincu : la meute fuit, l'escalier sort du sol à sa place.</summary>
        void OnBossDied(Enemy boss)
        {
            foreach (var cub in _cubs)
                if (cub != null && cub.IsActive)
                    cub.Flee();
            _cubs.Clear();
            FindAnyObjectByType<PlayerController>()?.Notify(Loc.T(boss is Boss b ? b.DefeatKey : "message.boss_vaincu"));
            StartCoroutine(OpenStairs(boss.Cell, boss.Maze));
        }

        System.Collections.IEnumerator OpenStairs(Vector2Int cell, Maze maze)
        {
            // Le boss a le temps de tomber.
            yield return new WaitForSeconds(1.2f);
            // Le joueur s'est avancé sur la case : l'escalier sort à côté de lui.
            var player = FindAnyObjectByType<PlayerController>();
            if (player != null && player.Cell == cell)
                for (var d = 0; d < Grid.Dirs.Length; d++)
                {
                    var n = cell + Grid.Dirs[d];
                    if (maze.CanStep(cell, d) && GridEntity.At<GridEntity>(n) == null)
                    {
                        cell = n;
                        break;
                    }
                }
            var stairs = Spawn(stairsPrefab, cell, "Escalier");
            if (stairs != null)
                stairs.Dungeon = dungeon;
            SpawnBossChest(cell, maze);
        }

        [Header("Trésor du boss")]
        [Tooltip("PV rendus par le coffre que laisse le boss (toujours des PV : de quoi descendre).")]
        [SerializeField, Range(0, 20)] int bossChestHeal = 6;

        /// <summary>Le trésor du boss : un coffre sur une case libre voisine de l'escalier, qui soigne bien.</summary>
        void SpawnBossChest(Vector2Int stairsCell, Maze maze)
        {
            var player = FindAnyObjectByType<PlayerController>();
            for (var d = 0; d < Grid.Dirs.Length; d++)
            {
                var n = stairsCell + Grid.Dirs[d];
                if (!maze.CanStep(stairsCell, d) || GridEntity.At<GridEntity>(n) != null || (player != null && player.Cell == n))
                    continue;
                var chest = Spawn(chestPrefab, n, "CoffreDuBoss");
                if (chest == null)
                    return;
                chest.CardChance = 0f;
                chest.HealAmount = bossChestHeal;
                return;
            }
        }

        // --- Sauvegarde de suspension (docs/sauvegarde.md) -----------------------------------

        /// <summary>
        /// Ce qui vit encore sur l'étage, pour la sauvegarde : chaque objet apparu et toujours actif
        /// (les monstres tués, coffres ouverts, vases brisés n'y sont plus), dans l'ordre où ils
        /// jouent, avec sa tuile (contenu ou décor d'ambiance) et son état.
        /// </summary>
        public List<EntityRecord> Snapshot()
        {
            var records = new List<EntityRecord>();
            var owners = new Dictionary<GridEntity, (Vector2Int anchor, int group)>();
            foreach (var contents in _contents.Values)
                foreach (var e in contents.Elements)
                    if (e != null)
                        owners[e] = (contents.Origin, EntityRecord.Contents);
            foreach (var kv in _ambience)
            {
                var anchor = _board != null ? _board.AnchorOf(kv.Key) : null;
                if (anchor == null)
                    continue;
                foreach (var go in kv.Value)
                    if (go != null && go.TryGetComponent<GridEntity>(out var e))
                        owners[e] = (anchor.Value, EntityRecord.Ambience);
            }
            foreach (var e in GridEntity.All)
            {
                if (e == null || !e.IsActive || e.transform.parent != transform || string.IsNullOrEmpty(e.SaveKind))
                    continue;
                var r = new EntityRecord
                {
                    kind = e.SaveKind,
                    cell = e.Cell,
                    position = e.transform.position,
                    rotation = e.transform.rotation,
                };
                if (owners.TryGetValue(e, out var owner))
                {
                    r.tile = owner.anchor;
                    r.group = owner.group;
                }
                switch (e)
                {
                    case Boss boss:
                        r.health = boss.Health;
                        r.flag = boss.IsAwake;
                        r.flag2 = boss.InPhaseTwo;
                        break;
                    case Mimic mimic:
                        r.health = mimic.Health;
                        r.flag = !mimic.IsHidden;
                        break;
                    case Slime slime:
                        r.health = slime.Health;
                        r.variant = (int)slime.Kind;
                        break;
                    case Enemy enemy:
                        r.health = enemy.Health;
                        break;
                    case SpikeTrap trap:
                        r.variant = trap.PhaseOffset;
                        r.flag = trap.IsCleared;
                        r.turn = trap.LastTurn;
                        break;
                    case Chest chest:
                        r.chance = chest.CardChance;
                        r.heal = chest.HealAmount;
                        break;
                }
                records.Add(r);
            }
            return records;
        }

        /// <summary>
        /// Remet ce que la sauvegarde contient (après <see cref="Dungeon.Restore"/>) : chaque objet
        /// à sa case et à sa place exacte, avec son état ; chaque élément rattaché à sa tuile, pour
        /// la mission. Le décor de l'antre, l'escalier et les louveteaux n'ont pas de tuile.
        /// </summary>
        public void Restore(List<EntityRecord> records)
        {
            Clear();
            if (_board == null && dungeon != null)
            {
                _board = dungeon.Board;
                if (_board != null)
                {
                    _board.TilePlaced += OnTilePlaced;
                    _board.TileRemoved += OnTileRemoved;
                }
            }
            if (records == null || _board == null)
                return;
            foreach (var r in records)
            {
                var e = RestoreOne(r);
                if (e == null)
                    continue;
                var card = _board.GetTile(r.tile);
                if (r.group == EntityRecord.Contents && card != null)
                {
                    if (!_contents.TryGetValue(card, out var contents))
                        _contents[card] = contents = new TileContents { Origin = _board.TileOrigin(r.tile), Card = card };
                    Attach(contents, e);
                }
                else if (r.group == EntityRecord.Ambience && card != null)
                {
                    if (!_ambience.TryGetValue(card, out var list))
                        _ambience[card] = list = new List<GameObject>();
                    list.Add(e.gameObject);
                }
            }
        }

        GridEntity RestoreOne(EntityRecord r)
        {
            GridEntity e;
            switch (r.kind)
            {
                case "Slime":
                    var slime = Spawn(slimePrefab, r.cell, "Slime");
                    if (slime != null)
                    {
                        slime.SetVariant((Slime.Variant)Mathf.Clamp(r.variant, 0, 2));
                        slime.ScaleForFloor(Floor);
                        slime.RestoreHealth(r.health);
                    }
                    e = slime;
                    break;
                case "Mimique":
                    var mimic = Spawn(mimicPrefab, r.cell, "Coffre");
                    if (mimic != null)
                    {
                        mimic.SaveKind = "Mimique";
                        mimic.ScaleForFloor(Floor);
                        mimic.RestoreHealth(r.health);
                        if (r.flag)
                            mimic.RestoreRevealed();
                    }
                    e = mimic;
                    break;
                case "Louveteau":
                    var cub = Spawn(cubPrefab, r.cell, "Louveteau");
                    if (cub != null)
                    {
                        cub.ScaleForFloor(Floor);
                        cub.RestoreHealth(r.health);
                        _cubs.Add(cub);
                    }
                    e = cub;
                    break;
                case "LoupGarou":
                case "GolemElementaire":
                case "Slayer":
                    var boss = SpawnBoss(r.cell);
                    if (boss != null)
                    {
                        boss.RestoreState(r.health, r.flag, r.flag2);
                        if (_board.BossLair != null)
                            boss.Lair = new HashSet<Vector2Int>(LairCells(_board.BossLairOrigin, _board.BossLair, null));
                        boss.Died += OnBossDied;
                    }
                    e = boss;
                    break;
                case "Dalle":
                    var trap = Spawn(spikeTrapPrefab, r.cell, "Dalle");
                    trap?.Restore(r.variant, r.flag, r.turn);
                    e = trap;
                    break;
                case "Coffre":
                case "CoffreDuBoss":
                    var chest = Spawn(chestPrefab, r.cell, r.kind);
                    if (chest != null)
                    {
                        chest.Deck = dungeon != null ? dungeon.Deck : null;
                        chest.CardChance = r.chance;
                        chest.HealAmount = r.heal;
                    }
                    e = chest;
                    break;
                case "Fontaine":
                    e = Spawn(shrinePrefab, r.cell, "Fontaine");
                    break;
                case "Escalier":
                    var stairs = Spawn(stairsPrefab, r.cell, "Escalier");
                    if (stairs != null)
                        stairs.Dungeon = dungeon;
                    e = stairs;
                    break;
                case "Vase":
                case "Caisse":
                    var breakable = Spawn(r.kind == "Vase" ? vasePrefab : caissePrefab, r.cell, r.kind);
                    if (breakable != null)
                        breakable.Deck = dungeon != null ? dungeon.Deck : null;
                    e = breakable;
                    break;
                default:
                    var decor = DecorPrefab(r.kind);
                    if (decor == null)
                    {
                        Debug.LogWarning($"Spawner : sorte inconnue dans la sauvegarde, « {r.kind} ».", this);
                        return null;
                    }
                    e = Spawn(decor, r.cell, r.kind);
                    break;
            }
            if (e == null)
                return null;
            // À sa place exacte (décor calé contre son mur, un peu tourné), sauf ce qui bouge :
            // un monstre sauvegardé en plein bond reprend au centre de sa case.
            if (!(e is Enemy))
                e.transform.position = r.position;
            e.transform.rotation = r.rotation;
            return e;
        }

        /// <summary>Le décor (d'ambiance ou de l'antre) d'une sorte sauvegardée.</summary>
        LairDecor DecorPrefab(string kind) => kind switch
        {
            "Statue" => statuePrefab,
            "Bougies" => bougiesPrefab,
            "Crâne" => cranePrefab,
            "Os" => osPetitsPrefab,
            "Décor_brasero" => braseroPrefab,
            "Décor_trone" => tronePrefab,
            "Décor_cage" => cagePrefab,
            "Décor_os" => osPrefab,
            "Décor_chaines" => chainesPrefab,
            "Décor_ossements" => ossementsPrefab,
            _ => null,
        };

        /// <summary>Les cases de l'antre (et, si `doors` n'est pas null, celles de ses portes).</summary>
        static List<Vector2Int> LairCells(Vector2Int pos, TileCard card, HashSet<Vector2Int> doors)
        {
            var cells = new List<Vector2Int>();
            foreach (var offset in card.Slots)
                for (var ly = 0; ly < DungeonBoard.TileCells; ly++)
                    for (var lx = 0; lx < DungeonBoard.TileCells; lx++)
                    {
                        var cell = (pos + offset) * DungeonBoard.TileCells + new Vector2Int(lx, ly);
                        cells.Add(cell);
                        if (doors != null && card.IsDoorCell(offset, lx, ly))
                            doors.Add(cell);
                    }
            return cells;
        }

        /// <summary>Un élément (« monstre », « piege », « tresor ») sur cette case. Null pour un élément pas encore géré.</summary>
        public GridEntity SpawnElement(string element, Vector2Int cell)
        {
            switch (element)
            {
                case "monstre":
                    return SpawnSlime(cell, (Slime.Variant)_rng.Next(3));
                case "piege":
                    return Spawn(spikeTrapPrefab, cell, "Dalle");
                case "tresor":
                    var chest = Spawn(chestPrefab, cell, "Coffre");
                    if (chest != null)
                        chest.Deck = dungeon != null ? dungeon.Deck : null;
                    return chest;
                case "mimique":
                    var mimic = Spawn(mimicPrefab, cell, "Coffre");
                    if (mimic != null)
                    {
                        mimic.SaveKind = "Mimique"; // nommé « Coffre » dans la scène : il s'y cache
                        mimic.ScaleForFloor(Floor);
                    }
                    return mimic;
                case "sanctuaire":
                    return Spawn(shrinePrefab, cell, "Fontaine");
                case "boss":
                    return SpawnBoss(cell);
                default:
                    Debug.LogWarning($"Spawner : élément inconnu « {element} ».", this);
                    return null;
            }
        }

        /// <summary>
        /// Le boss de l'étage, selon le sous-sol du sous-biome (docs/antre.md) : 1 = loup-garou,
        /// 2 = golem élémentaire, 3 = Slayer. Renforcé selon l'étage. Sans son prefab : le loup-garou.
        /// </summary>
        public Boss SpawnBoss(Vector2Int cell)
        {
            Boss boss;
            switch (BossRank)
            {
                case 1 when golemPrefab != null:
                    boss = Spawn(golemPrefab, cell, "GolemElementaire");
                    break;
                case 2 when slayerPrefab != null:
                    boss = Spawn(slayerPrefab, cell, "Slayer");
                    break;
                default:
                    var wolf = Spawn(werewolfPrefab, cell, "LoupGarou");
                    if (wolf != null)
                        wolf.CallsCubs += OnCallsCubs;
                    boss = wolf;
                    break;
            }
            boss?.ScaleForFloor(Floor);
            return boss;
        }

        /// <summary>Rang du sous-sol dans son sous-biome : 0, 1 ou 2 (étages 1, 2, 3 ; puis 4, 5, 6…).</summary>
        int BossRank => (Floor - 1) % Mathf.Max(1, dungeon != null ? dungeon.FloorsPerSubBiome : 3);

        public Slime SpawnSlime(Vector2Int cell, Slime.Variant variant)
        {
            var slime = Spawn(slimePrefab, cell, "Slime");
            if (slime != null)
            {
                slime.SetVariant(variant);
                slime.ScaleForFloor(Floor);
            }
            return slime;
        }

        T Spawn<T>(T prefab, Vector2Int cell, string label) where T : GridEntity
        {
            if (prefab == null)
            {
                Debug.LogWarning($"Spawner : pas de prefab pour {label}.", this);
                return null;
            }
            var maze = dungeon != null ? dungeon.Maze : FindAnyObjectByType<Maze>();
            var entity = Instantiate(prefab, transform);
            entity.name = $"{label}_{cell.x}_{cell.y}";
            entity.SaveKind = label;
            entity.Place(maze, cell);
            Spawned?.Invoke(entity);
            return entity;
        }
    }
}
