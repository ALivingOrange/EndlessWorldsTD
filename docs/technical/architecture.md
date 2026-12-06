# Architecture
[↑Index](../index.md) | [Design: Overview](../design/overview.md) | [Design: Core Loop](../design/core-loop.md)

**Related:** [Events & Registries](events-and-registries.md) · [Game Manager](systems/game-manager.md) · [Project Structure](project-structure.md) · [Scenes](scenes.md)

## Overview

Endless Worlds TD is developed using Unity and C#. The game's architecture consists of interconnected systems responsible for world generation, enemy behavior, modular tower construction, resource management, crafting, and user interface functionality.

The architecture separates gameplay logic, content data, and user interface controls to allow individual systems to be developed and maintained independently.

## Game States

The game uses a centralized GameManager to track the current gameplay state.

The available states are:

- `MainMenu` – The player is navigating the main menu.
- `Loading` – The game is transitioning into gameplay.
- `Play` – Gameplay is active.
- `Paused` – Gameplay is temporarily paused.
- `GameOver` – The player's session has ended.

The GameManager communicates state changes through the `OnGameStateChanged` event.

## System Architecture

The game consists of several major systems that work together.

### Game Management

`GameManager.cs` coordinates shared game states and provides functionality for starting, pausing, resuming, restarting, and ending gameplay.

The GameManager is automatically created when the game starts and persists between scenes using Unity's `DontDestroyOnLoad()` functionality.

### World Generation

The world generation system creates the gameplay environment and prepares the map for gameplay.

The world generation pipeline includes:

- World generation.
- Grid-based map construction.
- World rendering.
- Flow fields for enemy navigation.
- Enemy spawn point initialization.

These systems provide the environment in which enemies move and defensive towers are placed.

### Enemy System

The enemy system handles spawning, movement, and combat interactions.

Enemies navigate the generated environment using the game's pathfinding systems and attempt to reach the player's base.

Defeating enemies automatically awards resources to the player's inventory.

### Tower System

The tower system supports modular defensive structures constructed from three components:

1. Base
2. Core
3. Head

`TowerFactory.cs` creates tower components and manages their attachment.

`TowerPlacement.cs` validates placement locations, while `TowerPlacementUI.cs` manages component selection, construction cancellation, and orientation.

Completed towers interact with the enemy system to detect and attack targets.

### Resource and Crafting Systems

The resource system tracks Wood, Ore, and Crystals.

Resources are obtained from defeated enemies and resource extractors.

`ResourceInventory.cs` manages resource quantities, while `TowerPartInventory.cs` tracks owned tower components.

The crafting system checks available resources, processes crafting requirements, and adds completed tower components to the player's inventory.

### User Interface System

The user interface provides access to resource information, crafting, inventory management, tower construction, and game controls.

Important scripts include:

- `GameMenuController.cs` – Controls Inventory and Crafting menus.
- `TowerCraftingUI.cs` – Displays crafting options and progress.
- `TowerPlacementUI.cs` – Controls tower construction and selection.
- `PauseMenuUI.cs` – Manages the Pause Menu.
- `GameManager.cs` – Coordinates gameplay states.

The menu controllers communicate with GameManager to pause and resume gameplay when necessary.

## Startup Sequence

The game's startup process coordinates scene initialization and gameplay preparation.

The intended initialization sequence is:

1. `GameManager` is created before the first scene loads.
2. The game begins at the Main Menu.
3. Selecting Play loads the gameplay scene.
4. World generation creates the environment.
5. `GridMap` and related systems prepare the map and navigation data.
6. The player places their main base.
7. Enemy navigation and spawning systems initialize.
8. Normal tower defense gameplay begins.

This sequence ensures the world and its supporting gameplay systems are prepared before enemy waves begin.

## Architectural Patterns

### ScriptableObjects

Unity ScriptableObjects store configurable gameplay data, including resource types and tower component definitions.

This allows developers to modify gameplay content without rewriting the underlying logic.

### Events and Communication

The project uses several communication methods:

- C# events for notifying systems about changes.
- Singleton access for shared managers.
- Static registries for tracking gameplay objects.
- Inspector references for connecting components and UI elements.

These approaches allow different gameplay systems to interact while maintaining separate responsibilities.

See [Events & Registries](events-and-registries.md) for additional details.

### Persistent Systems

Shared systems such as GameManager and ResourceInventory persist across scene transitions.

This allows important gameplay information to remain available when scenes change.

### System Initialization

Some systems depend on other components being initialized first.

For example, enemy spawning requires prepared navigation data, and tower construction requires valid map tiles and available tower components.

The project coordinates these dependencies during gameplay initialization.

## Planned Multi-World Architecture

The original game design includes support for multiple worlds, world progression, and transitioning between active environments.

The planned architecture includes:

- Managing multiple generated worlds.
- Tracking completed and lost worlds.
- Maintaining shared resources between worlds.
- Switching focus between active worlds.

The currently reviewed GameManager implementation supports the main gameplay states and scene transitions but does not yet demonstrate the complete multi-world management interface described in the original design.

These features are documented separately from the current single-world gameplay implementation.

## Additional Documentation

Detailed technical documentation for individual systems is maintained in separate files.

These include:

- Game Manager
- Inventory and Resources
- Crafting
- Tower Construction
- Menus and HUD
- Events and Registries
- Project Structure
- Scenes

Keeping these details in separate documents reduces duplication and makes the architecture easier to maintain as development continues.