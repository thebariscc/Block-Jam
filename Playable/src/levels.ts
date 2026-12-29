import { parseLevel } from './rules.ts';

/** Teaches the drag. Level 1 of the game. */
export const EASY = parseLevel('Y P G', 'Purple Top 0 2, Green Bottom 2 2, Yellow Right 2 2',
  '..BB',
  'A...',
  'A...',
  '..C.',
  '.CC.');

/** Shows what makes the game hard. Level 5 of the game with ice added, so that the ad gets to the point faster. */
export const HARD = parseLevel('R B2 G G O R', 'Blue Top 3 2, Green Bottom 3 2 2, Orange Right 0 2, Red Right 2 3',
  '..AA.',
  'BBAA.',
  'C..DE',
  'CC..F',
  'C..FF');
