using System;
using System.Collections.Generic;
using UnityEngine;

namespace Deckscent
{
    /// <summary>Une amélioration permanente achetée au camp (chez la sorcière).</summary>
    public enum PermanentUpgrade { Health, Attack, Defense, Hand }

    /// <summary>
    /// Ce qui se vend au camp (docs/hub.md) : les salles verrouillées (chez le cartographe) et les
    /// améliorations permanentes par paliers (chez la sorcière). Asset `Resources/Catalogue`,
    /// réglable dans l'inspecteur ; sans lui, les valeurs par défaut (choix de l'utilisateur).
    /// Une salle qui n'est pas dans la liste est toujours dans la pioche (salle, galerie, salle en L).
    /// </summary>
    [CreateAssetMenu(menuName = "Deckscent/Catalogue du camp", fileName = "Catalogue")]
    public class HubCatalog : ScriptableObject
    {
        [Serializable]
        public class RoomOffer
        {
            [Tooltip("Forme de la salle (identifiant de TileCard.ShapeList).")]
            public string shape;
            [Tooltip("Prix en or.")]
            [Min(0)] public int price;

            public RoomOffer(string shape, int price)
            {
                this.shape = shape;
                this.price = price;
            }
        }

        [Serializable]
        public class UpgradeOffer
        {
            [Tooltip("Ce qui s'améliore.")]
            public PermanentUpgrade kind;
            [Tooltip("Gain par palier (PV max, ATQ, DÉF ou cartes en main).")]
            [Min(1)] public int gain = 1;
            [Tooltip("Prix de chaque palier, dans l'ordre (autant de paliers que de prix).")]
            public int[] prices = Array.Empty<int>();

            public UpgradeOffer(PermanentUpgrade kind, int gain, params int[] prices)
            {
                this.kind = kind;
                this.gain = gain;
                this.prices = prices;
            }

            public int MaxLevel => prices.Length;
        }

        [Tooltip("Salles verrouillées au départ, à débloquer chez le cartographe.")]
        public List<RoomOffer> rooms = new List<RoomOffer>
        {
            new RoomOffer("longue_galerie", 40), new RoomOffer("salle_t", 40), new RoomOffer("salle_z", 40),
            new RoomOffer("salle_u", 60), new RoomOffer("salle_croix", 60), new RoomOffer("grande_salle", 90),
            new RoomOffer("salle_piliers", 120), new RoomOffer("crypte", 150),
        };

        [Tooltip("Améliorations permanentes vendues par la sorcière.")]
        public List<UpgradeOffer> upgrades = new List<UpgradeOffer>
        {
            new UpgradeOffer(PermanentUpgrade.Health, 2, 30, 60, 100, 150, 220),
            new UpgradeOffer(PermanentUpgrade.Attack, 1, 80, 160, 280),
            new UpgradeOffer(PermanentUpgrade.Defense, 1, 80, 160, 280),
            new UpgradeOffer(PermanentUpgrade.Hand, 1, 120, 250),
        };

        static HubCatalog _current;

        /// <summary>Le catalogue du jeu (asset Resources/Catalogue, ou les valeurs par défaut).</summary>
        public static HubCatalog Current
        {
            get
            {
                if (_current == null)
                    _current = Resources.Load<HubCatalog>("Catalogue");
                if (_current == null)
                    _current = CreateInstance<HubCatalog>();
                return _current;
            }
        }

        public RoomOffer Room(string shape) => rooms.Find(r => r.shape == shape);

        public UpgradeOffer Upgrade(PermanentUpgrade kind) => upgrades.Find(u => u.kind == kind);

        /// <summary>La salle peut sortir de la pioche : pas à vendre, ou déjà débloquée.</summary>
        public bool IsRoomAvailable(string shape) => Room(shape) == null || Progression.IsRoomUnlocked(shape);

        /// <summary>Gain total des paliers achetés (0 si rien d'acheté).</summary>
        public int Bonus(PermanentUpgrade kind)
        {
            var offer = Upgrade(kind);
            return offer == null ? 0 : offer.gain * Mathf.Min(Progression.UpgradeLevel(kind), offer.MaxLevel);
        }

        /// <summary>Prix du prochain palier, ou -1 si tout est acheté.</summary>
        public int NextPrice(PermanentUpgrade kind)
        {
            var offer = Upgrade(kind);
            var level = Progression.UpgradeLevel(kind);
            return offer == null || level >= offer.MaxLevel ? -1 : offer.prices[level];
        }

        /// <summary>Achète une salle : faux si elle n'est pas à vendre, déjà là, ou trop chère.</summary>
        public bool BuyRoom(string shape)
        {
            var offer = Room(shape);
            if (offer == null || Progression.IsRoomUnlocked(shape) || !Progression.SpendGold(offer.price))
                return false;
            Progression.UnlockRoom(shape);
            return true;
        }

        /// <summary>Achète le palier suivant : faux si tout est acheté ou trop cher.</summary>
        public bool BuyUpgrade(PermanentUpgrade kind)
        {
            var price = NextPrice(kind);
            if (price < 0 || !Progression.SpendGold(price))
                return false;
            Progression.SetUpgradeLevel(kind, Progression.UpgradeLevel(kind) + 1);
            return true;
        }
    }
}
