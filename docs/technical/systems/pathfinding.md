# Pathfinding
[↑Index](../../index.md) | [Design](../../design/content/terrain.md)

**Related:** [Enemies](enemies.md) · [Map Generation](map-generation.md) · [Player Base](player-base.md) · [Enemy Spawning](enemy-spawning.md)

**Source:** `Assets/Scripts/Enemies/GridMap.cs` · `Assets/Scripts/Enemies/FlowField.cs` · `Assets/Scripts/Enemies/AITile.cs` · `Assets/Scripts/Enemies/AITileGrid.cs` · `Assets/Scripts/Enemies/MinHeap.cs` · `Assets/Scripts/Enemies/Direction.cs`

To know where to go, enemies use shared flow fields, which are grids of directions. There's one per enemy type (for different AI, such as swimmer vs non-swimmer, though as things are all non-swimmers would share a field anyway so it's a small waste). Enemies just look up the direction for the cell they're on.

## AITile / AITileGrid

`AITile` stores `walkable`, `isWater`, and `difficulty` (clamped to ≥ 1). `AITileGrid` is a 2D array of them. Its `[x, y]` indexer is read only; use the setters.

## Direction

`AI.Direction`: enum with `None` and the 8 compass directions, counterclockwise from E. `DirectionHelp` provides `DirToInts`, `IntsToDir`, and the `CARDINAL_DIRS` / `ORDINAL_DIRS` lists.

## MinHeap

A basic binary heap, since Unity doesn't have one. Used by `FlowField`.

## FlowField

`Compute` runs Dijkstra outward from the goal cells. A step costs the entered tile's difficulty (times 1.414 for diagonals). Water is only passable if the field's `swims` is true. Diagonals are skipped if either adjacent cardinal is blocked, so enemies don't cut corners. Each cell then points at its cheapest neighbor. Unreachable cells and the goal are assigned `None`.

## GridMap

On `Start`, GridMap generates the world. `BuildFromWorld` copies the world tiles into an `AITileGrid` and waits for the player to place the base.

`PlaceBase` rejects the cell if it's water, unwalkable, or unreachable from the map edge. Otherwise it moves the base there, computes a flow field for each enemy type, and picks spawn points (see [Enemy Spawning](enemy-spawning.md)).

`GetFlowField` returns an enemy's field, cached by `EnemyData.name`, computing it if missing.

`CellToWorld`, `CellToScene`, and `WorldToCell` convert between cells and positions. `DifficultyAt` gives a tile's difficulty, or infinity out of bounds.

Gizmos on GridMap can draw the AI grid: black is unwalkable, blue is water, green is 1.0 difficulty and more difficulty moves it closer to orange.
