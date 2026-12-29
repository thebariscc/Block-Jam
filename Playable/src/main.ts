// The course of the ad: an easy level that teaches the drag, a hard one against the clock, then the end card.
import clock from '../assets/clock.webp';
import hand from '../assets/hand.webp';
import icon from '../assets/icon.webp';
import rays from '../assets/rays.webp';
import { openStore, track, whenVisible } from './ad.ts';
import { EASY, HARD } from './levels.ts';
import { Renderer } from './renderer.ts';
import { Board, OUTWARD } from './rules.ts';
import type { Cell } from './rules.ts';
import { BLOCK_HEIGHT, Scene } from './scene.ts';
import { findMoves } from './solver.ts';
import { pauseSound, play, unlockSound } from './sound.ts';

// The game is not on the App Store yet, so the button leads to its repository.
const STORE_URL = 'https://github.com/thebariscc/Block-Jam';
const STAGES = [
  { level: EASY, title: 'Drag each block to its color', seconds: undefined, hintDelay: 0.6 },
  { level: HARD, title: 'Can you clear this one?', seconds: 45, hintDelay: 4 },
];
const LOW_TIME = 10;
const PICK_TOLERANCE = 0.4;
const HAND_SPEED = 2.6;
const HAND_REST = 0.5;

const find = (id: string) => document.getElementById(id)!;
const canvas = find('board') as HTMLCanvasElement;
const handImage = find('hand') as HTMLImageElement;
handImage.src = hand;
(find('icon') as HTMLImageElement).src = icon;
(find('rays') as HTMLImageElement).src = rays;
(find('clock') as HTMLImageElement).src = clock;

let renderer: Renderer;
let scene: Scene;
let board: Board;
let stage = 0;
let timeLeft: number | undefined;
let isOver = false;
let isPaused = false;
let isTouched = false;
let held: { id: number; pointer: number; position: Cell; grab: Cell } | undefined;
let idleTime = 0;
let hint: Cell[] | undefined;
let hintTime = 0;
let lastFrame = 0;

function startStage(index: number): void {
  stage = index;
  const { level, title, seconds } = STAGES[index];
  board = new Board(level);
  timeLeft = seconds;
  idleTime = 0;
  hint = undefined;
  scene.build(board);
  find('title').textContent = title;
  find('time').hidden = seconds === undefined;
  layout();
}

function layout(): void {
  const { left, top, width, height } = find('area').getBoundingClientRect();
  scene.frame({ left, top, width, height });
}

function toBoard(event: PointerEvent): Cell {
  return renderer.toBoard(event.clientX, event.clientY, BLOCK_HEIGHT);
}

// Fingers are imprecise, so a touch just beside a block still picks it up.
function findBlock({ x, y }: Cell): number {
  let id = board.blockAt(Math.floor(x), Math.floor(y));
  for (let i = 0; id < 0 && i < 8; i++) {
    const angle = (i * Math.PI) / 4;
    id = board.blockAt(Math.floor(x + Math.cos(angle) * PICK_TOLERANCE), Math.floor(y + Math.sin(angle) * PICK_TOLERANCE));
  }
  return id;
}

function pick(event: PointerEvent): void {
  if (isOver || isPaused) return;
  unlockSound();
  if (!isTouched) track('first_touch');
  isTouched = true;
  if (held) return;
  const point = toBoard(event);
  const id = findBlock(point);
  if (id < 0 || board.isFrozen(id)) return;

  const position = board.origins[id];
  held = { id, pointer: event.pointerId, position, grab: { x: point.x - position.x, y: point.y - position.y } };
  scene.moveBlock(id, position, true);
  hideHint();
  play('pick');
}

function drag(event: PointerEvent): void {
  if (!held || event.pointerId !== held.pointer) return;
  const point = toBoard(event);
  held.position = board.slide(held.id, held.position, { x: point.x - held.grab.x, y: point.y - held.grab.y });
  scene.moveBlock(held.id, held.position, true);
}

// A block only leaves when it is let go at its gate, so it can be dragged past the gate freely.
function release(event: PointerEvent): void {
  if (!held || event.pointerId !== held.pointer) return;
  const { id, position } = held;
  const origin = { x: Math.round(position.x), y: Math.round(position.y) };
  const gate = board.findExit(id, origin);
  held = undefined;
  idleTime = 0;
  if (!gate) {
    board.place(id, origin);
    scene.moveBlock(id, origin, false);
    play('place');
    return;
  }

  board.remove(id);
  scene.exitBlock(id, origin, gate);
  play('exit');
  if (scene.updateIce()) play('ice');
  navigator.vibrate?.(20);
}

function putDown(): void {
  if (!held) return;
  const { id, position } = held;
  const origin = { x: Math.round(position.x), y: Math.round(position.y) };
  board.place(id, origin);
  scene.moveBlock(id, origin, false);
  held = undefined;
}

