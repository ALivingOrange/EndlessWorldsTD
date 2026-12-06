# Tower Construction
[↑Index](../../index.md) | [Design](../../design/systems/tower-construction.md)

**Related:** [Towers](../content/towers.md) · [Inventory](inventory.md) · [Input](input.md) · [Map Generation](map-generation.md)

**Source:** `Assets/Scripts/Tower Placement/` · `Assets/Scripts/Towers/TowerFactory.cs`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- `TowerPlacement`: mouse → `WorldGeneration.GetTileAt`; `canPlaceTower`; occupied set; `confirmPlacement` (freed on `Died`); `markOccupied` (base tile); `cancelPlacement`
- `TowerPlacementUI` state machine: Base → Core → Head → orienting (Mermaid diagram)
  - Wheel population from `TowerPartInventory`; `selectPart`; `placeTower`; orientation in `Update`; `confirmOrientation` spends parts
  - Cancel paths: input action, outside-wheel click, other menu open; opening-click frame guards
- Wheel placement near tile (screen clamping); `TowerWheelLayout` radial layout
- `PartSelectionEntryUI` hover tooltip (static callbacks)
- `TowerRangePreview`: LineRenderer circle / cone
- `TowerFactory` orientation API (Begin / Rotate / Confirm)
- Construction audio
- Input arbitration with `BasePlacement.BlocksInput` and UI hit tests
