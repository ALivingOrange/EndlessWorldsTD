# World Rendering

The world rendering system is responsible for displaying the generated game world in Unity. `WorldRenderer.cs` takes the terrain data created by the world generation system and turns it into a visual representation using a generated texture and sprite. The goal is to make the different terrain types visually distinct while keeping the world from looking like a rigid tile grid.

## Responsibilities

- Display the generated world in the Unity scene.
- Give each terrain type its own visual appearance.
- Create irregular terrain boundaries to make the map look more natural.
- Add small visual details to the terrain to improve its appearance.

## Terrain Rendering

The renderer uses the generated tile data to create a `Texture2D`, which is then converted into a sprite and displayed through a `SpriteRenderer`. Each terrain type has its own visual details, including grass, rocks, water effects, and cliff shading.

To avoid making the terrain look like separate square tiles, the renderer uses noise to vary the boundaries between terrain types. This creates more irregular transitions while keeping the underlying grid intact for gameplay. The texture uses point filtering to preserve the intended pixel-art appearance.

## Terrain Appearance

The renderer uses separate colors for each terrain type, which can be adjusted through the Unity Inspector.

| Terrain | Appearance |
| --- | --- |
| Normal | Green terrain with grass details. |
| Rough | Brown terrain with stepped dirt and stone details. |
| Water | Blue terrain with reflections and ripples. |
| Cliff | Gray terrain with highlights and darker edges. |

Additional details are generated using a repeatable hash function. This gives the terrain some visual variation while keeping the placement consistent.

The texture uses Point filtering to maintain sharp pixel edges rather than smoothing the image. It also uses a Pixels Per Unit setting of 16.

## Terrain Boundaries and Settings

The terrain boundaries use Perlin noise to slightly adjust the positions where terrain samples are taken. This creates more irregular borders between terrain types.

Two Inspector settings control this behavior:

- `boundaryVariation` controls how much the sample positions are shifted.
- `boundaryNoiseScale` controls the scale of the noise used for the boundary adjustments.

## Connections to Other Systems

`WorldGeneration.cs` provides the generated map and terrain information that the renderer uses. `WorldTiles.cs` contains the terrain type and other tile properties needed to determine how each area should look. `WorldRenderer.cs` listens for the world generation event and draws the map once the data is ready.

The renderer only handles the visual appearance of the terrain. Gameplay systems continue to use the original tile data for movement, terrain restrictions, and tower placement.
