/***************************************************************
*file: GridMap.cs
*author: Ethan Buff
*class: CS 4700 – Game Development
*assignment: program 4
*date last modified: 12/02/2026
*
*purpose: This program defines how the map interacts with Unity
*         engine stuff. [Needs a better description]
****************************************************************/
using UnityEngine;
using System.Collections.Generic;

public class GridMap : MonoBehaviour
{

    // These variables are adjusted based on the worldgen data that's received
    private int width;
    private int height;
    private float tileSize;


    // This being serialized is TEMPorary, should be made on world creation
    [SerializeField] private EnemyData[] enemyTypes;
    private Dictionary<string, FlowField> aiFields;
    private (int x, int y)[] goals;

    // Another TEMPorary serialization, the GameManager should prob handle
    // connections between this script and worldgen
    [SerializeField] private WorldGeneration world;
    [SerializeField] private PlayerBase playerBase; // moved to goal on build

    [Header("Spawns")]
    [SerializeField] private int startingSpawns = 5;
    [SerializeField] private int maxSpawns = 20;

    // Edge cells that any enemy could path to the base from
    private List<Vector2Int> spawnCandidates = new List<Vector2Int>();
    private List<Vector2Int> spawnCells = new List<Vector2Int>();

    public IReadOnlyList<Vector2Int> SpawnCells => spawnCells;
    public int Width => width;
    public int Height => height;
    public event System.Action SpawnsChanged;

    // AITileGrid has an indexer (allows [x, y]) but it's READ ONLY!
    private AITileGrid grid;

    // function: Awake
    // purpose: Called first thing when an object becomes active (or e.g. the scene loads)
    //          Here we make sure the grid is instantiated as valid.
    void Awake()
    {
        world.Generated += BuildFromWorld;
        grid = new AITileGrid(width, height);

        aiFields = new Dictionary<string, FlowField>();
    }

    // function: Start
    // purpose: Generates the world after all listeners have subscribed.
    void Start()
    {
        world.GenerateWorld();
    }

    // function: CellToWorld
    // purpose: Gives center of a cell as a vector3 corresponding to position transform
    // (position is relative to parent object (which should be World))
    public Vector3 CellToWorld(int x, int y) {
                    return new Vector3((x + 0.5f) * tileSize, (y + 0.5f) * tileSize, 0);}
    public Vector3 CellToWorld(Vector2Int coords) {return CellToWorld(coords.x, coords.y);}

    // function: CellToScene
    // purpose: Center of a cell in scene (absolute) coordinates
    public Vector3 CellToScene(Vector2Int coords) {
        return transform.parent.TransformPoint(CellToWorld(coords));}

    // function: WorldToCell
    // purpose: Finds the cell which the provided (local to world) coordinates lie within.
    // Float to int should truncate properly, but I believe that due to finite float precision,
    // attempting to use this exactly on a border near tiles is unpredictable.
    public Vector2Int WorldToCell(Vector3 coords) {
        return new Vector2Int(Mathf.FloorToInt(coords.x / tileSize), Mathf.FloorToInt(coords.y / tileSize));}


    // function: GetFlowField
    // purpose: Gets enemy's flow field, computing it if missing
    public FlowField GetFlowField(EnemyData enemy)
    {
        if (!aiFields.TryGetValue(enemy.name, out FlowField field))
        {
            field = new FlowField(width, height, enemy.swims);
            field.Compute(grid, goals);
            aiFields[enemy.name] = field;
        }
        return field;
    }

    // True once the world has generated and flow fields exist.
    public bool IsReady { get; private set; }

    public float DifficultyAt(int x, int y) {

        if(x < width && y < height && x >= 0 && y >= 0) return grid[x, y].GetDifficulty();
        else return float.PositiveInfinity;
    }

