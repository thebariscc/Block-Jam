using System;
using BlockJam.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BlockJam
{
    /// <summary>Turns touches (or the mouse in the Editor) into block moves on the board.</summary>
    public sealed class DragController : MonoBehaviour
    {
        private const int None = -1;
        private const float PickTolerance = 0.4f;
        private const float GateTolerance = 0.1f;

        [SerializeField] private BoardView boardView;

        private BoardState _board;
        private int _blockId = None;
        private Vector2 _position;
        private Vector2 _grabOffset;

        public event Action BlockPicked;
        public event Action BlockExited;

        public void Begin(BoardState board)
        {
            _board = board;
            _blockId = None;
        }

        /// <summary>Drops the held block and ignores input until the next level starts.</summary>
        public void Stop()
        {
            if (_board != null && _blockId != None)
                Drop();
            _board = null;
        }

        private void Update()
        {
            var pointer = Pointer.current;
            if (_board == null || pointer == null)
                return;
            if (!boardView.TryScreenToBoard(pointer.position.ReadValue(), out var pointerPosition))
                return;

            if (_blockId == None)
            {
                if (pointer.press.wasPressedThisFrame)
                    TryPick(pointerPosition);
            }
            else if (pointer.press.isPressed)
            {
                Drag(pointerPosition);
            }
            else
            {
                Drop();
            }
        }

        private void TryPick(Vector2 pointerPosition)
        {
            var id = FindBlock(pointerPosition);
            if (id == None)
                return;

            var origin = _board.GetOrigin(id);
            _blockId = id;
            _position = new Vector2(origin.X, origin.Y);
            _grabOffset = pointerPosition - _position;
            boardView.GetBlock(id).MoveTo(_position.x, _position.y, true);
            BlockPicked?.Invoke();
        }

        private void Drag(Vector2 pointerPosition)
        {
            var target = pointerPosition - _grabOffset;
            _board.Slide(_blockId, ref _position.x, ref _position.y, target.x, target.y);

            var origin = NearestCell();
            if (_board.TryGetExit(_blockId, origin, out var gate) && IsTouching(gate, origin))
                Exit(origin, gate);
            else
                boardView.GetBlock(_blockId).MoveTo(_position.x, _position.y, true);
        }

        private void Drop()
        {
            var origin = NearestCell();
            _board.Place(_blockId, origin);
            boardView.GetBlock(_blockId).MoveTo(origin.X, origin.Y, false);
            _blockId = None;
        }

        private void Exit(GridPos origin, Gate gate)
        {
            var view = boardView.GetBlock(_blockId);
            _board.Remove(_blockId);
            _blockId = None;
            view.Exit(origin, gate);
            BlockExited?.Invoke();
        }

        private GridPos NearestCell() => new GridPos(Mathf.RoundToInt(_position.x), Mathf.RoundToInt(_position.y));

        private bool IsTouching(Gate gate, GridPos origin)
        {
            var distance = gate.IsHorizontal ? _position.y - origin.Y : _position.x - origin.X;
            return Mathf.Abs(distance) < GateTolerance;
        }

        // Fingers are imprecise, so a touch just beside a block still picks it up.
        private int FindBlock(Vector2 point)
        {
            var id = BlockAt(point);
            for (var i = 0; id == None && i < 8; i++)
            {
                var angle = i * Mathf.PI / 4f;
                id = BlockAt(point + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * PickTolerance);
            }

            return id;
        }

        private int BlockAt(Vector2 point) => _board.BlockAt(new GridPos(Mathf.FloorToInt(point.x), Mathf.FloorToInt(point.y)));
    }
}
