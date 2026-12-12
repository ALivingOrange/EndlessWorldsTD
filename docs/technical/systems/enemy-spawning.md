# Enemy Spawning
[↑Index](../../index.md) | [Design](../../design/systems/enemy-spawning.md)

**Related:** [Enemies](enemies.md) · [Pathfinding](pathfinding.md) · [Audio](audio.md) · [Enemy Data](../content/enemy-data.md)

**Source:** `Assets/Scripts/Enemies/EnemySpawner.cs` · `Assets/Scripts/Enemies/SpawnIndicator.cs` · `Assets/Scripts/Enemies/GridMap.cs`

`EnemySpawner` spawns enemies at a growing rate and cap. After enough time, a boss appears. Killing it resets the ramp, adds another spawn point (space permitting), and permanently makes everything harder (faster spawns, higher spawn cap, more enemy health). It also drives music mood.

## Spawn Points (GridMap)

After flow fields are constructed (which itself happens after the player places their base), the first spawn points are placed.

- `FindSpawnCandidates`: edge cells with a non-`None` direction in a walking (non-swimmer) field. No candidates means the base is walled in and placement is rejected.
- `PickSpawn`: first point is random; each later one is the candidate farthest (squared distance) from its nearest existing point, so points spread out. Capped at `maxSpawns`.
- Starts with `startingSpawns`; `AddSpawn` opens one more. Both raise the event `SpawnsChanged`.

## Loop

Does nothing until `gridMap.IsReady` and there's at least one spawn cell. Each `Update`:

1. If the boss was alive and is now destroyed: `ramp = 0`, `tier++`, `gridMap.AddSpawn()`.
2. `ramp += deltaTime`.
3. If no boss and `ramp ≥ bossAt`: spawn `bossData`, play the boss alarm.
4. `UpdateMusic`.
5. Count down `timer`. When it runs out and `EnemyHealth.Active.Count < MaxAlive`, reset it to `Interval` and spawn one `Pick()`.

`ramp` is seconds since the last reset. `tier` is bosses killed.

```
Interval   = baseInterval / (1 + ramp·rampRate) / (1 + tier·ratePerTier)  × bossSlowdown while boss lives
MaxAlive   = baseMaxAlive + ⌊ramp·capPerSecond⌋ + tier·capPerTier
HealthMult = 1 + tier·healthPerTier
```

While the boss lives, normal spawns are `bossSlowdown`× slower (3× in `Play`). The boss counts toward `MaxAlive`. It ignores the timer and cap.

## Pick / Spawn

`SpawnOption` is a `{data, weight, unlockAt}` that exists primarily for inspector editing convenience. `Pick` is a weighted random choice among options with `ramp ≥ unlockAt`. Because `ramp` resets on a boss kill, enemies lock again until they unlock. If nothing is unlocked, nothing spawns.

`Spawn` uses a random spawn cell, flashes its indicator, and instantiates `enemyPrefab` under the World object. It then calls `Initialize` on `EnemyMovement` (map, data), `EnemyAttack`, `EnemyHealth` (data, `HealthMult`), and `EnemyAnimator`, in that order. The animator has to come after health, which sets the static sprite. Flow fields come from `GridMap.GetFlowField`, which computes them lazily when missing, so `GridMap.enemyTypes` can be empty, as it is in `Play`.

## SpawnIndicator

It's an arrow that's rebuilt on every `SpawnsChanged`. Its index matches `SpawnCells` so `Spawn` can flash the right one. It points inward from its edge (diagonally in corners), or at the base if it isn't on an edge (should never happen but non-edge spawns were planned at one point). The sprite is built in code from an ASCII pattern (16 px, point filtering) and shared by all arrows. A child object bobs along the arrow's direction. `Flash` tints and scales it up for 0.35 s (it kinda just looks like throbbing though).

## Music

When there's no `GameManager` or the state is `MainMenu` / `GameOver`, music is skipped. Mood is `Boss` while the boss is alive. Otherwise it's `Intense` if `fill = alive / MaxAlive ≥ intenseOnFill`, or if music is already intense and `fill > intenseOffFill`, and it stays intense for `intenseHold` s after it stops being true. Otherwise `Calm`.

## Tuning Note

The default values in the script have been changed in the `Play` scene, so they don't really indicate what's going on very well.
