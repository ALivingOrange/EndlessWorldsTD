# Input
[↑Index](../../index.md) | [Design](../../design/controls.md)

**Related:** [Camera](camera.md) · [Tower Construction](tower-construction.md) · [Menus & HUD](menus-and-hud.md)

**Source:** `Assets/Settings/InputSystem_Actions.inputactions` · `Assets/Settings/ZoomInput.cs`

- Input System package and Active Input Handling setting
- Patterns in use: serialized `InputAction` fields (menus, placement cancel), generated wrapper (`ZoomInput`), direct `Mouse.current` polling (placement, nodes, camera)
- Default bindings table with owning component
- `InputSystem_Actions.inputactions`: unused default template?
- Arbitration: `BasePlacement.BlocksInput`, pointer-over-UI checks, open-menu checks, `timeScale` 0
- Rebinding (Inspector only today)
