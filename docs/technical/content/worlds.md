# Worlds
[↑Index](../../index.md) | [Design](../../design/content/worlds.md)

**Related:** [Map Generation](../systems/map-generation.md) · [Enemy Spawning](../systems/enemy-spawning.md) · [Game Manager](../systems/game-manager.md)

**Source:** `Assets/Worldgen Data/` · `Assets/Settings/DefaultWorldSettings.asset`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- Current: one world per `Play` scene = WorldGeneration + settings asset + spawner config
- Planned world definition asset (worldgen settings, enemy table, resources, part pool, palette)
- Planned multi-world runtime: instantiation, focus, GameManager tracking ([Architecture](../architecture.md) draft)
- Settings assets in repo and which one is used
- Adding a world (once supported)
