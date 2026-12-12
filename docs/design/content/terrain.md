# Terrain
[↑Index](../../index.md) | [Technical: Map Generation](../../technical/systems/map-generation.md) | [Technical: Pathfinding](../../technical/systems/pathfinding.md)

**Related:** [Map Generation](../systems/map-generation.md) · [Enemies](enemies.md) · [Tower Construction](../systems/tower-construction.md) · [Player Base](../systems/player-base.md)

- Types: Normal, Rough, Water, Cliff; walkable / water / difficulty / buildable for each
- Difficulty of a terrain represents movement cost/factor dividing enemy speed
- Towers and player base can only be built on dry walkable land but difficulty doesn't matter. Similar for resource nodes spawning.
- Only swimmers can traverse water.
- Standard terrain is green, rough terrain is yellow, water is blue, impassable terrain is gray.
