using System;
using System.Collections;
using BlockJam.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BlockJam
{
    /// <summary>The full-screen messages: level results, new boosters, the booster shop and pause.</summary>
    public sealed class PopupView : MonoBehaviour
    {
        private const float OpenDuration = 0.25f;
        private const float RaySpeed = 20f;

        [SerializeField] private GameObject panel;
        [SerializeField] private RectTransform content;
        [SerializeField] private RectTransform rays;
        [SerializeField] private Text titleText;
        [SerializeField] private Image iconImage;
        [SerializeField] private Text messageText;
        [SerializeField] private Text detailText;
        [SerializeField] private Button mainButton;
        [SerializeField] private Text mainButtonText;
        [SerializeField] private GameObject amountRow;
        [SerializeField] private Text amountText;
        [SerializeField] private Button closeButton;

        [Header("Sprites")]
        [SerializeField] private Sprite blueButton;
        [SerializeField] private Sprite greenButton;
        [SerializeField] private Sprite greyButton;
        [SerializeField] private Sprite coinsIcon;
        [SerializeField] private Sprite clockIcon;
        [Tooltip("In the order of BoosterType.")]
        [SerializeField] private Sprite[] boosterIcons;

        private Action _onMain;
        private Action _onClose;

        public bool IsOpen => panel.activeSelf;

        public void ShowLevelComplete(int coins, bool isLastLevel, Action onContinue)
        {
            SetTexts(isLastLevel ? "ALL LEVELS\nCOMPLETE!" : "LEVEL\nCOMPLETE!", "", "");
            SetButton(isLastLevel ? "Play again" : "Continue", blueButton, coins);
            Open(coinsIcon, onContinue);
        }

        public void ShowTimeUp(Action onRetry)
        {
            SetTexts("TIME'S UP!", "", "");
            SetButton("Try again", greenButton);
            Open(clockIcon, onRetry);
        }

        public void ShowPaused(Action onResume)
        {
            SetTexts("PAUSED", "", "");
            SetButton("Resume", greenButton);
            Open(clockIcon, onResume);
        }

        public void ShowBoosterUnlocked(BoosterType type, Action onClaim)
        {
            SetTexts("NEW\nBOOSTER!", $"You have unlocked\nthe <color=#FFC629>{GetName(type)}</color>!", GetDescription(type));
            SetButton("Claim", greenButton);
            Open(boosterIcons[(int)type], onClaim);
        }

        public void ShowShop(BoosterType type, int price, bool canBuy, Action onBuy, Action onClose)
        {
            SetTexts(GetName(type).ToUpperInvariant(), GetDescription(type), canBuy ? "" : "Not enough coins");
            SetButton("Buy", canBuy ? greenButton : greyButton, price);
            Open(boosterIcons[(int)type], onBuy, onClose);
            mainButton.interactable = canBuy;
        }

        private void Awake()
        {
            mainButton.onClick.AddListener(() => Close(_onMain));
            closeButton.onClick.AddListener(() => Close(_onClose));
        }

        private void Update()
        {
            if (IsOpen)
                rays.Rotate(0f, 0f, RaySpeed * Time.unscaledDeltaTime);
        }

        private void SetTexts(string title, string message, string detail)
        {
            titleText.text = title;
            messageText.text = message;
            detailText.text = detail;
        }

        private void SetButton(string label, Sprite sprite, int? amount = null)
        {
            mainButtonText.text = label;
            mainButton.image.sprite = sprite;
            mainButton.interactable = true;
            amountRow.SetActive(amount.HasValue);
            amountText.text = amount.ToString();
        }

        private void Open(Sprite icon, Action onMain, Action onClose = null)
        {
            iconImage.sprite = icon;
            _onMain = onMain;
            _onClose = onClose;
            closeButton.gameObject.SetActive(onClose != null);
            panel.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(Grow());
        }

        // Closes first, because the action may open the next popup.
        private void Close(Action action)
        {
            panel.SetActive(false);
            action?.Invoke();
        }

        private IEnumerator Grow()
        {
            for (var time = 0f; time < OpenDuration; time += Time.unscaledDeltaTime)
            {
                var t = time / OpenDuration;
                content.localScale = Vector3.one * (0.7f + 0.3f * Mathf.Sin(t * Mathf.PI * 0.65f) / Mathf.Sin(Mathf.PI * 0.65f));
                yield return null;
            }

            content.localScale = Vector3.one;
        }

        private static string GetName(BoosterType type)
        {
            switch (type)
            {
                case BoosterType.FreezeTimer: return "Freeze Timer";
                case BoosterType.Rocket: return "Rocket";
                case BoosterType.Hammer: return "Hammer";
                default: return "Color Vacuum";
            }
        }

        private static string GetDescription(BoosterType type)
        {
            switch (type)
            {
                case BoosterType.FreezeTimer: return $"Stops the clock for {GameController.FreezeSeconds} seconds";
                case BoosterType.Rocket: return "Clears the block you pick";
                case BoosterType.Hammer: return "Smashes the block you pick";
                default: return "Clears every block of the color you pick";
            }
        }
    }
}
