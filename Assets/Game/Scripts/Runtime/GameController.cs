using System.Collections;
using System.Collections.Generic;
using BlockJam.Core;
using UnityEngine;

namespace BlockJam
{
    /// <summary>Runs the game: loads levels, counts down and decides when a level is won or lost.</summary>
    public sealed class GameController : MonoBehaviour
    {
        private enum State
        {
            WaitingForFirstMove,
            Playing,
            Won,
            Lost
        }

        private const float ResultDelay = 0.5f;

        [SerializeField] private BoardView boardView;
        [SerializeField] private DragController dragController;
        [SerializeField] private HudView hud;

        private IReadOnlyList<LevelData> _levels;
        private BoardState _board;
        private State _state;
        private int _levelIndex;
        private float _timeLeft;

        private bool IsLastLevel => _levelIndex == _levels.Count - 1;

        private void Awake()
        {
            // iOS runs at 30 fps unless asked otherwise.
            Application.targetFrameRate = 60;

            _levels = StaticLevels.CreateAll();
            dragController.BlockPicked += OnBlockPicked;
            dragController.BlockExited += OnBlockExited;
            hud.RestartClicked += LoadLevel;
            hud.ResultClicked += OnResultClicked;
        }

        private void Start() => LoadLevel();

        private void Update()
        {
            if (_state != State.Playing)
                return;

            _timeLeft = Mathf.Max(0f, _timeLeft - Time.deltaTime);
            hud.ShowTime(_timeLeft);
            if (_timeLeft <= 0f)
                Finish(State.Lost);
        }

        private void LoadLevel()
        {
            StopAllCoroutines();
            var level = _levels[_levelIndex];
            _board = new BoardState(level);
            _timeLeft = level.TimeLimit;
            _state = State.WaitingForFirstMove;

            boardView.Build(level);
            hud.ShowLevel(_levelIndex + 1);
            hud.ShowTime(_timeLeft);
            dragController.Begin(_board);
        }

        private void OnBlockPicked()
        {
            if (_state == State.WaitingForFirstMove)
                _state = State.Playing;
        }

        private void OnBlockExited()
        {
            if (_board.IsCleared)
                Finish(State.Won);
        }

        private void OnResultClicked()
        {
            if (_state == State.Won)
                _levelIndex = IsLastLevel ? 0 : _levelIndex + 1;
            LoadLevel();
        }

        private void Finish(State result)
        {
            _state = result;
            dragController.Stop();
            StartCoroutine(ShowResult());
        }

        private IEnumerator ShowResult()
        {
            // Lets the last block finish leaving before the panel covers the board.
            yield return new WaitForSeconds(ResultDelay);
            if (_state == State.Lost)
                hud.ShowResult("Time's up!", "Try again");
            else if (IsLastLevel)
                hud.ShowResult("All levels complete!", "Play again");
            else
                hud.ShowResult("Level complete!", "Next level");
        }
    }
}
