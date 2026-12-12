# World Rendering
[↑Index](../../index.md) | [Design](../../design/art-direction.md)

**Related:** [Map Generation](map-generation.md) · [Camera](camera.md)

**Source:** `Assets/Scripts/World Generation/WorldRenderer.cs` · `Assets/Scripts/World Generation/WorldVisualizer.cs`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- `WorldRenderer`: draws on `Generated`; one `Texture2D` at 16 samples per unit
- Terrain choice per pixel with noisy boundaries (`boundaryVariation`, `boundaryNoiseScale`)
- Per-terrain detail via `hash01`; sprite creation; cleanup on regenerate/destroy
- `WorldVisualizer`: gizmo-only debug view
- Sorting orders (terrain, spawn arrows 4, enemies 5, health bars 20)
- Performance: texture size (160 × 100 × 16² ≈ 2560 × 1600)
- Extending colors and details
