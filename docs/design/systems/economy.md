# Economy
[↑Index](../../index.md) | [Technical](../../technical/systems/inventory.md)

**Related:** [Resources](../content/resources.md) · [Crafting](crafting.md) · [Resource Nodes & Extractors](resource-extractors.md) · [Balance & Pacing](balance.md)

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

### Goals
- What decisions the economy should create

### Resources & tiers
- Wood: basic parts + all extractors; Ore: upgrades; Crystals: elemental parts

### Income sources
- Enemy item drops (per-enemy table in [Enemies](../content/enemies.md))
- Boss part drop (Roulette Head)
- Extractors (rate per type)
- Starter parts (5 each)

### Sinks
- Crafting parts; building extractors
- Parts consumed on tower placement; all parts lost when a tower dies

### Flow diagram
- Sources → inventory → sinks (Mermaid)

### Balance levers
- See [Balance & Pacing](balance.md)

### Corrections needed in the draft below
- "Iron" → Crystals
- Drops now play a pickup animation (still auto-collected)
- Add extractors as an income source

---

## Existing draft

> Written before this outline. Fold it into the sections above during the write-up pass, then delete this section.

### Overview
Endless Worlds TD uses a resource-based economy where players collect materials and use them to craft defensive tower components. The economy encourages players to manage available resources and decide which towers to construct.

### Resources
The resource system supports multiple material types, including:

- Wood
- Ore
- Iron

Resources are stored in the player's inventory and displayed through the resource HUD.

Each resource type is represented using a ScriptableObject, allowing resource information to be configured in Unity.

### Resource Collection
Players earn resources by defeating enemies. When an enemy is killed, resources are automatically added to the player's inventory without requiring manual collection.

Collected resources can be used to craft tower Bases, Cores, and Heads. The resource HUD updates to display the player's current resource quantities.

### Crafting System
Players use collected resources to craft tower parts.

Tower components are divided into three categories:

1. Bases
2. Cores
3. Heads

Each component has its own resource requirements, allowing different parts to have different crafting costs.

The Crafting Menu displays the available components and their associated costs.

Crafting uses a timed process, providing visual feedback while a component is being produced.

### Tower Part Inventory
Crafted components are stored separately from raw resources.

The Tower Part Inventory tracks how many Bases, Cores, and Heads the player owns.

Players can view their available components in the Inventory menu and select them during tower placement.

### Resource Spending
Resources are spent when crafting tower components.

When constructing a tower, players select a Base, Core, and Head from their owned components.

The selected tower parts are deducted from inventory only after the player confirms the completed tower's orientation.

Canceling unfinished construction removes the partially built tower without consuming its components.

### Economy and Player Decisions
The economy creates decisions about how players allocate their resources.

Players must consider:
- Which tower components to craft.
- Whether they have enough materials for a component.
- Which available components to combine.
- When to save resources for future construction.

This connects resource collection, crafting, and defensive tower placement into a single gameplay system.

### Technical Implementation
The economy is implemented through Unity C# scripts and ScriptableObjects.

Important systems include:

- `Resource.cs` - Defines resource types.
- `ResourceInventory.cs` - Tracks resource quantities and handles spending.
- `TowerPartData.cs` - Stores tower part information and crafting requirements.
- `TowerPartInventory.cs` - Tracks owned tower components.
- `TowerCraftingUI.cs` - Displays crafting options and progress.
- `TowerPlacementUI.cs` - Handles tower part selection and inventory deductions.

The resource and tower part inventories support the crafting and construction systems throughout gameplay.
