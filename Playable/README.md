# Block Jam: playable ad

An HTML5 playable ad of Block Jam: one file of about 130 KB that makes no network requests. Open [`dist/index.html`](dist/index.html) in a browser to play it.

## What the player sees

1. **An easy level** with a hand that shows the drag.
2. **A hard level** with ice and 45 seconds on the clock.
3. **The end card**, after a win or when the time is up.

The "Play now" button is there from the start. If the player hesitates, the hand comes back and shows the next useful drag.

## How it stays small

- **No 3D models.** Blocks, walls and gates are built in code, with the same outlines and bevels as `Outline.cs` and `SolidMeshBuilder.cs` in the Unity project.
- **No engine or library.** It draws with plain WebGL, and the shader is a GLSL port of `Vivid.shader`.
- **Only four small pictures and six short sounds.** They are inside the HTML file.

## Code

| File | What it does |
|---|---|
| [`src/rules.ts`](src/rules.ts) | Movement, gates and ice, ported from `BoardState.cs`. Knows nothing about the page. |
| [`src/levels.ts`](src/levels.ts) | The two levels, in the text format of the game |
| [`src/solver.ts`](src/solver.ts) | Breadth-first search for the next useful drag, for the hand and the tests |
| [`src/geometry.ts`](src/geometry.ts) | Outlines and meshes |
| [`src/renderer.ts`](src/renderer.ts) | WebGL, the shader and the camera |
| [`src/scene.ts`](src/scene.ts) | Board, blocks, ice numbers and shards |
| [`src/ad.ts`](src/ad.ts) | MRAID, the store button and events |
| [`src/main.ts`](src/main.ts) | Touch input and the course of the ad |

## Ad networks

- **MRAID:** the ad waits until the SDK says it is visible, pauses when it is not, and opens the store with `mraid.open`.
- **Meta:** the button calls `FbPlayableAd.onCTAClick`.
- **Sound** starts with the first touch.
- **Events:** `start`, `first_touch`, `level_complete`, `win`, `time_up` and `cta` are sent as a `playable` event on `window`, so that variants can be compared.

Tested in Chrome, with a stand-in for the MRAID SDK. It has not been through the validators of the ad networks yet.

## Build

```
npm install
npm test         # rules, and a proof that both levels can be finished
npm run check    # types
npm run build    # writes dist/index.html, and fails above 5 MB
```
