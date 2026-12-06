# Known Issues & Tech Debt
[↑Index](../index.md)

**Related:** [Testing](testing.md) · [Coding Conventions](conventions.md) · [Project Structure](project-structure.md) · [Roadmap](../roadmap.md)

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

### Naming
- File/class mismatches: `CameraZoomer.cs` → `CameraZoom`, `UIClickSounds.cs` → `UIButtonSound`, `ResourceGeneration.cs` → `RescourceGeneration` (typo)
- Inconsistent `CreateAssetMenu` paths ("EndlessWorldsTD …" vs "Scriptable Objects/…")
- Mixed method casing conventions

### Data
- `SharkBandit.asset` has an empty `name` (flow fields are cached by enemy name)
- `H_Flower_Data` display name has a trailing space

### Unfilled headers
- `GameManagerTester.cs` (author, purpose), `UIClickSounds.cs` (purpose)

### Duplicates / legacy
- Sprites duplicated in `Assets/Sprites/` root and `Assets/Sprites/Tower Parts/`
- `ResourceEntry` / `TowerPartEntry` prefabs in both `Prefabs/` and `Prefabs/UI Prefabs/`
- `InventoryToggle` overlaps `GameMenuController`; `WorldVisualizer` vs `WorldRenderer`; `WorldGenerationRunner` vs `GridMap.Start` generation
- Unused or leftover: `Zombie` / `Moving Zombie` prefabs, `SampleScene`, `InputSystem_Actions` template, `DebugOrbitMovement`
- Multiple world-settings assets (`DefaultWorldgen`, `DefaultWorldSettings`, `TerrainDistributionTestSettings`)
- `ZoomInput.cs` (generated) lives in `Settings/`

### Behavior
- Camera pan bounds hard-coded (160 × 100) instead of read from world size
- Right mouse both pans and cancels construction
- Static state across scene reloads (`BasePlacement`, registries)

### Docs
- Stale facts in older drafts (Iron, `ExtractorPopupManager`, `OnMouseDown`, `MapGenerator` / `WorldGenSpecs`)

### Testing
- No automated tests
