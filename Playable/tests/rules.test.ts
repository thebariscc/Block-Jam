import assert from 'node:assert/strict';
import { test } from 'node:test';
import { EASY, HARD } from '../src/levels.ts';
import { Board, parseLevel } from '../src/rules.ts';
import type { Level } from '../src/rules.ts';
import { findMoves } from '../src/solver.ts';

function solve(level: Level): number {
  const board = new Board(level);
  let drags = 0;
  while (!board.isCleared) {
    const moves = findMoves(board);
    assert.ok(moves, `Stuck with ${board.cleared} blocks cleared.`);
    for (const { id, path, isExit } of moves) {
      const end = path[path.length - 1];
      assert.ok(!board.isFrozen(id));
      board.place(id, end);
      if (isExit) {
        assert.ok(board.findExit(id, end));
        board.remove(id);
      }
      drags++;
    }
  }
  return drags;
}

test('the easy level takes three drags', () => assert.equal(solve(EASY), 3));

test('the hard level can be finished', () => assert.ok(solve(HARD) <= 12));

test('a block stops at the block in its way', () => {
  const board = new Board(parseLevel('R B', 'Red Right 0 1', 'A.B'));
  assert.deepEqual(board.slide(0, { x: 0, y: 0 }, { x: 5, y: 0 }), { x: 1, y: 0 });
});

test('a block slides into a gap it is not quite aligned with', () => {
  const board = new Board(parseLevel('R B', 'Red Right 0 1', '..B', 'A..'));
  const end = board.slide(0, { x: 0, y: 0.3 }, { x: 2, y: 0.3 });
  assert.equal(Math.round(end.x), 2);
  assert.equal(end.y, 0);
});

test('a block only leaves through a gate of its colour that is wide enough', () => {
  const board = new Board(parseLevel('R B', 'Red Right 0 2, Blue Left 0 1', '.A', 'BA', 'B.'));
  assert.equal(board.findExit(0, { x: 1, y: 0 })?.color, 'Red');
  assert.equal(board.findExit(0, { x: 1, y: 1 }), undefined);
  assert.equal(board.findExit(1, { x: 0, y: 0 }), undefined);
});

test('ice breaks when enough blocks have left', () => {
  const board = new Board(parseLevel('R B1', 'Red Left 0 1, Blue Right 0 1 1', 'A.B'));
  assert.ok(board.isFrozen(1));
  assert.equal(board.findExit(1, { x: 2, y: 0 }), undefined);
  board.remove(0);
  assert.ok(!board.isFrozen(1));
  assert.equal(board.findExit(1, { x: 2, y: 0 })?.color, 'Blue');
});
