// Builds every mesh from outlines, ported from Outline.cs and SolidMeshBuilder.cs. The playable needs
// no 3D models, which keeps it small.
import type { Cell } from './rules.ts';

/** Position and outward normal of a point on an outline. */
type Point = readonly [x: number, y: number, nx: number, ny: number];

export interface Outline {
  readonly points: readonly Point[];
  readonly isConvex: boolean;
}

const MIN_CORNER_STEPS = 6;
const CORNER_STEPS_PER_RADIUS = 30;
const CIRCLE_STEPS = 18;
const BEVEL_STEPS = 4;

export function circle(x: number, y: number, radius: number): Outline {
  const points = Array.from({ length: CIRCLE_STEPS }, (_, i): Point => {
    const angle = (i * 2 * Math.PI) / CIRCLE_STEPS;
    const nx = Math.cos(angle);
    const ny = Math.sin(angle);
    return [x + nx * radius, y + ny * radius, nx, ny];
  });
  return { points, isConvex: true };
}

/** @param radii One radius, or those of the bottom left, bottom right, top right and top left corners. */
export function rectangle(x: number, y: number, width: number, height: number, radii: number | readonly number[]): Outline {
  const r = typeof radii === 'number' ? [radii, radii, radii, radii] : radii;
  const points: Point[] = [];
  addCorner(points, x, y, [-1, 0], [0, -1], r[0]);
  addCorner(points, x + width, y, [0, -1], [1, 0], r[1]);
  addCorner(points, x + width, y + height, [1, 0], [0, 1], r[2]);
  addCorner(points, x, y + height, [0, 1], [-1, 0], r[3]);
  return { points, isConvex: true };
}

/** The outline around a group of connected cells without holes. */
export function aroundCells(cells: readonly Cell[], inset: number, outerRadius: number, innerRadius: number): Outline {
  const corners = traceCorners(cells);
  const points: Point[] = [];
  let isConvex = true;
  corners.forEach(([x, y], i) => {
    const before = corners[(i + corners.length - 1) % corners.length];
    const after = corners[(i + 1) % corners.length];
    const normalIn = rightOf(x - before[0], y - before[1]);
    const normalOut = rightOf(after[0] - x, after[1] - y);
    const isOuter = normalIn[0] * normalOut[1] - normalIn[1] * normalOut[0] > 0;
    isConvex &&= isOuter;
    addCorner(points, x - (normalIn[0] + normalOut[0]) * inset, y - (normalIn[1] + normalOut[1]) * inset,
      normalIn, normalOut, isOuter ? outerRadius : -innerRadius);
  });
  return { points, isConvex };
}

type Vector = readonly [number, number];

// A negative radius rounds an inner corner, where the arc bends the other way.
function addCorner(points: Point[], x: number, y: number, normalIn: Vector, normalOut: Vector, radius: number): void {
  const centerX = x - (normalIn[0] + normalOut[0]) * radius;
  const centerY = y - (normalIn[1] + normalOut[1]) * radius;
  const steps = Math.max(MIN_CORNER_STEPS, Math.ceil(Math.abs(radius) * CORNER_STEPS_PER_RADIUS));
  for (let i = 0; i <= steps; i++) {
    // The two normals are always at a right angle.
    const angle = (i / steps) * 0.5 * Math.PI;
    const nx = normalIn[0] * Math.cos(angle) + normalOut[0] * Math.sin(angle);
    const ny = normalIn[1] * Math.cos(angle) + normalOut[1] * Math.sin(angle);
    points.push([centerX + nx * radius, centerY + ny * radius, nx, ny]);
  }
}

