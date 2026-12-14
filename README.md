# Paint Roll

![Gameplay demo](docs/media/gameplay.gif)

**[Download the Android prototype](https://github.com/svelhinh/PaintRoll/releases/tag/v1.0.0-prototype)**

**[Watch the gameplay video](https://github.com/svelhinh/PaintRoll/releases/download/v1.0.0-prototype/paintroll-gameplay.mp4)**

A **Unity mobile puzzle game prototype** built to revisit modern Unity development practices through a small, focused gameplay loop.

> **Status:** Prototype V1 / work in progress. Paint Roll is not a finished or released game.

## Gameplay

The player controls a paint roller on a grid using four-direction input.

One input sends the roller in a straight line until it reaches the edge of the grid or stops before an obstacle. Every paintable cell crossed by the roller is painted, and the level is completed once all paintable cells have been covered.

Prototype V1 currently includes:

- 10 handcrafted levels
- Swipe controls for mobile
- Keyboard controls for debugging
- Animated step-by-step movement
- Progressive paint feedback while moving
- Obstacle and invalid-move handling
- Victory, restart and next-level flows
- Android portrait configuration

## Technical highlights

The project is intentionally small, but its code is structured to keep gameplay rules testable and responsibilities separated.

- **Unity 6** (`6000.6.5f1`)
- **C#** gameplay code
- New **Unity Input System**
- **UI Toolkit** for runtime UI
- Separate systems for grid, movement, painting, input, level progression and camera framing
- `MovementCalculator`: a static, scene-independent class that computes a slide path from a start cell, a direction and an `IGridWalkability`
- `IGridWalkability`: a small interface implemented by `GridManager`, so movement rules can be tested with a fake grid
- Assembly definitions: `PaintRoll.Runtime` (references `Unity.InputSystem`) and `PaintRoll.Tests.EditMode` (Editor only, references the runtime assembly)
- **NUnit / Unity Test Framework** EditMode tests
- Android portrait build configuration

## Project structure

```text
Assets/_Project/
├── Prefabs/
├── Scenes/
├── Scripts/
│   ├── Camera/
│   ├── Core/
│   ├── Grid/
│   ├── Input/
│   ├── Levels/
│   ├── Roller/
│   └── UI/
├── Tests/
│   └── EditMode/
└── UI/
```

The gameplay code is split by responsibility rather than concentrated in a single controller. Movement calculation is kept independent from scene objects so that core rules can be tested without running the full game.

## Tests

EditMode tests currently cover core gameplay behaviour including:

- Movement stopping at grid boundaries
- Movement stopping before obstacles
- Invalid movement paths
- Paintable and non-paintable cells
- Preventing already-painted cells from being counted twice
- Level completion rules
- Level progression behaviour

Tests are located under:

```text
Assets/_Project/Tests/EditMode/
```

They can be run with the **Unity Test Runner** in EditMode.

**Latest result (Unity 6000.6.5f1): 9 / 9 passed, 0 failed, 0 skipped.**

| Fixture | Tests |
|---|---|
| `MovementCalculatorTests` | 4 (grid edge, obstacle, blocked move, test fake sanity check) |
| `GridCellTests` | 2 (already painted, obstacle) |
| `LevelProgressControllerTests` | 3 (completion, obstacle outside grid, count clamping) |

## Screenshots

Prototype V1 runs in Android portrait; captures below use a narrow width so the vertical layout reads clearly on the repository page.

<p align="center">
  <img src="docs/media/early-level.webp" width="240" alt="Early handcrafted level" />
  <img src="docs/media/advanced-level.webp" width="240" alt="Later level with obstacles" />
  <img src="docs/media/all-levels-complete.webp" width="240" alt="All ten levels completed" />
</p>

## Development approach

Paint Roll was developed iteratively through small milestones and refactors. The repository history includes focused gameplay additions, Android build configuration, test coverage and cleanup passes rather than one large prototype commit.

The project deliberately avoids unnecessary systems while the core gameplay is being validated: no monetization, scoring, procedural generation or heavy architecture has been added to Prototype V1.

## Running the project

### Requirements

- Unity `6000.6.5f1`
- Android Build Support (with the OpenJDK, Android SDK and NDK modules) if building for Android

Clone the repository and open the project directory from Unity Hub.

### Building an Android APK

1. Install the Android Build Support modules for the Unity version above.
2. Open `File > Build Profiles`, select Android and make sure `GameScene` is in the scene list.
3. Build. With no custom keystore configured, Unity signs the APK with its debug key, which is enough for testing and demos. Do not commit keystores or builds (`Builds/` is git-ignored).

The main prototype is designed for portrait mobile play, with keyboard input available for editor testing.

## Scope

Paint Roll is presented as a **gameplay and engineering prototype**, not a completed commercial game. Its main purpose is to demonstrate a compact Unity project with separated gameplay responsibilities, mobile input, iterative development and automated tests.
