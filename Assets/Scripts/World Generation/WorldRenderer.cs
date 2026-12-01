/***************************************************************
*file: WorldRenderer.cs
*author: Andrew Fincher
*class: CS 4700 - Game Development
*assignment: Program 3
*date last modified: 11/30/2026
*
*purpose: Displays generated terrain using smooth terrain regions,
*         rounded boundaries, color variation, and directional
*         lighting for a 2.5D appearance.
****************************************************************/

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class WorldRenderer : MonoBehaviour
{
    // Instance variables
    [SerializeField] private WorldGeneration worldGeneration;
    [SerializeField] private Color normalColor = new Color32(84, 125, 73, 255);
    [SerializeField] private Color roughColor = new Color32(169, 152, 88, 255);
    [SerializeField] private Color waterColor = new Color32(55, 102, 132, 255);
    [SerializeField] private Color cliffColor = new Color32(128, 128, 128, 255);
    [SerializeField] private float boundaryVariation = 0.12f;
    [SerializeField] private float edgeShadowStrength = 0.16f;

    private const int TERRAIN_COUNT = 4;
    private const int SUBDIVISIONS = 16;
    private const int SMOOTH_RADIUS = 2;
    private const float SMOOTH_SIGMA = 0.65f;

    private List<GameObject> terrainObjects;
    private List<Mesh> terrainMeshes;
    private List<Material> terrainMaterials;

    // Stores a mesh vertex and its terrain value.
    private struct TerrainPoint
    {
        public Vector3 position;
        public float value;

        public TerrainPoint(Vector3 position, float value)
        {
            this.position = position;
            this.value = value;
        }
    }

    // Initializes terrain storage lists.
    private void Awake()
    {
        terrainObjects = new List<GameObject>();
        terrainMeshes = new List<Mesh>();
        terrainMaterials = new List<Material>();
    }

    // Subscribes to world generation.
    private void OnEnable()
    {
        if (worldGeneration != null)
            worldGeneration.Generated += drawWorld;
    }

    // Removes the world generation subscription.
    private void OnDisable()
    {
        if (worldGeneration != null)
            worldGeneration.Generated -= drawWorld;
    }

    // Builds smooth terrain regions from the generated tile map.
    private void drawWorld()
    {
        clearWorld();

        int columns = worldGeneration.Columns;
        int rows = worldGeneration.Rows;
        WorldTiles[,] tileGrid = new WorldTiles[columns, rows];

        for (int x = 0; x < columns; x++)
            for (int y = 0; y < rows; y++)
                tileGrid[x, y] = worldGeneration.GetTile(x, y);

        int width = columns * SUBDIVISIONS;
        int height = rows * SUBDIVISIONS;
        float[,,] weights = new float[TERRAIN_COUNT, width, height];
        float[,,] fields = new float[TERRAIN_COUNT, width, height];

        calculateTerrainWeights(tileGrid, weights, width, height);
        calculateTerrainFields(weights, fields, width, height);

        for (int terrain = 0; terrain < TERRAIN_COUNT; terrain++)
        {
            List<Vector3> vertices = new List<Vector3>();
            List<Color> colors = new List<Color>();
            List<int> triangles = new List<int>();

            buildTerrainMesh(terrain, fields, vertices, colors, triangles, width, height);
            if (vertices.Count > 0)
                createTerrainMesh((TerrainType)terrain, vertices, colors, triangles);
        }

        Debug.Log("World Renderer created " + terrainObjects.Count + " smooth terrain region meshes.");
    }

    // Blends nearby terrain tiles to create rounded regions.
    private void calculateTerrainWeights(WorldTiles[,] tileGrid, float[,,] weights, int width, int height)
    {
        int columns = worldGeneration.Columns;
        int rows = worldGeneration.Rows;
        float denominator = 2f * SMOOTH_SIGMA * SMOOTH_SIGMA;

        for (int gx = 0; gx < width; gx++)
        for (int gy = 0; gy < height; gy++)
        {
            float worldX = (gx + 0.5f) / (float)SUBDIVISIONS;
            float worldY = (gy + 0.5f) / (float)SUBDIVISIONS;
            int centerX = Mathf.FloorToInt(worldX);
            int centerY = Mathf.FloorToInt(worldY);

            for (int x = centerX - SMOOTH_RADIUS; x <= centerX + SMOOTH_RADIUS; x++)
            for (int y = centerY - SMOOTH_RADIUS; y <= centerY + SMOOTH_RADIUS; y++)
            {
                if (x < 0 || x >= columns || y < 0 || y >= rows)
                    continue;

                WorldTiles tile = tileGrid[x, y];
                if (tile == null)
                    continue;

                int terrain = (int)tile.terrainType;
                if (terrain < 0 || terrain >= TERRAIN_COUNT)
                    continue;

                float dx = worldX - (x + 0.5f);
                float dy = worldY - (y + 0.5f);
                float weight = Mathf.Exp(-(dx * dx + dy * dy) / denominator);
                weight *= Mathf.Max(0.01f, 1f + getSmoothNoise(worldX, worldY, terrain + 5) * boundaryVariation);
                weights[terrain, gx, gy] += weight;
            }
        }
    }

    // Determines which terrain type owns each sampled position.
    private void calculateTerrainFields(float[,,] weights, float[,,] fields, int width, int height)
    {
        for (int x = 0; x < width; x++)
        for (int y = 0; y < height; y++)
        for (int terrain = 0; terrain < TERRAIN_COUNT; terrain++)
        {
            float otherWeight = 0f;
            for (int other = 0; other < TERRAIN_COUNT; other++)
                if (other != terrain)
                    otherWeight = Mathf.Max(otherWeight, weights[other, x, y]);

            fields[terrain, x, y] = weights[terrain, x, y] - otherWeight;
        }
    }

    // Creates smooth terrain meshes with directional shading.
    private void buildTerrainMesh(int terrain, float[,,] fields, List<Vector3> vertices,
        List<Color> colors, List<int> triangles, int width, int height)
    {
        float step = worldGeneration.TileSize / SUBDIVISIONS;

        for (int x = 0; x < width - 1; x++)
        for (int y = 0; y < height - 1; y++)
        {
            TerrainPoint bl = new TerrainPoint(new Vector3(x * step, y * step), fields[terrain, x, y]);
            TerrainPoint br = new TerrainPoint(new Vector3((x + 1) * step, y * step), fields[terrain, x + 1, y]);
            TerrainPoint tr = new TerrainPoint(new Vector3((x + 1) * step, (y + 1) * step), fields[terrain, x + 1, y + 1]);
            TerrainPoint tl = new TerrainPoint(new Vector3(x * step, (y + 1) * step), fields[terrain, x, y + 1]);

            addClippedTriangle(bl, br, tr, terrain, fields, vertices, colors, triangles);
            addClippedTriangle(bl, tr, tl, terrain, fields, vertices, colors, triangles);
        }
    }

    // Clips a triangle to its terrain boundary and adds its mesh data.
    private void addClippedTriangle(TerrainPoint a, TerrainPoint b, TerrainPoint c, int terrain,
        float[,,] fields, List<Vector3> vertices, List<Color> colors, List<int> indices)
    {
        TerrainPoint[] triangle = { a, b, c };
        List<TerrainPoint> polygon = new List<TerrainPoint>();

        for (int i = 0; i < triangle.Length; i++)
        {
            TerrainPoint current = triangle[i];
            TerrainPoint next = triangle[(i + 1) % triangle.Length];
            bool currentInside = current.value >= 0f;
            bool nextInside = next.value >= 0f;

            if (currentInside && nextInside)
                polygon.Add(next);
            else if (currentInside)
                polygon.Add(interpolatePoint(current, next));
            else if (nextInside)
            {
                polygon.Add(interpolatePoint(current, next));
                polygon.Add(next);
            }
        }

        if (polygon.Count < 3)
            return;

        int start = vertices.Count;
        foreach (TerrainPoint point in polygon)
        {
            vertices.Add(point.position);
            colors.Add(getTerrainLighting(point, terrain, fields));
        }

        for (int i = 1; i < polygon.Count - 1; i++)
        {
            indices.Add(start);
            indices.Add(start + i + 1);
            indices.Add(start + i);
        }
    }

    // Combines rounded shade variation with directional edge lighting.
    private Color getTerrainLighting(TerrainPoint point, int terrain, float[,,] fields)
    {
        float size = worldGeneration.TileSize;
        int x = Mathf.RoundToInt(point.position.x / size * SUBDIVISIONS);
        int y = Mathf.RoundToInt(point.position.y / size * SUBDIVISIONS);
        int width = fields.GetLength(1);
        int height = fields.GetLength(2);

        int left = Mathf.Max(0, x - 1), right = Mathf.Min(width - 1, x + 1);
        int down = Mathf.Max(0, y - 1), up = Mathf.Min(height - 1, y + 1);
        Vector2 gradient = new Vector2(
            fields[terrain, right, y] - fields[terrain, left, y],
            fields[terrain, x, up] - fields[terrain, x, down]).normalized;

        float light = Mathf.Max(0f, Vector2.Dot(gradient, new Vector2(-0.6f, 0.8f).normalized));
        float edge = Mathf.Clamp01(point.value / 0.18f);
        edge *= edge * (3f - 2f * edge);
        float edgeShade = Mathf.Lerp(1f - edgeShadowStrength, 1f, edge);
        float directionalLight = Mathf.Lerp(0.94f, 1f, light);

        float worldX = point.position.x / size;
        float worldY = point.position.y / size;
        float broadNoise = Mathf.PerlinNoise(worldX * 0.22f + terrain * 19.7f,
            worldY * 0.22f + terrain * 11.3f);
        float detailNoise = Mathf.PerlinNoise(worldX * 0.42f + terrain * 7.1f,
            worldY * 0.42f + terrain * 13.9f);
        float shade = Mathf.Lerp(0.94f, 1.06f, broadNoise * 0.75f + detailNoise * 0.25f);
        float brightness = edgeShade * directionalLight * shade;

        return new Color(brightness, brightness, brightness, 1f);
    }

    // Finds where a triangle edge crosses a terrain boundary.
    private TerrainPoint interpolatePoint(TerrainPoint start, TerrainPoint end)
    {
        float difference = start.value - end.value;
        float t = Mathf.Abs(difference) > 0.00001f ? start.value / difference : 0.5f;
        return new TerrainPoint(Vector3.Lerp(start.position, end.position, Mathf.Clamp01(t)), 0f);
    }

    // Generates gradual noise for natural terrain boundaries.
    private float getSmoothNoise(float x, float y, int seed)
    {
        return Mathf.PerlinNoise(x * 0.8f + seed * 17.3f, y * 0.8f + seed * 8.9f) * 2f - 1f;
    }

    // Creates one smoothly shaded mesh for each terrain type.
    private void createTerrainMesh(TerrainType terrainType, List<Vector3> vertices,
        List<Color> colors, List<int> triangles)
    {
        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null)
        {
            Debug.LogError("Terrain rendering shader not found!");
            return;
        }

        GameObject terrainObject = new GameObject(terrainType + " Terrain");
        terrainObject.transform.SetParent(transform);
        terrainObject.transform.localPosition = Vector3.zero;

        Mesh mesh = new Mesh { indexFormat = IndexFormat.UInt32 };
        mesh.SetVertices(vertices);
        mesh.SetColors(colors);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        terrainObject.AddComponent<MeshFilter>().sharedMesh = mesh;

        Material material = new Material(shader) { color = getTerrainColor(terrainType) };
        terrainObject.AddComponent<MeshRenderer>().sharedMaterial = material;

        terrainObjects.Add(terrainObject);
        terrainMeshes.Add(mesh);
        terrainMaterials.Add(material);
    }

    // Returns the base color for each terrain type.
    private Color getTerrainColor(TerrainType terrainType)
    {
        switch (terrainType)
        {
            case TerrainType.Normal: return normalColor;
            case TerrainType.Rough: return roughColor;
            case TerrainType.Water: return waterColor;
            case TerrainType.Cliff: return cliffColor;
            default: return Color.white;
        }
    }

    // Removes previously generated terrain objects and resources.
    private void clearWorld()
    {
        foreach (GameObject terrainObject in terrainObjects)
            Destroy(terrainObject);
        foreach (Mesh mesh in terrainMeshes)
            Destroy(mesh);
        foreach (Material material in terrainMaterials)
            Destroy(material);

        terrainObjects.Clear();
        terrainMeshes.Clear();
        terrainMaterials.Clear();
    }

    // Releases generated terrain resources.
    private void OnDestroy()
    {
        clearWorld();
    }
}
