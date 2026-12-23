using System;
using UnityEngine;
using UnityEngine.UI;

namespace BlockJam
{
    /// <summary>A button of a popup, with an amount of coins below its label when it is about coins.</summary>
    public sealed class PopupButton : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Text label;
        [SerializeField] private GameObject coinRow;
        [SerializeField] private Text coinText;

        private Action _onClick;

        public void Show(string text, Sprite sprite, Action onClick, int? coins = null, bool isEnabled = true)
        {
            label.text = text;
            button.image.sprite = sprite;
            button.interactable = isEnabled;
            coinRow.SetActive(coins.HasValue);
            coinText.text = coins.ToString();
            _onClick = onClick;
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        private void Awake() => button.onClick.AddListener(() => _onClick());
    }
}
