// The rules of the game, ported from Assets/Game/Scripts/Core. Nothing here knows about the page.

export type Color = 'Red' | 'Blue' | 'Green' | 'Yellow' | 'Purple' | 'Orange';
export type Side = 'Top' | 'Bottom' | 'Left' | 'Right';

/** A cell on the board. X grows to the right, Y grows upwards. */
export interface Cell {
  readonly x: number;
  readonly y: number;
}

/** The cells of a shape are relative to its origin, the bottom-left corner of its bounding box. */
export interface Block {
  readonly color: Color;
  readonly cells: readonly Cell[];
  readonly width: number;
  readonly height: number;
  readonly origin: Cell;
  /** How many blocks have to leave before the ice breaks. */
  readonly ice: number;
}

export interface Gate {
  readonly color: Color;
  readonly side: Side;
  readonly start: number;
  readonly length: number;
  readonly ice: number;
}

export interface Level {
  readonly width: number;
  readonly height: number;
  readonly blocks: readonly Block[];
  readonly gates: readonly Gate[];
}

export const OUTWARD: Record<Side, Cell> = {
  Top: { x: 0, y: 1 },
  Bottom: { x: 0, y: -1 },
  Left: { x: -1, y: 0 },
  Right: { x: 1, y: 0 },
};

const COLORS: Record<string, Color> = { R: 'Red', B: 'Blue', G: 'Green', Y: 'Yellow', P: 'Purple', O: 'Orange' };
const EMPTY = -1;
const EPSILON = 0.001;
const SLIDE_STEP = 0.2;

/**
 * Reads the same text format as StaticLevels.cs.
 * @param colors The colours of blocks A, B, C and so on. "R5" is a red block with ice 5.
 * @param gates Colour, side, start, length and ice of every gate.
 * @param rows The map from top to bottom, '.' is an empty cell.
 */
export function parseLevel(colors: string, gates: string, ...rows: string[]): Level {
  const cells = new Map<string, Cell[]>();
  rows.forEach((row, i) =>
    [...row].forEach((symbol, x) => {
      if (symbol === '.') return;
      cells.set(symbol, [...(cells.get(symbol) ?? []), { x, y: rows.length - 1 - i }]);
    }),
  );

  const blocks = colors.split(' ').map((text, i): Block => {
    const taken = cells.get(String.fromCharCode(65 + i));
    if (!taken) throw new Error(`Block ${i} is not on the map.`);
    const origin = { x: Math.min(...taken.map(c => c.x)), y: Math.min(...taken.map(c => c.y)) };
    const shape = taken.map(c => ({ x: c.x - origin.x, y: c.y - origin.y }));
    return {
      color: COLORS[text[0]],
      cells: shape,
      width: Math.max(...shape.map(c => c.x)) + 1,
      height: Math.max(...shape.map(c => c.y)) + 1,
      origin,
      ice: Number(text.slice(1)),
    };
  });

  return {
    width: rows[0].length,
    height: rows.length,
    blocks,
    gates: gates.split(', ').map((text): Gate => {
      const [color, side, start, length, ice] = text.split(' ');
      return { color: color as Color, side: side as Side, start: +start, length: +length, ice: +(ice ?? 0) };
    }),
  };
}

export class Board {
  readonly level: Level;
  readonly origins: Cell[];
  readonly onBoard: boolean[];
  cleared = 0;
  private readonly cells: Int8Array;

  constructor(level: Level, from?: Board) {
    this.level = level;
    this.origins = from ? [...from.origins] : level.blocks.map(b => b.origin);
    this.onBoard = from ? [...from.onBoard] : level.blocks.map(() => true);
    this.cleared = from ? from.cleared : 0;
    this.cells = from ? from.cells.slice() : new Int8Array(level.width * level.height).fill(EMPTY);
    if (from) return;
    level.blocks.forEach((block, id) => {
      if (!this.canPlace(id, block.origin)) throw new Error(`Block ${id} overlaps another block or leaves the board.`);
      this.fill(id, id);
    });
  }

  copy = (): Board => new Board(this.level, this);

  get isCleared(): boolean {
    return this.cleared === this.level.blocks.length;
  }

  /** What is left of the ice on a block or a gate. */
  iceOf(thing: Block | Gate): number {
    return Math.max(0, thing.ice - this.cleared);
  }

  isFrozen(id: number): boolean {
    return this.iceOf(this.level.blocks[id]) > 0;
  }

  /** The block covering a cell, or -1. */
  blockAt(x: number, y: number): number {
    return this.isInside(x, y) ? this.cells[y * this.level.width + x] : EMPTY;
  }

  canPlace(id: number, origin: Cell): boolean {
    return this.isFree(id, origin.x, origin.y);
  }

