# Elemental Effects
[↑Index](../../index.md) | [Design](../../design/systems/elemental-effects.md)

**Related:** [Projectiles](projectiles.md) · [Enemy AI](enemy-ai.md) · [Towers](../content/towers.md)

**Source:** `Assets/Scripts/Towers/DamageType.cs` · `Assets/Scripts/Enemies/EnemyElementalEffects.cs` · `Assets/Scripts/ChainLightning.cs`

## Documentation
Elemental Damages:
The script DamageType holds one thing, an enum holding the damage types {Normal, Ice, Fire, Lightning}.
All projectile scripts have checks to see if a projectile has Ice, Fire, or Lightning damage. If they have any one, they will trigger a status effect.

EnemyElementalEffects is the script used for Ice and Fire.
This script's Update() function checks to see if any given enemy has a status effect, and if it does Update()'s in charge of ticking the effect timer down.

If a tower utilizes Ice, then the projectile's OnTrigger2DEnter() (or Update() for immediateAOEs), will call the function ApplyFreeze().
This function sets the bool IsFrozen to true and set's a timer where the enemy will stop in its tracks for a set time.
You can't freeze an enemy while they're already frozen, but enemies also gain "freezeImmunity" which prevents them from being frozen again for a short period of time.

If a tower utilizes Fire, then the projectile will call ApplyBurn().
This function sets the bool IsBurning to true, sets a burn tick damage amount, a burn tick timer, and a burn duration.
In Update() every time burnTickTimer is 0 or less, we damage the enemy based on the burnDamagePerTick. This repeats until the burnTimer hits 0 itself.

Something to note: 
- freeze and burn can both happen at the same time to the same enemy.

In all projectile scripts, freeze and burn are status effects that require a EnemyElementalEffects component, Lightning doesn't have such a component.
So when a tower has lightning damage, we call from a new script, ChainLightning.
ChainLightning holds the actual effect of lightning damage, it holds 3 constant values denoting maximum number of chains (= 2), the range you can chain from (= 3), and the chain damage multiplier (= 0.5).
The projectile scripts call the function Trigger() which takes in the intial enemy, base damage, and a HashSet of "excluded enemies"
Trigger() then starts an if statement iterating through nearby enemies to determine the closest to hit with chain lightning, avoiding hitting the same enemy twice.
FindNearestEnemy() is how Trigger() finds the nearest enemy, this is what iterates though nearby enemies with a foreach loop, returning the nearest enemy.
When chain lightning does occur, we will also call the function SpawnArc(), which will give a visual the lightning actually connecting.
- This visualization makes use of a jittered LineRenderer component and utilizes a unique material
