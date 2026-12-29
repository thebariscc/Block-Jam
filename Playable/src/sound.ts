import exit from '../assets/exit.mp3';
import ice from '../assets/ice.mp3';
import lose from '../assets/lose.mp3';
import pick from '../assets/pick.mp3';
import place from '../assets/place.mp3';
import win from '../assets/win.mp3';

const FILES = { exit, ice, lose, pick, place, win };
export type SoundName = keyof typeof FILES;

const buffers: Partial<Record<SoundName, AudioBuffer>> = {};
let context: AudioContext | undefined;

/** Ads have to stay silent until the player touches them, so call this for the first touch. */
export function unlockSound(): void {
  if (context || !window.AudioContext) return;
  context = new AudioContext();
  for (const [name, url] of Object.entries(FILES)) {
    const bytes = Uint8Array.from(atob(url.slice(url.indexOf(',') + 1)), c => c.charCodeAt(0));
    context.decodeAudioData(bytes.buffer, buffer => { buffers[name as SoundName] = buffer; }, () => undefined);
  }
}

export function pauseSound(isPaused: boolean): void {
  void (isPaused ? context?.suspend() : context?.resume());
}

export function play(name: SoundName): void {
  const buffer = buffers[name];
  if (!context || !buffer) return;
  const source = context.createBufferSource();
  source.buffer = buffer;
  source.connect(context.destination);
  source.start();
}
