# Resource Nodes & Extractors
[↑Index](../../index.md) | [Technical](../../technical/systems/resource-extractors.md)

**Related:** [Economy](economy.md) · [Resources](../content/resources.md) · [Map Generation](map-generation.md)

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

Nodes are created during world generation, with the number appearing within the map being reliant on the number entered into the setting within Unity.

Once a node is clicked, it will give the user a popup prompt listing the cost of building an extractor on the node; if the user presses yes, an extractor is made; if not, the popup is dismissed.

The costs vary between types of extractor, but the ones implemented all cost wood currently so as not to cause a deadlock at the start of the game.

The extractors output the resource at an interval which is hard coded individually into each extractor, with the extractors having different rates of generation.

Extractors are targetable by enemies and have  25 HP. When destroyed, an extractor reverts back to an untapped node and can be rebuilt in the way a new extractor is normally made.

The role of extractors within the game is to provide a source of passive income, with the cost of which is an extra burden on the player to defend.

Crystals are the only resource type in the game that currently has no node. This is intentional so as to make their only source eliminating special enemies.
