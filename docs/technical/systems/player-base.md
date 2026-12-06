# Player Base
[↑Index](../../index.md) | [Design](../../design/systems/player-base.md)

**Related:** [Pathfinding](pathfinding.md) · [Game Manager](game-manager.md) · [Health & Damage](health-and-damage.md)

**Source:** `Assets/Scripts/PlayerBase.cs` · `Assets/Scripts/BasePlacement.cs` · `Assets/Scripts/BaseHealthBar.cs`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- `PlayerBase`: singleton; `IEnemyTarget` + `IHealthSource`; regen while `Play`; reports to `GameManager.HandleBaseHealthChanged`
- `BasePlacement`: opening phase; tinted ghost; `HoveredCell`; `IsTileOkay`; calls `GridMap.PlaceBase` (fails if no path); `TowerPlacement.markOccupied`; `BlocksInput` + placed-frame guard; runtime-built prompt banner
- `GridMap.PlaceBase`: moves base to goal, builds flow fields and spawn points
- Sequence diagram
