// Bundles the game and puts everything it needs into one HTML file, which is what ad networks ask for.
import { build } from 'esbuild';
import { mkdir, readFile, writeFile } from 'node:fs/promises';

const MAX_BYTES = 5 * 1024 * 1024;

const result = await build({
  entryPoints: ['src/main.ts'],
  bundle: true,
  minify: true,
  write: false,
  format: 'iife',
  target: ['safari14.1', 'chrome87'],
  loader: { '.webp': 'dataurl', '.mp3': 'dataurl' },
});
const script = result.outputFiles[0].text.replaceAll('</script', '<\\/script');
const page = await readFile('src/index.html', 'utf8');
const html = page.replace('<!-- script -->', () => `<script>${script}</script>`);

const size = Buffer.byteLength(html);
if (size > MAX_BYTES) throw new Error(`The playable is ${size} bytes, more than the ${MAX_BYTES} that ad networks accept.`);
await mkdir('dist', { recursive: true });
await writeFile('dist/index.html', html);
console.log(`dist/index.html: ${(size / 1024).toFixed(0)} KB`);
