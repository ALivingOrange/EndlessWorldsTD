/***************************************************************
 * file: BasePlacement.cs
 *author: Ethan Buff
 *class: CS 4700 – Game Development
 *assignment: Final Program
 *date last modified: 12/02/2026
 *
 *purpose: Opening phase where the player clicks a tile to put their
 *         base on. Enemies don't spawn until the base is placed.
 *
 ****************************************************************/
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class BasePlacement : MonoBehaviour
{
    [SerializeField] private GridMap gridMap;
    [SerializeField] private Camera mainCamera;          // falls back to Camera.main
    [SerializeField] private TowerPlacement towerPlacement; // optional, to block towers on the base tile
    [SerializeField] private Color validTint = new Color(0.4f, 1f, 0.4f, 0.6f);
    [SerializeField] private Color invalidTint = new Color(1f, 0.3f, 0.3f, 0.6f);
    [SerializeField] private string prompt = "Click a tile to place your base";

    // True while waiting for the base, plus the frame it gets placed, so the
    // placing click doesn't also open the tower menu
    public static bool BlocksInput => active || Time.frameCount == placedFrame;
    private static bool active;
    private static int placedFrame = -1;

    private SpriteRenderer ghost;
    private string message;
    private float messageUntil;
    private GUIStyle promptStyle;

    // function: Awake
    // purpose: Fills in missing references
    void Awake()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (towerPlacement == null) towerPlacement = FindAnyObjectByType<TowerPlacement>();
    }

    // function: OnDestroy
    // purpose: Statics outlive the scene, so clear them on reload
    void OnDestroy()
    {
        active = false;
        if (ghost != null) Destroy(ghost.gameObject);
    }

    // function: Update
    // purpose: Moves the ghost to the hovered tile and places the base on left click
    void Update()
    {
        active = gridMap != null && gridMap.AwaitingBase;
        if (!active || Mouse.current == null || mainCamera == null)
        {
            SetGhostVisible(false);
            return;
        }

        bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        Vector2Int cell = HoveredCell();
        bool terrainOkay = IsTileOkay(cell);

        UpdateGhost(cell, terrainOkay, !overUI);

        if (overUI || !Mouse.current.leftButton.wasPressedThisFrame) return;

        if (!terrainOkay)
        {
            ShowMessage("Can't build there");
            return;
        }
        if (!gridMap.PlaceBase(cell))
        {
            ShowMessage("Enemies need a path to your base - pick a more open spot");
            return;
        }

        if (towerPlacement != null)
            towerPlacement.markOccupied(gridMap.World.GetTile(cell.x, cell.y));
        active = false;
        placedFrame = Time.frameCount;
        SetGhostVisible(false);
    }

    // function: HoveredCell
    // purpose: Grid cell under the mouse
    private Vector2Int HoveredCell()
    {
        Vector2 mouse = Mouse.current.position.ReadValue();
        Vector3 scenePos = mainCamera.ScreenToWorldPoint(
            new Vector3(mouse.x, mouse.y, -mainCamera.transform.position.z));
        return gridMap.WorldToCell(gridMap.transform.parent.InverseTransformPoint(scenePos));
    }

    // function: IsTileOkay
    // purpose: Walkable dry land without a resource node on it
    private bool IsTileOkay(Vector2Int cell)
    {
        if (!gridMap.IsBaseTerrainOkay(cell)) return false;
        WorldTiles tile = gridMap.World.GetTile(cell.x, cell.y);
        return tile != null && !tile.hasResource;
    }

    // function: UpdateGhost
    // purpose: Shows a tinted copy of the base sprite over the hovered tile
    private void UpdateGhost(Vector2Int cell, bool valid, bool show)
    {
        bool inBounds = cell.x >= 0 && cell.y >= 0 && cell.x < gridMap.Width && cell.y < gridMap.Height;
        if (!show || !inBounds)
        {
            SetGhostVisible(false);
            return;
        }

        if (ghost == null) ghost = CreateGhost();
        if (ghost == null) return;

        ghost.transform.position = gridMap.CellToScene(cell);
        ghost.color = valid ? validTint : invalidTint;
        SetGhostVisible(true);
    }

    // function: CreateGhost
    // purpose: Copies the base's look (sprite, material, scale) into a new renderer
    private SpriteRenderer CreateGhost()
    {
        PlayerBase playerBase = PlayerBase.Instance;
        if (playerBase == null) playerBase = FindAnyObjectByType<PlayerBase>(FindObjectsInactive.Include);
        if (playerBase == null) return null;
        SpriteRenderer source = playerBase.GetComponent<SpriteRenderer>();
        if (source == null) return null;

        GameObject go = new GameObject("BasePlacementGhost");
        go.transform.localScale = playerBase.transform.lossyScale;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = source.sprite;
        sr.sharedMaterial = source.sharedMaterial;
        sr.sortingLayerID = source.sortingLayerID;
        sr.sortingOrder = source.sortingOrder;
        return sr;
    }

    // function: SetGhostVisible
    // purpose: Shows or hides the ghost if it exists
    private void SetGhostVisible(bool visible)
    {
        if (ghost != null && ghost.gameObject.activeSelf != visible)
            ghost.gameObject.SetActive(visible);
    }

    // function: ShowMessage
    // purpose: Briefly replaces the prompt with feedback
    private void ShowMessage(string text)
    {
        message = text;
        messageUntil = Time.unscaledTime + 2f;
    }

    // function: OnGUI
    // purpose: Draws the prompt at the top of the screen while placing
    void OnGUI()
    {
        if (!active) return;

        if (promptStyle == null)
        {
            promptStyle = new GUIStyle(GUI.skin.box)
            {
                fontSize = 22,
                alignment = TextAnchor.MiddleCenter,
            };
            promptStyle.normal.textColor = Color.white;
        }

        string text = Time.unscaledTime < messageUntil ? message : prompt;
        GUI.Box(new Rect(Screen.width * 0.5f - 300f, 20f, 600f, 44f), text, promptStyle);
    }
}
