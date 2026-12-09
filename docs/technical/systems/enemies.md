# Enemy
[↑Index](../../index.md) | [Design](../../design/content/enemies.md)

**Related:** [Pathfinding](pathfinding.md) · [Enemy Spawning](enemy-spawning.md) · [Health & Damage](health-and-damage.md) · [Elemental Effects](elemental-effects.md) · [Enemy Data](../content/enemy-data.md)

**Source:** `Assets/Scripts/Enemies/`

All enemies are instantiated as copies of the prefab `EnemyFab`. This prefab is a single object with several attached behaviors: `EnemyAnimator`, `EnemyAttack`, `EnemyElementalEffects`, `EnemyHealth`, and `EnemyMovement`. From Unity, it has Rigidbody2D, Collider2D, and SpriteRenderer.

When an enemy is instantiated by the spawner, the spawner must call `Initialize` on several components within it so that they can receive certain variables before their `Start()` function runs. These will be described in those components' subsections.

## EnemyAnimator

This script handles the enemy sprite's animations. It receives its `EnemyData data` attribute on initialize, and keeps a reference to SpriteRenderer, EnemyAttack, and EnemyElementalEffects instances on the enemy.

The update loop keeps the bulk of the logic. These are the checks in order:

1. Is the enemy data null or is the enemy frozen? If yes, skip this frame (sprite's animation stays on current frame).
2. Is the enemy playing an attack animation?
    - If it's not playing an attack animation, the EnemyAttack's HasTarget is checked. If HasTarget is true, we know that the enemy must not be moving, since enemies stand still while attacking. Thus, the idle animation is played (if present, we actually check if the idle animation is actually there. It could probably be removed now, but that's there since I initially only had walking animations for the enemy, no idle frames.)
3. The current animation is checked directly. If it's empty or null, we immediately retIturn to prevent issues.

After these checks happen, Time.deltaTime (time since last frame) is added to the `timer` variable. Once the timer is larger than the current frame's duration, we begin a loop to advance frames accordingly. 

Inside the loop, we first subtract the duration of the current frame from the timer to represent advancing through it. Then, we check if increasing `frame` (the frame index) would result in an index out of bounds of the current animation's frames. If it's safe, we increment the frame index. We don't simply take `frame % current.frames.Length` to avoid out of bounds because we only want animations where `loop == true` to loop.

Then we check if the enemy is attacking. If we're at this point in the loop, we've reached the end of the attack animation (frame + 1 was less than frames.Length), so we set `attacking` to false. We check if there's a target or if the idle animation is missing to see whether to play `idle` or `walk`, then once that's decided there's nothing else to check so we `return`.

If the enemy isn't attacking, we've reached the end of a non-attack animation, so we check if the animation should loop. If it should, we set `frame = 0` to start from the beginning, then `while` checks if the remaining time requires another frame advancement. If the animation doesn't loop, the enemy stalls on the last frame.

- Initialization order from the spawner (`Initialize` calls before `Start`)
- Movement: `FixedUpdate` follows flow-field direction; speed vs terrain difficulty; separation push; stops when frozen / attacking
- Attack: periodic `UpdateTarget` over `EnemyTargets`; range check; cooldown; instant hit vs `EnemyProjectile`; attack anim + sound
- `EnemyProjectile`: `Seek`, travel, face destination, damage on arrival, despawn timer
- Health and death: `TakeDamage`, hit flash/sound, `OnEnemyKilled`, drops via `ResourcePickupFX`, `Active` registry
- Debug: `DebugOrbitMovement`
- Rule: enemies never despawn at the base
