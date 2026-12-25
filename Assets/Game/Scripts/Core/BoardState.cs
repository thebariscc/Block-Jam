using System;
using System.Collections.Generic;
using System.Linq;

namespace BlockJam.Core
{
    /// <summary>
    /// The rules of the game: which cells are taken, how far a block can be dragged and when it
    /// may leave through a gate. Has no Unity dependency so it can be tested, and later solved,
    /// without a scene.
    /// </summary>
    public sealed class BoardState
    {
        private const int Empty = -1;
        private const float Epsilon = 0.001f;
        private const float SlideStep = 0.2f;

        private readonly LevelData _level;
        private readonly int[,] _cells;
        private readonly List<BlockData> _blocks = new List<BlockData>();
        private readonly List<GridPos> _origins = new List<GridPos>();
        private readonly List<bool> _onBoard = new List<bool>();

        public int Width => _level.Width;
        public int Height => _level.Height;

        /// <summary>How many blocks there have been so far, with the ones that have left. Ids go from 0 up to this.</summary>
        public int BlockCount => _blocks.Count;

        public int RemainingBlocks { get; private set; }
        public bool IsCleared => RemainingBlocks == 0;

        /// <summary>How many blocks have left, through a gate or because of a booster. This is what breaks the ice.</summary>
        public int ClearedBlocks { get; private set; }

        public BoardState(LevelData level)
        {
            _level = level;
            _cells = new int[level.Width, level.Height];
            for (var x = 0; x < level.Width; x++)
                for (var y = 0; y < level.Height; y++)
                    _cells[x, y] = Empty;

            foreach (var block in level.Blocks)
                Add(block);
        }

        public bool IsOnBoard(int id) => _onBoard[id];
        public GridPos GetOrigin(int id) => _origins[id];
        public BlockShape GetShape(int id) => _blocks[id].Shape;
        public BlockColor GetColor(int id) => _blocks[id].Color;

        /// <summary>How many more blocks have to leave before the ice around a block breaks.</summary>
        public int GetIce(int id) => GetIceLeft(_blocks[id].Ice);

        /// <summary>How many more blocks have to leave before the ice on a gate breaks.</summary>
        public int GetIce(Gate gate) => GetIceLeft(gate.Ice);

        /// <summary>A frozen block cannot be moved.</summary>
        public bool IsFrozen(int id) => GetIce(id) > 0;

        /// <summary>Returns the block covering a cell, or -1 when the cell is empty or outside the board.</summary>
        public int BlockAt(GridPos cell) => IsInside(cell.X, cell.Y) ? _cells[cell.X, cell.Y] : Empty;

        /// <summary>Returns every cell that is covered by a block.</summary>
        public IEnumerable<GridPos> GetTakenCells()
        {
            for (var x = 0; x < Width; x++)
                for (var y = 0; y < Height; y++)
                    if (_cells[x, y] != Empty)
                        yield return new GridPos(x, y);
        }

        public bool CanPlace(int id, GridPos origin) => IsFree(id, origin.X, origin.Y);

        public void Place(int id, GridPos origin)
        {
            if (!_onBoard[id])
                throw new InvalidOperationException($"Block {id} has already left the board.");
            if (!CanPlace(id, origin))
                throw new InvalidOperationException($"Block {id} does not fit at {origin}.");

            Fill(id, Empty);
            _origins[id] = origin;
            Fill(id, id);
        }

        /// <summary>
        /// Moves a block from (x, y) towards a target without passing through walls or other
        /// blocks, sliding along whatever it touches. Positions are fractional while dragging.
        /// </summary>
        public void Slide(int id, ref float x, ref float y, float targetX, float targetY)
        {
            var maxSteps = (int)((Math.Abs(targetX - x) + Math.Abs(targetY - y)) / SlideStep) + 4;
            for (var i = 0; i < maxSteps; i++)
            {
                var movedX = SlideAxis(id, ref x, ref y, targetX - x, targetY - y, true);
                var movedY = SlideAxis(id, ref y, ref x, targetY - y, targetX - x, false);
                if (!movedX && !movedY)
                    return;
            }
        }

        /// <summary>Finds the gate a block standing at <paramref name="origin"/> can leave through.</summary>
        public bool TryGetExit(int id, GridPos origin, out Gate exit)
        {
            foreach (var gate in _level.Gates)
            {
                if (GetIce(gate) == 0 && IsAtGate(id, origin, gate) && IsPathClear(id, origin, gate.Outward))
                {
                    exit = gate;
                    return true;
                }
            }

            exit = null;
            return false;
        }

        public void Remove(int id)
        {
            if (!_onBoard[id])
                return;
            TakeOff(id);
            ClearedBlocks++;
        }

        /// <summary>
        /// Destroys one cell of a block. The block itself is removed, and whatever is left of it
        /// becomes new blocks: one, or more when the block falls apart. They keep the ice of the block,
        /// and it only counts as cleared when nothing is left of it.
        /// </summary>
        public void DestroyCell(GridPos cell)
        {
            var id = BlockAt(cell);
            if (id == Empty)
                throw new ArgumentException($"There is no block at {cell}.", nameof(cell));

            var rest = GetShape(id).Cells.Select(c => _origins[id] + c).Where(c => c != cell).ToList();
            if (rest.Count == 0)
            {
                Remove(id);
                return;
            }

            TakeOff(id);
            while (rest.Count > 0)
                Add(BlockData.FromCells(GetColor(id), TakePiece(rest), _blocks[id].Ice));
        }

