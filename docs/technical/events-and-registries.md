# Events & Registries
[↑Index](../index.md)

**Related:** [Architecture](architecture.md) · [Game Manager](systems/game-manager.md) · [Health & Damage](systems/health-and-damage.md) · [Coding Conventions](conventions.md)

**Source:** `Assets/Scripts/IEnemyTarget.cs` · `Assets/Scripts/IHealthSource.cs`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

### Events
- `GameManager.OnGameStateChanged`
- `EnemyHealth.OnEnemyKilled` (static)
- `IHealthSource.HealthChanged` (player base, towers, extractors, enemies)
- `TowerBaseManager.Died`
- `ResourceInventory.onInventoryChanged`, `TowerPartInventory.onInventoryChanged`
- `WorldGeneration.Generated`, `GridMap.SpawnsChanged`
- `PartSelectionEntryUI` static hover callbacks

### Singletons
- `GameManager.Instance`, `PlayerBase.Instance`, `TowerPartInventory.Instance`, `ExtractorManager.Popup`

### Static registries & flags
- `EnemyHealth.Active`; `EnemyTargets.Active` (Register / Unregister)
- `BasePlacement.BlocksInput`

### Rules
- Publisher / listener matrix
- Subscription lifetimes; static state across scene reloads
