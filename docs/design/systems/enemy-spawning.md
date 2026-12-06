# Enemy Spawning & Difficulty
[↑Index](../../index.md) | [Technical](../../technical/systems/enemy-spawning.md)

**Related:** [Enemies](../content/enemies.md) · [Map Generation](map-generation.md) · [Balance & Pacing](balance.md) · [Audio](../audio.md)

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- Continuous ramp instead of discrete waves (why)
- Spawn interval and alive cap both scale with ramp time
- Roster: weights and unlock times per enemy
- Spawn points: start at 5, up to 20, on map edges, reachable, spread apart; arrows flash when an enemy emerges; when new points open
- Boss cycle: boss at a set ramp time, alarm, spawns slow ×3 while boss lives; boss kill → next tier
- Tier scaling: +50% enemy HP, +25% spawn rate, +3 cap per boss killed
- Enemies only leave play by dying (never despawn at the base)
- Music as difficulty signal
- Pacing targets: see [Balance & Pacing](balance.md)
