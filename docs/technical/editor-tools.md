# Editor Tools & Debugging
[↑Index](../index.md)

**Related:** [Coding Conventions](conventions.md) · [Testing](testing.md) · [Map Generation](systems/map-generation.md)

**Source:** `Assets/Editor/ScriptStylePostProcessor.cs`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- `ScriptStylePostProcessor`: inserts the header template on script creation; also wipes `.cs` files written outside Unity on first import (workaround)
- Gizmos: `WorldVisualizer` terrain view, `GridMap` AI-grid overlay
- Inspector test toggles: `TowerFactory` test tower, world seed / `randomSeed`
- `CreateAssetMenu` entries (enemy, tower parts, resource, world settings)
- Scene templates and `PixelSprites` preset
