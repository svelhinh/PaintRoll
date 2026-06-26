# AGENTS.md

This file provides guidance to AI coding agents such as Cursor, Codex, Claude Code, GitHub Copilot, Gemini CLI, and other AI coding assistants when working in this repository.

## Project Overview

Paint Roll is a minimalist 2D mobile puzzle game made with Unity.

The player controls a paint roller on a grid. The roller moves in straight lines in one of four directions: up, down, left, or right. When a direction is selected, the roller keeps moving until it reaches the edge of the grid or stops before an obstacle. It paints every paintable cell it passes through.

The goal of each level is to paint every paintable cell.

The current version is Prototype V1 for Android.

Prototype V1 includes:
- 10 handcrafted levels.
- Keyboard controls for debugging.
- Swipe controls for mobile.
- Animated step-by-step roller movement.
- Progressive painting while the roller moves.
- Light paint feedback on newly painted cells.
- Invalid movement feedback.
- Victory feedback.
- Restart current level.
- Next level.
- Play Again after the final level.
- EditMode tests for core gameplay rules.

## Current Tech Stack

- Unity 2D.
- Android portrait build.
- New Unity Input System.
- UI Toolkit for runtime UI.
- NUnit EditMode tests through Unity Test Runner.
- No external gameplay dependencies.

Do not use:
- `OnGUI` for runtime UI.
- uGUI/Canvas unless explicitly requested.
- Old `UnityEngine.Input` APIs.
- External tweening libraries unless explicitly requested.

## Important Gameplay Rules

Never change these rules unless explicitly asked:

1. The roller does not move one cell per input.
2. One input triggers a full straight-line movement.
3. The roller moves until the grid edge or until the cell before an obstacle.
4. Obstacles are never walkable.
5. Obstacles are never paintable.
6. The starting cell is painted when the level loads.
7. The starting cell must not play paint feedback on level load.
8. Already painted cells can be crossed again.
9. Already painted cells must not increase the painted counter again.
10. A level is complete when all paintable cells are painted.
11. Victory is determined by `PaintedCellsCount >= PaintableCellsCount`.
12. Inputs must be ignored while the roller movement animation is running.
13. Invalid moves must not change the roller grid position.
14. Invalid moves should trigger a small visual feedback.
15. Swipes that are too short must be ignored.
16. Swipes that are too diagonal or ambiguous must be ignored.
17. Restart reloads the current level.
18. Next loads the next level.
19. After the final level, the game shows an end state and allows Play Again.
20. The 10 existing levels must remain playable and finishable.

## Repository Structure

Runtime scripts live in:

```text
Assets/_Project/Scripts/
```

Expected runtime structure:

```text
Assets/_Project/Scripts/
├── Camera/
│   └── LevelCameraController.cs
├── Core/
│   └── GameManager.cs
├── Grid/
│   ├── GridCell.cs
│   ├── GridManager.cs
│   ├── IGridWalkability.cs
│   └── PaintingController.cs
├── Input/
│   ├── KeyboardInputController.cs
│   └── SwipeInputController.cs
├── Levels/
│   ├── LevelData.cs
│   ├── LevelLibrary.cs
│   └── LevelProgressController.cs
├── Roller/
│   ├── MovementCalculator.cs
│   ├── MovementResult.cs
│   ├── RollerController.cs
│   └── RollerMovementController.cs
└── UI/
    └── GameUIController.cs
```

Tests live in:

```text
Assets/_Project/Tests/EditMode/
```

Expected test structure:

```text
Assets/_Project/Tests/EditMode/
├── PaintRoll.Tests.EditMode.asmdef
├── MovementCalculatorTests.cs
├── GridCellTests.cs
└── LevelProgressControllerTests.cs
```

Assembly definitions:

* `PaintRoll.Runtime.asmdef` for runtime code.
* `PaintRoll.Tests.EditMode.asmdef` for EditMode tests.
* Runtime assembly must reference `Unity.InputSystem`.
* Test assembly must reference `PaintRoll.Runtime`.

## General Coding Rules

Follow these rules when editing code:

* Keep code simple and readable.
* Prefer small classes with one clear responsibility.
* Do not over-engineer the prototype.
* Do not introduce unnecessary design patterns.
* Avoid singletons.
* Avoid hidden dependencies.
* Prefer `[SerializeField] private` fields for Unity Inspector references.
* Prefer read-only public properties for state that other classes need to inspect.
* Use explicit method and variable names.
* Keep methods short when possible.
* Use `Vector2Int` for grid positions.
* Use `Vector3` for world positions.
* Keep gameplay logic out of input scripts.
* Keep UI logic out of pure gameplay classes.
* Keep grid logic inside grid-related classes.
* Keep painting logic separate from movement logic.
* Keep movement calculation independent from scene objects.
* Keep logs useful. Remove temporary debug logs after debugging.
* Keep warnings for real error states only.
* When game behavior, architecture, workflow, or conventions change in a way not covered by these rules, update `AGENTS.md` and the relevant `.cursor/rules/*.mdc` files in the same change.
* Do not add sounds, music, menus, saves, scoring, stars, monetization, or visual polish unless explicitly requested.

## Refactor Rules

When refactoring:

1. Do not change gameplay behavior.
2. Do not change the 10 existing levels.
3. Do not break the Android prototype flow.
4. Do not remove tests.
5. Do not rename many files/classes at once unless necessary.
6. Keep the project compiling after each small group of changes.
7. Run EditMode tests after logic changes.
8. Explain the risk before making larger edits.
9. Prefer progressive cleanup over large rewrites.
10. If the current code is simple and clear, do not replace it with a more abstract version.
11. If the refactor changes project rules, architecture, workflow, or accepted gameplay behavior, update the persistent AI-agent rules before finishing.

## Testing Rules

Run EditMode tests after changing:

* Movement calculation.
* Grid walkability.
* Painting logic.
* Level progress.
* Victory condition.
* Level data structure.
* Assembly definitions.

Expected tests:

* Movement stops at the grid edge.
* Movement stops before obstacles.
* Impossible movement returns no path.
* Already painted cells are not counted twice.
* Obstacles cannot be painted.
* Level completion is true when all paintable cells are painted.

Do not test now:

* Exact sprite colors.
* UI Toolkit animations.
* Coroutines timing.
* Swipe Input System behavior.
* Android builds.
* Prefab visuals.

## Current Backlog Items Not Included in V1

Do not add these during cleanup unless explicitly requested:

* Sound effects.
* Background music.
* Main menu.
* Save system.
* Level selection.
* Stars or scoring.
* Move counter.
* Undo.
* Hints.
* Final art direction.
* Monetization.
* Procedural levels.
