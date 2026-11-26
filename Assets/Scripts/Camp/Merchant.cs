using System.Collections;
using UnityEngine;

namespace Deckscent
{
    /// <summary>
    /// Un marchand du camp, derrière son étal (docs/hub.md) : le cartographe vend les salles, la
    /// sorcière les améliorations permanentes. Avancer vers son étal (ou Interact) ouvre sa
    /// boutique (<see cref="ShopScreen"/>). L'étal occupe sa case.
    /// </summary>
    public class Merchant : CampObstacle, IInteractable
    {
        [Tooltip("Ce qu'il vend : les salles (cartographe) ou les améliorations (sorcière).")]
        [SerializeField] ShopScreen.Kind kind;

        public ShopScreen.Kind Kind => kind;
        public bool CanInteract => IsActive;

        public IEnumerator Interact(PlayerController player)
        {
            var shop = FindAnyObjectByType<ShopScreen>();
            if (shop == null)
                yield break;
            shop.Open(kind);
            while (shop.IsOpen)
                yield return null;
        }
    }
}
