# Super Mario Bros. — 2D Platformer

An individual academic project developed with **Unity and C#**, recreating the classic Super Mario Bros. experience while implementing reusable gameplay systems and scene-based level progression.

## Screenshots

### Main Menu
![Main Menu](Screenshots/main-menu.gif)

### Gameplay
![Gameplay](Screenshots/gameplay.gif)

## Project Overview

A 2D platformer inspired by the original Super Mario Bros. The project focuses on player movement, physics, enemy interactions, power-ups, gameplay systems, and reusable level architecture.

## Features

### Player Controller
- Physics-based movement with acceleration and maximum speed.
- Running, braking, jumping, and crouching.
- Ground detection using multiple 2D Raycasts.
- Player states: Small Mario, Super Mario, and Fire Mario.
- Damage handling, temporary invulnerability, and death.
- Fireball attacks with a projectile limit.
- Temporary star power.

### Power-Ups and Enemies
- Mushroom and Flower power-ups.
- Different player states and abilities.
- Enemy behaviour and interactions.
- Reusable movement logic.

### Gameplay Systems
- Coin collection and scoring.
- Extra lives.
- Checkpoints.
- Death zones and player respawning.
- Flagpole and level completion.
- Audio management and gameplay feedback.

### Level Management and Progression
- Each level is an independent Unity scene.
- Reusable components make it possible to build new levels.
- Each playable level uses a player spawn point and a goal.
- The goal specifies the next scene, allowing levels to be connected into a progression.

### Additional Systems
- Centralized audio management.
- Runtime language switching using JSON translation data.
- UI and score display.
- Scene transitions.

## Technical Details

| Category | Technology |
|---|---|
| Engine | Unity 2022.3.62f3 |
| Language | C# |
| Gameplay | Unity 2D Physics |
| Input | Unity Input System |
| Animation | Unity Animator |
| Localization | JSON |

## Code Architecture

Some of the main scripts and their responsibilities:

- `PlayerController.cs` — player movement, states, abilities, and interactions.
- `BlockBase.cs` — reusable block behaviour and coin generation.
- `IMove.cs` — shared movement and collision logic.
- `PowerUp.cs` — power-up effects and player state changes.
- `Coin.cs` — coin collection and scoring.
- `AudioManager.cs` — centralized audio management.
- `i18n.cs` — localization and runtime language switching.

## Documentation

The project also includes generated HTML documentation.

## Author

**Gabriel Arráez García**

[GitHub Profile](https://github.com/Hox117)
