using System;
using BlockJam.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BlockJam
{
    /// <summary>Everything around the board: level, countdown, coins, restart, pause and boosters.</summary>
    public sealed class HudView : MonoBehaviour
    {
        private const int LowTimeSeconds = 10;

        private static readonly Color TimeColor = Color.white;
        private static readonly Color LowTimeColor = new Color(1f, 0.55f, 0.5f);
        private static readonly Color FrozenTimeColor = new Color(0.55f, 0.95f, 1f);
        private static readonly Color DimmedColor = new Color(0.62f, 0.62f, 0.68f);

        [SerializeField] private RectTransform safeArea;
        [SerializeField] private Text levelText;
        [SerializeField] private Text timeText;
        [SerializeField] private Text coinText;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button pauseButton;
        [SerializeField] private BoosterButton[] boosterButtons;
        [SerializeField] private GameObject selectionHint;

        private Rect _appliedSafeArea;
        private int _shownSeconds = -1;

        public event Action RestartClicked;
        public event Action PauseClicked;
        public event Action<BoosterType> BoosterClicked;

        public void ShowLevel(int number) => levelText.text = number.ToString();

        public void ShowTime(float timeLeft, bool isFrozen)
        {
            var seconds = Mathf.CeilToInt(timeLeft);
            if (seconds != _shownSeconds)
            {
                _shownSeconds = seconds;
                timeText.text = $"{seconds / 60:00}:{seconds % 60:00}";
            }

            timeText.color = isFrozen ? FrozenTimeColor : seconds <= LowTimeSeconds ? LowTimeColor : TimeColor;
        }

        /// <param name="isPlaying">There is nothing to restart or boost before the first move.</param>
        /// <param name="canBuy">Whether boosters are for sale at the moment.</param>
        public void ShowInventory(PlayerInventory inventory, bool isPlaying, bool canBuy)
        {
            coinText.text = inventory.Coins.ToString();
            restartButton.interactable = isPlaying;
            restartButton.targetGraphic.canvasRenderer.SetColor(isPlaying ? Color.white : DimmedColor);
            foreach (var boosterButton in boosterButtons)
                boosterButton.Show(inventory, isPlaying, canBuy);
        }

        /// <summary>Highlights the booster that is waiting for a block, or none.</summary>
        public void ShowSelection(BoosterType? booster)
        {
            selectionHint.SetActive(booster.HasValue);
            selectionHint.GetComponent<Text>().text = booster == BoosterType.Rocket ? "Tap a target" : "Tap a block";
            foreach (var boosterButton in boosterButtons)
                boosterButton.SetSelected(booster);
        }

        private void Awake()
        {
            restartButton.onClick.AddListener(() => RestartClicked?.Invoke());
            pauseButton.onClick.AddListener(() => PauseClicked?.Invoke());
            foreach (var boosterButton in boosterButtons)
                boosterButton.Clicked += type => BoosterClicked?.Invoke(type);
            ApplySafeArea();
        }

        private void Update()
        {
            if (_appliedSafeArea != Screen.safeArea)
                ApplySafeArea();
        }

        // Keeps the HUD clear of the notch and the home indicator.
        private void ApplySafeArea()
        {
            _appliedSafeArea = Screen.safeArea;
            var screen = new Vector2(Screen.width, Screen.height);
            safeArea.anchorMin = _appliedSafeArea.min / screen;
            safeArea.anchorMax = _appliedSafeArea.max / screen;
        }
    }
}
