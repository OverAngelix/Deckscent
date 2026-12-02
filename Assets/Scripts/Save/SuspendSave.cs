using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Deckscent
{
    /// <summary>
    /// Ce qui vit sur une case de l'étage, dans la sauvegarde (<see cref="Spawner.Snapshot"/>).
    /// Champs génériques : chaque sorte n'utilise que ceux dont elle a besoin.
    /// </summary>
    [Serializable]
    public class EntityRecord
    {
        public const int Loose = 0, Contents = 1, Ambience = 2;

        /// <summary>Sorte (<see cref="GridEntity.SaveKind"/>) : « Slime », « Coffre », « Vase », « Décor_trone »…</summary>
        public string kind;
        public Vector2Int cell;
        public Vector3 position;
        public Quaternion rotation = Quaternion.identity;
        /// <summary>Emplacement de sa tuile (contenu ou décor d'ambiance).</summary>
        public Vector2Int tile;
        /// <summary><see cref="Loose"/> (antre, escalier, louveteaux), <see cref="Contents"/> ou <see cref="Ambience"/>.</summary>
        public int group;
        public int health = -1;
        /// <summary>Sorte de slime, décalage d'une dalle.</summary>
        public int variant;
        /// <summary>Boss éveillé, mimique démasquée, dalle franchie.</summary>
        public bool flag;
        /// <summary>Boss en 2ᵉ phase.</summary>
        public bool flag2;
        /// <summary>Dernier tour joué par une dalle.</summary>
        public int turn;
        /// <summary>Coffre : chance d'une carte, PV rendus.</summary>
        public float chance;
        public int heal;
    }

    /// <summary>
    /// **Sauvegarde de suspension** (roguelike, docs/sauvegarde.md) : on sauvegarde l'expédition en
    /// quittant (menu pause « Sauvegarder et quitter », quitter le jeu, fermer la fenêtre), on la
    /// reprend depuis l'écran titre, et la sauvegarde est **effacée au chargement** : pas de
    /// retour en arrière. Un seul fichier, <c>expedition.json</c> à côté de la progression.
    ///
    /// Tout l'étage y est : numéro, plateau (tuiles, portes, antre), main, brouillard, mission et
    /// son suivi ; le joueur (case, orientation, tour, PV, ATQ / DÉF, niveau, lanterne), l'or
    /// porté et le bilan ; et tout ce qui vit encore sur les cases (monstres et leurs PV, boss
    /// éveillé ou non, coffres, dalles, décor, escalier). Seule une attaque annoncée en cours
    /// est perdue : le boss reprend en garde.
    ///
    /// Seulement dans la scène de jeu (Main) : les scènes de test ne sauvegardent jamais.
    /// </summary>
    public static class SuspendSave
    {
        [Serializable]
        public class CardRecord
        {
            public Vector2Int anchor;
            public string shape;
            public List<Vector2Int> slots = new List<Vector2Int>();
            public List<Vector2Int> doorSlots = new List<Vector2Int>();
            public List<int> doorMasks = new List<int>();
            public bool torch;
            public string content;
        }

        [Serializable]
        public class GoalRecord
        {
            public int kind, target, progress;
        }

        [Serializable]
        public class Data
        {
            public int version = 1;
            // Étage
            public int floor = 1;
            public string starter;
            public Vector2Int startTile;
            public List<CardRecord> tiles = new List<CardRecord>();
            public bool hasLair;
            public Vector2Int lair;
            public List<CardRecord> hand = new List<CardRecord>();
            public int roomsPlaced;
            public List<GoalRecord> goals = new List<GoalRecord>();
            public List<Vector2Int> seen = new List<Vector2Int>();
            public List<Vector2Int> visitedSlots = new List<Vector2Int>();
            // Suivi de la mission
            public int floorStartTurn;
            public List<Vector2Int> visitedRooms = new List<Vector2Int>();
            public List<Vector2Int> countedRooms = new List<Vector2Int>();
            public bool lairPending;
            // Joueur
            public Vector2Int cell;
            public int facing, turn, health, maxHealth, attack, defense, level = 1, xp, pendingLevels;
            public bool lantern = true;
            // Expédition
            public int gold;
            public int kills, chests, bosses, damageDealt, floorKills, floorChests, floorTurn;
            // Ce qui vit sur les cases
            public List<EntityRecord> entities = new List<EntityRecord>();
        }

        static string _path;

        /// <summary>Le fichier de la sauvegarde (persistentDataPath). Les tests en mettent un autre.</summary>
        public static string FilePath
        {
            get => _path ??= Path.Combine(Application.persistentDataPath, "expedition.json");
            set => _path = value;
        }

        /// <summary>Une expédition attend d'être reprise.</summary>
        public static bool Exists => File.Exists(FilePath);

        /// <summary>La sauvegarde lue au titre, à remettre dès que la scène de jeu est chargée.</summary>
        public static Data Pending { get; set; }

        // --- Sauvegarder ---------------------------------------------------------------------

        /// <summary>
        /// Vrai si l'expédition en cours peut être sauvegardée : scène de jeu (ou `anyScene`, pour
        /// les tests), joueur vivant, étage en place, pas en train de remonter.
        /// </summary>
        public static bool CanSave(bool anyScene = false)
        {
            if (!Application.isPlaying)
                return false;
            if (!anyScene && SceneManager.GetActiveScene().path != SceneFlow.GameScene)
                return false;
            var player = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
            var dungeon = UnityEngine.Object.FindAnyObjectByType<Dungeon>();
            return player != null && !player.IsDead && dungeon != null && dungeon.Board != null && !Leaving;
        }

        /// <summary>L'expédition se termine (escalier de la remontée, mort) : plus rien à sauvegarder.</summary>
        public static bool Leaving { get; set; }

        /// <summary>Photographie l'expédition en cours (null si rien à sauvegarder).</summary>
        public static Data Capture()
        {
            var player = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
            var dungeon = UnityEngine.Object.FindAnyObjectByType<Dungeon>();
            if (player == null || dungeon == null || dungeon.Board == null)
                return null;
            var board = dungeon.Board;
            var data = new Data
            {
                floor = dungeon.Floor,
                starter = board.StarterName,
                startTile = board.StartTile,
                hasLair = board.BossLair != null,
                lair = board.BossLairOrigin,
                roomsPlaced = dungeon.Deck != null ? dungeon.Deck.RoomsPlaced : 0,
                cell = player.Cell,
                facing = player.Facing,
                turn = player.Turn,
                health = player.Health,
                maxHealth = player.MaxHealth,
                attack = player.Attack,
                defense = player.Defense,
                level = player.Experience.Level,
                xp = player.Experience.Xp,
                pendingLevels = player.Experience.Pending,
                lantern = player.LanternOn,
                gold = Gold.Carried,
                kills = RunStats.Kills,
                chests = RunStats.Chests,
                bosses = RunStats.Bosses,
                damageDealt = RunStats.DamageDealt,
                floorKills = RunStats.FloorStartKills,
                floorChests = RunStats.FloorStartChests,
                floorTurn = RunStats.FloorStartTurn,
            };
            foreach (var (anchor, card) in board.PlacedTiles())
                data.tiles.Add(Record(card, anchor));
            if (dungeon.Deck != null)
                foreach (var card in dungeon.Deck.Hand)
                    data.hand.Add(Record(card, Vector2Int.zero));
            if (dungeon.Mission != null)
                foreach (var g in dungeon.Mission.Goals)
                    data.goals.Add(new GoalRecord { kind = (int)g.Kind, target = g.Target, progress = g.Progress });
            if (dungeon.Exploration != null)
            {
                data.seen.AddRange(dungeon.Exploration.SeenCells);
                data.visitedSlots.AddRange(dungeon.Exploration.VisitedSlots);
            }
            var tracker = UnityEngine.Object.FindAnyObjectByType<MissionTracker>();
            if (tracker != null)
            {
                data.floorStartTurn = tracker.FloorStartTurn;
                data.lairPending = tracker.BossLairPending;
                foreach (var card in tracker.VisitedRooms)
                    if (board.AnchorOf(card) is Vector2Int a)
                        data.visitedRooms.Add(a);
                foreach (var card in tracker.CountedRooms)
                    if (board.AnchorOf(card) is Vector2Int a)
                        data.countedRooms.Add(a);
            }
            var spawner = UnityEngine.Object.FindAnyObjectByType<Spawner>();
            if (spawner != null)
                data.entities = spawner.Snapshot();
            return data;
        }

        /// <summary>Écrit l'expédition en cours dans le fichier. Faux si rien n'a été écrit.</summary>
        public static bool Save(bool anyScene = false)
        {
            if (!CanSave(anyScene))
                return false;
            var data = Capture();
            if (data == null)
                return false;
            try
            {
                File.WriteAllText(FilePath, JsonUtility.ToJson(data));
                return true;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Expédition non sauvegardée ({FilePath}) : {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// Sauvegarder et quitter (menu pause, fermeture du jeu) : l'or porté part avec la
        /// sauvegarde, il n'est donc pas réglé comme pour un abandon (<see cref="SceneFlow"/>).
        /// </summary>
        public static bool SaveAndSuspend(bool anyScene = false)
        {
            if (!Save(anyScene))
                return false;
            Gold.ResetRun();
            return true;
        }

        static CardRecord Record(TileCard card, Vector2Int anchor)
        {
            var r = new CardRecord { anchor = anchor, shape = card.ShapeId, torch = card.Torch, content = card.Content };
            r.slots.AddRange(card.Slots);
            foreach (var kv in card.Doors)
            {
                r.doorSlots.Add(kv.Key);
                r.doorMasks.Add(kv.Value);
            }
            return r;
        }

        static TileCard Card(CardRecord r)
        {
            if (string.IsNullOrEmpty(r.shape) || !TileCard.HasShape(r.shape))
                return null;
            var doors = new List<(Vector2Int, int)>();
            for (var i = 0; i < Mathf.Min(r.doorSlots.Count, r.doorMasks.Count); i++)
                doors.Add((r.doorSlots[i], r.doorMasks[i]));
            return TileCard.Restore(r.shape, r.slots, doors, r.torch, r.content);
        }

        // --- Reprendre ----------------------------------------------------------------------

        /// <summary>Lit la sauvegarde (null si illisible ou absente). Ne l'efface pas.</summary>
        public static Data Read()
        {
            try
            {
                if (!File.Exists(FilePath))
                    return null;
                var data = JsonUtility.FromJson<Data>(File.ReadAllText(FilePath));
                return data != null && data.tiles != null && data.tiles.Count > 0 ? data : null;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Expédition illisible ({FilePath}) : {e.Message}");
                return null;
            }
        }

        /// <summary>Efface la sauvegarde (reprise, ou expédition abandonnée).</summary>
        public static void Delete()
        {
            try
            {
                if (File.Exists(FilePath))
                    File.Delete(FilePath);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Sauvegarde non effacée ({FilePath}) : {e.Message}");
            }
        }

        /// <summary>
        /// Reprendre (écran titre) : lit la sauvegarde, l'**efface** aussitôt (roguelike), et la
        /// garde en attente pour la scène de jeu. Faux si elle est illisible (elle est alors effacée).
        /// </summary>
        public static bool BeginResume()
        {
            Pending = Read();
            Delete();
            return Pending != null;
        }

        /// <summary>
        /// Une nouvelle expédition part alors qu'une autre était suspendue : celle-ci est
        /// abandonnée, et son or compte comme à la mort (on en garde la part du camp, docs/or.md).
        /// </summary>
        public static void Abandon()
        {
            var data = Read();
            Delete();
            if (data != null && data.gold > 0)
                Progression.AddGold(Gold.KeptOnDeath(data.gold, Gold.KeptShare));
        }

        /// <summary>
        /// Remet l'expédition sauvegardée dans la scène (après le démarrage de tous ses objets) :
        /// le donjon reprend l'étage, le Spawner ce qui y vivait, puis le joueur, la mission, l'or.
        /// </summary>
        public static bool Apply(Data data)
        {
            var dungeon = UnityEngine.Object.FindAnyObjectByType<Dungeon>();
            var player = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
            var spawner = UnityEngine.Object.FindAnyObjectByType<Spawner>();
            if (data == null || dungeon == null || player == null)
                return false;
            var tiles = new List<(Vector2Int, TileCard)>();
            var byAnchor = new Dictionary<Vector2Int, TileCard>();
            foreach (var r in data.tiles)
            {
                var card = Card(r);
                if (card == null)
                    continue;
                tiles.Add((r.anchor, card));
                byAnchor[r.anchor] = card;
            }
            var hand = new List<TileCard>();
            foreach (var r in data.hand)
                if (Card(r) is TileCard c)
                    hand.Add(c);
            var goals = new List<(GoalKind, int, int)>();
            foreach (var g in data.goals)
                goals.Add(((GoalKind)g.kind, g.target, g.progress));

            dungeon.Restore(data.floor, data.starter, data.startTile, tiles, data.hasLair ? data.lair : (Vector2Int?)null,
                hand, data.roomsPlaced, Mission.Restore(goals), data.seen, data.visitedSlots);
            spawner?.Restore(data.entities);
            player.Restore(data.cell, data.facing, data.turn, data.health, data.maxHealth, data.attack, data.defense,
                data.level, data.xp, data.pendingLevels, data.lantern);
            Gold.Restore(data.gold);
            RunStats.Restore(data.kills, data.chests, data.bosses, data.damageDealt, data.floorKills, data.floorChests, data.floorTurn);
            var tracker = UnityEngine.Object.FindAnyObjectByType<MissionTracker>();
            if (tracker != null)
            {
                var visited = new List<TileCard>();
                foreach (var a in data.visitedRooms)
                    if (byAnchor.TryGetValue(a, out var c))
                        visited.Add(c);
                var counted = new List<TileCard>();
                foreach (var a in data.countedRooms)
                    if (byAnchor.TryGetValue(a, out var c))
                        counted.Add(c);
                tracker.Restore(data.floorStartTurn, visited, counted, data.lairPending);
            }
            UnityEngine.Object.FindAnyObjectByType<ExplorationTracker>()?.Look();
            player.Notify(Loc.F("message.reprise", data.floor));
            return true;
        }

        // --- Branchement aux scènes ------------------------------------------------------------

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Hook()
        {
            Pending = null;
            Leaving = false;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        /// <summary>
        /// Une scène avec un donjon vient de se charger (avant les Start) : on y pose le gardien de
        /// la sauvegarde, qui la remet si une reprise est en attente et sauvegarde si l'on ferme le jeu.
        /// </summary>
        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Leaving = false;
            if (UnityEngine.Object.FindAnyObjectByType<Dungeon>() == null)
                return;
            // Nouvelle expédition dans le jeu alors qu'une autre était suspendue : elle est abandonnée.
            if (Pending == null && scene.path == SceneFlow.GameScene && Exists)
                Abandon();
            if (UnityEngine.Object.FindAnyObjectByType<SuspendSaveKeeper>() == null)
                new GameObject("Sauvegarde").AddComponent<SuspendSaveKeeper>();
        }
    }

    /// <summary>
    /// Posé par <see cref="SuspendSave"/> dans une scène de donjon : remet une reprise en attente
    /// après le Start de tous les objets (ordre d'exécution tardif : rien ne s'affiche avant), et
    /// sauvegarde l'expédition si l'on ferme le jeu (fenêtre, Alt+F4, fin du Play mode).
    /// </summary>
    [DefaultExecutionOrder(1000)]
    public class SuspendSaveKeeper : MonoBehaviour
    {
        void Start()
        {
            var data = SuspendSave.Pending;
            if (data == null)
                return;
            SuspendSave.Pending = null;
            if (!SuspendSave.Apply(data))
                Debug.LogWarning("Sauvegarde : la reprise n'a pas pu être appliquée (donjon ou joueur absent).");
        }

        void OnApplicationQuit()
        {
            if (!SuspendSave.Exists)
                SuspendSave.SaveAndSuspend();
        }
    }
}
