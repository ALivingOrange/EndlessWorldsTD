# Resources
[↑Index](../../index.md) | [Design](../../design/content/resources.md)

**Related:** [Inventory](../systems/inventory.md) · [Resource Nodes & Extractors](../systems/resource-extractors.md) · [Enemy Data](enemy-data.md)

**Source:** `Assets/Scripts/Inventory/Resource.cs` · `Assets/ResourceData/` · `Assets/Sprites/Resource/`

- `Resource` ScriptableObject (displayName, icon); create menu
- Assets: Wood, Ore, Crystals
- Referenced by: `EnemyData.itemDrop`, `ResourceCost`, `RescourceGeneration.type`, `ExtractorManager` costs
- Identity = asset reference (dictionary key)
- Adding a new resource (asset, icon, UI listing)