  place(id: number, origin: Cell): void {
    this.fill(id, EMPTY);
    this.origins[id] = origin;
    this.fill(id, id);
  }

  remove(id: number): void {
    this.fill(id, EMPTY);
    this.onBoard[id] = false;
    this.cleared++;
  }

  /**
   * Moves a block from a position towards a target without passing through walls or other blocks,
   * sliding along whatever it touches. Positions are fractional while dragging.
   */
  slide(id: number, from: Cell, target: Cell): Cell {
    let { x, y } = from;
    const steps = Math.floor((Math.abs(target.x - x) + Math.abs(target.y - y)) / SLIDE_STEP) + 4;
    for (let i = 0; i < steps; i++) {
      const alongX = this.slideAxis(id, x, y, target.x - x, target.y - y, true);
      if (alongX) [x, y] = alongX;
      const alongY = this.slideAxis(id, y, x, target.y - y, target.x - x, false);
      if (alongY) [y, x] = alongY;
      if (!alongX && !alongY) break;
    }
    return { x, y };
  }

  /** The gate through which a block standing at an origin can leave. */
  findExit(id: number, origin: Cell): Gate | undefined {
    return this.level.gates.find(
      gate => this.iceOf(gate) === 0 && this.isAtGate(id, origin, gate) && this.isPathClear(id, origin, OUTWARD[gate.side]),
    );
  }

  // Moves along one axis. "main" is the axis being moved, "cross" the other one.
  private slideAxis(id: number, main: number, cross: number, delta: number, crossDelta: number, mainIsX: boolean): [number, number] | undefined {
    if (Math.abs(delta) < EPSILON) return undefined;
    const isFree = (m: number, c: number) => (mainIsX ? this.isFree(id, m, c) : this.isFree(id, c, m));

    const next = main + Math.max(-SLIDE_STEP, Math.min(SLIDE_STEP, delta));
    if (isFree(next, cross)) return [next, cross];

    // Close the remaining gap to whatever is in the way.
    const edge = delta > 0 ? Math.ceil(main - EPSILON) : Math.floor(main + EPSILON);
    if (Math.abs(edge - main) > EPSILON && isFree(edge, cross)) return [edge, cross];

    // A finger is never perfectly aligned with a one-cell gap, so line the block up for it.
    const aligned = Math.round(cross);
    if (Math.abs(delta) >= Math.abs(crossDelta) && Math.abs(aligned - cross) > EPSILON && isFree(next, aligned)) return [next, aligned];
    return undefined;
  }

  // A block between two cells needs both of them.
  private isFree(id: number, x: number, y: number): boolean {
    const minX = Math.floor(x + EPSILON);
    const maxX = Math.ceil(x - EPSILON);
    const minY = Math.floor(y + EPSILON);
    const maxY = Math.ceil(y - EPSILON);
    for (const cell of this.level.blocks[id].cells)
      for (let cx = cell.x + minX; cx <= cell.x + maxX; cx++)
        for (let cy = cell.y + minY; cy <= cell.y + maxY; cy++) {
          if (!this.isInside(cx, cy)) return false;
          const other = this.blockAt(cx, cy);
          if (other !== EMPTY && other !== id) return false;
        }
    return true;
  }

  private isAtGate(id: number, origin: Cell, gate: Gate): boolean {
    const block = this.level.blocks[id];
    if (gate.color !== block.color) return false;
    const covers = (start: number, length: number) => start >= gate.start && start + length <= gate.start + gate.length;
    switch (gate.side) {
      case 'Top': return origin.y + block.height === this.level.height && covers(origin.x, block.width);
      case 'Bottom': return origin.y === 0 && covers(origin.x, block.width);
      case 'Left': return origin.x === 0 && covers(origin.y, block.height);
      case 'Right': return origin.x + block.width === this.level.width && covers(origin.y, block.height);
    }
  }

  // The hollow side of an L or T can still hold another block between it and the gate.
  private isPathClear(id: number, origin: Cell, step: Cell): boolean {
    for (const cell of this.level.blocks[id].cells)
      for (let x = origin.x + cell.x + step.x, y = origin.y + cell.y + step.y; this.isInside(x, y); x += step.x, y += step.y) {
        const other = this.blockAt(x, y);
        if (other !== EMPTY && other !== id) return false;
      }
    return true;
  }

  private fill(id: number, value: number): void {
    for (const cell of this.level.blocks[id].cells)
      this.cells[(this.origins[id].y + cell.y) * this.level.width + this.origins[id].x + cell.x] = value;
  }

  private isInside(x: number, y: number): boolean {
    return x >= 0 && y >= 0 && x < this.level.width && y < this.level.height;
  }
}