    // function: BuildFromWorld
    // purpose: Sets up AI grid and such based on generated world
    private void BuildFromWorld()
    {
        width = world.Columns;
        height = world.Rows;
        tileSize = world.TileSize;
        grid = new AITileGrid(width, height);
        for(int x = 0; x < width; x++) {
            for(int y = 0; y < height; y++) {
                WorldTiles tile = world.GetTile(x, y);
                grid.SetWalkable(x, y, tile.walkable);
                grid.SetIsWater(x, y, tile.isWater);
                grid.SetDifficulty(x, y, tile.difficulty);
            }
        }
        //TEMP: Goal at center
        (int x, int y) goal = (width/2, height/2);
        goals = new (int x, int y)[1];
        goals[0] = goal;
        if (playerBase != null)
            playerBase.transform.position = CellToScene(new Vector2Int(goal.x, goal.y));
        aiFields.Clear(); // world may regenerate
        foreach(EnemyData enemy in enemyTypes)
        {
            GetFlowField(enemy);
        }

        // Spawns only where walking all types of enemies could reach the base
        FlowField walkField = new FlowField(width, height, false);
        walkField.Compute(grid, goals);
        FindSpawnCandidates(walkField);
        spawnCells.Clear();
        for (int i = 0; i < startingSpawns; i++) PickSpawn();

        IsReady = true;
        SpawnsChanged?.Invoke();
    }

    // function: AddSpawn
    // purpose: Opens one more spawn point (up to maxSpawns). Returns false if none were added.
    public bool AddSpawn()
    {
        if (!PickSpawn()) return false;
        SpawnsChanged?.Invoke();
        return true;
    }

    // function: FindSpawnCandidates
    // purpose: Collects edge cells that walking enemies can reach the base from.
    //   Falls back to any reachable cell if the whole edge is cut off.
    private void FindSpawnCandidates(FlowField walkField)
    {
        spawnCandidates.Clear();
        for (int x = 0; x < width; x++) {
            for (int y = 0; y < height; y++) {
                bool edge = x == 0 || y == 0 || x == width - 1 || y == height - 1;
                if (edge && walkField.DirectionAt(x, y) != AI.Direction.None)
                    spawnCandidates.Add(new Vector2Int(x, y));
            }
        }
        if (spawnCandidates.Count > 0) return;

        Debug.LogWarning("No reachable edge cells, spawning from any reachable cell instead");
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                if (walkField.DirectionAt(x, y) != AI.Direction.None)
                    spawnCandidates.Add(new Vector2Int(x, y));
    }

    // function: PickSpawn
    // purpose: Adds the candidate farthest from every existing spawn (first one is random),
    //   which keeps spawns spread around the map. Returns false if nothing could be added.
    private bool PickSpawn()
    {
        if (spawnCells.Count >= maxSpawns) return false;

        Vector2Int best = default;
        float bestDist = -1f;
        if (spawnCells.Count == 0 && spawnCandidates.Count > 0)
        {
            best = spawnCandidates[Random.Range(0, spawnCandidates.Count)];
            bestDist = 1f;
        }
        else
        {
            foreach (Vector2Int c in spawnCandidates)
            {
                float nearest = float.PositiveInfinity;
                foreach (Vector2Int s in spawnCells)
                    nearest = Mathf.Min(nearest, (c - s).sqrMagnitude);
                if (nearest > bestDist) { bestDist = nearest; best = c; }
            }
        }

        if (bestDist <= 0f) return false; // no candidates, or all already taken
        spawnCells.Add(best);
        return true;
    }

    // function: OnDrawGizmos
    // purpose: If Gizmos are enabled, draws an overlay of the AITile grid
    // which shows how the enemy AI is treating the landscape
    private void OnDrawGizmos() {
        if (grid == null) return;
        for(int i = 0; i < width; i++) {
            for(int j = 0; j < height; j++) {
                // For now, just black or white boxes.
                if (!grid[i, j].GetWalkable()) Gizmos.color = Color.black;
                else if (grid[i, j].GetIsWater()) Gizmos.color = Color.blue;
                else Gizmos.color = new Color((grid[i, j].GetDifficulty()/3.0f), 0.5f, 0.2f);
                Gizmos.DrawCube(center: CellToWorld(i, j), size: new Vector3(tileSize, tileSize, 0));
                Gizmos.color = Color.red;
            }
        }
    }
}
