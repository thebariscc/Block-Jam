using System;
using System.Collections.Generic;
using System.Linq;

namespace BlockJam.Core
{
    public sealed class BlockData
    {
        public BlockColor Color { get; }
        public BlockShape Shape { get; }
        public GridPos Origin { get; }

        public BlockData(BlockColor color, BlockShape shape, GridPos origin)
        {
            Color = color;
            Shape = shape;
            Origin = origin;
        }
    }

    /// <summary>Immutable description of a level: what the board looks like before the first move.</summary>
    public sealed class LevelData
    {
        public const char EmptyCell = '.';

        public int Width { get; }
        public int Height { get; }
        public float TimeLimit { get; }
        public IReadOnlyList<BlockData> Blocks { get; }
        public IReadOnlyList<Gate> Gates { get; }

        public LevelData(int width, int height, float timeLimit, IReadOnlyList<BlockData> blocks, IReadOnlyList<Gate> gates)
        {
            Width = width;
            Height = height;
            TimeLimit = timeLimit;
            Blocks = blocks;
            Gates = gates;
        }

        /// <summary>
        /// Builds a level from a text map. Rows go from top to bottom, '.' is an empty cell and
        /// every other character is one block, coloured through <paramref name="colors"/>.
        /// </summary>
        public static LevelData FromMap(float timeLimit, string[] rows, IReadOnlyDictionary<char, BlockColor> colors, params Gate[] gates)
        {
            var height = rows.Length;
            var width = rows[0].Length;
            if (rows.Any(r => r.Length != width))
                throw new ArgumentException("Every row of the map must have the same length.", nameof(rows));

            var cells = new SortedDictionary<char, List<GridPos>>();
            for (var row = 0; row < height; row++)
            {
                for (var x = 0; x < width; x++)
                {
                    var symbol = rows[row][x];
                    if (symbol == EmptyCell)
                        continue;
                    if (!colors.ContainsKey(symbol))
                        throw new ArgumentException($"Block '{symbol}' has no colour.", nameof(colors));
                    if (!cells.TryGetValue(symbol, out var list))
                        cells[symbol] = list = new List<GridPos>();
                    list.Add(new GridPos(x, height - 1 - row));
                }
            }

            var blocks = new List<BlockData>();
            foreach (var pair in cells)
            {
                var origin = new GridPos(pair.Value.Min(c => c.X), pair.Value.Min(c => c.Y));
                blocks.Add(new BlockData(colors[pair.Key], new BlockShape(pair.Value), origin));
            }

            return new LevelData(width, height, timeLimit, blocks, gates);
        }
    }
}
