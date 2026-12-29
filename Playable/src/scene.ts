// The board as the player sees it: walls, gates, blocks, ice and the shards of what breaks.
import { MeshBuilder, aroundCells, circle, rectangle } from './geometry.ts';
import type { Outline } from './geometry.ts';
import { Board, OUTWARD } from './rules.ts';
import type { Block, Cell, Color, Gate, Level, Side } from './rules.ts';
import type { Mesh, Point3, Rect, Renderer, Rgb } from './renderer.ts';

export const BLOCK_HEIGHT = 0.5;

const STUD_HEIGHT = 0.13;
const WALL = 0.5;
const WALL_HEIGHT = 0.6;
const WALL_GAP = 0.012;
const GROUND_DEPTH = 0.12;
const OUTLINE_WIDTH = 0.055;
const LIFT = 0.07;
const FOLLOW_SPEED = 30;
const EXIT_SPEED = 7;
const SHARDS_PER_CELL = 12;
const GRAVITY = 16;

const rgb = (r: number, g: number, b: number): Rgb => [r / 255, g / 255, b / 255];
const GROUND = rgb(134, 156, 214);
const TILE = rgb(112, 129, 168);
const WALL_COLOR = rgb(62, 72, 116);
const WALL_CORE = rgb(34, 40, 72);
const HELD = rgb(255, 249, 219);
const ICE = rgb(122, 200, 250);
const COLORS: Record<Color, Rgb> = {
  Red: rgb(240, 34, 58),
  Blue: rgb(18, 126, 255),
  Green: rgb(56, 196, 38),
  Yellow: rgb(255, 200, 16),
  Purple: rgb(168, 62, 240),
  Orange: rgb(255, 122, 14),
};

interface Part {
  mesh: Mesh;
  color: Rgb;
  gate?: Gate;
  isArrow?: boolean;
}

interface BlockView {
  block: Block;
  mesh: Mesh;
  outline: Mesh;
  position: Cell;
  target: Cell;
  lift: number;
  isHeld: boolean;
  exit?: { gate: Gate; edge: number; unbroken: Cell[] };
  isGone: boolean;
}

interface Shard {
  position: [number, number, number];
  velocity: [number, number, number];
  rotation: [number, number, number];
  spin: Point3;
  size: number;
  age: number;
  lifetime: number;
  color: Rgb;
  isIce: boolean;
}

interface IceNumber {
  owner: Block | Gate;
  id: number;
  offset: Point3;
  size: number;
  cells: Cell[];
  element: HTMLElement;
}

export class Scene {
  private readonly renderer: Renderer;
  private readonly labels: HTMLElement;
  private readonly shardMesh: Mesh;
  private board!: Board;
  private parts: Part[] = [];
  private blocks: BlockView[] = [];
  private numbers: IceNumber[] = [];
  private shards: Shard[] = [];

  constructor(renderer: Renderer, labels: HTMLElement) {
    this.renderer = renderer;
    this.labels = labels;
    this.shardMesh = renderer.createMesh(new MeshBuilder().addSolid(rectangle(-0.5, -0.5, 1, 1, 0.16), -0.35, 0.35, 0.1));
  }

  build(board: Board): void {
    for (const { mesh } of this.parts) this.renderer.deleteMesh(mesh);
    for (const { mesh, outline } of this.blocks) {
      this.renderer.deleteMesh(mesh);
      this.renderer.deleteMesh(outline);
    }
    this.labels.replaceChildren();
    this.numbers = [];
    this.shards = [];
    this.board = board;

    const { level } = board;
    this.parts = [...this.createFloor(level), ...this.createWalls(level)];
    this.blocks = level.blocks.map((block, id) => {
      if (block.ice > 0) {
        const middle = averageOf(block.cells);
        const offset: Point3 = [middle.x + 0.5, BLOCK_HEIGHT + STUD_HEIGHT, middle.y + 0.5];
        this.addNumber(block, id, offset, 0.78, [...block.cells]);
      }
      return {
        block,
        mesh: this.renderer.createMesh(createBlock(block.cells, 0)),
        outline: this.renderer.createMesh(createBlock(block.cells, OUTLINE_WIDTH)),
        position: block.origin,
        target: block.origin,
        lift: 0,
        isHeld: false,
        isGone: false,
      };
    });
  }

