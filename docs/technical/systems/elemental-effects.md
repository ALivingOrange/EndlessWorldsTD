# Elemental Effects
[↑Index](../../index.md) | [Design](../../design/systems/elemental-effects.md)

**Related:** [Projectiles](projectiles.md) · [Enemy AI](enemy-ai.md) · [Towers](../content/towers.md)

**Source:** `Assets/Scripts/Towers/DamageType.cs` · `Assets/Scripts/Enemies/EnemyElementalEffects.cs` · `Assets/Scripts/ChainLightning.cs`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- `DamageType` enum: Normal, Ice, Fire, Lightning
- `EnemyElementalEffects`: freeze (1.5 s, 2 s immunity), burn (duration + per-tick damage passed in by projectiles), tints, timers in `Update`
- `ChainLightning` (static): constants (2 chains, 3 range, 0.5×), `Trigger`, `FindNearestEnemy`, `SpawnArc` (jittered LineRenderer, shared material)
- Where each projectile script applies effects
- Adding a new element
