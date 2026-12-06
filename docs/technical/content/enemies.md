# Enemies
[↑Index](../../index.md) | [Design](../../design/content/enemies.md)

**Related:** [Enemy AI](../systems/enemy-ai.md) · [Enemy Spawning](../systems/enemy-spawning.md) · [Pathfinding](../systems/pathfinding.md)

**Source:** `Assets/Scripts/Enemies/EnemyData.cs` · `Assets/Enemy Data/` · `Assets/Prefabs/EnemyFab.prefab` · `Assets/Sprites/Enemy/`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- `EnemyData` field reference (identity, health, boss flag, swims, speed, drops, sprite, animations, attack stats, projectile)
- Asset table (`Assets/Enemy Data/`)
- Single generic prefab (`EnemyFab`) configured from data at spawn
- Sprites and animations from Aseprite sources
- Adding an enemy: data asset, sprites, spawner `SpawnOption`, `GridMap.enemyTypes`
- Names must be unique and non-empty (flow-field cache key)
- Legacy prefabs: `Zombie`, `Moving Zombie`; `DefaultEnemyProjectile`