        private void Add(BlockData block)
        {
            var id = _blocks.Count;
            _blocks.Add(block);
            _origins.Add(block.Origin);
            _onBoard.Add(true);
            if (!CanPlace(id, block.Origin))
                throw new ArgumentException($"Block {id} overlaps another block or leaves the board.", nameof(block));
            Fill(id, id);
            RemainingBlocks++;
        }

        private void TakeOff(int id)
        {
            Fill(id, Empty);
            _onBoard[id] = false;
            RemainingBlocks--;
        }

        private int GetIceLeft(int ice) => Math.Max(0, ice - ClearedBlocks);

        // Moves the first cell and everything connected to it out of the list.
        private static List<GridPos> TakePiece(List<GridPos> cells)
        {
            var piece = new List<GridPos> { cells[0] };
            cells.RemoveAt(0);
            for (var i = 0; i < piece.Count; i++)
            {
                foreach (var neighbour in cells.Where(c => Math.Abs(c.X - piece[i].X) + Math.Abs(c.Y - piece[i].Y) == 1).ToList())
                {
                    piece.Add(neighbour);
                    cells.Remove(neighbour);
                }
            }

            return piece;
        }

        // Moves along one axis. "main" is the axis being moved, "cross" the other one.
        private bool SlideAxis(int id, ref float main, ref float cross, float delta, float crossDelta, bool mainIsX)
        {
            if (Math.Abs(delta) < Epsilon)
                return false;

            var next = main + Clamp(delta, -SlideStep, SlideStep);
            if (IsFree(id, next, cross, mainIsX))
            {
                main = next;
                return true;
            }

            // Close the remaining gap to whatever is in the way.
            var edge = delta > 0 ? (float)Math.Ceiling(main - Epsilon) : (float)Math.Floor(main + Epsilon);
            if (Math.Abs(edge - main) > Epsilon && IsFree(id, edge, cross, mainIsX))
            {
                main = edge;
                return true;
            }

            // A finger is never perfectly aligned with a one-cell gap, so line the block up for it.
            var aligned = (float)Math.Round(cross);
            if (Math.Abs(delta) >= Math.Abs(crossDelta) && Math.Abs(aligned - cross) > Epsilon && IsFree(id, next, aligned, mainIsX))
            {
                main = next;
                cross = aligned;
                return true;
            }

            return false;
        }

        private bool IsFree(int id, float main, float cross, bool mainIsX) =>
            mainIsX ? IsFree(id, main, cross) : IsFree(id, cross, main);

        // A block between two cells needs both of them.
        private bool IsFree(int id, float x, float y)
        {
            var minX = (int)Math.Floor(x + Epsilon);
            var maxX = (int)Math.Ceiling(x - Epsilon);
            var minY = (int)Math.Floor(y + Epsilon);
            var maxY = (int)Math.Ceiling(y - Epsilon);

            foreach (var cell in GetShape(id).Cells)
            {
                for (var cx = minX; cx <= maxX; cx++)
                {
                    for (var cy = minY; cy <= maxY; cy++)
                    {
                        if (!IsInside(cell.X + cx, cell.Y + cy))
                            return false;
                        var other = _cells[cell.X + cx, cell.Y + cy];
                        if (other != Empty && other != id)
                            return false;
                    }
                }
            }

            return true;
        }

        private bool IsAtGate(int id, GridPos origin, Gate gate)
        {
            if (gate.Color != GetColor(id))
                return false;

            var shape = GetShape(id);
            switch (gate.Side)
            {
                case BoardSide.Top: return origin.Y + shape.Height == Height && gate.Covers(origin.X, shape.Width);
                case BoardSide.Bottom: return origin.Y == 0 && gate.Covers(origin.X, shape.Width);
                case BoardSide.Left: return origin.X == 0 && gate.Covers(origin.Y, shape.Height);
                default: return origin.X + shape.Width == Width && gate.Covers(origin.Y, shape.Height);
            }
        }

        // The hollow side of an L or T can still hold another block between it and the gate.
        private bool IsPathClear(int id, GridPos origin, GridPos direction)
        {
            foreach (var cell in GetShape(id).Cells)
            {
                for (var p = origin + cell + direction; IsInside(p.X, p.Y); p += direction)
                {
                    var other = _cells[p.X, p.Y];
                    if (other != Empty && other != id)
                        return false;
                }
            }

            return true;
        }

        private void Fill(int id, int value)
        {
            foreach (var cell in GetShape(id).Cells)
            {
                var p = _origins[id] + cell;
                _cells[p.X, p.Y] = value;
            }
        }

        private bool IsInside(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

        private static float Clamp(float value, float min, float max) => Math.Max(min, Math.Min(max, value));
    }
}
