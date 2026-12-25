using System;
using System.Collections.Generic;
using System.Linq;
using BlockJam.Core;
using NUnit.Framework;

namespace BlockJam.Tests
{
    public sealed class BoardStateTests
    {
        private readonly Dictionary<char, BlockColor> _colors = new Dictionary<char, BlockColor>
        {
            ['A'] = BlockColor.Red,
            ['B'] = BlockColor.Blue,
            ['C'] = BlockColor.Green,
            ['D'] = BlockColor.Yellow
        };

        // Block ids follow the alphabetical order of the letters in the map: A is 0, B is 1.
        private const int A = 0;
        private const int B = 1;
        private const int C = 2;
        private const int D = 3;

        private BoardState Board(string[] rows, params Gate[] gates) =>
            Board(rows, new Dictionary<char, int>(), gates);

        private BoardState Board(string[] rows, Dictionary<char, int> ice, params Gate[] gates) =>
            new BoardState(LevelData.FromMap(60f, rows, _colors, ice, gates));

        [Test]
        public void MapRowsAreReadFromTopToBottom()
        {
            var board = Board(new[] { "A..", "...", "..B" });

            Assert.AreEqual(new GridPos(0, 2), board.GetOrigin(A));
            Assert.AreEqual(new GridPos(2, 0), board.GetOrigin(B));
        }

        [Test]
        public void SlideStopsAtWall()
        {
            var board = Board(new[] { "A..." });
            float x = 0, y = 0;

            board.Slide(A, ref x, ref y, 10f, 0f);

            Assert.AreEqual(3f, x, 0.01f);
            Assert.AreEqual(0f, y, 0.01f);
        }

        [Test]
        public void SlideStopsAtOtherBlockEvenWhenDraggedFarPastIt()
        {
            var board = Board(new[] { "A..B...." });
            float x = 0, y = 0;

            board.Slide(A, ref x, ref y, 7f, 0f);

            Assert.AreEqual(2f, x, 0.01f);
        }

        [Test]
        public void SlideGoesAlongAnObstacle()
        {
            var board = Board(new[] { "..B", "A.B", "..." });
            float x = 0, y = 1;

            board.Slide(A, ref x, ref y, 2f, 0f);

            Assert.AreEqual(2f, x, 0.01f);
            Assert.AreEqual(0f, y, 0.01f);
        }

        [Test]
        public void SlideLinesUpWithAOneCellGap()
        {
            // Two separate blocks on the right with a gap one cell high between them.
            var cell = new BlockShape(new[] { new GridPos(0, 0) });
            var board = new BoardState(new LevelData(3, 3, 60f, new[]
            {
                new BlockData(BlockColor.Red, cell, new GridPos(0, 1)),
                new BlockData(BlockColor.Blue, cell, new GridPos(1, 0)),
                new BlockData(BlockColor.Blue, cell, new GridPos(1, 2))
            }, Array.Empty<Gate>()));
            float x = 0, y = 1.3f;

            board.Slide(0, ref x, ref y, 2f, 1.3f);

            Assert.AreEqual(2f, x, 0.01f);
        }

        [Test]
        public void SlideNeverEndsInsideAnotherBlock()
        {
            var random = new Random(1);
            foreach (var level in StaticLevels.CreateAll())
            {
                var board = new BoardState(level);
                for (var i = 0; i < 200; i++)
                {
                    var id = random.Next(board.BlockCount);
                    float x = board.GetOrigin(id).X, y = board.GetOrigin(id).Y;
                    for (var j = 0; j < 3; j++)
                        board.Slide(id, ref x, ref y, (float)random.NextDouble() * 10f - 2f, (float)random.NextDouble() * 10f - 2f);

                    var cell = new GridPos((int)Math.Round(x), (int)Math.Round(y));
                    Assert.IsTrue(board.CanPlace(id, cell), $"Block {id} was dropped on something at {cell}.");
                    board.Place(id, cell);
                }
            }
        }

        [Test]
        public void ExitNeedsMatchingColor()
        {
            var board = Board(new[] { "A.", "B." }, new Gate(BlockColor.Red, BoardSide.Left, 0, 2));

            Assert.IsTrue(board.TryGetExit(A, board.GetOrigin(A), out _));
            Assert.IsFalse(board.TryGetExit(B, board.GetOrigin(B), out _));
        }