  frame(area: Rect): void {
    const { width, height } = this.board.level;
    const corners: Point3[] = [];
    for (const x of [-WALL, width + WALL]) for (const z of [-WALL, height + WALL]) for (const y of [-GROUND_DEPTH, WALL_HEIGHT]) corners.push([x, y, z]);
    this.renderer.frame(corners, area);
  }

  moveBlock(id: number, target: Cell, isHeld: boolean): void {
    this.blocks[id].target = target;
    this.blocks[id].isHeld = isHeld;
  }

  /** Pushes a block into its gate, where it breaks. */
  exitBlock(id: number, origin: Cell, gate: Gate): void {
    const view = this.blocks[id];
    const step = OUTWARD[gate.side];
    const { width, height } = this.board.level;
    view.isHeld = false;
    view.target = { x: origin.x + step.x * view.block.width, y: origin.y + step.y * view.block.height };
    view.position = origin;
    view.exit = { gate, edge: gate.side === 'Top' ? height : gate.side === 'Right' ? width : 0, unbroken: [...view.block.cells] };
  }

  /** Counts the ice down and breaks what has melted. Returns whether any did. */
  updateIce(): boolean {
    const melted = this.numbers.filter(n => this.board.iceOf(n.owner) === 0);
    for (const number of melted) {
      number.element.remove();
      const from = 'cells' in number.owner ? this.blocks[number.id].position : { x: 0, y: 0 };
      for (const cell of number.cells) this.scatter(from.x + cell.x + 0.5, from.y + cell.y + 0.5);
    }
    this.numbers = this.numbers.filter(n => !melted.includes(n));
    for (const number of this.numbers) number.element.textContent = String(this.board.iceOf(number.owner));
    return melted.length > 0;
  }

  get isMoving(): boolean {
    return this.shards.length > 0 || this.blocks.some(b => b.exit && !b.isGone);
  }

  draw(seconds: number): void {
    this.animateBlocks(seconds);
    this.animateShards(seconds);

    const { renderer } = this;
    renderer.begin();
    for (const { mesh, color, gate, isArrow } of this.parts) {
      const isIce = gate !== undefined && this.board.iceOf(gate) > 0;
      if (!isIce) renderer.draw(mesh, { position: [0, 0, 0] }, { color });
      else if (!isArrow) renderer.draw(mesh, { position: [0, 0, 0] }, { color: ICE, isIce });
    }
    this.blocks.forEach(({ block, mesh, position, lift, exit, isGone }) => {
      if (isGone) return;
      const isIce = this.board.iceOf(block) > 0;
      const step = exit && OUTWARD[exit.gate.side];
      renderer.draw(mesh, { position: [position.x, lift, position.y] }, {
        color: isIce ? ICE : COLORS[block.color],
        isIce,
        clip: step && [step.x, step.y, exit.edge * (step.x + step.y)],
      });
    });
    for (const { position, rotation, size, age, lifetime, color, isIce } of this.shards) {
      const scale = size * Math.min(1, (2 * (lifetime - age)) / lifetime);
      renderer.draw(this.shardMesh, { position, rotation, scale }, { color, isIce });
    }
    for (const { mesh, outline, position, lift, isHeld } of this.blocks)
      if (isHeld) renderer.drawOutline(mesh, outline, { position: [position.x, lift, position.y] }, HELD);
    this.placeNumbers();
  }

  private animateBlocks(seconds: number): void {
    const t = 1 - Math.exp(-FOLLOW_SPEED * seconds);
    for (const view of this.blocks) {
      const { position, target, exit } = view;
      if (view.isGone) continue;
      if (!exit) {
        view.position = { x: position.x + (target.x - position.x) * t, y: position.y + (target.y - position.y) * t };
        view.lift += ((view.isHeld ? LIFT : 0) - view.lift) * t;
        continue;
      }

      const step = OUTWARD[exit.gate.side];
      const left = Math.abs(target.x - position.x) + Math.abs(target.y - position.y);
      const distance = Math.min(left, EXIT_SPEED * seconds);
      view.lift = 0;
      view.position = { x: position.x + step.x * distance, y: position.y + step.y * distance };
      // A cell breaks when its middle reaches the gate.
      exit.unbroken = exit.unbroken.filter(cell => {
        const x = view.position.x + cell.x + 0.5;
        const y = view.position.y + cell.y + 0.5;
        if ((step.x ? x - exit.edge : y - exit.edge) * (step.x + step.y) < 0) return true;
        this.throwShards(x, y, step, COLORS[view.block.color]);
        return false;
      });
      view.isGone = distance === left;
    }
  }

