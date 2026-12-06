# Enemy AI
[↑Index](../../index.md) | [Design](../../design/content/enemies.md)

**Related:** [Pathfinding](pathfinding.md) · [Enemy Spawning](enemy-spawning.md) · [Health & Damage](health-and-damage.md) · [Elemental Effects](elemental-effects.md) · [Enemies](../content/enemies.md)

**Source:** `Assets/Scripts/Enemies/`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- Prefab composition (`EnemyFab`): `EnemyHealth`, `EnemyMovement`, `EnemyAttack`, `EnemyAnimator`, `EnemyElementalEffects`, Rigidbody2D, Collider2D, SpriteRenderer
- Initialization order from the spawner (`Initialize` calls before `Start`)
- Movement: `FixedUpdate` follows flow-field direction; speed vs terrain difficulty; separation push; stops when frozen / attacking
- Attack: periodic `UpdateTarget` over `EnemyTargets`; range check; cooldown; instant hit vs `EnemyProjectile`; attack anim + sound
- `EnemyProjectile`: `Seek`, travel, face destination, damage on arrival, despawn timer
- Animation: `SpriteAnim` (frames, durations, loop); `EnemyAnimator` state selection
- Health and death: `TakeDamage`, hit flash/sound, `OnEnemyKilled`, drops via `ResourcePickupFX`, `Active` registry
- Debug: `DebugOrbitMovement`
- Rule: enemies never despawn at the base
