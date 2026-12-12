# Game Manager
[↑Index](../../index.md) | [Design](../../design/systems/game-over-scoring.md)

**Related:** [Architecture](../architecture.md) · [Events & Registries](../events-and-registries.md) · [Audio](audio.md) · [Inventory](inventory.md) · [Menus & HUD](menus-and-hud.md)

**Source:** `Assets/Scripts/GameManager.cs`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- Bootstrapping: created via `RuntimeInitializeOnLoadMethod`; requires `ResourceInventory` + `MusicPlayer`; `DontDestroyOnLoad`
- `GameState` enum and transition diagram
- Scene API: `StartGame`, `RestartGame`, `LoadMainMenu`
- `PauseGame` / `ResumeGame` and `Time.timeScale`
- Base health → `EndGame` → `DelayedGameOver` (3 s); cancelled on scene change
- Score: `Kills` / `BossKills` via `EnemyHealth.OnEnemyKilled`; `ResetScore`
- Owned services: `resInventory`, `Music`; inventory reset between runs
- Test hooks: `TestEnterPlayState`, `GameManagerTester`
- Draft fixes: header was missing; update diagram (score, music)

---

## Existing draft

> Written before this outline. Fold it into the sections above during the write-up pass, then delete this section.

`GameManager` is the persistent coordinator for the game's global state. It is implemented using 
`GameManager.cs` and is made available for other systems to use with `GameManager.Instance`.


## Responsibilities

The Game Manager:
- maintains and tracks current `GameState`;
- persists between scene changes;
- owns the shared `ResourceInventory`;
- loads the main menu and gameplay scenes;
- pauses and resumes gameplay;
- receives base health updates and switches to `GameOver` state when base health reaches zero.


## Creation and Persistence

The game manager is automatically created before the first scene loads. 
The `ResourceInventory` component is then added to the same GameObject.
In the `Awake` method, it assigns the singleton instance, destroys duplicate managers, and calls
`DontDestroyOnLoad` so that the same manager and inventory are available across scenes.

```mermaid
flowchart LR
    A[Before first scene] 
    A --> B[Create GameManager]
    B --> C[Attach ResourceInventory]
    C --> D[Set Instance]
    D --> E[DontDestroyOnLoad]
    E --> F[Reuse across scenes]
```

## Game States

The initial state is set to `MainMenu` in `Start`.

| State | Purpose |
|---|---|
| `MainMenu` | Main-menu state. |
| `Loading` | A gameplay scene is being requested. |
| `Play` | Gameplay is active. |
| `Paused` | Gameplay is stopped with `Time.timeScale = 0`. |
| `GameOver` | Gameplay has ended. |

All state changes use the private `ChangeState` method. When the state changes, 
`OnGameStateChanged` is invoked so other systems can react.

```mermaid
flowchart TD
    A[MainMenu] -->|StartGame| B[Play]
    B -->|PauseGame| C[Paused]
    C -->|ResumeGame| B
    B -->|Base health <= 0| D[GameOver]
    D -->|after 3 seconds| E[Time.timeScale = 0]
```
`DelayedGameOver` was added so gameplay doesn't end so abruptly and helps make the end
of a run more smooth


`StartGame` and `RestartGame` load the `Play` scene. `LoadMainMenu` loads the `MainMenuScene`. 
The code will briefly assign the loading state before changing to `Play`; however, 
no actual loading screen has been implemented.

## Pause and Game Over

`PauseGame` only works from `Play`, changes the state to `Paused`, and sets the time scale to zero.
`ResumeGame` only works from `Paused`, restores the time scale to one and returns to `Play`.

`PlayerBase.TakeDamage` reports its current health through the `HandleBaseHealthChanged` method. 
If the health is zero or lower while the manager is in `Play`, the manager calls `EndGame`. The 
`EndGame` method changes the state over to `GameOver`, then freezes time after a short delay.

`GameOverController` and `GameOverUI` listen for `OnGameStateChanged` and then display the
Game Over interface when the state becomes `GameOver`.

## Shared Inventory
The manager exposes its attached inventory through `resInventory`. Other systems would then use 
this shared inventory directly as shown:

```mermaid
flowchart LR
    A[TowerCraftingUI] -->|Spend resources| B[GameManager]
    C[ResourceUI] -->|Read inventory| B
    D[PlayerBase] -->|Report health| B
    B -->|State event| E[Game-over UI]
```

`ResourceInventory` stores the resource quantities as well as supporting adding, reading, spending, 
and notifying listeners when the quantities change. The inventory persists with the game manager 
across scenes.

## Testing

`GameManagerTester` is used to test state changes, inventory operations, and scene transitions.
It uses these specific keys for testing scene transitions:
- `P` for pause.
- `R` for resume.
- `G` for game over.
- `T` for entering `Play`.
- `F` for switching scenes.
