# Economy
[↑Index](../../index.md) | [Technical](../../technical/systems/inventory.md)

**Related:** [Resources](../content/resources.md) · [Crafting](crafting.md) · [Resource Nodes & Extractors](resource-extractors.md) · [Balance & Pacing](balance.md)


## Overview
Endless Worlds TD uses a resource-based economy that connects enemy combat, resource collection, extractors, crafting, and tower construction.

Players must decide how to spend their available materials between constructing new defensive towers, crafting stronger components, and purchasing resource extractors.

## Economy Goals
The economy encourages strategic resource management throughout gameplay.

Players must balance:
- Investing resources in immediate defenses.
- Crafting different tower Bases, Cores, and Heads.
- Purchasing extractors to increase future resource production.
- Saving materials for more expensive tower components.

These decisions influence how players expand their defenses and respond to increasingly difficult enemies.

## Resources and Tiers
The game currently uses three primary resources:

### Wood
Wood is a basic crafting material used for introductory tower components and purchasing resource extractors.

### Ore
Ore is used to craft upgraded tower components, allowing players to strengthen their defenses.

### Crystals
Crystals are used for elemental tower components and specialized crafting options.

Resource quantities are stored in the player's inventory and displayed through the resource HUD.

## Resource Income

### Enemy Drops
Players earn resources by defeating enemies.

Different enemy types provide different materials. For example:
- Basic Bandits provide Wood.
- Beefy enemies and Bosses provide Ore.
- Riders and Sharks provide Crystals.

Resources are automatically awarded when enemies are defeated, with a pickup animation providing visual feedback.

Specific enemy resource drops are documented in the Enemies section.

### Resource Extractors
Players can purchase resource extractors using collected materials.

Extractors generate additional resources over time, providing an alternative source of income beyond defeating enemies.

Different extractor types produce different materials, allowing players to invest in the resources they need for future crafting.

### Starter Tower Parts
Players begin with five components of each tower part category, allowing them to construct initial defenses before crafting additional components.

### Boss Rewards
Defeating bosses can reward special tower components, including the Roulette Head.

These rewards provide additional customization options beyond standard crafting.

## Crafting and Resource Spending
Resources are primarily spent on crafting tower components and purchasing resource extractors.

Tower components are divided into three categories:

1. Bases
2. Cores
3. Heads

Each component has its own crafting requirements.

The Crafting Menu displays available components, required resources, and owned quantities. Crafting also uses a timed process to produce components.

Once crafted, tower parts are stored in the Tower Part Inventory.

## Tower Construction Costs
Players construct towers by selecting one Base, one Core, and one Head from their inventory.

Tower parts are consumed only after the player confirms the completed tower's orientation.

If construction is canceled, unfinished components are removed from the map without being deducted from inventory.

When a completed tower is destroyed, its installed components are lost.

## Economy Flow

```mermaid
flowchart TD
    A[Defeat Enemies] --> D[Resource Inventory]
    B[Resource Extractors] --> D
    D --> E[Craft Tower Parts]
    D --> F[Purchase Extractors]
    F --> B
    E --> G[Tower Part Inventory]
    H[Starter Parts and Boss Rewards] --> G
    G --> I[Construct Defensive Towers]
    I --> J[Defend Against Enemies]
    J --> A
```

The economy creates a continuous gameplay loop where defeating enemies and operating extractors provides materials for crafting and expanding the player's defenses.

## Economy Balance
The game's economy can be adjusted through several factors:

- Resource quantities awarded by enemies.
- Resource production rates of extractors.
- Crafting costs for tower components.
- Extractor purchase costs.
- Availability of stronger or specialized components.
- Difficulty and frequency of enemy waves.

These factors influence how quickly players can expand their defenses and access more powerful towers.

Additional balancing considerations are documented in [Balance & Pacing](balance.md).

## Technical Implementation
The economy uses Unity C# scripts and ScriptableObjects to manage materials, crafting requirements, and tower part inventories.

Important scripts include:

- `Resource.cs` - Defines resource types using ScriptableObjects.
- `ResourceInventory.cs` - Tracks collected resources and handles resource spending.
- `TowerPartData.cs` - Stores tower component information and crafting requirements.
- `TowerPartInventory.cs` - Tracks owned Bases, Cores, and Heads.
- `TowerCraftingUI.cs` - Displays crafting options and progress.
- `TowerPlacementUI.cs` - Handles tower selection and component deductions.

Resource collection, extractors, crafting, and tower construction work together to support the player's progression through the game.