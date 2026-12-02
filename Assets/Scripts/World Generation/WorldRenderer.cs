/***************************************************************
*file: WorldRenderer.cs
*author: Andrew Fincher
*class: CS 4700 - Game Development
*assignment: Program 3
*date last modified: 12/02/2026
*
*purpose: This program displays the generated world as a pixel-art
*terrain sprite. It selects terrain from nearby generated tiles and
*adds separate visual details for grass, rough terrain, water, and cliffs.
****************************************************************/

using UnityEngine;
public class WorldRenderer : MonoBehaviour
{
    [SerializeField] private WorldGeneration worldGeneration;
    [Header("Terrain Colors")]
    [SerializeField] private Color normalColor = new Color(0.33f, 0.48f, 0.28f);
    [SerializeField] private Color roughColor = new Color(0.58f, 0.49f, 0.32f);
    [SerializeField] private Color waterColor = new Color(0.20f, 0.38f, 0.52f);
    [SerializeField] private Color cliffColor = new Color(0.43f, 0.43f, 0.43f);

    [Header("Pixel Art Settings")]
    [SerializeField] private int pixelsPerUnit = 16;
    [Header("Terrain Boundaries")]
    [SerializeField] private float boundaryVariation = 0.19f;
    [SerializeField] private float boundaryNoiseScale = 0.12f;

    private const int SAMPLES_PER_UNIT = 16;
    private GameObject terrainObject;
    private Texture2D terrainTexture;
    private Sprite terrainSprite;

    //function: OnEnable
    //purpose: Subscribe to the world generation event.
    private void OnEnable()
    {
        if (worldGeneration == null)
            return;

        worldGeneration.Generated += drawWorld;
        if (worldGeneration.Columns > 0 && worldGeneration.Rows > 0 && terrainObject == null)
            drawWorld();
    }

    //function: OnDisable
    //purpose: Unsubscribe from the world generation event.
    private void OnDisable()
    {
        if (worldGeneration != null)
            worldGeneration.Generated -= drawWorld;
    }

    //function: drawWorld
    //purpose: Build the terrain texture and create its sprite.
    private void drawWorld()
    {
        clearWorld();
        if (worldGeneration == null || pixelsPerUnit != 16)
        {
            Debug.LogWarning("WorldRenderer requires 16 PPU.");
            return;
        }
        int columns = worldGeneration.Columns;
        int rows = worldGeneration.Rows;
        float tileSize = worldGeneration.TileSize;
        if (columns <= 0 || rows <= 0 || tileSize <= 0f)
            return;
        WorldTiles[,] tiles = new WorldTiles[columns, rows];
        for (int x = 0; x < columns; x++)
            for (int y = 0; y < rows; y++) tiles[x, y] = worldGeneration.GetTile(x, y);
        int mapWidth = Mathf.CeilToInt(columns * tileSize);
        int mapHeight = Mathf.CeilToInt(rows * tileSize);
        int sampleWidth = mapWidth * SAMPLES_PER_UNIT;
        int sampleHeight = mapHeight * SAMPLES_PER_UNIT;
        int blockSize = pixelsPerUnit / SAMPLES_PER_UNIT;
        int width = sampleWidth * blockSize;
        int height = sampleHeight * blockSize;
        Color32[] pixels = new Color32[width * height];
        for (int y = 0; y < sampleHeight; y++)
        {
            for (int x = 0; x < sampleWidth; x++)
            {
                float worldX =
                    (x + 0.5f) / (SAMPLES_PER_UNIT * tileSize);
                float worldY =
                    (y + 0.5f) / (SAMPLES_PER_UNIT * tileSize);
                int terrain = getPixelTerrain(
                    tiles, worldX, worldY, columns, rows);
                Color32 color = getTerrainTextureColor(
                    getTerrainColor((TerrainType)terrain),
                    terrain, x, y);
                for (int py = 0; py < blockSize; py++)
                {
                    for (int px = 0; px < blockSize; px++)
                    {
                        int index = (y * blockSize + py) * width + x * blockSize + px;
                        pixels[index] = color;
                    }
                }
            }
        }
        createTerrainSprite(pixels, width, height);
    }
    
