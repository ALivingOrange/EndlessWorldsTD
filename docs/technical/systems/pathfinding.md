# Pathfinding
[↑Index](../../index.md) | [Design](../../design/content/terrain.md)

**Related:** [Enemy AI](enemy-ai.md) · [Map Generation](map-generation.md) · [Player Base](player-base.md) · [Enemy Spawning](enemy-spawning.md)

**Source:** `Assets/Scripts/Enemies/GridMap.cs` · `Assets/Scripts/Enemies/FlowField.cs` · `Assets/Scripts/Enemies/AITile.cs` · `Assets/Scripts/Enemies/AITileGrid.cs` · `Assets/Scripts/Enemies/MinHeap.cs` · `Assets/Scripts/Enemies/Direction.cs`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- `GridMap`: bridges `WorldGeneration` → `AITileGrid` (`BuildFromWorld`); `CellToWorld` / `CellToScene` / `WorldToCell`; `IsReady`, `AwaitingBase`
- `AITile` / `AITileGrid`: walkable, isWater, difficulty (clamped ≥ 1)
- `FlowField`: Dijkstra integration from goal cells using `MinHeap`; 8-direction field; `swims` variant; cost model and diagonals
- Per-enemy field cache keyed by enemy name (`GetFlowField`)
- Goals = player-base cell; when fields are (re)computed
- `Direction` / `DirectionHelp` utilities
- Gizmo overlay
- Limits and future: flying layer, towers as obstacles?