// Walks along the cell edges that have the shape on their left and nothing on their right.
function traceCorners(cells: readonly Cell[]): Vector[] {
  const has = (x: number, y: number) => cells.some(c => c.x === x && c.y === y);
  const next = new Map<string, Vector>();
  const key = (x: number, y: number) => `${x},${y}`;
  for (const { x, y } of cells) {
    if (!has(x, y - 1)) next.set(key(x, y), [x + 1, y]);
    if (!has(x + 1, y)) next.set(key(x + 1, y), [x + 1, y + 1]);
    if (!has(x, y + 1)) next.set(key(x + 1, y + 1), [x, y + 1]);
    if (!has(x - 1, y)) next.set(key(x, y + 1), [x, y]);
  }

  const start = [...next.values()][0];
  const loop: Vector[] = [];
  let position = start;
  do {
    loop.push(position);
    position = next.get(key(position[0], position[1]))!;
  } while (position[0] !== start[0] || position[1] !== start[1]);

  // Only the points where the direction changes are corners.
  return loop.filter(([x, y], i) => {
    const before = loop[(i + loop.length - 1) % loop.length];
    const after = loop[(i + 1) % loop.length];
    return Math.abs((x - before[0]) * (after[1] - y) - (y - before[1]) * (after[0] - x)) > 0.5;
  });
}

const rightOf = (x: number, y: number): Vector => {
  const length = Math.hypot(x, y);
  return [y / length, -x / length];
};

/** Raises outlines into solid pieces with soft edges and collects them in one mesh. */
export class MeshBuilder {
  /** Position and normal of every vertex, six numbers each. */
  readonly vertices: number[] = [];
  readonly triangles: number[] = [];

  /** Adds a piece standing on "bottom". The bevel must be smaller than the corner radius. */
  addSolid(outline: Outline, bottom: number, top: number, bevel: number): this {
    let ring = this.addRing(outline, 0, bottom, 0);
    for (let i = 0; i <= BEVEL_STEPS; i++) {
      const angle = (i * 0.5 * Math.PI) / BEVEL_STEPS;
      const next = this.addRing(outline, bevel * (1 - Math.cos(angle)), top - bevel * (1 - Math.sin(angle)), angle);
      this.connect(ring, next, outline.points.length);
      ring = next;
    }
    return this.addFace(outline, bevel, top);
  }

  /** Adds only the flat top of an outline. */
  addFace(outline: Outline, shrink: number, height: number): this {
    const first = this.vertices.length / 6;
    const points = outline.points.map(([x, y, nx, ny]): Vector => [x - nx * shrink, y - ny * shrink]);
    for (const [x, y] of points) this.vertices.push(x, height, y, 0, 1, 0);
    if (outline.isConvex) for (let i = 1; i < points.length - 1; i++) this.triangles.push(first, first + i, first + i + 1);
    else this.clipEars(points, first);
    return this;
  }

  private addRing(outline: Outline, shrink: number, height: number, angle: number): number {
    const first = this.vertices.length / 6;
    const side = Math.cos(angle);
    for (const [x, y, nx, ny] of outline.points)
      this.vertices.push(x - nx * shrink, height, y - ny * shrink, nx * side, Math.sin(angle), ny * side);
    return first;
  }

  private connect(lower: number, upper: number, count: number): void {
    for (let i = 0; i < count; i++) {
      const next = (i + 1) % count;
      this.triangles.push(lower + i, upper + next, upper + i, lower + i, lower + next, upper + next);
    }
  }

  // Cuts corners off a hollow shape until only triangles are left.
  private clipEars(points: readonly Vector[], first: number): void {
    const remaining = points.map((_, i) => i);
    while (remaining.length > 2) {
      const ear = remaining.findIndex((_, i) => isEar(points, remaining, i));
      if (ear < 0) return;
      const count = remaining.length;
      this.triangles.push(first + remaining[(ear + count - 1) % count], first + remaining[ear], first + remaining[(ear + 1) % count]);
      remaining.splice(ear, 1);
    }
  }
}

function isEar(points: readonly Vector[], remaining: readonly number[], i: number): boolean {
  const before = remaining[(i + remaining.length - 1) % remaining.length];
  const after = remaining[(i + 1) % remaining.length];
  const [a, b, c] = [points[before], points[remaining[i]], points[after]];
  if (cross(a, b, c) <= 0) return false;
  return !remaining.some(other => {
    if (other === before || other === remaining[i] || other === after) return false;
    const p = points[other];
    return cross(a, b, p) >= 0 && cross(b, c, p) >= 0 && cross(c, a, p) >= 0;
  });
}

const cross = (a: Vector, b: Vector, c: Vector) => (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]);
