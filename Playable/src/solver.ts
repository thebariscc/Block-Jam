// Finds the next useful drag. The playable shows it when the player hesitates, and the tests use it
// to prove that every level can be finished.
import { Board, OUTWARD } from './rules.ts';
import type { Cell } from './rules.ts';

export interface Move {
  readonly id: number;
  /** Every cell the block passes, from where it stands to where it should be let go. */
  readonly path: readonly Cell[];
  readonly isExit: boolean;
}

/**
 * The fewest drags until the next block can leave. A block that leaves only ever makes room and
 * thaws ice, so going from one exit to the next never leads into a dead end.
 */
export function findMoves(start: Board, maxBoards = 20000): Move[] | undefined {
  interface Node { board: Board; move?: Move; previous?: Node }
  const seen = new Set([keyOf(start)]);
  const queue: Node[] = [{ board: start }];
  for (let i = 0; i < queue.length && i < maxBoards; i++) {
    const node = queue[i];
    for (const move of listMoves(node.board)) {
      if (move.isExit) return collect({ board: node.board, move, previous: node });
      const board = node.board.copy();
      board.place(move.id, move.path[move.path.length - 1]);
      const key = keyOf(board);
      if (seen.has(key)) continue;
      seen.add(key);
      queue.push({ board, move, previous: node });
    }
  }
  return undefined;

  function collect(last: Node): Move[] {
    const moves: Move[] = [];
    for (let node: Node | undefined = last; node?.move; node = node.previous) moves.unshift(node.move);
    return moves;
  }
}

const keyOf = (board: Board) => board.origins.map((o, id) => (board.onBoard[id] ? o.y * 16 + o.x : '-')).join();

// Every place each block can be dragged to. Exits come first.
function listMoves(board: Board): Move[] {
  const moves: Move[] = [];
  board.level.blocks.forEach((_, id) => {
    if (!board.onBoard[id] || board.isFrozen(id)) return;
    const paths: Cell[][] = [[board.origins[id]]];
    const seen = new Set([board.origins[id].y * 16 + board.origins[id].x]);
    for (let i = 0; i < paths.length; i++) {
      const path = paths[i];
      const end = path[path.length - 1];
      const isExit = board.findExit(id, end) !== undefined;
      if (isExit || i > 0) moves.push({ id, path, isExit });
      for (const step of Object.values(OUTWARD)) {
        const next = { x: end.x + step.x, y: end.y + step.y };
        const key = next.y * 16 + next.x;
        if (seen.has(key) || !board.canPlace(id, next)) continue;
        seen.add(key);
        paths.push([...path, next]);
      }
    }
  });
  return moves.sort((a, b) => Number(b.isExit) - Number(a.isExit) || a.path.length - b.path.length);
}
