using System;
using BlockJam.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BlockJam
{
    /// <summary>One of the round booster buttons: locked, owned (with a count) or for sale (with a plus).</summary>
    public sealed class BoosterButton : MonoBehaviour
    {
        private const float SelectedScale = 1.12f;

        private static readonly Color DimmedColor = new Color(0.55f, 0.57f, 0.66f);

        [SerializeField] private BoosterType type;
        [SerializeField] private Button button;
        [SerializeField] private GameObject icon;
        [SerializeField] private GameObject countBadge;
        [SerializeField] private Text countText;
        [SerializeField] private GameObject plusBadge;
        [SerializeField] private GameObject lockGroup;
        [SerializeField] private Text lockText;

        public event Action<BoosterType> Clicked;

        public void Show(PlayerInventory inventory)
        {
            var isUnlocked = inventory.IsUnlocked(type);
            var count = inventory.GetCount(type);
            icon.SetActive(isUnlocked);
            lockGroup.SetActive(!isUnlocked);
            lockText.text = $"Lv.{PlayerInventory.GetUnlockLevel(type)}";
            countBadge.SetActive(isUnlocked && count > 0);
            countText.text = count.ToString();
            plusBadge.SetActive(isUnlocked && count == 0);
        }

        /// <summary>Boosters only work while the clock is running and look darker otherwise.</summary>
        public void SetUsable(bool isUsable)
        {
            button.interactable = isUsable;
            foreach (var graphic in GetComponentsInChildren<Graphic>(true))
                graphic.canvasRenderer.SetColor(isUsable ? Color.white : DimmedColor);
        }

        public void SetSelected(BoosterType? selected) =>
            transform.localScale = Vector3.one * (selected == type ? SelectedScale : 1f);

        private void Awake() => button.onClick.AddListener(() => Clicked?.Invoke(type));
    }
}
