using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Deckscent.Tests
{
    /// <summary>
    /// Les boss des sous-sols 2 et 3 (docs/monstres/golem.md, slayer.md), dans le donjon de démo :
    /// le bon boss selon le sous-sol, puis leurs attaques annoncées (cases rouges) qu'on esquive en
    /// s'écartant, et la parade du Slayer. Fixture d'entrée (sans touche simulée) : Input System propre.
    /// </summary>
    public class RivalBossTests : InputTestFixture
    {
        const string DemoScene = "Assets/Scenes/Tests/Test_Donjon.unity";

        Dungeon _dungeon;
        PlayerController _player;

        public override void Setup()
        {
            base.Setup();
            GameSettings.SetLocale("fr", false);
        }

        /// <summary>Charge le donjon de démo au sous-sol `floor` et fait poser l'antre (mission d'un tour, remplie).</summary>
        IEnumerator LairAtFloor(int floor)
        {
#if UNITY_EDITOR
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                DemoScene, new LoadSceneParameters(LoadSceneMode.Single));
#else
            yield return null;
#endif
            yield return null;
            _dungeon = Object.FindAnyObjectByType<Dungeon>();
            _player = Object.FindAnyObjectByType<PlayerController>();
            typeof(Dungeon).GetProperty("Floor").SetValue(_dungeon, floor);
            var mission = new Mission(new[] { new MissionGoal(GoalKind.Turns, 1) });
            _dungeon.SetMission(mission);
            yield return null;
            mission.SetTurn(1);
            yield return null;
            Assert.That(_dungeon.Board.BossLair, Is.Not.Null, "l'antre est posée");
        }

        void PutPlayer(Vector2Int cell)
        {
            typeof(PlayerController).GetProperty("Cell").SetValue(_player, cell);
            _player.transform.position = _dungeon.Maze.CellToWorld(cell);
        }

        /// <summary>Une direction depuis le boss avec `count` cases libres en ligne droite (ni mur, ni décor).</summary>
        static int OpenLine(Boss boss, int count)
        {
            for (var d = 0; d < 4; d++)
            {
                var c = boss.Cell;
                var k = 0;
                for (; k < count && boss.Maze.CanStep(c, d); k++)
                {
                    c += Grid.Dirs[d];
                    var e = GridEntity.At<GridEntity>(c);
                    if (e != null && e.BlocksPlayer)
                        break;
                }
                if (k >= count)
                    return d;
            }
            return -1;
        }

        /// <summary>Réveille le boss : le joueur au bout d'une ligne libre de `count` cases.</summary>
        IEnumerator Wake(Boss boss, int dir, int count)
        {
            PutPlayer(boss.Cell + Grid.Dirs[dir] * count);
            yield return boss.TakeTurn(_player);
            Assert.That(boss.IsAwake, Is.True, "réveillé");
            Assert.That(Boss.Current, Is.SameAs(boss), "barre de vie au HUD");
        }

        [UnityTest]
        public IEnumerator ChaqueSousSolASonBoss()
        {
            yield return LairAtFloor(2);
            var golem = GridEntity.AllOf<ElementalGolem>().SingleOrDefault();
            Assert.That(golem, Is.Not.Null, "sous-sol 2 : le golem élémentaire");
            Assert.That(GridEntity.AllOf<Werewolf>(), Is.Empty);
            Assert.That(golem.MaxHealth, Is.EqualTo(14), "pas renforcé à son sous-sol d'origine");

            yield return LairAtFloor(3);
            Assert.That(GridEntity.AllOf<Slayer>().Count, Is.EqualTo(1), "sous-sol 3 : le Slayer");

            yield return LairAtFloor(5);
            golem = GridEntity.AllOf<ElementalGolem>().Single();
            Assert.That(golem.MaxHealth, Is.EqualTo(14 + 3 * 2), "sous-sol 5 : le golem, renforcé de 3 étages");
        }

        [UnityTest]
        public IEnumerator LOndeDeChocDuGolemEstAnnonceeEtSEsquive()
        {
            yield return LairAtFloor(2);
            var golem = GridEntity.AllOf<ElementalGolem>().Single();
            var dir = OpenLine(golem, 3);
            Assert.That(dir, Is.GreaterThanOrEqualTo(0), "une ligne libre devant le golem");
            yield return Wake(golem, dir, 3);

            // À côté : il lève les poings, les cases autour de lui passent au rouge.
            golem.SetAttackWeights(0f, 1f, 0f);
            PutPlayer(golem.Cell + Grid.Dirs[dir]);
            yield return golem.TakeTurn(_player);
            Assert.That(golem.IsRaised, Is.True, "l'onde de choc est annoncée");
            Assert.That(golem.DangerCount, Is.GreaterThanOrEqualTo(3), "cases rouges autour de lui");
            // Le joueur s'écarte de deux cases : rien reçu.
            var health = _player.Health;
            PutPlayer(golem.Cell + Grid.Dirs[dir] * 3);
            yield return golem.TakeTurn(_player);
            Assert.That(_player.Health, Is.EqualTo(health), "esquivée");
            Assert.That(golem.IsRaised, Is.False);
            Assert.That(golem.DangerCount, Is.Zero, "les cases rouges s'effacent");

            // Il recommence, le joueur reste à côté : touché.
            PutPlayer(golem.Cell + Grid.Dirs[dir]);
            yield return golem.TakeTurn(_player);
            Assert.That(golem.IsRaised, Is.True);
            yield return golem.TakeTurn(_player);
            Assert.That(_player.Health, Is.EqualTo(health - Combat.DamageAfterDefense(3, _player.Defense)), "onde de choc à 3");
        }

        [UnityTest]
        public IEnumerator LeRocherDuGolemSuitSaLigne()
        {
            yield return LairAtFloor(2);
            var golem = GridEntity.AllOf<ElementalGolem>().Single();
            var dir = OpenLine(golem, 4);
            Assert.That(dir, Is.GreaterThanOrEqualTo(0), "une ligne libre devant le golem");
            yield return Wake(golem, dir, 4);

            golem.SetAttackWeights(0f, 0f, 1f);
            yield return golem.TakeTurn(_player);
            Assert.That(golem.IsHolding, Is.True, "il soulève un rocher");
            Assert.That(golem.DangerCount, Is.GreaterThanOrEqualTo(4), "la ligne est en rouge");
            // Hors de la ligne : le rocher passe.
            var health = _player.Health;
            var side = Grid.Dirs[(dir + 1) % 4];
            PutPlayer(golem.Cell + Grid.Dirs[dir] * 4 + side * 50);
            yield return golem.TakeTurn(_player);
            Assert.That(_player.Health, Is.EqualTo(health), "esquivé");
            Assert.That(golem.IsHolding, Is.False);

            // Sur la ligne : touché.
            PutPlayer(golem.Cell + Grid.Dirs[dir] * 4);
            yield return golem.TakeTurn(_player);
            Assert.That(golem.IsHolding, Is.True);
            yield return golem.TakeTurn(_player);
            Assert.That(_player.Health, Is.EqualTo(health - Combat.DamageAfterDefense(3, _player.Defense)), "rocher à 3");
        }

        [UnityTest]
        public IEnumerator LeBondDuSlayerEstAnnonceSurLaCaseDuJoueur()
        {
            yield return LairAtFloor(3);
            var slayer = GridEntity.AllOf<Slayer>().Single();
            var dir = OpenLine(slayer, 3);
            Assert.That(dir, Is.GreaterThanOrEqualTo(0), "une ligne libre devant le Slayer");
            yield return Wake(slayer, dir, 3);

            slayer.SetAttackWeights(0f, 0f, 1f, 0f);
            var target = slayer.Cell + Grid.Dirs[dir] * 3;
            yield return slayer.TakeTurn(_player);
            Assert.That(slayer.IsCrouched, Is.True, "il se ramasse");
            Assert.That(slayer.LeapTarget, Is.EqualTo(target), "sur la case du joueur");
            Assert.That(slayer.DangerCount, Is.EqualTo(1));
            // Le joueur s'en va : il retombe sur la case vide.
            var health = _player.Health;
            PutPlayer(target + Grid.Dirs[(dir + 1) % 4] * 50);
            yield return slayer.TakeTurn(_player);
            Assert.That(_player.Health, Is.EqualTo(health), "esquivé");
            Assert.That(slayer.Cell, Is.EqualTo(target), "il atterrit sur la case marquée");
            Assert.That(slayer.DangerCount, Is.Zero);
        }

        [UnityTest]
        public IEnumerator LeSlayerPareEtRiposteEtSonMoulinetTouche()
        {
            yield return LairAtFloor(3);
            var slayer = GridEntity.AllOf<Slayer>().Single();
            var dir = OpenLine(slayer, 3);
            Assert.That(dir, Is.GreaterThanOrEqualTo(0));
            yield return Wake(slayer, dir, 3);

            // En garde : le coup du joueur est paré, la riposte part.
            slayer.SetAttackWeights(0f, 0f, 0f, 1f);
            PutPlayer(slayer.Cell + Grid.Dirs[dir]);
            yield return slayer.TakeTurn(_player);
            Assert.That(slayer.IsGuarding, Is.True, "garde haute");
            var bossHealth = slayer.Health;
            var health = _player.Health;
            slayer.TakeDamage(5);
            Assert.That(slayer.Health, Is.EqualTo(bossHealth), "paré : aucun dégât");
            Assert.That(slayer.IsGuarding, Is.False, "une seule parade");
            yield return new WaitForSeconds(0.6f);
            Assert.That(_player.Health, Is.EqualTo(health - Combat.DamageAfterDefense(3, _player.Defense)), "riposte à 3");

            // Moulinet : annoncé, puis il touche le joueur resté à côté.
            health = _player.Health;
            slayer.SetAttackWeights(0f, 1f, 0f, 0f);
            yield return slayer.TakeTurn(_player);
            Assert.That(slayer.IsWinding, Is.True, "le moulinet est armé");
            Assert.That(slayer.DangerCount, Is.GreaterThanOrEqualTo(3));
            yield return slayer.TakeTurn(_player);
            Assert.That(_player.Health, Is.EqualTo(health - Combat.DamageAfterDefense(3, _player.Defense)), "moulinet à 3");
            Assert.That(slayer.IsWinding, Is.False);
        }
    }
}