  private animateShards(seconds: number): void {
    for (const shard of this.shards) {
      shard.age += seconds;
      shard.velocity[1] -= GRAVITY * seconds;
      for (let i = 0; i < 3; i++) {
        shard.position[i] += shard.velocity[i] * seconds;
        shard.rotation[i] += shard.spin[i] * seconds;
      }
    }
    this.shards = this.shards.filter(s => s.age < s.lifetime);
  }

  // Shoots a cell of a block out of a gate. The shards stay low, or they would seem to be above the board again.
  private throwShards(x: number, y: number, step: Cell, color: Rgb): void {
    for (let i = 0; i < SHARDS_PER_CELL; i++) {
      const along = random(0, 0.4);
      const aside = random(-0.4, 0.4);
      const speed = random(2, 6.5);
      const drift = random(-1.5, 1.5);
      this.addShard(
        [x + step.x * along + step.y * aside, BLOCK_HEIGHT, y + step.y * along + step.x * aside],
        [step.x * speed + step.y * drift, random(0, 2.5), step.y * speed + step.x * drift], color, false);
    }
  }

  // Breaks a cell of ice on the spot.
  private scatter(x: number, y: number): void {
    for (let i = 0; i < SHARDS_PER_CELL; i++) {
      const dx = random(-0.4, 0.4);
      const dy = random(-0.4, 0.4);
      this.addShard([x + dx, BLOCK_HEIGHT, y + dy], [dx * 6, random(3, 6.5), dy * 6], ICE, true);
    }
  }

  private addShard(position: Shard['position'], velocity: Shard['velocity'], color: Rgb, isIce: boolean): void {
    this.shards.push({
      position, velocity, color, isIce,
      rotation: [random(-3, 3), random(-3, 3), random(-3, 3)],
      spin: [random(-9, 9), random(-9, 9), random(-9, 9)],
      size: random(0.14, 0.36),
      age: 0,
      lifetime: random(0.5, 0.85),
    });
  }

  private placeNumbers(): void {
    for (const { owner, id, offset, size, element } of this.numbers) {
      const from = 'cells' in owner ? this.blocks[id].position : { x: 0, y: 0 };
      const point = this.renderer.toPage([from.x + offset[0], offset[1], from.y + offset[2]]);
      if (!point) continue;
      element.style.transform = `translate(${point.x}px, ${point.y}px) translate(-50%, -50%)`;
      element.style.fontSize = `${size * point.pixelsPerUnit}px`;
    }
  }

  private addNumber(owner: Block | Gate, id: number, offset: Point3, size: number, cells: Cell[]): void {
    const element = document.createElement('div');
    element.className = 'number';
    element.textContent = String(owner.ice);
    this.labels.append(element);
    this.numbers.push({ owner, id, offset, size, cells, element });
  }

  private createFloor({ width, height }: Level): Part[] {
    const margin = WALL * 0.6;
    const ground = new MeshBuilder().addFace(rectangle(-margin, -margin, width + 2 * margin, height + 2 * margin, 0.01), 0, -0.01);
    const tiles = new MeshBuilder();
    for (let x = 0; x < width; x++) for (let y = 0; y < height; y++) tiles.addFace(rectangle(x, y, 1, 1, 0.13), 0.018, 0);
    return [this.createPart(ground, GROUND), this.createPart(tiles, TILE)];
  }

