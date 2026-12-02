using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Deckscent.Tests
{
    /// <summary>
    /// Sauvegarde de suspension (docs/sauvegarde.md) : on sauvegarde un étage en cours dans le
    /// donjon de démo, on recharge la scène, on reprend, et tout est revenu à l'identique (plateau,
    /// main, mission, joueur, or, monstres et leurs PV, boss éveillé, décor) ; la sauvegarde est
    /// effacée à la reprise. Fichier à part, dans le dossier temporaire. Sans touche simulée :
    /// pas d'InputTestFixture (elle échoue juste après un test ordinaire, comme SpawnerTests).
    /// </summary>
    public class SuspendSaveTests
    {
        const string DemoScene = "Assets/Scenes/Tests/Test_Donjon.unity";
        string _previousPath;

        [SetUp]
        public void Setup()
        {
            GameSettings.SetLocale("fr", false);
            _previousPath = SuspendSave.FilePath;
            SuspendSave.FilePath = Path.Combine(Application.temporaryCachePath, "expedition_test.json");
            SuspendSave.Delete();
        }

        [TearDown]
        public void TearDown()
        {
            SuspendSave.Delete();
            SuspendSave.FilePath = _previousPath;
            SuspendSave.Pending = null;
        }

        static IEnumerator LoadDemo()
        {
#if UNITY_EDITOR
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                DemoScene, new LoadSceneParameters(LoadSceneMode.Single));
#else
            yield return null;
#endif
            yield return null;
        }

        static string Signature(SuspendSave.Data d) =>
            string.Join("|", d.entities.Select(e => $"{e.kind}@{e.cell}:{e.health}:{e.flag}:{e.group}:{e.tile}").OrderBy(s => s));

        [UnityTest]
        public IEnumerator UnEtageSauvegardeSeRetrouveALIdentiqueEtLaSauvegardeSEfface()
        {
            yield return LoadDemo();
            var dungeon = Object.FindAnyObjectByType<Dungeon>();
            var player = Object.FindAnyObjectByType<PlayerController>();

            // Un étage en cours : sous-sol 2, antre posée, golem réveillé et blessé, un slime blessé,
            // le joueur blessé avec de l'or, une partie de la mission faite.
            typeof(Dungeon).GetProperty("Floor").SetValue(dungeon, 2);
            var mission = new Mission(new[] { new MissionGoal(GoalKind.Turns, 1), new MissionGoal(GoalKind.Monsters, 2) });
            dungeon.SetMission(mission);
            yield return null;
            mission.SetTurn(1);
            mission.Report(GoalKind.Monsters, 2);
            yield return null;
            Assert.That(dungeon.Board.BossLair, Is.Not.Null, "l'antre est posée");
            var golem = GridEntity.AllOf<ElementalGolem>().Single();
            golem.RestoreState(golem.MaxHealth - 3, true, false);
            var slime = GridEntity.AllOf<Slime>().First();
            slime.RestoreHealth(1);
            player.TakeDamage(3);
            Gold.Restore(42);
            var expectedHealth = player.Health;

            Assert.That(SuspendSave.Save(anyScene: true), Is.True, "sauvegardé");
            Assert.That(SuspendSave.Exists, Is.True);
            var saved = SuspendSave.Read();
            var tiles = dungeon.Board.PlacedTiles().Count;
            var layout = dungeon.Board.ToLayout();
            var hand = string.Join(",", dungeon.Deck.Hand.Select(c => c.ShapeId + c.Content));
            var cell = player.Cell;

            // Reprise dans une scène neuve.
            Assert.That(SuspendSave.BeginResume(), Is.True);
            Assert.That(SuspendSave.Exists, Is.False, "effacée dès la reprise");
            yield return LoadDemo();
            yield return null;
            dungeon = Object.FindAnyObjectByType<Dungeon>();
            player = Object.FindAnyObjectByType<PlayerController>();

            Assert.That(dungeon.Floor, Is.EqualTo(2), "sous-sol");
            Assert.That(dungeon.Board.PlacedTiles().Count, Is.EqualTo(tiles), "tuiles");
            Assert.That(dungeon.Board.ToLayout(), Is.EqualTo(layout), "plan du labyrinthe");
            Assert.That(dungeon.Board.BossLair, Is.Not.Null, "antre");
            Assert.That(string.Join(",", dungeon.Deck.Hand.Select(c => c.ShapeId + c.Content)), Is.EqualTo(hand), "main");
            Assert.That(dungeon.Mission.Goals.Single(g => g.Kind == GoalKind.Monsters).Progress, Is.EqualTo(2), "mission");
            Assert.That(player.Cell, Is.EqualTo(cell), "case du joueur");
            Assert.That(player.Health, Is.EqualTo(expectedHealth), "PV du joueur");
            Assert.That(Gold.Carried, Is.EqualTo(42), "or porté");

            var golemBack = GridEntity.AllOf<ElementalGolem>().Single();
            Assert.That(golemBack.IsAwake, Is.True, "golem toujours éveillé");
            Assert.That(golemBack.Health, Is.EqualTo(golemBack.MaxHealth - 3), "PV du golem");
            Assert.That(GridEntity.AllOf<Slime>().Any(s => s.Health == 1), Is.True, "le slime blessé");
            var again = SuspendSave.Capture();
            Assert.That(Signature(again), Is.EqualTo(Signature(saved)), "tout ce qui vit sur les cases");
        }

        [UnityTest]
        public IEnumerator HorsDeLaSceneDeJeuOnNeSauvegardePas()
        {
            yield return LoadDemo();
            Assert.That(SuspendSave.CanSave(), Is.False, "scène de test");
            Assert.That(SuspendSave.Save(), Is.False);
            Assert.That(SuspendSave.Exists, Is.False);
        }
    }
}
