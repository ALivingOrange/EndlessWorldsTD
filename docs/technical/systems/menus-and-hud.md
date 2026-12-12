# Menus & HUD
[↑Index](../../index.md) | [Design](../../design/ui-ux.md)

**Related:** [Game Manager](game-manager.md) · [Inventory](inventory.md) · [Crafting](crafting.md) · [Tower Construction](tower-construction.md) · [Input](input.md)

**Source:** `Assets/Scripts/Menus/` · `Assets/Scripts/Game Over/` · `Assets/Scripts/Crafting/GameMenuController.cs` · `Assets/Prefabs/UI Prefabs/`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- Canvas setup (scaler reference resolution, sorting, EventSystem)
- `MainMenuController`: `playGame`, `quitGame`
- `GameMenuController`: inventory / crafting toggles, pause ownership, dark overlay, HUD hide
- `PauseMenuUI`: pause input; defers to inventory / crafting; buttons → GameManager
- `GameOverController` / `GameOverUI`: state listener; score text cloned from title; retry / main menu
- HUD: `ResourceUI`
- Runtime-built UI: base-placement banner, crafting footer, score line
- UI prefabs; fonts and materials (`UIFont SDF`)
- Menu / pause interaction matrix
