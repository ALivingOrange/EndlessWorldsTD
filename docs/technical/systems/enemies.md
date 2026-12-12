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


## EnemyAttack

This script handles the enemy attacking. It receives its `EnemyData enemyData` when the spawner calls Initialize on it, which is used for its `attackRange`, `attackDamage`, `attackCooldown`, and `projectile` variables.

In start, `UpdateTarget` is invoked to repeat at an interval of 0.2 seconds. It's set to repeat less frequently than `Update()` to prevent enemy AI target checks from lagging the game when there are a lot of enemies alive. Start also grabs a reference to the `EnemyElementalEffects` (to know when the enemy is frozen, which prevents attacking) and `EnemyAnimator` (to let the animator know when an attack starts).

`UpdateTarget()` checks the registry of EnemyTargets (a static which valid objects should register themselves to when created) and sets the closest one as the target if there are any within range. If there's already a valid target, the main check is skipped and the enemy keeps attacking the same guy, though this check also sees if the previous target was killed or otherwise made invalid.

`Update()` in EnemyAttack only manages the cooldown, tracking how often the enemy should attack. It only advances the cooldown if the enemy is not frozen. Once enough time has passed for the attack's cooldown, it either creates a new projectile attack if there's a valid projectile attached to the enemy data or just directly damages the target if the enemyData is missing its projectile prefab.

`FireProjectile`, `PlayAttackSound`, `InRange`, and `IsValid` all do basically exactly what they say that do, with the latter being checks for whether a target's position is within range and for whether a target exists and is alive.

## EnemyElementalEffects

See also [Elemental Effects](elemental-effects.md)

On `Start` EnemyElementalEffects grabs a reference to the `EnemyHealth` (to deal burn damage) and `SpriteRenderer` (to tint the sprite to indicate an elemental effect).

In `Update`, it first makes sure to update the immuneTimer (prevents permanent freeze-locking) if it's active. Then, it checks if the enemy is frozen. If it does, it decreases the freezeTimer, sets the tint to blue, and unfreezes if the freeze timer has reached zero. Then, it checks if the enemy is burning. It manages the burn damage ticks in addition to the duration, and similarly to freezing tints the enemy orange if they're burning. Note that since burn tint is set later, a burning and frozen enemy will show as orange. If the burn timer is up, it stops burning the enemy.

`ApplyFreeze` is called by a projectile to tell EnemyElementalEffects to freeze an enemy. The same for burning applies to `ApplyBurn`.

## EnemyHealth

EnemyHealth takes an `EnemyData` and a `healthMult` on initialize. The former defines base max health and the latter multiplies it based on how many bosses have been killed. In Initialize the EnemyHealth also grabs a reference to the SpriteRenderer, applies the sprite in the enemy's data to it, and adds a health bar display if the enemy is a boss.

`ApplySprite` contains the logic for applying the sprite. It's a bit silly to have that in EnemyHealth specifically, it's an artifact of EnemyHealth being one of the earliest enemy scripts. In a more complete version, a dedicated EnemyVisuals handler might have been better.

There's a registry of enemies (`Active`)kept for tower targeting. EnemyHealth adds itself to this `OnEnable` and removes itself `OnDisable`.

The public `TakeDamage` function is called by anything that deals damage to the EnemyHealth. If it's damaged, it plays the sound effect if assigned, subtracts the damage, emits the HealthChanged event (used e.g. for a boss' health bar), and flashes to indicate the hit. Then, it checks if its new health is below zero. If so, it sets the `isDead` flag to prevent death logic such as drops from running twice, then handles its drops through `ResourcePickupFX`, then destroys itself

## EnemyMovement

See also [Pathfinding](pathfinding.md)

On `Initialize` the EnemyMovement receives a reference to the `GridMap` being used for enemy AI and the `EnemyData` of the goon it's responsible for.

On `Start` (which should run after initialize) it gets the flow field for its enemy type, its Rigidbody2D, its EnemyAttack (to tell when it's attacking so it can stop), and its EnemyElementalEffects (to tell when it's frozen so it can stop). It also grabs its colider and makes a ContactFilter2D that's masked to the Enemy layer (for enemy spreading logic so they don't all pile up on the exact same spot).

`Separation` handles separation logic. It's called during the `FixedUpdate` movement update and uses an OverlapCircle to detect nearby enemies and creates a velocity vector that nudges it away from them. This is created from a sum of vectors that are nudges away from every individual nearby enemy, with closer enemies pushing harder.

`FixedUpdate` first checks if the enemy should not be moving, which happens while it's attacking something or it's frozen. If it is, the only movement that applies is the `Separation` force. If it is able to move, the enemy checks the Flow Field of the GridMap tile it's on (see Pathfinding) and moves in that direction at its speed, divided by the difficulty of the terrain.
