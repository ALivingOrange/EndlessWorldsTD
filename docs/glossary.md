# Glossary
[↑Index](index.md)

**Related:** [Overview (Design)](design/overview.md) · [Documentation Style Guide](doc-style.md)

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

### Player & Map
- **Player Base** (the structure you defend) vs **Tower Base** (a tower part): always disambiguate
- World / map; tile vs cell (world tile vs AI grid cell); world units vs cells
- Terrain types: Normal, Rough, Water, Cliff; see [Terrain (Design)](design/content/terrain.md)
- Difficulty (movement cost ≥ 1.0); walkable, buildable, impassable, water
- Spawn point / spawn cell; spawn indicator (red arrow)
- Resource Node vs Extractor
- Opening phase (base placement)

### Towers
- Tower part; Base, Core, Head; socket; composite tower
- Effective stats vs base stats vs modifiers
- Range, vision angle / field of view (FoV), turn speed, turn speed modifier
- Orientation / default orientation; "locked" orientation
- Fire interval (lower = faster), shots per burst, projectiles per shot, spread angle
- AOE stat (means pierce count, explosion radius or shockwave radius depending on projectile)
- Projectile categories: Single Shot, Piercing, Contact AOE, Immediate AOE (Shockwave)
- Damage type / element: Normal, Fire → Burn, Ice → Freeze, Lightning → Chain Lightning

### Enemies & Spawning
- Ramp (seconds of escalation), spawn interval, max alive (cap)
- Tier (bosses killed), boss cycle, boss slowdown
- Flow field, integration field, goal cell, separation
- Swimmer; (planned) flyer
- Item drop vs part drop

### Economy
- Resource (Wood, Ore, Crystals); crafting; craft time; starter parts
- Pickup FX

### Code
- `GameState`; singleton (`Instance`); static registry (`EnemyHealth.Active`, `EnemyTargets.Active`)
- ScriptableObject data asset; `IEnemyTarget`; `IHealthSource`
