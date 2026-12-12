# Resources
[↑Index](../../index.md) | [Design](../../design/content/resources.md)

**Related:** [Inventory](../systems/inventory.md) · [Resource Nodes & Extractors](../systems/resource-extractors.md) · [Enemy Data](enemy-data.md)

**Source:** `Assets/Scripts/Inventory/Resource.cs` · `Assets/ResourceData/` · `Assets/Sprites/Resource/`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- `Resource` ScriptableObject (displayName, icon); create menu
- Assets: Wood, Ore, Crystals
- Referenced by: `EnemyData.itemDrop`, `ResourceCost`, `RescourceGeneration.type`, `ExtractorManager` costs
- Identity = asset reference (dictionary key)
- Adding a new resource (asset, icon, UI listing)
