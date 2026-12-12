# Map Generation
[↑Index](../../index.md) | [Design: Map Generation](../../design/systems/map-generation.md) | [Design: Terrain](../../design/content/terrain.md)

**Related:** [World Rendering](world-rendering.md) · [Pathfinding](pathfinding.md) · [Resource Nodes & Extractors](resource-extractors.md) · [Worlds](../content/worlds.md)

**Source:** `Assets/Scripts/World Generation/` · `Assets/Worldgen Data/DefaultWorldgen.asset`

> **Status:** Outline. Bullets list everything this doc will cover; the prose write-up is the next pass.

## Outline

- Classes: `WorldGeneration`, `WorldGenerationSettings`, `WorldTiles` + `TerrainType`, `WorldBounds`, `WorldGenerationRunner`
- Settings reference table with `DefaultWorldgen` values (160 × 100, tile 1, noise 0.07, thresholds 0.30 / 0.58 / 0.78, smoothing 2, minimums, `maxGen` 10, `resources` 10)
- Pipeline: `CreateGrid` → `GenerateTerrain` (Perlin + random offset) → `TerrainSmoothing` (8-neighbor majority × N) → `CheckMap` (buildable / walkable / `findImpassableTiles` reachability) → retry → `ResourcePoints` → `Generated`
- Per-terrain tile properties (walkable, isWater, difficulty)
- Coordinates: `GetTile`, `GetTileAt`, `Columns` / `Rows` / `TileSize`
- Who triggers generation (`GridMap.Start` vs `WorldGenerationRunner`); which settings asset `Play` uses
- Extending: adding a terrain type
- Draft fixes: `MapGenerator` / `WorldGenSpecs` names are outdated

---

## Existing draft

> Written before this outline. Fold it into the sections above during the write-up pass, then delete this section.

In its initial pass, the MapGenerator is only concerned with placing three types of features: Impassable terrain, water, and difficulty. The first two are both boolean; that is, terrain is either impassable or not, and either water or not. Difficulty is a float, which should generally be within 1.0 to 5.0. This isn't a hard limit and in the future worlds may be able to make terrain with less than 1.0 difficulty or greater than 5.0. However, difficulty should **never** be negative.

Instances of the MapGenerator class contain a WorldGenSpecs ScriptableObject, which specifies shape, size, and frequency of the three features (plus intensity of difficulty features).

In addition, MapGenerator also has these parameters:
```csharp
[SerializeField] private float width;
[SerializeField] private float height;
```
which specify its width and height in Unity units.

MapGenerator should never deal in negative coordinates; the map spans from the origin to (width, height).

(Second pass: Call flow field to find reachable areas, if too much unreachable reject, place resource points in reachable areas)

Joshua:
World Generation was something that I have never handled before and this was my first time doing so. The world generation portion of the game is made up with 5 different scripts being WorldBounds.cs, WorldTiles.cs, WorldGeneration.cs, WorldGenerationSettings.cs, and WorldVisualizer.cs.

The first script is WorldBounds.cs. This script handles the size and shape of the world through taking in width and height floating point parameters to make sure no tiles are generated outside of those bounds. It also helps limit where the enemy AI and player can move. This script contains a Vector2 Min and Max function which returns the location of the top right and bottom left tile of the set parameters. The reason for this is so that the script can determine whether or not there were tiles generated outside of the bounds. This is unlikely to happen since any dev working on this game can manually set the parameters for the world bounds but just in case a tile is generated outside of the bounds, the script will be able to catch it.

Next up is the WorldTiles.cs script. The script determines the properties and attributes of each generated tile and also determines if that tile holds a resource point. In order to do this, the script gets the position of the tile and assigns every generated tile to normal tile. After doing so, it will look at the perlin’s noise value, which is going to be discussed more under the WorldGeneration.cs script, and depending on the value, if it’s higher or lower, it will assign it the properties of either normal, rough, water, or cliff. Each property has it’s own walkable, isWater, and difficulty value. Walkable determines whether or not an enemy AI can walk on that tile. The isWater property determines whether or not the tile is water, which is only true for water tiles. Lastly, difficulty determines how hard it would be for an enemy AI to pass over it. For difficulty, the values range from 1.0f being the easy to walk through, and 3.0f being impassable, meaning enemy AI can’t walk through it. This script also determines whether or not a tile holds a resource point, which is default to a false boolean until the player creates or finds a resource point on the tile. 

The bulk of the world generation comes from the WorldGeneration.cs script. This script creates the actual tiles to fill up the world and calls to WorldTiles.cs to assign each tile a property. It also contains world smoothing capabilities to make a more coherent world with better pathing so there aren’t walkable areas that can’t be reached. The most important function in this script is the GenerateWorld() function which the game manager should be able to call when a new world is generated. This script contains a method under the GenerateWorld() function that determines whether or not the generated world is a good generation with it being determined by the amount of walkable tiles compared to water, rough, and cliff tiles. Too many unwalkable or unreachable tiles causes the world to regenerate using a new randomized seed offset of perlin’s noise until a good world is created. In order to store all of the generated tiles, I stored it into a list that keeps track of all tile locations which will be used later for the world visualizer. There exists a GenerateTerrain() function that generates the tiles which GenerateWorld() calls for the actual world generation. GenerateTerrain() uses Mathf.PerlinNoise(x, y); to create the perlin noise grid and, depending on the value, assigns the tile a terrain type which WorldTiles.cs will receive and assign a property to. 
TerrainSmoothing() is pretty simple to understand. The program creates a list that stores all existing tiles inside and a for loop iterates through the list to read every terrain type and property that the tile has to determine the terrain smoothing. Depending on the terrain type the tile has, the program will check neighboring tiles and determine the most common tile within the 8 tiles that surround the current selected tile. After determining the most common tile, the program will replace the currently selected tile with the most common tile surrounding it. The function CheckMap() is what determines whether or not the map generation is “bad”. It checks the amount of buildable tiles, walkable/rough, and the amount of walkable tiles, walkable/rough/water. If the generated world fails to meet the minimum generated values, it will cause the generated world to regenerate. The WorldGeneration.cs script also handled placing resource points by determining whether the tile was buildable, and if it was, the program would be able to pull a resource point and place it onto the tile.

In addition to WorldGeneration.cs, there is also the WorldGenerationSettings.cs script. The WorldGenerationSettings.cs script allows any developer to see all of the values that are able to be changed, ranging from the world bounds to tile terrain type to the amount of resources generated, etc. It makes it easier for testing so there’s no back and forth changing the code to test a generated world. This should also allow for game manager to use and create a settings menu where the player can change the different float values for more custom generation.

Lastly, there is the WorldVisualizer.cs script. This script handles the basic visuals of the generated world. Depending on the tile terrain type, the WorldVisualizer.cs script creates a 3D vector using different colors to represent the terrain type, green for walkable, yellow for rough, blue for water, and grey for cliff in which these colors can also be changed through the inspector scene. The OnDrawGizmos() function will take the generated tiles and draw it onto Unity’s game scene to display the world that was generated.
