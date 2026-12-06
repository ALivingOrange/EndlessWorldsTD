# Roadmap
[↑Index](index.md)

**Related:** [Overview (Design)](design/overview.md) · [Progression (Design)](design/systems/progression.md) · [Worlds (Design)](design/content/worlds.md) · [Known Issues & Tech Debt (Technical)](technical/known-issues.md)

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

### Implemented (current build)
- One procedurally generated world per run (Play scene)
- Opening phase: player chooses base location (path-checked)
- Modular towers: 3 bases, 6 cores, 6 heads; crafting; staged placement + orientation
- 5 enemy types incl. boss; flow-field pathing that respects terrain; enemies attack towers, extractors and base
- Endless ramp with boss cycle and per-boss difficulty tiers
- Elemental effects: burn, freeze, chain lightning
- Resource nodes + extractors (passive income, destructible)
- Music moods (calm/intense/boss) + SFX; main, pause and game-over menus; score (kills / boss kills)

### Planned
- Multiple worlds per run + world choice screen (architecture draft: `FocusWorld`, `StartWorld`, `OnWorldCompleted`, `OnWorldLost`; `Paused` during World Choice)
- More Forest enemies from the worlds draft: Goblin Bandits (swarm), Trained Falcons (flying)
- Flying movement layer (ignores impassable terrain)
- Save/Load + meta progression (unlock alternative starting worlds); see [Progression (Design)](design/systems/progression.md)
- Loading screen (`Loading` state exists, no screen yet)
- Settings menu: audio volume, key rebinding, custom world generation values

### Open questions
- Win condition, or endless only?
- Should any parts be recoverable when a tower dies? Selling, moving or repairing towers?
- Crafting concurrency/queueing rules
- Per-world resources and part pools

### Deferred / cut
- Items considered and dropped, with reason
