using UnityEngine;

namespace BlockJam
{
    /// <summary>Shows a hand dragging a block to its gate until the player does it.</summary>
    public sealed class TutorialHand : MonoBehaviour
    {
        private const float Period = 1.8f;
        private const float MoveShare = 0.6f;

        [SerializeField] private BoardView boardView;
        [SerializeField] private RectTransform hand;

        private Vector2 _from;
        private Vector2 _to;
        private float _time;

        /// <param name="from">Start of the drag in board coordinates.</param>
        /// <param name="to">End of the drag in board coordinates.</param>
        public void Show(Vector2 from, Vector2 to)
        {
            _from = from;
            _to = to;
            _time = 0f;
            gameObject.SetActive(true);
            MoveHand();
        }

        public void Hide() => gameObject.SetActive(false);

        private void LateUpdate()
        {
            _time += Time.deltaTime;
            MoveHand();
        }

        private void MoveHand()
        {
            var t = Mathf.Clamp01(Mathf.Repeat(_time, Period) / (Period * MoveShare));
            hand.position = boardView.BoardToScreen(Vector2.Lerp(_from, _to, Mathf.SmoothStep(0f, 1f, t)));
        }
    }
}
