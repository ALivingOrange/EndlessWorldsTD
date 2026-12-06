# Health & Damage
[↑Index](../../index.md) | [Design](../../design/systems/combat.md)

**Related:** [Projectiles](projectiles.md) · [Enemy AI](enemy-ai.md) · [Player Base](player-base.md) · [Resource Nodes & Extractors](resource-extractors.md) · [Events & Registries](../events-and-registries.md)

**Source:** `Assets/Scripts/IEnemyTarget.cs` · `Assets/Scripts/IHealthSource.cs` · `Assets/Scripts/BaseHealthBar.cs` · `Assets/Scripts/Enemies/EnemyHealth.cs`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- `IHealthSource` (CurHealth, MaxHealth, HealthChanged)
- `IEnemyTarget` (Position, IsAlive, TakeDamage) + `EnemyTargets` registry
- Implementers: `PlayerBase`, `TowerBaseManager`, `RescourceGeneration` (extractor); `EnemyHealth` is `IHealthSource` only
- `BaseHealthBar`: procedural quads, not parented (manual cleanup), color blend, `hideWhenFull`, sorting order
- Damage flash per type
- Death handling per type
- Enemy health scaling (`healthMult`)
