# Inventory
[↑Index](../../index.md) | [Design](../../design/systems/economy.md)

**Related:** [Crafting](crafting.md) · [Menus & HUD](menus-and-hud.md) · [Game Manager](game-manager.md) · [Resources](../content/resources.md)

**Source:** `Assets/Scripts/Inventory/`

- `ResourceInventory`: add / get / spend / getAll / clear, `onInventoryChanged`; lives on GameManager
- `Resource` ScriptableObject
- `TowerPartInventory`: per-type dictionaries, `addPart` dispatch, spend / count / getAll, singleton, event
- `StarterParts`
- `ResourcePickupFX`: `Add` / `AddPart` / `Play`; hop-then-fly animation to viewport (0.04, 0.96)
- UI: `ResourceUI` (HUD + cards), `ResourceEntryUI`, `TowerPartInventoryUI` / `EntryUI`, `InventoryTabs`, `InventoryToggle` (legacy)
- Persistence across scenes; reset on restart
- `InventoryTest`
