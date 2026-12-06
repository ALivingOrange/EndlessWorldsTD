# Towers
[↑Index](../../index.md) | [Design: Towers](../../design/content/towers.md) | [Design: Tower Bases](../../design/content/tower-bases.md) | [Design: Tower Cores](../../design/content/tower-cores.md) | [Design: Tower Heads](../../design/content/tower-heads.md)

**Related:** [Projectiles](../systems/projectiles.md) · [Tower Construction](../systems/tower-construction.md) · [Elemental Effects](../systems/elemental-effects.md) · [Crafting](../systems/crafting.md)

**Source:** `Assets/Scripts/Towers/` · `Assets/Tower Data/` · `Assets/Prefabs/Bases/` · `Assets/Prefabs/Cores/` · `Assets/Prefabs/Heads/`

## Documentation
Tower Formation:
Actually constructing the tower takes place in the TowerFactory script.
Upon starting a tower placement, we would call CreateTowerBase() which determines the tower base for the modular tower creation.
- Specifically this instantiates a base gameObject with data, spawn location, and rotation identity, returning this newly formed TowerBaseManager object.

Then we call AttachTowerCore which instantiates the core we plan to use for our modular tower. This function will return true if attachment was a success, and false if there was an error of any kind

Then we call AttachTowerHead which instantiates the head we plan to use for our modular tower. This function also returns true if successful and false if something is amiss.

There are also three unique orientation functions found within TowerFactory:
- BeginTowerOrientation: This function disables tower functions while choosing the head's orientation
- RotateTower: Rotates the tower head toward a specified world position, where we then call SetOrientation() from the tower.attachedHead to immortalize the tower's orientation.
- ConfirmTowerOrientation: Fully confirms the tower's default orientation and reenables tower functions.

Tower Functionality:
There are 7 main scripts all tied together to make a tower functional:
- TowerBaseManager
- TowerCoreManager
- TowerHeadManager
- TowerPartData
- TowerBaseData
- TowerCoreData
- TowerHeadData

The "data" scripts all hold the pertinent information about a tower (effective stats, crafting cost, component icon, part prefat, etc...)
The TowerPartData script is the parent script to the others, where every component specific data inherents data tied to the resource and inventory system; those being displayName, craftingCosts, and partIcon.
- TowerPartData also holds 3 functions to return these data pieces, all titled get(DisplayName/CraftingCosts/PartIcon), where each function returns their determined data.

TowerBaseManager holds all functions for the tower base, including tower base data (unity setup field) and attached cores and heads.
The Start() function, it sets currentHP and currentRange to that of the TowerBaseData "baseData", checks to see if the base already has parts attached, if they do Start() initializes them, and calls the line "InvokeRepeating(nameof(UpdateTarget), 0f, 0.1f);"
- This sets the function UpdateTarget() to repeat every 0.1 seconds, or 10 times a second. 
The tower base requires an attached core and attached head to be able to access the TowerBaseManager functions. The function IsTowerComplete() makes sure the tower has all components before allowing it to function.
- Upon all parts being attached, IsTowerComplete will return true, giving access to UpdateTarget(), if not then the function will return false.
UpdateTarget() helps the base with targeting and tracking enemies. 
If the tower already has a target, it will point the tower head toward the enemy.
If the tower doesn't have a target, we iterate through a foreach loop of every enemy on the game scene. The loop will determine which enemy is the shortest distance away from the tower and make that the new target.
TakeDamage() is how the tower takes damage.
Enemies can decrease the tower's health pool, when the amount taken overtakes the tower's health amount, the tower base, core, and head are all destroyed.

TowerHeadManager holds the functions for the tower head.
Tower heads start with the SetOrientation(), which is where we set what direction the tower will be aiming for the remainder of its lifespan.
Then we actually get to Initialize(), where parentBase is set to the tower's specified base. 
Given the head is on a functional tower, the Update() function will rotate the head towards the current Target enemy, or to it's default orientation if there is no target enemy.
When there is an enemy, the function IsFacingTarget() checks to see if the head is within 5 degrees of facing the enemy. Return true if true and false if false.
- Used to prevent premature firing
The Shoot() function is how the tower shoots at the enemy. It accomodates different factors like multiple projectiles, random projectile count, and elemental damage types (explained later).

TowerCoreManager holds the functions for the tower core. This is where all physical stats are held (damage, fire rate, AOE, shots per burst, damage type)
Cores also start with an Initialize() function, where we check to see if there's also a tower head. If there is, set all TowerCoreManager effective stats to those of the accompanying TowerHeadData multiplied by the TowerCoreData's stat modifiers.
The Update() function for this part checks to see if the tower is able to fire again. If fireCountdown is more than 0f, then we decrease it by time.deltaTime. If fireCountdown is less than 0f, we call FireBurst() and restart the countdown.
FireBurst() is a coroutine in charge of calling the attached head's Shoot() function. Will repeat for the number of shots per burst.

