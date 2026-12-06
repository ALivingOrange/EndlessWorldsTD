# Towers
[↑Index](../../index.md) | [Technical](../../technical/content/towers.md)

**Related:** [Combat](../systems/combat.md) · [Tower Construction](../systems/tower-construction.md) · [Crafting](../systems/crafting.md)

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- Modular concept: role of Base, Core, Head
- Combination space: 3 × 6 × 6 = 108 towers
- Archetypes and notable combos
- Lifecycle: craft → place → orient → fight → die (parts lost)
- Naming and iconography
- Catalogues: [Tower Bases](tower-bases.md), [Tower Cores](tower-cores.md), [Tower Heads](tower-heads.md)
- Move placement and combat material from the draft into [Tower Construction](../systems/tower-construction.md) and [Combat](../systems/combat.md)

---

## Existing draft

> Written before this outline. Fold it into the sections above during the write-up pass, then delete this section.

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

The projectiles our towers could receive also can be divided into four categories:
- Single Shot: This is the basic projectile, it simply flies towards an enemy, deals damage to it, and it gets destroyed. Very simple projectile, makes 0 use of the area of effect stat.
- Piercing Shot: Just like the single shot, it'll mainly fly towards an enemy, but where it differs is that it can go through enemies and attack others in its path.
               The max amount of enemies it can pierce is determined by the tower's area of effect stat.
- Contact AOE: This projectile's damage comes in two stages: Contact damage similar to a single shot, then an "explosion" of sorts damaging surrounding enemies.
               The radius of the explosion is determined by the tower's area of effect stat, and it's damage is determined by the tower's damage stat
- Immediate AOE: This is the most unique of our projectile types. It essentially sends out a shockwave stemming from the center of the tower, out to the max radius where it will start to dissipate.
               The max radius of the shockwave is determined by the area of effect stat. Towers with this projectile type are exempt from having FOV, as its attack range is its vision.

When you're on the map, you are able to click on most terrain (avoid water/rocky areas) to begin the tower creating process. 
Upon clicking, you'd begin by being presented with a wheel of parts, letting you pick from any that you have in your inventory. There are three total wheels, one for your base, one for your cores, and one for your heads, each one showing a "preview" of each part as you place them down. 
After placing the head, you get presented with a visual of the tower's range, and you can control the orientation it will have by moving your cursor around the tower, locking the position in place by clicking. Once you click, the tower's orientation is locked, and now you have a functional tower. 
- I (Greg Valdiviez) was not in charge of creating tower placement, merely just getting the towers to function. There should be more information about this topic within one of these documents.

Once the tower is placed, it will target the nearest enemy within its line of sight at the earliest possible frame. After this the tower rotates its head to face the tower and start firing at it. Once a tower locks on to an enemy, the tower continues to fire at it until the enemy gets eliminated. Once the enemy is dispatched, the tower will target the next closest enemy, but if there aren't any within its field of vision, it will rotate its head back to the orientation you placed it with.
- Projectiles (not including single shot) function to check to make sure they aren't attacking the same enemy multiple times with their shots.
  Upon hitting an enemy, the projectile registers them as "hit" preventing damage from stacking over multiple frames.
  Elemental damage effects are also affected this way. Once an enemy gains a status effect, the tower isn't going to stack those effects continuously.
  Once an enemy gets “burn” or “freeze”, it doesn't gain it again until after it wears off.

Enemies also have the ability to attack towers. Upon being attacked, the tower bases' health decreases by however much damage the enemy can deal. Once an enemy gets a tower's HP to 0, it is promptly destroyed. You cannot retrieve the core or the head used for the tower either, so once the base is destroyed the other parts go with it.
