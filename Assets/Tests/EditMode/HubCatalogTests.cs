using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace Deckscent.Tests
{
    /// <summary>Boutiques du camp (docs/hub.md) : salles à débloquer, améliorations par paliers, pioche filtrée.</summary>
    public class HubCatalogTests
    {
        string _savedPath, _testPath;
        HubCatalog _catalog;

        [SetUp]
        public void SetUp()
        {
            _savedPath = Progression.FilePath;
            _testPath = Path.Combine(Application.temporaryCachePath, "progression_hubtests.json");
            Progression.FilePath = _testPath;
            Progression.Reset();
            _catalog = ScriptableObject.CreateInstance<HubCatalog>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_catalog);
            Progression.FilePath = _savedPath;
            if (File.Exists(_testPath))
                File.Delete(_testPath);
        }

        [Test]
        public void LesPetitesSallesSontLaDesLeDepartLesAutresSontAVendre()
        {
            Assert.That(_catalog.rooms.Count, Is.EqualTo(8));
            foreach (var free in new[] { "salle", "galerie", "salle_l", "couloir", "virage" })
                Assert.That(_catalog.IsRoomAvailable(free), Is.True, free);
            foreach (var offer in _catalog.rooms)
                Assert.That(_catalog.IsRoomAvailable(offer.shape), Is.False, offer.shape + " verrouillée");
            Assert.That(_catalog.Room("crypte").price, Is.EqualTo(150));
        }

        [Test]
        public void AcheterUneSalleCouteSonPrixEtLaDebloquePourToujours()
        {
            Assert.That(_catalog.BuyRoom("grande_salle"), Is.False, "pas d'or");
            Progression.AddGold(100);
            Assert.That(_catalog.BuyRoom("grande_salle"), Is.True);
            Assert.That(Progression.Gold, Is.EqualTo(10));
            Assert.That(_catalog.IsRoomAvailable("grande_salle"), Is.True);
            Assert.That(_catalog.BuyRoom("grande_salle"), Is.False, "déjà débloquée");
            Progression.FilePath = _testPath; // relit le fichier
            Assert.That(Progression.IsRoomUnlocked("grande_salle"), Is.True, "sauvegardé");
        }

        [Test]
        public void LesAmeliorationsSAchetentParPaliersDePlusEnPlusChers()
        {
            Progression.AddGold(1000);
            Assert.That(_catalog.NextPrice(PermanentUpgrade.Health), Is.EqualTo(30));
            Assert.That(_catalog.BuyUpgrade(PermanentUpgrade.Health), Is.True);
            Assert.That(_catalog.BuyUpgrade(PermanentUpgrade.Health), Is.True);
            Assert.That(_catalog.Bonus(PermanentUpgrade.Health), Is.EqualTo(4), "2 paliers de +2 PV");
            Assert.That(_catalog.NextPrice(PermanentUpgrade.Health), Is.EqualTo(100));
            Assert.That(Progression.Gold, Is.EqualTo(1000 - 30 - 60));

            Assert.That(_catalog.BuyUpgrade(PermanentUpgrade.Hand), Is.True);
            Assert.That(_catalog.BuyUpgrade(PermanentUpgrade.Hand), Is.True);
            Assert.That(_catalog.NextPrice(PermanentUpgrade.Hand), Is.EqualTo(-1), "tout acheté");
            Assert.That(_catalog.BuyUpgrade(PermanentUpgrade.Hand), Is.False);
            Assert.That(_catalog.Bonus(PermanentUpgrade.Hand), Is.EqualTo(2));
        }

        [Test]
        public void LaPiocheNeDonnePasDeSalleVerrouilleeEtLaMainGrandit()
        {
            var settings = new DeckSettings { roomChance = 1f, maxRoomsPerFloor = 999 };
            var deck = new TileDeck(settings, 7, 0, _catalog.IsRoomAvailable, 2);
            Assert.That(deck.Hand.Count, Is.EqualTo(settings.handSize + 2), "main agrandie");
            for (var i = 0; i < 200; i++)
            {
                var card = deck.DrawCard();
                Assert.That(_catalog.IsRoomAvailable(card.ShapeId), Is.True, card.ShapeId + " ne devrait pas sortir");
            }
        }
    }
}
