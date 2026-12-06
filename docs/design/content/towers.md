# Towers
[↑Index](../../index.md) | [Technical](../../technical/content/towers.md)

**Related:** [Combat](../systems/combat.md) · [Tower Construction](../systems/tower-construction.md) · [Crafting](../systems/crafting.md)

## Documentation

Towers are the main way to defend yourself from the onslaught of enemies. You can create a tower with three "Tower Parts".
- Tower Base: As the name implies this is the foundation of our tower. This is the part that determines a tower's health amount, attack range, and field of vision. It also can affect Turn speed multiplicatively.
- Tower Head: This is how the tower damages the enemies. This part as a multitude of functions and data, including:
-             The type of projectile the tower fires, the number of projectiles fired per shot, and the number of shots per burst. 
              The base attack stats for damage amount, fire interval (time between shots), and area of effect.
              How quickly a tower can turn to target an enemy.
              And it has some special properties for random projectile count and spread angle when the number of projectiles is more than 1.
- Tower Core: This acts as the modifier of the tower. In essence, it takes the base stats from the head and multiplicatively increases/decreases them based on the core's modifier stats.
-             In some special cases, the core will add a status effect to the tower's projectile. This can include:
              Fire/Burn - If a projectile has the "fire" damage type, any hit enemies will get the "burn" status effect, which damages them over time for a set amount of time.
              Ice/Freeze - If a projectile has the "ice" damage type, any hit enemies will get the "freeze" status effect, holding the enemy in place for a set amount of time.
              Lightning - If a projectile has the "lightning" damage type, any it enemy will emit "chain lightning", which will damage up to the nearest 2 enemies with half the shot's damage (1 -> 0.5)
Now, when I say we can create towers, I mean that you can mix and match any of the parts together. In total we have 3 bases, 6 heads, and 6 cores, totaling to 108 total tower combinations.
- The majority of tower combinations would default to "slow firing but high damaging" or "rapid fire but low damage", however the addition of elemental damage types allow for new archetypes like support towers (with freeze) or mass crowd control (with fire or lightning).

The average tower's life cycle might look something like this:
- crafting the tower by choosing any base, core, and head you'd want to use
- successfully crafting the tower and setting up its default orientation
- having the tower thrown into battle, defending the player base
- when it has too much damage dealt to it, the tower will be destroyed, with all the tower parts not being retrievable 


The projectiles our towers could receive also can be divided into four categories:
- Single Shot: This is the basic projectile, it simply flies towards an enemy, deals damage to it, and it gets destroyed. Very simple projectile, makes 0 use of the area of effect stat.
- Piercing Shot: Just like the single shot, it'll mainly fly towards an enemy, but where it differs is that it can go through enemies and attack others in its path.
               The max amount of enemies it can pierce is determined by the tower's area of effect stat.
- Contact AOE: This projectile's damage comes in two stages: Contact damage similar to a single shot, then an "explosion" of sorts damaging surrounding enemies.
               The radius of the explosion is determined by the tower's area of effect stat, and it's damage is determined by the tower's damage stat
- Immediate AOE: This is the most unique of our projectile types. It essentially sends out a shockwave stemming from the center of the tower, out to the max radius where it will start to dissipate.
               The max radius of the shockwave is determined by the area of effect stat. Towers with this projectile type are exempt from having FOV, as its attack range is its vision.
