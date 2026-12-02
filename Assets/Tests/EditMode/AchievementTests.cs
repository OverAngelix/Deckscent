using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Deckscent.Tests
{
    /// <summary>Les succès (docs/succes.md) et leurs compteurs, sur un fichier de progression temporaire.</summary>
    public class AchievementTests
    {
        string _savedPath, _testPath;

        [SetUp]
        public void SetUp()
        {
            _savedPath = Progression.FilePath;
            _testPath = Path.Combine(Application.temporaryCachePath, "progression_succes.json");
            Progression.FilePath = _testPath;
            Progression.Reset();
        }

        [TearDown]
        public void TearDown()
        {
            Progression.FilePath = _savedPath;
            if (File.Exists(_testPath))
                File.Delete(_testPath);
        }

        [Test]
        public void UneQuinzaineDeSuccesAuxIdentifiantsUniquesEtTraduits()
        {
            Assert.That(Achievements.All.Count, Is.InRange(15, 20));
            Assert.That(Achievements.All.Select(a => a.Id).Distinct().Count(), Is.EqualTo(Achievements.All.Count));
            foreach (var a in Achievements.All)
            {
                Assert.That(Loc.Fr.ContainsKey(a.NameKey) && Loc.En.ContainsKey(a.NameKey), a.NameKey);
                Assert.That(Loc.Fr.ContainsKey(a.DescKey) && Loc.En.ContainsKey(a.DescKey), a.DescKey);
            }
        }

        [Test]
        public void UnSuccesNeSeDebloqueQuUneFoisEtResteApresRelecture()
        {
            Assert.That(Achievements.Unlock("mort"), Is.True);
            Assert.That(Achievements.Unlock("mort"), Is.False, "déjà débloqué");
            Progression.FilePath = _testPath; // oublie l'état en mémoire, relit le fichier
            Assert.That(Achievements.Get("mort").Unlocked, Is.True);
            Assert.That(Achievements.UnlockedCount, Is.EqualTo(1));
        }

        [Test]
        public void LesCassesComptentSurToutesLesExpeditions()
        {
            Achievements.Count(Achievements.Breaks);
            Assert.That(Achievements.Get("casse_1").Unlocked, Is.True, "premier vase");
            Assert.That(Achievements.Get("casse_30").Unlocked, Is.False);
            Achievements.Count(Achievements.Breaks, 28);
            Assert.That(Achievements.Get("casse_30").Progress, Is.EqualTo(29));
            Achievements.Count(Achievements.Breaks);
            Assert.That(Achievements.Get("casse_30").Unlocked, Is.True, "30 casses");
            Assert.That(Achievements.Get("casse_50").Unlocked, Is.False);
            Achievements.Count(Achievements.Breaks, 20);
            Assert.That(Achievements.Get("casse_50").Unlocked, Is.True, "50 casses");
        }

        [Test]
        public void LeCampDebloqueLesSuccesDesSallesEtDesAmeliorations()
        {
            var catalog = HubCatalog.Current;
            Achievements.CheckHub();
            Assert.That(Achievements.Get("premiere_salle").Unlocked, Is.False);
            Progression.UnlockRoom(catalog.rooms[0].shape);
            Achievements.CheckHub();
            Assert.That(Achievements.Get("premiere_salle").Unlocked, Is.True);
            Assert.That(Achievements.Get("toutes_salles").Unlocked, Is.False);
            foreach (var r in catalog.rooms)
                Progression.UnlockRoom(r.shape);
            Achievements.CheckHub();
            Assert.That(Achievements.Get("toutes_salles").Unlocked, Is.True);

            Progression.SetUpgradeLevel(catalog.upgrades[0].kind, 1);
            Achievements.CheckHub();
            Assert.That(Achievements.Get("premiere_amelioration").Unlocked, Is.True);
            Assert.That(Achievements.Get("toutes_ameliorations").Unlocked, Is.False);
            foreach (var u in catalog.upgrades)
                Progression.SetUpgradeLevel(u.kind, u.MaxLevel);
            Achievements.CheckHub();
            Assert.That(Achievements.Get("toutes_ameliorations").Unlocked, Is.True);
        }

        [Test]
        public void LOrMisALAbriSAdditionneJusquA500()
        {
            Achievements.Count(Achievements.BankedGold, 300);
            Assert.That(Achievements.Get("or_500").Unlocked, Is.False);
            Achievements.Count(Achievements.BankedGold, 250);
            Assert.That(Achievements.Get("or_500").Unlocked, Is.True);
        }
    }
}