    //function: getPixelTerrain
    //purpose: Select the strongest nearby terrain type at a sample position.
    private int getPixelTerrain(
        WorldTiles[,] tiles,
        float worldX,
        float worldY,
        int columns,
        int rows)
    {
        float normal = 0f;
        float rough = 0f;
        float water = 0f;
        float cliff = 0f;
        int centerX = Mathf.FloorToInt(worldX);
        int centerY = Mathf.FloorToInt(worldY);
        float noiseX = Mathf.PerlinNoise(
            worldX * boundaryNoiseScale,
            worldY * boundaryNoiseScale);
        float noiseY = Mathf.PerlinNoise(
            worldX * boundaryNoiseScale + 31.7f,
            worldY * boundaryNoiseScale + 19.3f);
        float warpedX =
            worldX + (noiseX - 0.5f) * boundaryVariation;
        float warpedY =
            worldY + (noiseY - 0.5f) * boundaryVariation;
        for (int x = centerX - 2; x <= centerX + 2; x++)
        {
            for (int y = centerY - 2; y <= centerY + 2; y++)
            {
                if (x < 0 || x >= columns || y < 0 || y >= rows)
                    continue;
                WorldTiles tile = tiles[x, y];
                if (tile == null)
                    continue;
                float dx = warpedX - (x + 0.5f);
                float dy = warpedY - (y + 0.5f);
                float weight = 1f / (dx * dx + dy * dy + 0.05f);
                switch (tile.terrainType)
                {
                    case TerrainType.Normal: normal += weight; break;
                    case TerrainType.Rough: rough += weight; break;
                    case TerrainType.Water: water += weight; break;
                    case TerrainType.Cliff: cliff += weight; break;
                }
            }
        }
        float strongest = normal;
        int selectedTerrain = (int)TerrainType.Normal;

        if (rough > strongest)
        {
            strongest = rough;
            selectedTerrain = (int)TerrainType.Rough;
        }
        if (water > strongest)
        {
            strongest = water;
            selectedTerrain = (int)TerrainType.Water;
        }
        if (cliff > strongest)
        {
            selectedTerrain = (int)TerrainType.Cliff;
        }

        return selectedTerrain;
    }

