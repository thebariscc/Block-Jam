using System;
using System.Collections;
using System.Collections.Generic;
using BlockJam.Core;
using UnityEngine;

namespace BlockJam
{
    /// <summary>Runs the game: loads levels, counts down, applies boosters and decides who won.</summary>
    public sealed class GameController : MonoBehaviour
    {
        private enum State
        {
            WaitingForFirstMove,
            Playing,
            SelectingBlock,
            Won,
            Lost
        }

        public const int FreezeSeconds = 10;

        private const float ResultDelay = 0.6f;

        [SerializeField] private BoardView boardView;
        [SerializeField] private DragController dragController;
        [SerializeField] private HudView hud;
        [SerializeField] private PopupView popup;
        [SerializeField] private TutorialHand tutorial;

        private readonly PlayerInventory _inventory = new PlayerInventory();
        private IReadOnlyList<LevelData> _levels;
        private BoardState _board;
        private State _state;
        private BoosterType _selectedBooster;
        private int _levelIndex;
        private float _timeLeft;
        private float _freezeLeft;

        private bool IsLastLevel => _levelIndex == _levels.Count - 1;

        private void Awake()
        {
            // iOS runs at 30 fps unless asked otherwise.
            Application.targetFrameRate = 60;

            _levels = StaticLevels.CreateAll();
            dragController.BlockPicked += OnBlockPicked;
            dragController.BlockExited += FinishIfCleared;
            dragController.BlockSelected += OnBlockSelected;
            hud.RestartClicked += LoadLevel;
            hud.PauseClicked += Pause;
            hud.BoosterClicked += OnBoosterClicked;
        }

        private void Start() => LoadLevel();

        private void Update()
        {
            dragController.IsPaused = popup.IsOpen;
            if (_state != State.Playing || popup.IsOpen)
                return;

            if (_freezeLeft > 0f)
                _freezeLeft -= Time.deltaTime;
            else
                _timeLeft = Mathf.Max(0f, _timeLeft - Time.deltaTime);

            ShowTime();
            if (_timeLeft <= 0f)
                Finish(State.Lost);
        }

        private void LoadLevel()
        {
            StopAllCoroutines();
            var level = _levels[_levelIndex];
            _board = new BoardState(level);
            _timeLeft = level.TimeLimit;
            _freezeLeft = 0f;

            boardView.Build(level);
            dragController.Begin(_board);
            hud.ShowLevel(_levelIndex + 1);
            ShowTime();
            SetState(State.WaitingForFirstMove);

            if (_inventory.TryUnlock(_levelIndex + 1, out var unlocked))
                popup.ShowBoosterUnlocked(unlocked, null);
            hud.ShowInventory(_inventory);

            if (_levelIndex == 0)
                ShowTutorial();
            else
                tutorial.Hide();
        }

        // The first block of the first level only has to go straight to its gate.
        private void ShowTutorial()
        {
            const int id = 0;
            var shape = _board.GetShape(id);
            var center = new Vector2(shape.Width, shape.Height) * 0.5f;
            var origin = _board.GetOrigin(id);
            for (var x = 0; x < _board.Width; x++)
            {
                var target = new GridPos(x, origin.Y);
                if (!_board.CanPlace(id, target) || !_board.TryGetExit(id, target, out _))
                    continue;
                tutorial.Show(new Vector2(origin.X, origin.Y) + center, new Vector2(target.X, target.Y) + center);
                return;
            }
        }

        private void SetState(State state)
        {
            _state = state;
            dragController.IsSelecting = state == State.SelectingBlock;
            hud.SetPlaying(state == State.Playing || state == State.SelectingBlock);
            hud.ShowSelection(state == State.SelectingBlock ? _selectedBooster : (BoosterType?)null);
        }

        private void ShowTime() => hud.ShowTime(_timeLeft, _freezeLeft > 0f);

        private void OnBlockPicked()
        {
            tutorial.Hide();
            if (_state == State.WaitingForFirstMove)
                SetState(State.Playing);
        }

        private void Pause()
        {
            if (_state != State.Won && _state != State.Lost)
                popup.ShowPaused(null);
        }

        private void OnBoosterClicked(BoosterType type)
        {
            if (!_inventory.IsUnlocked(type))
                return;

            // Tapping the waiting booster again puts it back.
            if (_state == State.SelectingBlock)
            {
                SetState(State.Playing);
                if (_selectedBooster == type)
                    return;
            }

            if (_inventory.GetCount(type) == 0)
            {
                OpenShop(type);
            }
            else if (type == BoosterType.FreezeTimer)
            {
                UseBooster(type);
                _freezeLeft += FreezeSeconds;
            }
            else
            {
                _selectedBooster = type;
                SetState(State.SelectingBlock);
            }
        }

        private void OnBlockSelected(int id)
        {
            UseBooster(_selectedBooster);
            if (_selectedBooster == BoosterType.ColorVacuum)
                ClearColor(_board.GetColor(id));
            else
                ClearBlock(id);

            SetState(State.Playing);
            FinishIfCleared();
        }

        private void UseBooster(BoosterType type)
        {
            if (!_inventory.TryUse(type))
                throw new InvalidOperationException($"There is no {type} left.");
            hud.ShowInventory(_inventory);
        }

        private void OpenShop(BoosterType type)
        {
            popup.ShowShop(type, PlayerInventory.BoosterPrice, _inventory.CanBuy(type), Buy, () => { });

            void Buy()
            {
                _inventory.TryBuy(type);
                hud.ShowInventory(_inventory);
            }
        }

        private void ClearColor(BlockColor color)
        {
            for (var id = 0; id < _board.BlockCount; id++)
                if (_board.IsOnBoard(id) && _board.GetColor(id) == color)
                    ClearBlock(id);
        }

        private void ClearBlock(int id)
        {
            _board.Remove(id);
            boardView.GetBlock(id).Pop();
        }

        private void FinishIfCleared()
        {
            if (_board.IsCleared)
                Finish(State.Won);
        }

        private void Finish(State result)
        {
            dragController.Stop();
            SetState(result);
            StartCoroutine(ShowResult());
        }

        private IEnumerator ShowResult()
        {
            // Lets the last block finish leaving before the popup covers the board.
            yield return new WaitForSeconds(ResultDelay);
            if (_state == State.Won)
                popup.ShowLevelComplete(PlayerInventory.LevelReward, IsLastLevel, LoadNextLevel);
            else
                popup.ShowTimeUp(LoadLevel);
        }

        private void LoadNextLevel()
        {
            _inventory.CollectLevelReward();
            _levelIndex = IsLastLevel ? 0 : _levelIndex + 1;
            LoadLevel();
        }
    }
}
