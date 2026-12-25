using System;
using BlockJam.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace BlockJam
{
    /// <summary>Turns touches (or the mouse in the Editor) into block moves on the board.</summary>
    public sealed class DragController : MonoBehaviour
    {
        private const int None = -1;
        private const float PickTolerance = 0.4f;

        [SerializeField] private BoardView boardView;

        private BoardState _board;
        private int _blockId = None;
        private Vector2 _position;
        private Vector2 _grabOffset;
        private bool _isPaused;

        // The finger or mouse button that holds the block, and where it is.
        private ButtonControl _press;
        private Vector2Control _pointer;

        public event Action BlockPicked;
        public event Action BlockPlaced;
        public event Action BlockExited;
        public event Action<GridPos> CellSelected;

        /// <summary>While on, a touch reports the cell of a block under it instead of dragging the block.</summary>
        public bool IsSelecting { get; set; }

        /// <summary>Ignores input, for example while a popup covers the board.</summary>
        public bool IsPaused
        {
            get => _isPaused;
            set
            {
                _isPaused = value;
                if (value)
                    PutDown();
            }
        }

        public void Begin(BoardState board)
        {
            _board = board;
            _blockId = None;
            IsSelecting = false;
        }

        /// <summary>Puts the held block down and ignores input until the next level starts.</summary>
        public void Stop()
        {
            PutDown();
            _board = null;
        }

        private void Update()
        {
            if (_board == null || IsPaused)
                return;

            if (_blockId == None)
                FindPress();
            else if (_press.isPressed)
                Drag();
            else
                Release();
        }

        // Looks at every finger. The shortcut for the first one, Pointer.press, would ignore a new
        // touch while another finger rests on the edge of the screen.
        private void FindPress()
        {
            foreach (var device in InputSystem.devices)
            {
                if (device is Touchscreen touchscreen)
                {
                    foreach (var touch in touchscreen.touches)
                        if (TryPress(touch.press, touch.position))
                            return;
                }
                else if (device is Pointer pointer && TryPress(pointer.press, pointer.position))
                {
                    return;
                }
            }
        }

        private bool TryPress(ButtonControl press, Vector2Control pointer)
        {
            if (!press.wasPressedThisFrame || !boardView.TryScreenToBoard(pointer.ReadValue(), out var position))
                return false;
            if (!TryFindBlock(position, out var cell))
                return false;
            if (!IsSelecting && _board.IsFrozen(_board.BlockAt(cell)))
                return false;

            _press = press;
            _pointer = pointer;
            if (IsSelecting)
                CellSelected?.Invoke(cell);
            else
                Pick(_board.BlockAt(cell), position);
            return true;
        }

        private void Pick(int id, Vector2 pointerPosition)
        {
            var origin = _board.GetOrigin(id);
            _blockId = id;
            _position = new Vector2(origin.X, origin.Y);
            _grabOffset = pointerPosition - _position;
            boardView.GetBlock(id).MoveTo(_position.x, _position.y, true);
            BlockPicked?.Invoke();
        }

        private void Drag()
        {
            if (!boardView.TryScreenToBoard(_pointer.ReadValue(), out var pointerPosition))
                return;
            var target = pointerPosition - _grabOffset;
            _board.Slide(_blockId, ref _position.x, ref _position.y, target.x, target.y);
            boardView.GetBlock(_blockId).MoveTo(_position.x, _position.y, true);
        }

        // A block only leaves when it is let go at its gate, so it can be dragged past the gate freely.
        private void Release()
        {
            var origin = NearestCell();
            if (_board.TryGetExit(_blockId, origin, out var gate))
            {
                Exit(origin, gate);
                BlockExited?.Invoke();
            }
            else
            {
                Place(origin);
                BlockPlaced?.Invoke();
            }
        }

        private void PutDown()
        {
            if (_board != null && _blockId != None)
                Place(NearestCell());
        }

        private void Place(GridPos origin)
        {
            _board.Place(_blockId, origin);
            boardView.GetBlock(_blockId).MoveTo(origin.X, origin.Y, false);
            _blockId = None;
        }

        private void Exit(GridPos origin, Gate gate)
        {
            _board.Remove(_blockId);
            boardView.ExitBlock(_blockId, origin, gate);
            _blockId = None;
        }

        private GridPos NearestCell() => new GridPos(Mathf.RoundToInt(_position.x), Mathf.RoundToInt(_position.y));

        // Fingers are imprecise, so a touch just beside a block still picks it up.
        private bool TryFindBlock(Vector2 point, out GridPos cell)
        {
            cell = CellAt(point);
            for (var i = 0; _board.BlockAt(cell) == None && i < 8; i++)
            {
                var angle = i * Mathf.PI / 4f;
                cell = CellAt(point + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * PickTolerance);
            }

            return _board.BlockAt(cell) != None;
        }

        private static GridPos CellAt(Vector2 point) => new GridPos(Mathf.FloorToInt(point.x), Mathf.FloorToInt(point.y));
    }
}