  private createWalls(level: Level): Part[] {
    const { width, height } = level;
    const solid = (builder: MeshBuilder, outline: Outline) => builder.addSolid(outline, -GROUND_DEPTH, WALL_HEIGHT, 0.07);

    // A dark bar inside every wall. Without it the background shines through where two pieces meet.
    const core = new MeshBuilder();
    const depth = WALL - 0.12;
    for (const [x, y, w, h] of [
      [-0.15, height + 0.06, width + 0.3, depth],
      [-0.15, 0.06 - WALL, width + 0.3, depth],
      [0.06 - WALL, -0.15, depth, height + 0.3],
      [width + 0.06, -0.15, depth, height + 0.3],
    ]) core.addSolid(rectangle(x, y, w, h, 0.06), -GROUND_DEPTH, WALL_HEIGHT - 0.06, 0);

    const size = WALL - WALL_GAP;
    const right = width + WALL_GAP;
    const top = height + WALL_GAP;
    const walls = new MeshBuilder();
    solid(walls, rectangle(-WALL, -WALL, size, size, [0.42, 0.1, 0.1, 0.1]));
    solid(walls, rectangle(right, -WALL, size, size, [0.1, 0.42, 0.1, 0.1]));
    solid(walls, rectangle(right, top, size, size, [0.1, 0.1, 0.42, 0.1]));
    solid(walls, rectangle(-WALL, top, size, size, [0.1, 0.1, 0.1, 0.42]));

    const gates: Part[] = [];
    for (const side of Object.keys(OUTWARD) as Side[]) {
      let position = 0;
      const edge = (start: number, length: number) => edgeOutline(level, side, start, length);
      for (const gate of level.gates.filter(g => g.side === side).sort((a, b) => a.start - b.start)) {
        if (gate.start > position) solid(walls, edge(position, gate.start - position));
        gates.push(this.createPart(solid(new MeshBuilder(), edge(gate.start, gate.length)), COLORS[gate.color], gate), this.createArrow(level, gate));
        position = gate.start + gate.length;
      }
      const length = side === 'Top' || side === 'Bottom' ? width : height;
      if (length > position) solid(walls, edge(position, length - position));
    }
    return [this.createPart(core, WALL_CORE), this.createPart(walls, WALL_COLOR), ...gates];
  }

  private createArrow(level: Level, gate: Gate): Part {
    const step = OUTWARD[gate.side];
    const middle = gate.start + gate.length / 2;
    const depth = WALL / 2;
    const x = step.x === 0 ? middle : step.x > 0 ? level.width + depth : -depth;
    const y = step.y === 0 ? middle : step.y > 0 ? level.height + depth : -depth;
    const size = 0.15;
    const corner = (along: number, aside: number) => [x + step.x * along - step.y * aside, y + step.y * along + step.x * aside, 0, 0] as const;
    const arrow = new MeshBuilder().addFace({ points: [corner(size, 0), corner(-size * 0.8, size), corner(-size * 0.8, -size)], isConvex: true }, 0, WALL_HEIGHT + 0.01);

    if (gate.ice > 0) {
      const cells = Array.from({ length: gate.length }, (_, i) => (step.x ? { x: x - 0.5, y: gate.start + i } : { x: gate.start + i, y: y - 0.5 }));
      this.addNumber(gate, -1, [x, WALL_HEIGHT, y], 0.6, cells);
    }
    const color = COLORS[gate.color].map(c => c + (1 - c) * 0.75) as unknown as Rgb;
    return { ...this.createPart(arrow, color, gate), isArrow: true };
  }

  private createPart(builder: MeshBuilder, color: Rgb, gate?: Gate): Part {
    return { mesh: this.renderer.createMesh(builder), color, gate };
  }
}

// Local X and Z are the board's X and Y. "grow" makes the block bigger on every side, for its outline.
function createBlock(cells: readonly Cell[], grow: number): MeshBuilder {
  const builder = new MeshBuilder();
  builder.addSolid(aroundCells(cells, 0.02 - grow, 0.24 + grow, 0.16 - grow), 0, BLOCK_HEIGHT + grow, 0.09 + grow);
  if (grow > 0) return builder;
  for (const { x, y } of cells)
    for (const dx of [0.25, 0.75]) for (const dy of [0.25, 0.75]) builder.addSolid(circle(x + dx, y + dy, 0.168), BLOCK_HEIGHT, BLOCK_HEIGHT + STUD_HEIGHT, 0.075);
  return builder;
}

function edgeOutline({ width, height }: Level, side: Side, start: number, length: number): Outline {
  const depth = WALL - WALL_GAP;
  const from = start + WALL_GAP;
  const size = length - 2 * WALL_GAP;
  switch (side) {
    case 'Top': return rectangle(from, height + WALL_GAP, size, depth, 0.1);
    case 'Bottom': return rectangle(from, -WALL, size, depth, 0.1);
    case 'Left': return rectangle(-WALL, from, depth, size, 0.1);
    case 'Right': return rectangle(width + WALL_GAP, from, depth, size, 0.1);
  }
}

const averageOf = (cells: readonly Cell[]): Cell => ({
  x: cells.reduce((sum, c) => sum + c.x, 0) / cells.length,
  y: cells.reduce((sum, c) => sum + c.y, 0) / cells.length,
});

const random = (min: number, max: number) => min + Math.random() * (max - min);
