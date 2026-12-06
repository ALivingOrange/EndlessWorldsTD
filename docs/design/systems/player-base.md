# Player Base
[↑Index](../../index.md) | [Technical](../../technical/systems/player-base.md)

**Related:** [Core Loop](../core-loop.md) · [Map Generation](map-generation.md)

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- Opening phase: player picks base tile; rules (walkable, dry, no resource node); must leave enemies a path; feedback messages
- Stats: 100 HP, regenerates 0.5 HP/s during play
- Base is the enemies' goal and an attack target
- Health bar
- Loss condition → [Game Over & Scoring](game-over-scoring.md)
- Placement strategy (open ground vs chokepoints, distance to nodes)