// Shows the next useful drag when the player hesitates.
function updateHint(seconds: number): void {
  if (held || board.isCleared) return;
  idleTime += seconds;
  if (!hint && idleTime > STAGES[stage].hintDelay) {
    const move = findMoves(board)?.[0];
    if (!move) return;
    const { cells } = board.level.blocks[move.id];
    const middle = { x: average(cells.map(c => c.x)), y: average(cells.map(c => c.y)) };
    const grip = [...cells].sort((a, b) => distance(a, middle) - distance(b, middle))[0];
    hint = move.path.map(p => ({ x: p.x + grip.x + 0.5, y: p.y + grip.y + 0.5 }));
    const gate = board.findExit(move.id, move.path[move.path.length - 1]);
    if (move.isExit && gate) {
      const end = hint[hint.length - 1];
      hint.push({ x: end.x + OUTWARD[gate.side].x * 0.6, y: end.y + OUTWARD[gate.side].y * 0.6 });
    }
    hintTime = 0;
  }
  if (!hint) return;

  hintTime += seconds;
  const length = hint.length - 1;
  const duration = length / HAND_SPEED;
  const along = Math.max(0, Math.min(1, ((hintTime % (duration + 2 * HAND_REST)) - HAND_REST) / duration)) * length;
  const from = hint[Math.floor(along)];
  const to = hint[Math.min(length, Math.floor(along) + 1)];
  const part = along % 1;
  const point = renderer.toPage([from.x + (to.x - from.x) * part, BLOCK_HEIGHT, from.y + (to.y - from.y) * part]);
  if (!point) return;
  const width = point.pixelsPerUnit * 0.95;
  handImage.style.width = `${width}px`;
  // The tip of the finger is a third from the left at the top of the picture.
  handImage.style.transform = `translate(${point.x - width * 0.35}px, ${point.y - width * 0.05}px)`;
  handImage.hidden = false;
}

function hideHint(): void {
  hint = undefined;
  idleTime = 0;
  handImage.hidden = true;
}

function updateTime(seconds: number): void {
  if (timeLeft === undefined || board.isCleared) return;
  timeLeft = Math.max(0, timeLeft - seconds);
  const shown = Math.ceil(timeLeft);
  find('seconds').textContent = `0:${String(shown).padStart(2, '0')}`;
  find('time').classList.toggle('low', shown <= LOW_TIME);
  if (timeLeft === 0) finish(false);
}

function finish(isWin: boolean): void {
  putDown();
  hideHint();
  isOver = true;
  play(isWin ? 'win' : 'lose');
  track(isWin ? 'win' : 'time_up');
  showEndCard(isWin ? 'Level complete!' : 'So close!', isWin ? 'Ready for 100 levels?' : 'Try again in the full game');
}

function showEndCard(title: string, text: string): void {
  find('end-title').textContent = title;
  find('end-text').textContent = text;
  document.body.classList.add('over');
}

function update(now: number): void {
  requestAnimationFrame(update);
  if (isPaused) return;
  // The clock follows real time, but things must not jump far when a frame comes late.
  const passed = Math.min(1, (now - lastFrame) / 1000);
  const seconds = Math.min(0.05, passed);
  lastFrame = now;
  if (!isOver) {
    updateHint(seconds);
    updateTime(passed);
    if (board.isCleared && !scene.isMoving) {
      if (stage + 1 < STAGES.length) {
        track('level_complete');
        play('win');
        startStage(stage + 1);
      } else {
        finish(true);
      }
    }
  }
  scene.draw(seconds);
}

const average = (values: number[]) => values.reduce((sum, v) => sum + v, 0) / values.length;
const distance = (a: Cell, b: Cell) => Math.hypot(a.x - b.x, a.y - b.y);

for (const button of document.querySelectorAll('button'))
  button.addEventListener('click', () => {
    track('cta');
    openStore(STORE_URL);
  });

whenVisible(
  () => {
    try {
      renderer = new Renderer(canvas);
    } catch {
      // Without WebGL there is no game to show, but the ad still works.
      isOver = true;
      showEndCard('Ready to play?', '100 color block puzzles');
      return;
    }
    scene = new Scene(renderer, find('labels'));
    canvas.addEventListener('pointerdown', pick);
    window.addEventListener('pointermove', drag);
    window.addEventListener('pointerup', release);
    window.addEventListener('pointercancel', release);
    window.addEventListener('resize', layout);
    startStage(0);
    track('start');
    lastFrame = performance.now();
    requestAnimationFrame(update);
  },
  isVisible => {
    isPaused = !isVisible;
    lastFrame = performance.now();
    pauseSound(isPaused);
    if (isPaused && board) putDown();
  },
);