We also have a unique ShockwaveHeadManager, specifically for towers with the immediate AOE projectile type.
This is a child class to TowerHeadManager, so most of the functions and local variables are the same. This version does have it's own Shoot() function though. 
This version of Shoot() will check all enemies within a tower's range (based on AOE stat with this head), and emits a projectile, calling a specialized Initialize() function.

Tower Prefab Anatomy:
- Sockets are found on the Tower Base Prefabs. This Transform acts as the placement point for both the tower core and tower head, allowing them to be placed in the center of the bases no matter where we place them.
- FirePoints are found on the Tower Head Prefabs. This transform is where the tower head will fire the projectile from. Typically found at the tip of the head, the Shoot() function will Instantiate projectiles        using the FirePoint's position as a starting point. Alongside that, it'll rotate with the head, altering it's firing position and angle as it moves.
- PartToRotate can be found on the Tower Head Prefabs as well. This determines what part of the head is supposed to rotate (typically the head sprite is what rotates). This Transform determines everything about a     tower's current rotation, it's the main backbone behind tracking and going back to its default position, it even affects the way the projectile is rotated.

If we wanted to create a new tower part, here's exactly how we would do it:
- We'd make a basic 2D shape (like a square or something) and attach a tower part manager to it (depending on which part you'd make)
- We'd then make the tower data for it (pertaining to the part you specified) and full out all the fields EXCEPT prefab and crafting costs for now.
- If you're making a base, add an empty game object at the center of the sprite to act as the socket. If you're making a head, set an empty game object to the tip of the head to act as the fire point _and_ set the partToRotate to the tower head sprite itself.
- We would then attach that data to the to the part manager component and make this new object a prefab. We would then make this new prefab the specified prefab in the new part's data.
- If you have an external sprite you want to use for the tower, you add it to the part as a child to the original 2D sprite (the square from earlier) and set the old sprite's alpha value to 0. Readjust socket/fire point as needed.
- Lastly, you need to determine how much your part is gonna cost to craft. The "crafting cost" tab in the part data allow you to pick and choose the resource type and amount. 

Projectiles:
BulletPhysics deals with single shot projectile functionality.
When a BulletPhysics projectile is instantiated, we call the Seek() function, which determines the projectile's direction, damage, and damage type.
Start() calls a Destroy(gameObject, time) function, which will automatically destory the projectile after a set amount of time.
Update() repeatedly translates the bullet's transform towards the enemy until...
OnTriggerEnter2D is called, which will damamge the enemy for the projectile's damage stat, and inflicting a status effect if applicable, then promptly being destroyed.

PierceBulletPhysics deals with piercing projectile functionality.
Piercing projectiles also call the Seek() function after instantiation, but it will also incorporate a pierceLimit (the amount of enemies a projectile can pierce before destruction).
- This specific part also deals with facting the projectile towards the target enemy.
Start() and Update() are identical to the BulletPhysics version.
OnTriggerEnter2D() is also similar, however before destruction we check to see if pierceLimit has been reached, if not the projectile continues to fly, if so the projectile is destroyed.
- These projectiles can afflict status effects on multiple enemies because of the piercing, but never the same enemy twice.

ContactAOEPhysics deals with contact AOE projectile functionality.
This also starts with Seek(), but here we also initialize an aoeRadius variable.
Start() and Update() remain unchanged.
With OnTriggerEnter2D though, rather than destroying the projectile immediately, we will call the new Explode() function.
Explode() will create an area around the target enemy that will damage any surrounding enemies as well. We can't damage an enemy with both the collision and the explosion.
- All enemies are affected by status effects if the projectile can cause them.
SpawnExplosionVisual() is called from Explode(), it creates a filled circle representing the projectile's explosion. Giving some visual clarity for where the area of effect is.
- There's also a separate script "ExplosionFade" which will cause the explosion to fade over time.
The projectile is then destroyed after these function calls.

ShockwavePhysics deals with the immediate AOE projectile functionality.
This is a fundamentally different kind of projectile, so it starts with Initialize(). Giving data for maxRadius and an "initialization check" (practically just makes initialized true on function call)
Update() will cause the shockwave's radius to increase until it reaches the maxRadius value. It will damage all enemies in it's path, but the same shockwave can't attack an enemy twice.
- Status effects are inflicted on ALL enemies it hits.
Update() also calls DrawShockwave() which give a visual to the shockwave, again giving visual clarity.
