# Map Generation
[↑Index](../../index.md) | [Technical](../../technical/systems/map-generation.md)

**Related:** [Terrain](../content/terrain.md) · [Worlds](../content/worlds.md) · [Player Base](player-base.md) · [Enemy Spawning & Difficulty](enemy-spawning.md)

- Goals: layouts with tactical implications
- Terrain features: noise bands for water / rough / cliff; smoothing for coherent regions
- Validity: min 30% buildable, min 30% walkable, max 10% impassable (unreachable); up to 10 retries
- Size: 160 × 100 tiles of 1 unit
- Resource node placement
- Seeds: random by default, fixed for testing
- Per-world variation (planned)

---

Maps are procedurally generated with some features to give layouts tactical implications:
- Terrain difficulty: Score (floating point) that determines how long it takes most enemies to traverse it. Current values: Normal 1.0, Rough 1.5, Water 3.0, Cliff 3.0.
- Impassable terrain: Only flying enemies can move through these
- Water/liquids: Only flying and swimming enemies can move through these. Water terrain's difficulty still matters for swimmers.
The settings on the frequency, shapes, sizes, et cetera of these features vary with different worlds and are a major part of what distinguishes them.
