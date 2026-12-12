# Projectiles
[↑Index](../../index.md) | [Design](../../design/systems/combat.md)

**Related:** [Towers](../content/towers.md) · [Elemental Effects](elemental-effects.md) · [Health & Damage](health-and-damage.md)

**Source:** `Assets/Scripts/Towers/BulletPhysics.cs` · `Assets/Scripts/Towers/PierceBulletPhysics.cs` · `Assets/Scripts/Towers/ContactAOEPhysics.cs` · `Assets/Scripts/Towers/ShockwavePhysics.cs` · `Assets/Scripts/Towers/ExplosionFade.cs` · `Assets/Prefabs/Projectiles/`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- Common contract: `Seek` / `Initialize` parameters, despawn timer, trigger hits on `EnemyHealth`
- `BulletPhysics`: single hit
- `PierceBulletPhysics`: `pierceLimit` from AOE, damaged-set, lightning once per projectile
- `ContactAOEPhysics`: direct hit + `Explode` radius; explosion visual + `ExplosionFade`
- `ShockwavePhysics`: expanding ring (current / previous radius band), LineRenderer visual
- `ShockwaveHeadManager`: no target required
- Prefab table: `P_Arrowhead`, `P_Bomb`, `P_BombExplosionVisual`, `P_Bullet`, `P_Flower_Petal`, `P_Iron_Ball`, `P_Shockwave` → script + heads using it
- Physics setup: colliders, triggers, layers
- How AOE is interpreted per type
- Adding a new projectile type
