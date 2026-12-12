# Scenes
[↑Index](../index.md)

**Related:** [Getting Started](getting-started.md) · [Testing](testing.md) · [Architecture](architecture.md)

**Source:** `Assets/Scenes/`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- `MainMenuScene`: canvas, `MainMenuController`, Controls and Credits panels
- `Play`: hierarchy walkthrough: GridMap + WorldGeneration + WorldRenderer, EnemySpawner, PlayerBase, BasePlacement, TowerPlacement/UI + TowerFactory, ExtractorManager, StarterParts, canvases and menus, camera (panner + zoom)
- Key inspector wiring in `Play` (which component references which)
- Test scenes and what each exercises: CraftingTestScene, EnemyAITestWorld, InventoryTestScene, PlacementTestScene, ResourceExtractorTest, SoundEffectTester, WorldRenderingTest, testing/GameManagerTest
- Leftover: SampleScene
- Scene templates (`Settings/Lit2DSceneTemplate`, `URP2DSceneTemplate`)
- Persistent objects (GameManager) and scene-load flow