        [Test]
        public void ExitNeedsAGateWideEnough()
        {
            var narrow = Board(new[] { "AA." }, new Gate(BlockColor.Red, BoardSide.Top, 0, 1));
            var wide = Board(new[] { "AA." }, new Gate(BlockColor.Red, BoardSide.Top, 0, 2));

            Assert.IsFalse(narrow.TryGetExit(A, new GridPos(0, 0), out _));
            Assert.IsTrue(wide.TryGetExit(A, new GridPos(0, 0), out _));
            Assert.IsFalse(wide.TryGetExit(A, new GridPos(1, 0), out _), "Half of the block is outside the gate.");
        }

        [Test]
        public void ExitIsBlockedByABlockInsideTheHollowOfAnL()
        {
            var gate = new Gate(BlockColor.Red, BoardSide.Top, 0, 2);
            var blocked = Board(new[] { "AB", "AA" }, gate);
            var clear = Board(new[] { "A.", "AA" }, gate);

            Assert.IsFalse(blocked.TryGetExit(A, blocked.GetOrigin(A), out _));
            Assert.IsTrue(clear.TryGetExit(A, clear.GetOrigin(A), out _));
        }

        [Test]
        public void BoardIsClearedWhenEveryBlockHasLeft()
        {
            var board = Board(new[] { "AB" });

            board.Remove(A);
            Assert.IsFalse(board.IsCleared);
            Assert.AreEqual(-1, board.BlockAt(new GridPos(0, 0)));

            board.Remove(B);
            Assert.IsTrue(board.IsCleared);
        }

        [Test]
        public void DestroyingACellAtTheEndLeavesOneSmallerBlock()
        {
            var board = Board(new[] { "AAA", "B.." });

            board.DestroyCell(new GridPos(0, 1));

            const int rest = 2;
            Assert.IsFalse(board.IsOnBoard(A));
            Assert.AreEqual(2, board.RemainingBlocks);
            Assert.AreEqual(-1, board.BlockAt(new GridPos(0, 1)));
            Assert.AreEqual(rest, board.BlockAt(new GridPos(1, 1)));
            Assert.AreEqual(new GridPos(1, 1), board.GetOrigin(rest));
            Assert.AreEqual(2, board.GetShape(rest).Width);
            Assert.AreEqual(BlockColor.Red, board.GetColor(rest));
        }

        [Test]
        public void DestroyingTheMiddleOfABlockSplitsIt()
        {
            var board = Board(new[] { ".A.", "AAA", ".A." });

            board.DestroyCell(new GridPos(1, 1));

            Assert.AreEqual(4, board.RemainingBlocks);
            foreach (var cell in new[] { new GridPos(1, 2), new GridPos(0, 1), new GridPos(2, 1), new GridPos(1, 0) })
            {
                var id = board.BlockAt(cell);
                Assert.AreEqual(cell, board.GetOrigin(id));
                Assert.AreEqual(1, board.GetShape(id).Cells.Count);
            }
        }

        [Test]
        public void DestroyingTheOnlyCellRemovesTheBlock()
        {
            var board = Board(new[] { "A" });

            board.DestroyCell(new GridPos(0, 0));

            Assert.IsTrue(board.IsCleared);
        }

        [Test]
        public void DestroyingACellWorksWhereTheBlockWasMovedTo()
        {
            var board = Board(new[] { "AA..", "...." });
            board.Place(A, new GridPos(2, 0));

            board.DestroyCell(new GridPos(3, 0));

            Assert.AreEqual(new GridPos(2, 0), board.GetOrigin(board.BlockAt(new GridPos(2, 0))));
            Assert.Throws<ArgumentException>(() => board.DestroyCell(new GridPos(0, 1)));
        }

        [Test]
        public void OverlappingBlocksAreRejected()
        {
            var cell = new BlockShape(new[] { new GridPos(0, 0) });
            var blocks = new[]
            {
                new BlockData(BlockColor.Red, cell, new GridPos(0, 0)),
                new BlockData(BlockColor.Blue, cell, new GridPos(0, 0))
            };

            Assert.Throws<ArgumentException>(() => new BoardState(new LevelData(2, 2, 60f, blocks, Array.Empty<Gate>())));
        }

