<div align="center">

<img src="Assets/Game/Art/Icon/AppIcon.png" width="120" alt="Block Jam app icon">

# Block Jam

**A colour block puzzle game for iPhone, made with Unity 6 and C#.**

Slide each block to the gate of its colour and clear the board before the time runs out.

### [▶ Play it in your browser](https://thebariscc.github.io/Block-Jam/Playable/dist/)

A two-level playable ad of the game, in one HTML file of about 130 KB. [See the code](Playable)

![Unity 6](https://img.shields.io/badge/Unity-6000.7-000000?logo=unity)
![C#](https://img.shields.io/badge/C%23-game%20code-512BD4)
![iOS 16+](https://img.shields.io/badge/iOS-16%2B-000000?logo=apple)
![34 unit tests](https://img.shields.io/badge/unit%20tests-34-2EA44F)

<img src="Docs/gameplay.gif" width="300" alt="Level 10 played from start to finish: blocks slide to gates of their colour, break into shards, and the ice counts down">

</div>

## At a glance

| | |
|---|---|
| **Genre** | Casual puzzle, colour block sorting |
| **Platform** | iPhone, portrait, iOS 16 or later |
| **Engine** | Unity 6 (6000.7.1f1), Universal Render Pipeline |
| **Languages** | C#, HLSL (shader), Swift (iOS haptics) |
| **Content** | 100 levels, 4 boosters, frozen gates and blocks, coins and a shop |
| **Tests** | 34 edit mode tests (Unity Test Framework, NUnit) |
| **Playable ad** | [HTML5 version](Playable) in TypeScript and WebGL, no engine |
| **Status** | Playable prototype, runs on a real iPhone |

## Gameplay

- **Drag** a block anywhere it can slide. It cannot pass through walls or other blocks.
- **Let go** at a gate of the same colour that is wide enough, and the block leaves the board.
- **Ice** covers some gates (from level 6) and blocks (from level 10). The number on it is how many blocks still have to leave before it breaks. A frozen gate hides its colour until then.
- **Beat the clock:** two minutes per level, three for the levels with long solutions.

<img src="Docs/screens.png" alt="Four screens: the tutorial in level 1, ice in level 24, choosing a target for the rocket in level 39, and level 74">

| Booster | Unlocks at | What it does |
|---|---|---|
| Freeze Timer | Level 6 | Stops the clock for 10 seconds |
| Rocket | Level 8 | Destroys one square of a block, which can split the block in two or more |
| Hammer | Level 12 | Smashes a whole block |
| Color Vacuum | Level 16 | Removes every block of one colour |

## What is interesting in the code

- **The rules do not know about Unity.** [`BoardState`](Assets/Game/Scripts/Core/BoardState.cs) holds movement, exits, ice and block splitting in a plain C# assembly that is compiled with `noEngineReferences`. It can be tested without a scene.
- **Dragging without a physics engine.** Blocks move in small steps on fractional coordinates, slide along whatever they touch and line up with one-cell gaps, because a finger is never perfectly aligned.
- **The board is built in code.** [`Outline`](Assets/Game/Scripts/Runtime/Outline.cs) traces the edge of any cell shape and rounds its corners. [`SolidMeshBuilder`](Assets/Game/Scripts/Runtime/SolidMeshBuilder.cs) turns it into a bevelled mesh, with ear clipping for hollow shapes. New block shapes need no 3D model.
- **Custom URP shader.** [`Vivid.shader`](Assets/Game/Shaders/Vivid.shader) draws flat, saturated colours without lights, the cracks in the ice and the outline of the held block.
- **Native haptics.** [`Haptics.swift`](Assets/Game/Plugins/iOS/Haptics.swift) is a Swift plugin for Core Haptics with its own patterns for breaking blocks, the freeze, the hammer and the vacuum.
- **Small things players notice.** Leaving the app pauses the game, a second finger resting on the screen does not block input, and progress is saved right away.

## Level design

What makes this kind of puzzle satisfying is having to make several moves just to free one block. So the difficulty of a level is not judged by its size, but by its **longest preparation**: the most drags a player needs before any block can leave.

The levels come from an offline search that changes boards step by step and measures them with a breadth-first search. (That tool is not in this repository.) Every solution was then replayed against the rules of the game. From level 14 on, difficulty comes in waves: a hard level is followed by a break.

| Levels | Blocks | Drags in the solution | Longest preparation | Board filled |
|---|---|---|---|---|
| 1–5 | 3–6 | 3–8 | 0–1 | 49 % |
| 6–19 | 12–18 | 16–37 | 2–6 | 95 % |
| 20–50 | 17–20 | 23–48 | 2–8 | 96 % |
| 51–100 | 18–22 | 26–55 | 2–9 | 97 % |

A level is a small text map, easy to read and to review in a diff:

```csharp
// 10: 25 drags, up to 3 before a block can leave
Level(120, "P R Y B B Y R R5 Y P R O P O R R", "Blue Top 0 1 9, Orange Top 2 3 11, Purple Bottom 3 2 13, Red Left 1 3, Yellow Right 0 2",
    "ABCDEF",
    "GBHIJF",
    "GKKKJJ",
    "GLMKJ.",
    "NNNOOP")
```

The first line gives the time and the colours of blocks A, B, C and so on (`R5` is a red block with ice 5). The gates come next, as colour, side, start, length and ice.

## Architecture

```mermaid
flowchart TB
    subgraph Runtime["BlockJam.Runtime (Unity)"]
        Drag["DragController<br>touch input"] -->|events| Game["GameController<br>game flow"]
        Game --> UI["HudView, PopupView<br>UI"]
        Game --> Feedback["Feedback, Haptics, Music"]
        Game --> View["BoardView, BlockView, IceView<br>board"]
    end
    subgraph Core["BlockJam.Core (plain C#)"]
        Board["BoardState<br>rules"]
        Levels["StaticLevels, LevelData"]
        Inventory["PlayerInventory, SaveData"]
    end
    Tests["BlockJam.Tests.EditMode"]

    Runtime --> Core
    Tests --> Core
```

```
Assets/Game
├── Scripts/Core      Rules, levels, inventory and save data. No Unity reference.
├── Scripts/Runtime   Input, views, UI, sound, haptics and the game flow
├── Shaders           The URP shader of blocks, gates and ice
├── Plugins/iOS       Core Haptics plugin
├── Tests/EditMode    Unit tests of the rules, the levels and the inventory
├── Art, Audio        Icons, sounds and music
└── Scenes            Game.unity, the only scene
```

## Skills in this project

| Skill | Where to see it |
|---|---|
| C# and object-oriented design | [`Scripts/Core`](Assets/Game/Scripts/Core), [`Scripts/Runtime`](Assets/Game/Scripts/Runtime) |
| Unity 6 architecture, assembly definitions | [`BlockJam.Core.asmdef`](Assets/Game/Scripts/Core/BlockJam.Core.asmdef), [`BlockJam.Runtime.asmdef`](Assets/Game/Scripts/Runtime/BlockJam.Runtime.asmdef) |
| Mobile touch input (Unity Input System) | [`DragController`](Assets/Game/Scripts/Runtime/DragController.cs) |
| Procedural meshes and computational geometry | [`Outline`](Assets/Game/Scripts/Runtime/Outline.cs), [`SolidMeshBuilder`](Assets/Game/Scripts/Runtime/SolidMeshBuilder.cs) |
| Shaders (URP, HLSL) | [`Vivid.shader`](Assets/Game/Shaders/Vivid.shader) |
| Particle effects and game feel | [`ShardEmitter`](Assets/Game/Scripts/Runtime/ShardEmitter.cs), [`Feedback`](Assets/Game/Scripts/Runtime/Feedback.cs) |
| Mobile UI (uGUI) | [`HudView`](Assets/Game/Scripts/Runtime/HudView.cs), [`PopupView`](Assets/Game/Scripts/Runtime/PopupView.cs) |
| Native iOS integration (Xcode, Swift, Core Haptics) | [`Haptics.swift`](Assets/Game/Plugins/iOS/Haptics.swift), [`Haptics.cs`](Assets/Game/Scripts/Runtime/Haptics.cs) |
| Unit testing (NUnit) | [`Tests/EditMode`](Assets/Game/Tests/EditMode) |
| Level design, difficulty tuning, casual game economy | [`StaticLevels`](Assets/Game/Scripts/Core/StaticLevels.cs), [`PlayerInventory`](Assets/Game/Scripts/Core/PlayerInventory.cs) |

## Run it

**In the Editor**

1. Open the project with Unity **6000.7.1f1**.
2. Open `Assets/Game/Scenes/Game.unity`, choose a portrait size in the Game view and press Play. The mouse works like a finger.

**On an iPhone**

1. In Unity, open *File > Build Profiles*, choose the iOS profile and build.
2. Open the generated project in Xcode, choose your team under *Signing & Capabilities* and run it on the device. Haptics only work on a real iPhone.

**Tests:** *Window > General > Test Runner > EditMode > Run All*