    //function: createTerrainSprite
    //purpose: Create the pixel-art texture, sprite, and renderer object.
    private void createTerrainSprite(
        Color32[] pixels, int width, int height)
    {
        terrainTexture = new Texture2D(
            width, height, TextureFormat.RGBA32, false);
        terrainTexture.name = "Pixel Art Terrain";
        terrainTexture.filterMode = FilterMode.Point;
        terrainTexture.wrapMode = TextureWrapMode.Clamp;
        terrainTexture.SetPixels32(pixels);
        terrainTexture.Apply(false, false);
        terrainSprite = Sprite.Create(
            terrainTexture,
            new Rect(0, 0, width, height),
            Vector2.zero,
            pixelsPerUnit);
        terrainSprite.name = "Pixel Art Terrain Sprite";
        terrainObject = new GameObject("World Terrain");
        terrainObject.transform.SetParent(transform);
        terrainObject.transform.localPosition = Vector3.zero;
        terrainObject.transform.localRotation = Quaternion.identity;
        terrainObject.transform.localScale = Vector3.one;
        SpriteRenderer renderer =
            terrainObject.AddComponent<SpriteRenderer>();
        renderer.sprite = terrainSprite;
        renderer.color = Color.white;
        Debug.Log("World Renderer created 16 PPU pixel-art terrain.");
    }
    //function: getTerrainTextureColor
    //purpose: Add varied pixel-art details to each terrain type.
    private Color32 getTerrainTextureColor(
        Color32 baseColor, int terrain, int x, int y)
    {
        Color result = baseColor;

        // Each terrain uses a different-sized area for placing details.
        int cellSize = 16;
        if ((TerrainType)terrain == TerrainType.Rough)
            cellSize = 19;
        else if ((TerrainType)terrain == TerrainType.Water)
            cellSize = 20;
        else if ((TerrainType)terrain == TerrainType.Cliff)
            cellSize = 20;

        int cellX = x / cellSize;
        int cellY = y / cellSize;

        // Check nearby cells so details can sit naturally across cell edges.
        for (int offsetY = -1; offsetY <= 1; offsetY++)
        {
            for (int offsetX = -1; offsetX <= 1; offsetX++)
            {
                int gridX = cellX + offsetX;
                int gridY = cellY + offsetY;
                float chance = hash01(gridX, gridY, terrain + 100);

                int detailX = gridX * cellSize + 3 +
                    Mathf.FloorToInt(hash01(gridX, gridY, terrain + 200) * 12f);
                int detailY = gridY * cellSize + 3 +
                    Mathf.FloorToInt(hash01(gridX, gridY, terrain + 300) * 10f);

                int dx = x - detailX;
                int dy = y - detailY;
                int variant = Mathf.FloorToInt(
                    hash01(gridX, gridY, terrain + 400) * 3f);

                if ((TerrainType)terrain == TerrainType.Normal && chance > 0.48f)
                {
                    // Grass tufts have a dark base, middle blades and light tips.
                    Color darkGreen = new Color(0.24f, 0.38f, 0.22f);
                    Color midGreen = new Color(0.37f, 0.54f, 0.30f);
                    Color lightGreen = new Color(0.45f, 0.62f, 0.36f);

                    bool dark = dx >= -1 && dx <= 1 && dy == 1;
                    bool middle = (dx == -2 && dy == 0) ||
                                  (dx == -1 && dy == -1) ||
                                  (dx == 0 && dy == 0) ||
                                  (dx == 1 && dy == -1) ||
                                  (dx == 2 && dy == 0);
                    bool light = (dx == -1 && dy == -2) ||
                                 (dx == 1 && dy == -2);

                    if (variant == 1)
                    {
                        middle = (dx >= -2 && dx <= 2 && dy == 0) ||
                                 (dx == 0 && dy == -1);
                        light = dx == 0 && dy == -2;
                    }
                    else if (variant == 2)
                    {
                        dark = dx >= -1 && dx <= 1 && dy == 0;
                        middle = (dx == -2 && dy == -1) ||
                                 (dx == 1 && dy == -1) ||
                                 (dx == 2 && dy == -2);
                        light = dx == 0 && dy == -3;
                    }

                    if (dark)
                        result = Color.Lerp(result, darkGreen, 0.82f);
                    else if (light)
                        result = Color.Lerp(result, lightGreen, 0.90f);
                    else if (middle)
                        result = Color.Lerp(result, midGreen, 0.85f);
                }
                else if ((TerrainType)terrain == TerrainType.Rough && chance > 0.42f)
                {
                    // Dirt has wider stepped stones with a bright edge and shade.
                    Color dirtLight = new Color(0.79f, 0.69f, 0.42f);
                    Color dirtMiddle = new Color(0.68f, 0.58f, 0.35f);
                    Color dirtDark = new Color(0.48f, 0.41f, 0.25f);

                    bool top = dx >= -2 && dx <= 1 && dy == -2;
                    bool body = dx >= -3 && dx <= 2 && dy >= -1 && dy <= 0;
                    bool bottom = dx >= -1 && dx <= 2 && dy == 1;

                    if (variant == 1)
                    {
                        top = dx >= -1 && dx <= 2 && dy == -2;
                        body = (dx >= -2 && dx <= 3 && dy == -1) ||
                               (dx >= -3 && dx <= 2 && dy == 0);
                        bottom = dx >= -2 && dx <= 0 && dy == 1;
                    }
                    else if (variant == 2)
                    {
                        top = dx >= -2 && dx <= 2 && dy == -2;
                        body = dx >= -3 && dx <= 3 && dy == -1;
                        bottom = dx >= -2 && dx <= 2 && dy == 1;
                    }

                    if (top)
                        result = Color.Lerp(result, dirtLight, 0.92f);
                    else if (body)
                        result = Color.Lerp(result, dirtMiddle, 0.82f);
                    else if (bottom)
                        result = Color.Lerp(result, dirtDark, 0.88f);
                }
                else if ((TerrainType)terrain == TerrainType.Water && chance > 0.35f)
                {
                    // Water uses reflections,  middle tones and ripples.
                    Color waterLight = new Color(0.34f, 0.58f, 0.69f);
                    Color waterMiddle = new Color(0.27f, 0.49f, 0.61f);
                    Color waterDark = new Color(0.12f, 0.29f, 0.40f);

                    int lineLength = 2 +
                        Mathf.FloorToInt(hash01(gridX, gridY, 500) * 6f);

                    bool reflection = dy == 0 && dx >= 0 && dx < lineLength;
                    bool middle = dy == -1 && dx >= 1 && dx <= 3;
                    bool ripple = dy == 2 && dx >= 1 && dx <= 3;

                    if (variant == 1)
                    {
                        middle = dy == 1 && dx >= 1 && dx <= 3;
                        ripple = dy == -2 && dx >= 1 && dx <= 3;
                    }
                    else if (variant == 2)
                    {
                        reflection = dy == 0 && dx >= 0 && dx < 3;
                        middle = dy == -1 && dx >= 1 && dx <= 4;
                        ripple = dy == 1 && dx >= 1 && dx <= 2;
                    }

                    if (reflection)
                        result = Color.Lerp(result, waterLight, 0.92f);
                    else if (middle)
                        result = Color.Lerp(result, waterMiddle, 0.82f);
                    else if (ripple && chance > 0.62f)
                        result = Color.Lerp(result, waterDark, 0.86f);
                }
                else if ((TerrainType)terrain == TerrainType.Cliff && chance > 0.68f)
                {
                    // Cliffs use broad stone faces, highlights and dark lower edges.
                    Color stoneLight = new Color(0.62f, 0.62f, 0.60f);
                    Color stoneMiddle = new Color(0.50f, 0.50f, 0.49f);
                    Color stoneDark = new Color(0.30f, 0.30f, 0.30f);

                    bool top = dx >= -2 && dx <= 2 && dy == -2;
                    bool face = dx >= -3 && dx <= 3 && dy >= -1 && dy <= 0;
                    bool shadow = dx >= -1 && dx <= 2 && dy == 1;

                    if (variant == 1)
                    {
                        top = dx >= -3 && dx <= 1 && dy == -2;
                        face = (dx >= -3 && dx <= 2 && dy == -1) ||
                               (dx >= -2 && dx <= 3 && dy == 0);
                        shadow = dx >= 0 && dx <= 3 && dy == 1;
                    }
                    else if (variant == 2)
                    {
                        top = dx >= -1 && dx <= 2 && dy == -2;
                        face = dx >= -3 && dx <= 3 && dy == -1;
                        shadow = dx >= -2 && dx <= 1 && dy == 1;
                    }

                    if (top)
                        result = Color.Lerp(result, stoneLight, 0.78f);
                    else if (face)
                        result = Color.Lerp(result, stoneMiddle, 0.45f);
                    else if (shadow)
                        result = Color.Lerp(result, stoneDark, 0.82f);
                }
            }
        }

        return (Color32)result;
    }