        [Test]
        public void IceAroundABlockCountsDownWithEveryBlockThatLeaves()
        {
            var board = Board(new[] { "ABCD" }, new Dictionary<char, int> { ['A'] = 2 });
            Assert.IsTrue(board.IsFrozen(A));

            board.Remove(B);
            Assert.AreEqual(1, board.GetIce(A));
            Assert.IsTrue(board.IsFrozen(A));

            board.Remove(C);
            Assert.IsFalse(board.IsFrozen(A));

            board.Remove(D);
            Assert.AreEqual(0, board.GetIce(A));
        }

        [Test]
        public void NothingLeavesThroughAGateWithIce()
        {
            var gate = new Gate(BlockColor.Red, BoardSide.Left, 0, 1, 1);
            var board = Board(new[] { "AB" }, gate);
            Assert.IsFalse(board.TryGetExit(A, board.GetOrigin(A), out _));

            board.Remove(B);

            Assert.AreEqual(0, board.GetIce(gate));
            Assert.IsTrue(board.TryGetExit(A, board.GetOrigin(A), out _));
        }

        [Test]
        public void DestroyingACellBreaksNoIceWhileSomethingIsLeftOfTheBlock()
        {
            var board = Board(new[] { "ABB" }, new Dictionary<char, int> { ['A'] = 1 });

            board.DestroyCell(new GridPos(1, 0));
            Assert.IsTrue(board.IsFrozen(A));

            board.DestroyCell(new GridPos(2, 0));
            Assert.IsFalse(board.IsFrozen(A));
        }

        [Test]
        public void PiecesOfAFrozenBlockStayFrozen()
        {
            var board = Board(new[] { "AAAB" }, new Dictionary<char, int> { ['A'] = 1 });

            board.DestroyCell(new GridPos(1, 0));

            var left = board.BlockAt(new GridPos(0, 0));
            var right = board.BlockAt(new GridPos(2, 0));
            Assert.IsTrue(board.IsFrozen(left) && board.IsFrozen(right));

            board.Remove(B);
            Assert.IsFalse(board.IsFrozen(left) || board.IsFrozen(right));
        }

        [Test]
        public void ThereAreAHundredStaticLevels()
        {
            Assert.AreEqual(100, StaticLevels.CreateAll().Count);
        }

        [Test]
        public void EveryStaticLevelHasAFittingGateForEachBlock()
        {
            ForEachStaticLevel((level, number) =>
            {
                foreach (var block in level.Blocks)
                    Assert.IsTrue(level.Gates.Any(g => g.Color == block.Color &&
                        (g.IsHorizontal ? block.Shape.Width : block.Shape.Height) <= g.Length),
                        $"Level {number} has a {block.Color} block that fits no gate.");
            });
        }

        [Test]
        public void EveryStaticLevelHasItsGatesOnTheBoardWithoutOverlap()
        {
            ForEachStaticLevel((level, number) =>
            {
                foreach (var gate in level.Gates)
                {
                    var side = gate.IsHorizontal ? level.Width : level.Height;
                    Assert.IsTrue(gate.Start >= 0 && gate.Start + gate.Length <= side,
                        $"Level {number} has a {gate.Color} gate outside the board.");
                    Assert.IsFalse(level.Gates.Any(g => g != gate && g.Side == gate.Side &&
                        g.Start < gate.Start + gate.Length && gate.Start < g.Start + g.Length),
                        $"Level {number} has a {gate.Color} gate on top of another one.");
                }
            });
        }

        [Test]
        public void AllIceOfEveryStaticLevelCanBreak()
        {
            ForEachStaticLevel((level, number) =>
            {
                var board = new BoardState(level);
                var isStuck = false;
                while (!board.IsCleared && !isStuck)
                {
                    var next = Enumerable.Range(0, board.BlockCount).Where(id => board.IsOnBoard(id) && !board.IsFrozen(id) &&
                        level.Gates.Any(g => g.Color == board.GetColor(id) && board.GetIce(g) == 0)).ToList();
                    isStuck = next.Count == 0;
                    if (!isStuck)
                        board.Remove(next[0]);
                }

                Assert.IsFalse(isStuck, $"Level {number} has ice that never breaks.");
            });
        }

        private static void ForEachStaticLevel(Action<LevelData, int> check)
        {
            var levels = StaticLevels.CreateAll();
            for (var i = 0; i < levels.Count; i++)
                check(levels[i], i + 1);
        }
    }
}
