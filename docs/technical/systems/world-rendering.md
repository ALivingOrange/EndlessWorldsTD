# World Rendering

[↑Index](../../index.md) | [Design](../../design/art-direction.md)

**Related:** [Map Generation](map-generation.md) · [Camera](camera.md)

**Source:** `Assets/Scripts/World Generation/WorldRenderer.cs` · `Assets/Scripts/World Generation/WorldVisualizer.cs`

**Status:** Draft

## Overview

The world rendering system is responsible for displaying the generated game world in Unity. `WorldRenderer` takes the terrain data produced by the world generation system and turns it into a visual representation using a generated texture and sprite.

The renderer gives each terrain type its own appearance while keeping the world from looking like a rigid tile grid. It handles the visual presentation of the environment, while the underlying grid and tile data continue to control gameplay.

## Responsibilities

The rendering system displays the generated world, gives terrain types distinct appearances, creates irregular terrain boundaries, and adds visual details to make the environment look more natural. It also handles the creation and cleanup of the generated texture and sprite.

## Terrain Rendering

`WorldRenderer` listens for the `Generated` event and draws the map once the world generation system has finished preparing the terrain data.

The renderer creates a `Texture2D` using the generated map data. Each pixel represents a terrain sample, and the texture is converted into a sprite for display in the Unity scene. The texture uses 16 samples per world unit, with Point filtering to preserve the intended pixel-art appearance.

To avoid making the terrain look like separate square tiles, the renderer uses noise to vary the positions where terrain types are sampled. This creates more irregular boundaries while keeping the underlying grid intact for gameplay.

## Terrain Appearance

The renderer uses separate colors and visual details for each terrain type. These details help distinguish different areas of the map and make the environment look less repetitive.

| Terrain | Appearance |
|---|---|
| Normal | Green terrain with grass details. |
| Rough | Brown terrain with stepped dirt and stone details. |
| Water | Blue terrain with reflections and ripples. |
| Cliff | Gray terrain with highlights and darker edges. |

Additional details are generated using a `hash01` function. This provides repeatable variation in the placement of terrain details, so their appearance remains consistent rather than changing randomly every time the map is drawn.

## Terrain Boundaries and Settings

Terrain boundaries use Perlin noise to adjust where terrain samples are taken. This creates more irregular transitions between terrain types without changing the underlying gameplay grid.

Two settings control this behavior. `boundaryVariation` determines how much the sample positions are shifted, while `boundaryNoiseScale` controls the scale of the noise used for these adjustments.

Terrain colors and other rendering settings can be adjusted through the Unity Inspector, allowing the appearance of the world to be changed without modifying the underlying terrain data.

## Texture Size and Performance

The generated texture uses 16 samples per world unit. For a world measuring 160 by 100 units, this produces a texture approximately 2560 by 1600 pixels.

The texture is created from the generated terrain data and converted into a sprite for display. Because the texture is generated from the map, it is cleaned up when the world is regenerated or when the renderer is destroyed. This prevents old generated textures and sprites from remaining in use.

## World Visualizer

`WorldVisualizer` provides a separate debug view of the generated world using Unity Gizmos. Unlike the main renderer, it is intended for visualization during development rather than normal gameplay rendering.

This allows developers to inspect the generated map and its information in the Unity Editor without changing the actual terrain data or gameplay systems.

## Sorting and Visual Layers

The rendering system uses sorting orders to control how different visual elements appear in relation to one another. Terrain is drawn behind gameplay objects, while other elements use higher sorting orders to remain visible.

The spawn arrows use sorting order 4, enemies use sorting order 5, and health bars use sorting order 20. These values help keep important gameplay elements visible above the terrain and in the correct visual order.

## Data Flow and Connections

`WorldGeneration` provides the generated map and terrain information used by `WorldRenderer`. The renderer responds to the `Generated` event and uses the resulting terrain data to create the visual representation.

The renderer only handles the visual appearance of the terrain. Gameplay systems continue using the original tile data for movement, terrain restrictions, enemy navigation, and tower placement. `WorldVisualizer` provides an additional Gizmo-based view for inspecting the generated world during development.

## Maintaining and Extending the Renderer

Changes to terrain appearance should be handled through the renderer rather than changing the underlying gameplay tile data. This keeps visual adjustments separate from gameplay behavior.

To change the appearance of an existing terrain type, its assigned color and visual details can be adjusted. Additional terrain details can also be added using the existing hash-based approach to keep their placement consistent.

When modifying terrain rendering, the boundary settings, texture resolution, and sorting orders should be considered together. This helps ensure that visual changes do not interfere with the underlying grid or other gameplay elements.
