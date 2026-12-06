# Resource Nodes & Extractors
[↑Index](../../index.md) | [Design](../../design/systems/resource-extractors.md)

**Related:** [Map Generation](map-generation.md) · [Inventory](inventory.md) · [Health & Damage](health-and-damage.md)

**Source:** `Assets/Scripts/ResourceExtractors/`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- Node spawning: `ExtractorManager.SpawnNode` at world-gen resource points (wood vs ore)
- `ClickBehavior`: polls the mouse in `Update` (`OnMouseDown` doesn't fire with the new Input System)
- `ExtractorManager`: static `Popup`, `Appear`, prompt + cost text, `CostFor` by node name, all-or-nothing `TrySpend`, Yes → swap node for extractor, No → hide
- `RescourceGeneration`: `Repetition` coroutine adds resource every `rate`; `IEnemyTarget` / `IHealthSource`; hit flash; at 0 HP swaps back to a node
- Prefabs: Ore/Wood Node, Ore/Wood Extractor
- Draft fixes: `ExtractorPopupManager` is now `ExtractorManager`; `OnMouseDown` no longer used

---

## Existing draft

> Written before this outline. Fold it into the sections above during the write-up pass, then delete this section.

Resource Nodes are meant to be generated on the map and be a passive source of income. Resource Extractors are the structures that are placed onto these nodes that produce materials. When you click a Node, you get a prompt to build and extractor with yes or no
If you press yes, an Extractor is made which periodically generates the resource. If you press no, the prompt vanishes and nothing happens.

Made up of three scripts: ClickBehavior, ExtractorPopupManager, ResourceGeneration

ClickBehavior is attached to the Nodes. It utilizes Unity’s built-in OnMouseDown to fire a function from the ExtractorPopupManager script to make the prompt appear.

ExtractorPopupManager is the primary manager that manages the creation of Extractors. It manages the appearance of the prompt, as well as what happens when you click each button. It is attached to the game canvas.

ResourceGeneration is attached to the Extractors. It utilizes a Coroutine to make the loop that causes the amount of resources to increment when they are gained.
