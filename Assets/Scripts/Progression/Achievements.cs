using System;
using System.Collections.Generic;
using UnityEngine;

namespace Deckscent
{
    /// <summary>
    /// Les **succès** (docs/succes.md, demande de l'utilisateur) : une quinzaine, gardés dans la
    /// progression (<see cref="Progression.HasAchievement"/>), consultables depuis l'écran titre
    /// (carte « Succès ») et annoncés quand on les débloque (<see cref="AchievementToast"/>).
    ///
    /// Certains comptent sur toutes les expéditions (vases et caisses brisés, monstres tués, or mis
    /// à l'abri) : leurs compteurs sont aussi dans la progression (<see cref="Progression.Counter"/>).
    /// Ils se branchent tout seuls sur les événements du jeu au lancement.
    /// </summary>
    public static class Achievements
    {
        public sealed class Def
        {
            public readonly string Id;
            /// <summary>Compteur suivi (null : succès d'un seul coup).</summary>
            public readonly string Counter;
            public readonly int Target;

            public Def(string id, string counter = null, int target = 1)
            {
                Id = id;
                Counter = counter;
                Target = Mathf.Max(1, target);
            }

            /// <summary>Nom affiché : clé « succes.&lt;id&gt; ».</summary>
            public string NameKey => "succes." + Id;
            /// <summary>Ce qu'il faut faire : clé « succes.&lt;id&gt;.desc ».</summary>
            public string DescKey => "succes." + Id + ".desc";
            public bool Unlocked => Progression.HasAchievement(Id);
            /// <summary>Avancement d'un succès à compteur (plafonné à la cible), sinon 0 ou 1.</summary>
            public int Progress => Counter != null ? Mathf.Min(Progression.Counter(Counter), Target) : Unlocked ? 1 : 0;
        }

        public const string Breaks = "casses", Kills = "monstres", BankedGold = "or";

        /// <summary>Tous les succès, dans l'ordre de l'écran titre.</summary>
        public static readonly IReadOnlyList<Def> All = new List<Def>
        {
            new Def("boss_loup"),
            new Def("boss_golem"),
            new Def("boss_slayer"),
            new Def("remontee"),
            new Def("profondeurs"),
            new Def("mort"),
            new Def("niveau_5"),
            new Def("mimique"),
            new Def("monstres_100", Kills, 100),
            new Def("casse_1", Breaks, 1),
            new Def("casse_30", Breaks, 30),
            new Def("casse_50", Breaks, 50),
            new Def("premiere_salle"),
            new Def("toutes_salles"),
            new Def("premiere_amelioration"),
            new Def("toutes_ameliorations"),
            new Def("or_500", BankedGold, 500),
        };

        /// <summary>Sous-sol à atteindre pour « Plus profond » (le premier du 2ᵉ sous-biome).</summary>
        public const int DeepFloor = 4;
        /// <summary>Niveau à atteindre pour « Aguerri ».</summary>
        public const int Veteran = 5;

        /// <summary>Un succès vient d'être débloqué (annonce).</summary>
        public static event Action<Def> Unlocked;

        public static Def Get(string id)
        {
            foreach (var d in All)
                if (d.Id == id)
                    return d;
            return null;
        }

        public static int UnlockedCount
        {
            get
            {
                var n = 0;
                foreach (var d in All)
                    if (d.Unlocked)
                        n++;
                return n;
            }
        }

        /// <summary>Débloque ce succès (s'il ne l'est pas déjà) et l'annonce. Vrai s'il vient d'être débloqué.</summary>
        public static bool Unlock(string id)
        {
            var def = Get(id);
            if (def == null || !Progression.AddAchievement(id))
                return false;
            Unlocked?.Invoke(def);
            AchievementToast.Show(def);
            return true;
        }

        /// <summary>Ajoute au compteur et débloque les succès dont il atteint la cible.</summary>
        public static void Count(string counter, int amount = 1)
        {
            if (amount <= 0)
                return;
            var value = Progression.AddCounter(counter, amount);
            foreach (var d in All)
                if (d.Counter == counter && value >= d.Target)
                    Unlock(d.Id);
        }

        /// <summary>Les succès du camp : salles et améliorations (vérifiés à chaque changement de la progression).</summary>
        public static void CheckHub()
        {
            var catalog = HubCatalog.Current;
            int rooms = 0, roomsAll = catalog.rooms.Count;
            foreach (var r in catalog.rooms)
                if (Progression.IsRoomUnlocked(r.shape))
                    rooms++;
            int levels = 0, levelsAll = 0;
            foreach (var u in catalog.upgrades)
            {
                levels += Mathf.Min(Progression.UpgradeLevel(u.kind), u.MaxLevel);
                levelsAll += u.MaxLevel;
            }
            if (rooms > 0)
                Unlock("premiere_salle");
            if (roomsAll > 0 && rooms >= roomsAll)
                Unlock("toutes_salles");
            if (levels > 0)
                Unlock("premiere_amelioration");
            if (levelsAll > 0 && levels >= levelsAll)
                Unlock("toutes_ameliorations");
        }

        // --- Branchement aux événements du jeu ---------------------------------------------

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Hook()
        {
            Enemy.Killed -= OnKilled;
            Enemy.Killed += OnKilled;
            Breakable.Broken -= OnBroken;
            Breakable.Broken += OnBroken;
            Stairs.Ascended -= OnAscended;
            Stairs.Ascended += OnAscended;
            Dungeon.FloorReached -= OnFloor;
            Dungeon.FloorReached += OnFloor;
            PlayerController.AnyDied -= OnDied;
            PlayerController.AnyDied += OnDied;
            PlayerController.AnyLevelUp -= OnLevel;
            PlayerController.AnyLevelUp += OnLevel;
            Progression.GoldBanked -= OnBanked;
            Progression.GoldBanked += OnBanked;
            Progression.Changed -= CheckHub;
            Progression.Changed += CheckHub;
        }

        /// <summary>
        /// Au lancement, les succès du camp déjà mérités (salles et améliorations achetées avant
        /// l'arrivée des succès) se débloquent tout de suite.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void CheckAtStart() => CheckHub();

        static void OnKilled(Enemy enemy)
        {
            switch (enemy)
            {
                case Werewolf _: Unlock("boss_loup"); break;
                case ElementalGolem _: Unlock("boss_golem"); break;
                case Slayer _: Unlock("boss_slayer"); break;
                case Mimic _: Unlock("mimique"); break;
            }
            Count(Kills);
        }

        static void OnBroken(Breakable b) => Count(Breaks);
        static void OnAscended(Stairs s) => Unlock("remontee");
        static void OnFloor(int floor)
        {
            if (floor >= DeepFloor)
                Unlock("profondeurs");
        }
        static void OnDied(PlayerController p)
        {
            if (!p.Abandoned)
                Unlock("mort");
        }
        static void OnLevel(int level)
        {
            if (level >= Veteran)
                Unlock("niveau_5");
        }
        static void OnBanked(int amount) => Count(BankedGold, amount);
    }
}
