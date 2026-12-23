using System;
using System.Collections.Generic;
using System.Linq;

namespace BlockJam.Core
{
    /// <summary>
    /// The cells a block covers, relative to its origin. The origin is the bottom-left corner
    /// of the bounding box, so every cell has non-negative coordinates.
    /// </summary>
    public sealed class BlockShape
    {
        public IReadOnlyList<GridPos> Cells { get; }
        public int Width { get; }
        public int Height { get; }

        public BlockShape(IEnumerable<GridPos> cells)
        {
            var list = cells.ToList();
            if (list.Count == 0)
                throw new ArgumentException("A shape needs at least one cell.", nameof(cells));

            var min = new GridPos(list.Min(c => c.X), list.Min(c => c.Y));
            Cells = list.Select(c => c - min).ToArray();
            Width = Cells.Max(c => c.X) + 1;
            Height = Cells.Max(c => c.Y) + 1;
        }

        public bool Contains(GridPos cell) => Cells.Contains(cell);
    }
}
