# Crafting
[↑Index](../../index.md) | [Design](../../design/systems/crafting.md)

**Related:** [Inventory](inventory.md) · [Towers](../content/towers.md) · [Menus & HUD](menus-and-hud.md)

**Source:** `Assets/Scripts/Crafting/`

- `TowerCraftingUI`: builds cards from `availableBases` / `Cores` / `Heads`; footer note; dependency wiring
- `TowerPartEntryUI`: `PartType`, `CRAFT_TIME` (5 s), cost text, `getRequiredResources` (merges duplicate costs), affordability, button refresh on inventory change, `startCrafting`, `craftRoutine` (scaled time → pauses)
- `craftingRunner`: why coroutines run on an always-active object
- `PartDetailsUI` stat formatting; `CraftingTabs`; `ResourceCost`
- Adding a part to the crafting menu
