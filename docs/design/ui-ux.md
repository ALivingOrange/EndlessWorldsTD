# UI/UX
[↑Index](../index.md) | [Technical](../technical/systems/menus-and-hud.md)

**Related:** [Controls](controls.md) · [Art Direction](art-direction.md) · [Crafting](systems/crafting.md) · [Game Over & Scoring](systems/game-over-scoring.md)

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

### UX principles
- Menus pause the game; nothing is spent until confirmed; threats always visible

### Screen flow
- Main menu → Play ⇄ Pause / Inventory / Crafting overlays → Game Over → Retry or Main Menu (Mermaid diagram)

### Main menu
- Title, Play, Controls panel, Credits panel, Quit

### HUD
- Resource counter (top-left); pickup icons fly to it
- Player-base and tower health bars; spawn arrows
- Opening-phase banner prompt + error messages

### Inventory menu
- Tabs: Resources / Tower Parts; entries show icon, name, quantity

### Crafting menu
- Tabs: Bases / Cores / Heads; part card (icon, name, cost, owned, Craft, Details)
- Progress bar; footer note "Crafting only progresses while the game is not paused"
- Details panel with actual stats

### Tower construction UI
- Part wheel, hover tooltip, range/FoV preview; flow in [Tower Construction](systems/tower-construction.md)

### Extractor prompt
- Build question with cost line, Yes / No

### Pause menu
- Resume / Restart / Main Menu; hidden when Inventory or Crafting owns the pause

### Game Over screen
- Title, score line (kills, boss kills), Retry, Main Menu

### Visual style
- Jersey 15 font, palette, panel styling, 1920×1080 reference resolution

### Feedback
- Click and construction sounds, hit flashes, pickup FX

### Corrections needed in the draft below
- Resource list says Iron: actual resources are Wood, Ore, Crystals

---

## Existing draft

> Written before this outline. Fold it into the sections above during the write-up pass, then delete this section.

### Overview
Endless Worlds TD uses a user interface designed to make resource management, tower construction, and gameplay navigation accessible to players. The interface provides information about available resources and tower parts while allowing players to interact with different menus during gameplay.

### Resource HUD and Inventory
The resource HUD displays the player's current resources, including Wood, Ore, and Iron.

Players can open the Inventory menu using a configurable input binding. The Inventory displays collected resources and owned tower components, including Bases, Cores, and Heads.

While the Inventory is open:
- Gameplay is paused.
- The background is darkened.
- The resource HUD is hidden.
- Closing the Inventory resumes gameplay.

### Crafting Menu
The Crafting menu allows players to construct tower components using collected resources.

Each component has a crafting cost, and players can view the materials required before crafting.

The interface includes:
- Available tower components.
- Required crafting resources.
- Owned component quantities.
- A crafting timer and progress feedback.

Opening the Crafting menu pauses gameplay and darkens the background. Players can switch between Inventory and Crafting without resuming gameplay.

### Tower Placement Interface
Tower construction uses a circular selection wheel positioned near the selected map tile.

The construction process follows three stages:

1. Select a Base, which appears on the selected tile.
2. Select a Core, which attaches to the Base.
3. Select a Head, which attaches to the existing tower.

The wheel displays available components using icons. Hovering over an icon displays the component's name.

After selecting all three components, the player can rotate the tower Head toward the desired direction. A range preview displays the tower's attack coverage before placement is confirmed.

### Tower Placement Cancellation
Players can cancel unfinished tower construction by:
- Right-clicking using a configurable input binding.
- Clicking outside the circular selection wheel.
- Opening the Inventory, Crafting, or Pause Menu.

Canceling removes unfinished tower components and restores the normal placement interface.

Inventory quantities are deducted only after construction and orientation are confirmed, so canceling does not consume tower parts.

### Pause Menu
The Pause Menu provides three main options:

- Resume Game: Returns to active gameplay.
- Restart Game: Restarts the current gameplay session.
- Main Menu: Returns to the game's main menu.

Players can open the Pause Menu using a configurable input binding.

When paused, gameplay stops, including enemy movement and tower attacks. A dark overlay visually indicates the paused state.

The Pause Menu remains hidden when Inventory or Crafting controls the paused state.

### Implementation
The interface is implemented using Unity UI, TextMeshPro, and Unity's Input System.

Important scripts include:

- `ResourceInventory.cs` - Tracks available resources.
- `TowerPartInventory.cs` - Tracks owned tower components.
- `GameMenuController.cs` - Controls Inventory and Crafting menus.
- `TowerCraftingUI.cs` - Displays crafting options.
- `TowerPlacementUI.cs` - Manages the circular placement wheel and tower construction interface.
- `TowerWheelLayout.cs` - Positions tower selection icons around the wheel.
- `PauseMenuUI.cs` - Controls the Pause Menu.
- `GameManager.cs` - Manages gameplay states, including pausing and resuming.

Input bindings are configurable through the Unity Inspector, allowing controls to be changed without modifying the scripts.
