using System;
using BlockJam.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BlockJam
{
    /// <summary>One of the round booster buttons: locked, owned (with a count) or for sale (with a plus).</summary>
    public sealed class BoosterButton : MonoBehaviour
    {
        private static readonly Color DimmedColor = new Color(0.55f, 0.57f, 0.66f);

        [SerializeField] private BoosterType type;
        [SerializeField] private Button button;
        [SerializeField] private GameObject selectedRing;
        [SerializeField] private GameObject icon;
        [SerializeField] private GameObject countBadge;
        [SerializeField] private Text countText;
        [SerializeField] private GameObject plusBadge;
        [SerializeField] private GameObject lockGroup;
        [SerializeField] private Text lockText;

        public event Action<BoosterType> Clicked;

        /// <summary>
        /// Boosters only work while the clock is running and look darker otherwise. One that has run
        /// out can be bought before the first move as well.
        /// </summary>
        public void Show(PlayerInventory inventory, bool canUse, bool canBuy)
        {
            var isUnlocked = inventory.IsUnlocked(type);
            var count = inventory.GetCount(type);
            var isForSale = isUnlocked && count == 0;
            icon.SetActive(isUnlocked);
            lockGroup.SetActive(!isUnlocked);
            lockText.text = $"Lv.{PlayerInventory.GetUnlockLevel(type)}";
            countBadge.SetActive(isUnlocked && count > 0);
            countText.text = count.ToString();
            plusBadge.SetActive(isForSale);

            // Comes last, because parts that are still hidden cannot be dimmed.
            var isActive = isForSale ? canBuy : canUse;
            button.interactable = isActive;
            foreach (var graphic in GetComponentsInChildren<Graphic>(true))
                graphic.canvasRenderer.SetColor(isActive ? Color.white : DimmedColor);
        }

        public void SetSelected(BoosterType? selected) => selectedRing.SetActive(selected == type);

        private void Awake() => button.onClick.AddListener(() => Clicked?.Invoke(type));
    }
}
