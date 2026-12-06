# Testing
[↑Index](../index.md)

**Related:** [Scenes](scenes.md) · [Editor Tools & Debugging](editor-tools.md) · [Known Issues & Tech Debt](known-issues.md)

**Source:** `Assets/Scenes/testing/` · `Assets/Scripts/Game Over/GameOverTester.cs` · `Assets/Scripts/Inventory/InventoryTest.cs` · `Assets/Scripts/Enemies/DebugOrbitMovement.cs`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- Automated tests: none yet (Unity Test Framework installed but unused)
- Tester scripts and keys: `GameManagerTester` (P pause, R resume, G game over, T play, F switch scene), `GameOverTester` (G), `InventoryTest` (runs on Start), `TowerFactory.spawnTestTower`, `DebugOrbitMovement`
- Test scenes and what each verifies ([Scenes](scenes.md))
- Manual QA checklist: menu → base placement → build → extractor → boss → game over → retry → main menu
- Proposed EditMode tests: FlowField, MinHeap, inventories, world validity checks
- Proposed PlayMode tests: spawn ramp, boss cycle, construction cancel paths
- Debug visualizations ([Editor Tools & Debugging](editor-tools.md))
