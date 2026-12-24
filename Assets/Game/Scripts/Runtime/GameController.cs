using System;
using System.Collections;
using System.Collections.Generic;
using BlockJam.Core;
using UnityEngine;

namespace BlockJam
{
    /// <summary>
    /// Runs the game: loads levels, counts down, applies boosters, decides who won and saves the
    /// progress.
    /// </summary>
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

        private PlayerInventory _inventory;
        private IReadOnlyList<LevelData> _levels;
        private BoardState _board;
        private State _state;
        private BoosterType _selectedBooster;
        private int _levelIndex;
        private float _timeLeft;
        private float _freezeLeft;

        private bool IsPlaying => _state == State.Playing || _state == State.SelectingBlock;
        private bool IsOver => _state == State.Won || _state == State.Lost;

        private void Awake()
        {
            // iOS runs at 30 fps unless asked otherwise.
            Application.targetFrameRate = 60;

            _levels = StaticLevels.CreateAll();
            Restore(SaveStorage.Load());
            dragController.BlockPicked += OnBlockPicked;
            dragController.BlockExited += FinishIfCleared;
            dragController.CellSelected += OnCellSelected;
            hud.RestartClicked += LoadLevel;
            hud.PauseClicked += Pause;
            hud.BoosterClicked += OnBoosterClicked;
        }

        private void Start() => LoadLevel();

        // Leaving the app must not cost time: the player comes back to the pause popup.
        private void OnApplicationPause(bool isPaused)
        {
            if (isPaused && IsPlaying && !popup.IsOpen)
                Pause();
        }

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
                Finish(State.Lost, () => popup.ShowTimeUp(LoadLevel));
        }

        private void Restore(SaveData save)
        {
            _inventory = new PlayerInventory(save);

            // An update of the game may come with fewer levels than before.
            _levelIndex = Mathf.Clamp(save.levelIndex, 0, _levels.Count - 1);
        }

        private void Save()
        {
            var save = new SaveData { levelIndex = _levelIndex };
            _inventory.WriteTo(save);
            SaveStorage.Write(save);
        }

        private void ResetGame()
        {
            Restore(new SaveData());
            LoadLevel();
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

            if (_inventory.TryUnlock(_levelIndex + 1, out var unlocked))
                popup.ShowBoosterUnlocked(unlocked);
            Save();
            SetState(State.WaitingForFirstMove);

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
            ShowInventory();

            var waitingBooster = state == State.SelectingBlock ? _selectedBooster : (BoosterType?)null;
            hud.ShowSelection(waitingBooster);
            if (waitingBooster == BoosterType.Rocket)
                boardView.ShowTargets(_board.GetTakenCells());
            else
                boardView.HideTargets();
        }

        private void ShowInventory() => hud.ShowInventory(_inventory, IsPlaying, !IsOver);

        private void ShowTime() => hud.ShowTime(_timeLeft, _freezeLeft > 0f);

        private void OnBlockPicked()
        {
            tutorial.Hide();
            if (_state == State.WaitingForFirstMove)
                SetState(State.Playing);
        }

        private void Pause()
        {
            if (!IsOver)
                popup.ShowPaused(() => popup.ShowResetConfirmation(ResetGame, Pause));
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

        private void OnCellSelected(GridPos cell)
        {
            var id = _board.BlockAt(cell);
            UseBooster(_selectedBooster);
            if (_selectedBooster == BoosterType.Rocket)
                DestroyCell(id, cell);
            else if (_selectedBooster == BoosterType.Hammer)
                ClearBlock(id);
            else
                ClearColor(_board.GetColor(id));

            SetState(State.Playing);
            FinishIfCleared();
        }

        private void UseBooster(BoosterType type)
        {
            if (!_inventory.TryUse(type))
                throw new InvalidOperationException($"There is no {type} left.");
            ShowInventory();
            Save();
        }

        private void OpenShop(BoosterType type)
        {
            popup.ShowShop(type, PlayerInventory.BoosterPrice, _inventory.Coins, Buy);

            void Buy()
            {
                _inventory.TryBuy(type);
                ShowInventory();
                Save();
            }
        }

        private void DestroyCell(int id, GridPos cell)
        {
            var firstPiece = _board.BlockCount;
            _board.DestroyCell(cell);
            boardView.BreakBlock(id, _board.GetColor(id), cell);
            for (var piece = firstPiece; piece < _board.BlockCount; piece++)
                boardView.AddBlock(_board.GetColor(piece), _board.GetShape(piece), _board.GetOrigin(piece));
            Haptics.Play(HapticType.Shatter);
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
            if (!_board.IsCleared)
                return;

            // Counts at once, so that closing the game on the next screen does not undo the level.
            var isLastLevel = _levelIndex == _levels.Count - 1;
            _levelIndex = isLastLevel ? 0 : _levelIndex + 1;
            _inventory.CollectLevelReward();
            Save();

            Finish(State.Won, () => popup.ShowLevelComplete(PlayerInventory.LevelReward, isLastLevel, LoadLevel));
        }

        private void Finish(State result, Action showResult)
        {
            dragController.Stop();
            SetState(result);
            StartCoroutine(ShowLater());

            // Lets the last block finish leaving before the popup covers the board.
            IEnumerator ShowLater()
            {
                yield return new WaitForSeconds(ResultDelay);
                showResult();
            }
        }
    }
}
