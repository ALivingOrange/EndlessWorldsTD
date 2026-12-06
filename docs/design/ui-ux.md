# UI/UX
[↑Index](../index.md) | [Technical](../technical/systems/menus-and-hud.md)

**Related:** [Controls](controls.md) · [Art Direction](art-direction.md) · [Crafting](systems/crafting.md) · [Game Over & Scoring](systems/game-over-scoring.md)

## Overview
Endless Worlds TD uses a user interface designed to support tower construction, resource management, and strategic gameplay. Menus prioritize clear navigation, visual feedback, and preventing accidental resource spending.

## User Experience Principles
- Gameplay pauses when Inventory, Crafting, or the Pause Menu is open.
- Tower components are consumed only after construction is confirmed.
- Important gameplay information is displayed through the HUD.
- Configurable controls allow players to interact with different menus.

## Screen Flow
Players begin at the Main Menu and enter gameplay by selecting Play. During gameplay, they can access Inventory, Crafting, and the Pause Menu.

When the player's base is destroyed, the Game Over screen allows players to retry or return to the Main Menu.

## Main Menu
The Main Menu provides access to:
- Play
- Controls
- Credits
- Quit

## Heads-Up Display (HUD)
The HUD provides important gameplay information, including:
- Resource quantities for Wood, Ore, and Crystals.
- Resource pickup feedback and icons.
- Player base and tower health bars.
- Enemy spawn indicators.
- Gameplay prompts and error messages.

The resource HUD is hidden while Inventory or Crafting is open.

## Inventory Menu
The Inventory menu contains two categories:
- Resources: Displays collected materials.
- Tower Parts: Displays available Bases, Cores, and Heads.

Inventory entries display their corresponding icons, names, and quantities.

Opening Inventory pauses gameplay and darkens the background. Closing it resumes gameplay.

## Crafting Menu
The Crafting menu allows players to create tower components using collected resources.

Players can browse three categories:
- Bases
- Cores
- Heads

Each component displays its icon, name, crafting requirements, and owned quantity.

Crafting provides a progress indicator and component details. Crafting progress uses gameplay time and therefore does not advance while gameplay is paused.

## Tower Construction Interface
Players construct towers using a circular selection wheel positioned near the selected map tile.

Construction consists of three stages:

1. Select a Base, which appears on the map.
2. Select a Core, which attaches to the Base.
3. Select a Head, completing the tower assembly.

Hovering over a component icon displays its name.

After assembly, players rotate the tower Head toward the desired direction. A range and field-of-view preview shows the tower's attack coverage.

Players confirm the final orientation to complete construction.

### Canceling Construction
Unfinished construction can be canceled by:
- Using the configurable cancel input.
- Clicking outside the placement wheel.
- Opening Inventory, Crafting, or the Pause Menu.

Canceling destroys unfinished tower components without deducting them from inventory.

## Resource Extractor Interface
Players can spend resources to purchase extractors that generate additional materials.

The extractor interface displays the resource cost and provides Yes and No options to confirm or cancel construction.

## Pause Menu
The Pause Menu provides:
- Resume Game
- Restart Game
- Main Menu

Opening the Pause Menu freezes gameplay, including enemy movement and tower attacks.

The Pause Menu uses a darkened background to communicate the paused state.

When Inventory or Crafting is open, gameplay remains paused without displaying the Pause Menu.

## Game Over Screen
When the player's base is destroyed, the Game Over screen displays the end of the session.

The interface includes:
- Game Over title.
- Score information, including enemy kills and boss kills.
- Retry button.
- Main Menu button.

## Visual Style
The interface uses a consistent visual style across gameplay menus.

UI styling includes the Jersey 15 font, coordinated panel designs, and a reference resolution of 1920 × 1080.

## Player Feedback
The game provides feedback through:
- Button and construction sound effects.
- Tower placement and completion sounds.
- Hover tooltips.
- Crafting progress indicators.
- Resource pickup effects.
- Combat hit effects.
- Gameplay prompts and error messages.

These elements help players understand their actions and recognize changes in the game state.