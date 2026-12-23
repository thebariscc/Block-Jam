using System;
using UnityEngine;
using UnityEngine.UI;

namespace BlockJam
{
    /// <summary>Level number, countdown, restart button and the win/lose panel.</summary>
    public sealed class HudView : MonoBehaviour
    {
        private const int LowTimeSeconds = 10;

        private static readonly Color TimeColor = Color.white;
        private static readonly Color LowTimeColor = new Color(1f, 0.42f, 0.38f);

        [SerializeField] private RectTransform safeArea;
        [SerializeField] private Text levelText;
        [SerializeField] private Text timeText;
        [SerializeField] private Button restartButton;
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private Text resultText;
        [SerializeField] private Button resultButton;
        [SerializeField] private Text resultButtonText;

        private Rect _appliedSafeArea;
        private int _shownSeconds = -1;

        public event Action RestartClicked;
        public event Action ResultClicked;

        public void ShowLevel(int number)
        {
            levelText.text = $"Level {number}";
            resultPanel.SetActive(false);
        }

        public void ShowTime(float timeLeft)
        {
            var seconds = Mathf.CeilToInt(timeLeft);
            if (seconds == _shownSeconds)
                return;
            _shownSeconds = seconds;
            timeText.text = $"{seconds / 60}:{seconds % 60:00}";
            timeText.color = seconds <= LowTimeSeconds ? LowTimeColor : TimeColor;
        }

        public void ShowResult(string message, string buttonLabel)
        {
            resultText.text = message;
            resultButtonText.text = buttonLabel;
            resultPanel.SetActive(true);
        }

        private void Awake()
        {
            restartButton.onClick.AddListener(() => RestartClicked?.Invoke());
            resultButton.onClick.AddListener(() => ResultClicked?.Invoke());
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
