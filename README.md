# Gold Miner | Unity 2D Arcade Game

A 2D arcade game inspired by the classic Gold Miner, independently developed using Unity and C# as a Northwestern University game development project.

## Overview

Players control an automatically swinging claw to collect valuable underground objects and reach a monetary goal within 90 seconds. Varying object values, retrieval speeds, moving obstacles, and explosives introduce strategic risk-reward decisions under time pressure.

## Gameplay

- Collect gold, diamonds, and animals to earn money.

- Avoid rocks that consume time without awarding points.

- Avoid TNT, which destroys nearby collectible objects.

- Adapt to moving animals that displace nearby objects.

- Reach the monetary goal before the timer expires.

## Controls

| Input | Action |
| - | - |
| Space | Launch the claw |
| Q | Restart after time expires |

## Technical Implementation

### Claw State Machine

Implemented a three-state finite state machine to manage claw behavior:

| State | Behavior |
| - | - |
| Swinging | Automatic sinusoidal rotation |
| Shooting | Forward movement until collision or maximum distance |
| Reeling | Return to the starting position at an item-dependent speed |

### Component-Based Item System

Designed a reusable, enum-based item component supporting five object types: gold, diamonds, rocks, animals, and TNT.

Item configurations determine monetary value, object size, and retrieval speed, reducing duplicated logic and introducing strategic trade-offs.

### Physics and Object Interactions

- Implemented collision detection, physics deactivation, and transform parenting for object collection and retrieval.

- Developed radius-based TNT explosions using `Physics2D.OverlapCircleAll()` and layer masks for selective object destruction.

- Implemented autonomous animal patrol behavior with boundary clamping, directional sprite flipping, and randomized object displacement.

### Game State Management

- Centralized scoring with dynamic monetary goal indicators.

- Implemented a 90-second countdown timer and shared game-over state.

- Integrated scene-based restart functionality and context-specific audio feedback.

## Technologies

- Unity

- C#

- Unity 2D Physics

- Unity Input System

- TextMeshPro

- Finite State Machines

- Component-Based Architecture

## Project Structure

| Script | Responsibility |
| - | - |
| `Claw.cs` | Claw movement, state transitions, and item collection |
| `Items.cs` | Item classification, value, size, and retrieval speed |
| `AnimalMovement.cs` | Autonomous patrol and object displacement |
| `Tnt.cs` | Radius-based explosions and object destruction |
| `Score.cs` | Centralized scoring and UI updates |
| `Timer.cs` | Countdown, game-over state, and restart |

## Running Locally

1. Clone this repository.

2. Open the project through Unity Hub.

3. Open the gameplay scene.

4. Enter Play Mode.

## Documentation

- [Gameplay Instructions](Docs/INSTRUCTIONS.pdf)

- [Development Log](Docs/devlog.pdf)

- [Asset Credits](Docs/CREDITS.txt)

## Acknowledgments

This project was developed for educational purposes and is inspired by the original Gold Miner arcade game. Third-party visual and audio assets are acknowledged in `CREDITS.txt`. This project is not affiliated with the original game's creators.
