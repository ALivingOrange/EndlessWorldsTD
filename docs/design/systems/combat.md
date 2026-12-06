# Combat
[↑Index](../../index.md) | [Technical: Projectiles](../../technical/systems/projectiles.md) | [Technical: Health & Damage](../../technical/systems/health-and-damage.md)

**Related:** [Towers](../content/towers.md) · [Elemental Effects](elemental-effects.md) · [Enemies](../content/enemies.md)

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

### Tower targeting
- Nearest enemy within range and FoV; stays locked until it dies; returns to default orientation when idle
- Fires only when facing the target (within 5°)

### Stat composition
- Head base stats × core modifiers; base supplies HP, range, FoV, turn speed modifier

### Projectile categories
- Single Shot, Piercing (AOE = pierce count), Contact AOE (AOE = explosion radius), Immediate AOE / Shockwave (AOE = radius, no FoV)
- Multi-projectile spread, random counts (Roulette), bursts

### Damage rules
- A projectile never hits the same enemy twice; status effects don't stack while active

### Enemy attacks
- Enemies attack towers, extractors and the player base within attack range; instant or projectile; cooldowns

### Health pools
- Towers (from base), extractors (25 HP → revert to node), player base (100 HP, regen 0.5/s)

### Feedback
- Hit flashes, health bars, hit/attack sounds