    //function: hash01
    //purpose: Return a repeatable pseudo-random value for detail placement.
    private float hash01(int x, int y, int seed)
    {
        float value = Mathf.Sin(x * 127.1f + y * 311.7f + seed * 74.7f) * 43758.5453f;
        return value - Mathf.Floor(value);
    }
    //function: getTerrainColor
    //purpose: Return the base color for the requested terrain type.
    private Color32 getTerrainColor(TerrainType type)
    {
        switch (type)
        {
            case TerrainType.Normal: return normalColor;
            case TerrainType.Rough: return roughColor;
            case TerrainType.Water: return waterColor;
            case TerrainType.Cliff: return cliffColor;
            default: return Color.magenta;
        }
    }
    //function: clearWorld
    //purpose: Destroy the previous terrain object, sprite, and texture.
    private void clearWorld()
    {
        if (terrainObject != null)
            Destroy(terrainObject);
        if (terrainSprite != null)
            Destroy(terrainSprite);
        if (terrainTexture != null)
            Destroy(terrainTexture);
        terrainObject = null;
        terrainSprite = null;
        terrainTexture = null;
    }
    //function: OnDestroy
    //purpose: Clean up generated terrain resources when this object is destroyed.
    private void OnDestroy()
    {
        clearWorld();
    }
}
