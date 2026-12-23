using System.Collections.Generic;

namespace BlockJam.Core
{
    /// <summary>
    /// Fixed levels for the prototype. The comments give the smallest number of drags that clears
    /// each board, counting one drag as moving a block anywhere it can reach.
    /// </summary>
    public static class StaticLevels
    {
        public static IReadOnlyList<LevelData> CreateAll() => new[]
        {
            // 3 drags: every block has a free way out, teaches dragging and matching colours.
            LevelData.FromMap(60f,
                new[]
                {
                    "AA..",
                    "....",
                    ".BB.",
                    "...C",
                    "...C"
                },
                new Dictionary<char, BlockColor>
                {
                    ['A'] = BlockColor.Red,
                    ['B'] = BlockColor.Blue,
                    ['C'] = BlockColor.Green
                },
                new Gate(BlockColor.Red, BoardSide.Top, 2, 2),
                new Gate(BlockColor.Blue, BoardSide.Left, 1, 2),
                new Gate(BlockColor.Green, BoardSide.Right, 2, 2)),

            // 8 drags: only one block can leave at the start, so the order matters.
            LevelData.FromMap(90f,
                new[]
                {
                    "EE.CC",
                    "E..CC",
                    ".AA..",
                    ".AAFF",
                    "B.DDF",
                    "BBD.."
                },
                new Dictionary<char, BlockColor>
                {
                    ['A'] = BlockColor.Red,
                    ['B'] = BlockColor.Blue,
                    ['C'] = BlockColor.Green,
                    ['D'] = BlockColor.Green,
                    ['E'] = BlockColor.Blue,
                    ['F'] = BlockColor.Red
                },
                new Gate(BlockColor.Red, BoardSide.Left, 1, 2),
                new Gate(BlockColor.Blue, BoardSide.Top, 1, 3),
                new Gate(BlockColor.Green, BoardSide.Right, 1, 3)),

            // 11 drags: crowded board with L and T shapes.
            LevelData.FromMap(120f,
                new[]
                {
                    "DD...G",
                    "DFFFGG",
                    "..FA..",
                    "...AAE",
                    ".H..EE",
                    "CHHBBB",
                    "CC..B."
                },
                new Dictionary<char, BlockColor>
                {
                    ['A'] = BlockColor.Red,
                    ['B'] = BlockColor.Blue,
                    ['C'] = BlockColor.Green,
                    ['D'] = BlockColor.Yellow,
                    ['E'] = BlockColor.Red,
                    ['F'] = BlockColor.Red,
                    ['G'] = BlockColor.Red,
                    ['H'] = BlockColor.Blue
                },
                new Gate(BlockColor.Red, BoardSide.Right, 3, 3),
                new Gate(BlockColor.Blue, BoardSide.Right, 1, 2),
                new Gate(BlockColor.Green, BoardSide.Top, 2, 2),
                new Gate(BlockColor.Yellow, BoardSide.Bottom, 2, 3))
        };
    }
}
