# World Rendering
[↑Index](../../index.md) | [Design](../../design/art-direction.md)

**Related:** [Map Generation](map-generation.md) · [Camera](camera.md)

**Source:** `Assets/Scripts/World Generation/WorldRenderer.cs` · `Assets/Scripts/World Generation/WorldVisualizer.cs` · `WorldGeneration.cs` · `WorldTiles.cs`

## Overview

The world rendering system is responsible for displaying the generated game world in Unity. `WorldRenderer.cs` takes the terrain data created by the world generation system and turns it into a visual representation using a generated texture and sprite.

It gives each terrain type its own appearance while keeping the world from looking like a rigid tile grid. It handles the visual presentation of the environment, while the underlying tile data continues to control gameplay.

## Responsibilities

The renderer displays the generated world, gives terrain types distinct appearances, creates irregular terrain boundaries, and adds visual details to make the environment look more natural.

## Terrain Rendering

The renderer uses the generated tile data to create a `Texture2D`, which is converted into a sprite and displayed through a `SpriteRenderer`. Each terrain type has its own visual details, including grass, rocks, water effects, and cliff shading.

To avoid making the terrain look like separate square tiles, the renderer uses noise to vary the boundaries between terrain types. This creates more irregular transitions while keeping the underlying grid intact for gameplay.

The texture uses Point filtering to preserve the intended pixel-art appearance. It also uses a Pixels Per Unit setting of 16.

## Terrain Appearance

The renderer uses separate colors for each terrain type, which can be adjusted through the Unity Inspector.

| Terrain | Appearance |
|---|---|
| Normal | Green terrain with grass details. |
| Rough | Brown terrain with stepped dirt and stone details. |
| Water | Blue terrain with reflections and ripples. |
| Cliff | Gray terrain with highlights and darker edges. |

Additional visual details are generated using a repeatable hash function. This gives the terrain variation while keeping detail placement consistent.

## Terrain Boundaries and Settings

Terrain boundaries use Perlin noise to adjust where terrain samples are taken. This creates more irregular borders between terrain types without changing the underlying gameplay grid.

Two Inspector settings control this behavior. `boundaryVariation` determines how much the sample positions are shifted, while `boundaryNoiseScale` controls the scale of the noise used for these adjustments.

Terrain colors and other rendering settings can also be adjusted through the Unity Inspector.

## Data Flow and Connections

`WorldGeneration.cs` provides the generated map and terrain information used by the renderer. `WorldTiles.cs` contains the terrain type and other tile properties needed to determine how each area should look.

`WorldRenderer.cs` listens for the world generation event and draws the map once the data is ready. The renderer only handles the visual appearance of the terrain. Gameplay systems continue using the original tile data for movement, terrain restrictions, and tower placement.

## Maintaining and Extending the Renderer

Changes to terrain appearance should be handled through the renderer rather than changing the underlying gameplay tile data. This keeps visual adjustments separate from gameplay behavior.

When modifying terrain rendering, the existing terrain types, generated texture, and boundary settings should be considered together so that visual changes do not interfere with the grid used by gameplay.

## Implementation Notes

- The renderer draws on the `Generated` event and cleans up its texture and sprite on regenerate/destroy
- Per-terrain detail placement uses `hash01`
- `WorldVisualizer` is a gizmo-only debug view and is not part of the rendered game
- Sorting orders: terrain lowest, spawn arrows 4, enemies 5, health bars 20
- Whole map is one texture (160 × 100 tiles × 16² ≈ 2560 × 1600 px)
