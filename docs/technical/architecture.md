# Architecture
[↑Index](../index.md) | [Design: Overview](../design/overview.md) | [Design: Core Loop](../design/core-loop.md)

**Related:** [Events & Registries](events-and-registries.md) · [Game Manager](systems/game-manager.md) · [Project Structure](project-structure.md) · [Scenes](scenes.md)

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

### System map
- Diagram: GameManager; WorldGeneration → GridMap → FlowFields → enemies; EnemySpawner; towers; inventories + crafting; UI

### Startup sequence
- GameManager auto-created before first scene → MainMenu → Play: GridMap.Start generates world → `Generated` → WorldRenderer draws, GridMap builds AI grid → awaiting base → `PlaceBase` → flow fields + spawn points → spawner runs

### Patterns
- Data-driven content (ScriptableObjects)
- Communication: C# events, singletons, static registries, inspector references; see [Events & Registries](events-and-registries.md)
- Cross-scene persistence (GameManager + ResourceInventory + MusicPlayer)
- Update-order assumptions

### Planned multi-world architecture
- Draft's GameManager world API vs current single-world implementation

### Draft cleanup
- Per-system sections in the draft below move to their system docs (inventory, crafting, tower construction, menus); keep only the overview here

---

## Existing draft

> Written before this outline. Fold it into the sections above during the write-up pass, then delete this section.

### All Game States
`MainMenu`
`Loading`
`Play`
`Paused` (both player pausing and during World Choice)
`GameOver`

### GameManager
#### Purpose
Coordinator responsible for tracking shared states and values which many other scripts are dependent upon. Always loaded regardless of active scenes (in its own persistent scene)

#### Main Responsibilities
- Tracking Game State
- Tracking active worlds
- Carrying inventory (since inventory is shared across worlds)
- Tracking world progression (how many completed)
- Instantiating and removing new worlds

#### Communication
Raised events: OnGameStateChanged, OnWorldFocus, OnWorldCompleted, OnWorldLost
Public functions: ResourceSpend/ResourceGain, FocusWorld, StartWorld (from a world after generation when it's ready), Pause

### Resource Inventory System

#### Purpose
Manages the resources collected by the player and makes them available for crafting.

#### Main Responsibilities
- Stores resource quantities, including Wood, Ore, and Iron.
- Receives resources automatically when enemies are defeated.
- Checks whether the player has sufficient resources.
- Adds and spends resources during gameplay.
- Provides resource quantities to the HUD and Inventory UI.

#### Main Scripts
- `Resource.cs` - Defines resource types using ScriptableObjects.
- `ResourceInventory.cs` - Manages resource quantities.

### Tower Crafting and Part Inventory

#### Purpose
Allows players to craft and store components used to construct defensive towers.

#### Main Responsibilities
- Displays available tower Bases, Cores, and Heads.
- Checks crafting costs against available resources.
- Deducts resources when components are crafted.
- Tracks owned tower parts and their quantities.
- Displays crafting progress and owned components.

#### Main Scripts
- `TowerPartData.cs` - Defines tower component information and crafting costs.
- `TowerPartInventory.cs` - Stores owned tower components.
- `TowerCraftingUI.cs` - Manages the crafting interface.

### Tower Placement System

#### Purpose
Allows players to assemble towers on valid map tiles using a staged construction interface.

#### Main Responsibilities
- Validates selected map tiles.
- Displays a circular selection wheel.
- Allows players to select and place a Base, Core, and Head individually.
- Displays tower orientation and attack range previews.
- Confirms completed construction and deducts tower parts.
- Cancels unfinished construction without deducting parts.

#### Main Scripts
- `TowerPlacement.cs` - Handles tile selection and placement validation.
- `TowerPlacementUI.cs` - Controls the construction interface and component selection.
- `TowerWheelLayout.cs` - Arranges component icons in a circular layout.
- `TowerFactory.cs` - Creates and attaches tower components.
- `TowerRangePreview.cs` - Displays tower attack coverage.

#### Communication
1. `TowerPlacement` detects a valid selected tile.
2. `TowerPlacementUI` displays available components from `TowerPartInventory`.
3. `TowerFactory` creates the Base and attaches the selected Core and Head.
4. The player selects the tower's orientation using the range preview.
5. After confirmation, `TowerPartInventory` deducts the selected components and the tile is marked occupied.
6. If construction is canceled, the unfinished tower is destroyed without consuming components.

### Menu and Pause Management

#### Purpose
Coordinates gameplay menus and the game's paused state.

#### Main Responsibilities
- Opens and closes Inventory and Crafting.
- Pauses gameplay while either menu is open.
- Prevents conflicts between menu inputs.
- Displays a darkened background behind open menus.
- Provides Resume, Restart, and Main Menu options.
- Cancels unfinished tower construction when another menu opens.

#### Main Scripts
- `GameMenuController.cs` - Controls Inventory and Crafting visibility.
- `PauseMenuUI.cs` - Handles the Pause Menu and its configurable input.
- `GameManager.cs` - Controls game states and pausing.

#### Communication
- `GameMenuController` calls `GameManager.PauseGame()` when Inventory or Crafting opens.
- Closing both menus calls `GameManager.ResumeGame()`.
- `PauseMenuUI` communicates with `GameManager` to pause, resume, restart, or return to the Main Menu.
- `TowerPlacementUI` detects open menus and cancels unfinished construction.
- Unity's Input System provides configurable menu and placement controls.
