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
        [Tooltip("Stacks everything below, so that texts and buttons that are not used leave no gap.")]
        [SerializeField] private CanvasGroup content;
        [SerializeField] private RectTransform rays;
        [SerializeField] private Text titleText;
        [SerializeField] private Image iconImage;
        [SerializeField] private Text messageText;
        [SerializeField] private Text detailText;
        [SerializeField] private PopupButton mainButton;
        [SerializeField] private PopupButton secondButton;
        [SerializeField] private Button closeButton;

        [Header("Sprites")]
        [SerializeField] private Sprite blueButton;
        [SerializeField] private Sprite greenButton;
        [SerializeField] private Sprite greyButton;
        [SerializeField] private Sprite redButton;
        [SerializeField] private Sprite coinsIcon;
        [SerializeField] private Sprite clockIcon;
        [SerializeField] private Sprite pauseIcon;
        [SerializeField] private Sprite resetIcon;
        [Tooltip("In the order of BoosterType.")]
        [SerializeField] private Sprite[] boosterIcons;

        public event Action ButtonClicked;

        public bool IsOpen => panel.activeSelf;

        public void ShowLevelComplete(int coins, bool isLastLevel, Action onContinue)
        {
            SetContent(coinsIcon, isLastLevel ? "ALL LEVELS\nCOMPLETE!" : "LEVEL\nCOMPLETE!");
            mainButton.Show(isLastLevel ? "Play again" : "Continue", blueButton, () => Close(onContinue), coins);
            Open();
        }

        public void ShowTimeUp(Action onRetry)
        {
            SetContent(clockIcon, "TIME'S UP!");
            mainButton.Show("Try again", greenButton, () => Close(onRetry));
            Open();
        }

        public void ShowPaused(Action onReset)
        {
            SetContent(pauseIcon, "PAUSED");
            mainButton.Show("Resume", greenButton, () => Close());
            secondButton.Show("Reset", redButton, () => Close(onReset));
            Open();
        }

        // "Cancel" comes up where the pause popup has "Reset", so that tapping twice by accident
        // does not delete anything.
        public void ShowResetConfirmation(Action onReset, Action onCancel)
        {
            SetContent(resetIcon, "RESET\nGAME?", "You will start again at level 1", "Your coins and boosters will be lost");
            mainButton.Show("Cancel", blueButton, () => Close(onCancel));
            secondButton.Show("Reset", redButton, () => Close(onReset));
            Open();
        }

        public void ShowBoosterUnlocked(BoosterType type)
        {
            SetContent(GetIcon(type), "NEW\nBOOSTER!", $"You have unlocked\nthe <color=#FFC629>{GetName(type)}</color>!", GetDescription(type));
            mainButton.Show("Claim", greenButton, () => Close());
            Open();
        }

        public void ShowShop(BoosterType type, int price, int coins, Action onBuy)
        {
            var canBuy = coins >= price;
            SetContent(GetIcon(type), GetName(type).ToUpperInvariant(), GetDescription(type), canBuy ? "" : $"You need {price - coins} more coins");
            mainButton.Show("Buy", canBuy ? greenButton : greyButton, () => Close(onBuy), price, canBuy);
            closeButton.gameObject.SetActive(true);
            Open();
        }

        private void Awake() => closeButton.onClick.AddListener(() => Close());

        private void Update()
        {
            if (IsOpen)
                rays.Rotate(0f, 0f, RaySpeed * Time.unscaledDeltaTime);
        }

        private void SetContent(Sprite icon, string title, string message = "", string detail = "")
        {
            iconImage.sprite = icon;
            titleText.text = title;
            SetText(messageText, message);
            SetText(detailText, detail);
            secondButton.Hide();
            closeButton.gameObject.SetActive(false);
        }

        private static void SetText(Text target, string text)
        {
            target.text = text;
            target.gameObject.SetActive(text.Length > 0);
        }

        private void Open()
        {
            panel.SetActive(true);
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)content.transform);
            rays.position = iconImage.transform.position;
            StopAllCoroutines();
            StartCoroutine(Grow());
        }

        // Closes first, because the action may open the next popup.
        private void Close(Action action = null)
        {
            panel.SetActive(false);
            ButtonClicked?.Invoke();
            action?.Invoke();
        }

        private IEnumerator Grow()
        {
            // A tap meant for the board must not hit a button that has only just appeared.
            content.interactable = false;
            for (var time = 0f; time < OpenDuration; time += Time.unscaledDeltaTime)
            {
                // Overshoots a little before it settles.
                var t = time / OpenDuration;
                content.transform.localScale = Vector3.one * (0.7f + 0.3f * Mathf.Sin(t * Mathf.PI * 0.65f) / Mathf.Sin(Mathf.PI * 0.65f));
                yield return null;
            }

            content.transform.localScale = Vector3.one;
            content.interactable = true;
        }

        private Sprite GetIcon(BoosterType type) => boosterIcons[(int)type];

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
                case BoosterType.Rocket: return "Destroys one square of a block";
                case BoosterType.Hammer: return "Smashes a whole block";
                default: return "Clears all blocks of one color";
            }
        }
    }
}
