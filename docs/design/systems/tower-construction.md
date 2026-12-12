
## Overview

The tower construction system allows players to build defensive towers on valid map tiles. Each tower consists of three modular components: a Base, Core, and Head.

Construction happens in stages, with each component physically appearing as it is selected. Players then choose the tower's orientation before confirming construction.

## Main Scripts

| Script | Responsibility |
|---|---|
| `TowerPlacement.cs` | Handles tile selection and placement validation. |
| `TowerPlacementUI.cs` | Manages component selection, construction state, and cancellation. |
| `TowerFactory.cs` | Instantiates Bases and attaches Cores and Heads. |
| `TowerPartInventory.cs` | Stores owned tower components and quantities. |
| `TowerWheelLayout.cs` | Arranges selection icons in a circular layout. |
| `PartSelectionEntryUI.cs` | Displays component icons and hover information. |
| `TowerRangePreview.cs` | Displays tower range and field of view. |
| `TowerBaseManager.cs` | Manages attached components and tower placement state. |

## Tile Selection and Validation

`TowerPlacement.cs` detects player input and determines which map tile was selected.

The system checks whether the tile is suitable for tower construction. Invalid terrain, occupied tiles, and unavailable locations cannot be used.

Tile selection also respects `BasePlacement.BlocksInput`, preventing defensive tower construction before the player's main base has been placed.

When a valid tile is selected, the placement interface opens and displays the available tower Bases.

## Construction State Machine

Construction progresses through four stages:

1. Base Selection
2. Core Selection
3. Head Selection
4. Tower Orientation

### Base Selection

`TowerPlacementUI` retrieves owned Bases from `TowerPartInventory` and displays them in the selection wheel.

When the player selects a Base, `TowerFactory.CreateTowerBase()` creates the physical Base on the selected tile.

The system stores the selected Base and automatically advances to Core selection.

### Core Selection

The interface displays available Cores.

When a Core is selected, `TowerFactory.AttachTowerCore()` attaches the Core to the existing Base.

The selected Core is stored, and the interface advances to Head selection.

### Head Selection

The interface displays available Heads.

`TowerFactory.AttachTowerHead()` attaches the selected Head to the existing tower.

Once all three components are attached, the system verifies that the tower is complete and begins orientation.

### Tower Orientation

During orientation, the player moves the cursor to aim the tower.

`TowerFactory.RotateTower()` updates the tower Head's direction.

`TowerRangePreview` uses a LineRenderer to display the tower's attack range and field of view.

Left-clicking confirms the final direction through `TowerFactory.ConfirmTowerOrientation()`.

## Placement Confirmation

After orientation is confirmed, the system:

1. Finalizes the tower's placement state.
2. Hides the range preview.
3. Deducts one Base, Core, and Head from `TowerPartInventory`.
4. Marks the selected tile as occupied.
5. Plays the construction completion sound.
6. Closes the placement interface and restores normal tile selection.

Tower parts are consumed only after construction is successfully confirmed.

## Construction Cancellation

Players can cancel unfinished construction through several methods:

- Using the configurable cancel input action.
- Clicking outside the circular selection wheel.
- Opening Inventory, Crafting, or the Pause Menu.

`TowerPlacementUI.cancelTowerConstruction()` handles cancellation.

The method destroys the unfinished tower, clears selected component references, hides the range preview, and resets the placement state.

It also restores normal tile selection using `TowerPlacement.cancelPlacement()`.

Because components are not deducted until confirmation, canceling construction does not consume inventory parts.

Input guards prevent the click that initially opens the wheel from immediately canceling construction.

## Circular Selection Wheel

`TowerWheelLayout.cs` arranges selectable tower components around a circular interface.

The wheel is centered near the selected tile or the physical tower Base.

The positioning system converts world coordinates into screen coordinates and clamps the wheel's position to keep it visible near screen edges.

`PartSelectionEntryUI.cs` displays component icons and provides hover callbacks for showing component names.

The wheel automatically changes its available selections as construction progresses from Base to Core to Head.

## Construction Audio

The construction system provides audio feedback during assembly:

- Hammer sound when placing a Base.
- Screw gun sounds when attaching components.
- Completion sound after confirming tower orientation.

These sounds are managed through the AudioSource and AudioClip references in `TowerPlacementUI.cs`.

## Integration With Other Systems

The construction system communicates with several gameplay components:

- `TowerPartInventory` provides available tower parts and handles deductions.
- `TowerFactory` creates and assembles tower components.
- `TowerBaseManager` manages the assembled tower and its placement state.
- `TowerPlacement` validates tiles and tracks occupied locations.
- `GameMenuController` and `PauseMenuUI` manage menus that can interrupt construction.

This separation allows the placement interface, tower logic, and inventory system to operate independently while supporting the same construction process.