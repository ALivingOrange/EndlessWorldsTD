# Enemy Spawning
[↑Index](../../index.md) | [Design](../../design/systems/enemy-spawning.md)

**Related:** [Enemies](enemies.md) · [Pathfinding](pathfinding.md) · [Audio](audio.md) · [Enemy Data](../content/enemy-data.md)

**Source:** `Assets/Scripts/Enemies/EnemySpawner.cs` · `Assets/Scripts/Enemies/SpawnIndicator.cs` · `Assets/Scripts/Enemies/GridMap.cs`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- `SpawnOption` (data, weight, unlockAt)
- Formulas:
  - Interval = baseInterval / (1 + ramp·rampRate) / (1 + tier·ratePerTier), × bossSlowdown while boss lives
  - MaxAlive = baseMaxAlive + ramp·capPerSecond + tier·capPerTier
  - HealthMult = 1 + tier·healthPerTier
- `Update`: ramp advance, boss spawn at `bossAt`, boss tracking, tier++ on boss death
- `Pick`: weighted random among unlocked; `Spawn`: random spawn cell, instantiate, initialize, flash indicator
- Spawn points (in `GridMap`): `FindSpawnCandidates` (reachable edge cells), `PickSpawn` (farthest-point), `startingSpawns` 5, `maxSpawns` 20, `AddSpawn`, `SpawnsChanged`
- `SpawnIndicator`: procedural arrow sprite from ASCII pattern, bob, flash
- Music: `UpdateMusic` thresholds; boss alarm
- Inspector field reference table (defaults vs `Play` scene values)
