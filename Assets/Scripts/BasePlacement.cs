/***************************************************************
 * file: BasePlacement.cs
 *author: Ethan Buff
 *class: CS 4700 – Game Development
 *assignment: Final Program
 *date last modified: 12/05/2026
 *
 *purpose: Opening phase where the player clicks a tile to put their
 *         base on. Enemies don't spawn until the base is placed.
 *
 ****************************************************************/
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BasePlacement : MonoBehaviour
{
    [SerializeField] private GridMap gridMap;
    [SerializeField] private Camera mainCamera;          // falls back to Camera.main
    [SerializeField] private TowerPlacement towerPlacement; // used to block towers on the base tile

    // === UI variables ==========
    [Header("Ghost")]
    [SerializeField] private Color validTint = new Color(0.4f, 1f, 0.4f, 0.6f);
    [SerializeField] private Color invalidTint = new Color(1f, 0.3f, 0.3f, 0.6f);

    [Header("Prompt text")]
    [SerializeField] private string prompt = "Click a tile to place your base";
    [SerializeField] private string badTileMessage = "Can't build there";
    [SerializeField] private string noPathMessage = "Enemies need a path to your base - pick a more open spot";
    [SerializeField] private float messageDuration = 2f;   // seconds a message replaces the prompt

    [Header("Prompt style")]
    [SerializeField] private TMP_FontAsset promptFont;
    [SerializeField] private Material promptMaterial;
    [SerializeField] private float promptFontSize = 32f;
    [SerializeField] private Color promptTextColor = new Color32(0xF4, 0xEC, 0xDC, 0xFF);
    [SerializeField] private Color promptPanelColor = new Color32(0x1E, 0x1B, 0x2A, 0xD9);
    [SerializeField] private Vector2 promptSize = new Vector2(1000f, 64f);  // reference-res units
    [SerializeField] private float promptTopMargin = 24f;
    [SerializeField] private int promptSortingOrder = 10;  // above other canvases
    [SerializeField] private Vector2 referenceResolution = new Vector2(1920, 1080);

    // True while waiting for the base & on the frame it gets placed so
    // placing click doesn't also e.g. open the tower menu
    public static bool BlocksInput => active || Time.frameCount == placedFrame;
    private static bool active;
    private static int placedFrame = -1;

    private SpriteRenderer ghost;
    private string message;
    private float messageUntil;
    private GameObject promptRoot;
    private TMP_Text promptText;

    // function: Awake
    // purpose: Fills in missing references
    void Awake()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (towerPlacement == null) towerPlacement = FindAnyObjectByType<TowerPlacement>();
        BuildPrompt();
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
            ShowMessage(badTileMessage);
            return;
        }
        if (!gridMap.PlaceBase(cell))
        {
            ShowMessage(noPathMessage);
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
        messageUntil = Time.unscaledTime + messageDuration;
    }

    // function: LateUpdate
    // purpose: Shows the prompt (or feedback message) while placing
    void LateUpdate()
    {
        if (promptRoot.activeSelf != active) promptRoot.SetActive(active);
        if (active) promptText.text = Time.unscaledTime < messageUntil ? message : prompt;
    }

    // function: BuildPrompt
    // purpose: Creates a banner for the build prompt based on UI variables (see top of class)
    //          For future projects I'm 100% making UI styling ScriptableObjects before any UI
    private void BuildPrompt()
    {
        // Own canvas; dies with scene
        promptRoot = new GameObject("BasePlacementPrompt", typeof(Canvas), typeof(CanvasScaler));
        promptRoot.transform.SetParent(transform, false);

        // Screen overlay (prioritized over other canvases)
        Canvas canvas = promptRoot.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = promptSortingOrder;

        // Match scene canvas scaling
        CanvasScaler scaler = promptRoot.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = referenceResolution;
        scaler.matchWidthOrHeight = 0.5f;

        // Background panel
        GameObject panel = new GameObject("Panel", typeof(Image));
        panel.transform.SetParent(promptRoot.transform, false);
        Image img = panel.GetComponent<Image>();
        img.color = promptPanelColor;
        img.raycastTarget = false; // don't block placement clicks

        // Place in top-center of screen
        RectTransform pr = img.rectTransform;
        pr.anchorMin = pr.anchorMax = pr.pivot = new Vector2(0.5f, 1f);
        pr.anchoredPosition = new Vector2(0f, -promptTopMargin);
        pr.sizeDelta = promptSize;

        // Make the text
        GameObject label = new GameObject("Text", typeof(TextMeshProUGUI));
        label.transform.SetParent(panel.transform, false);
        promptText = label.GetComponent<TextMeshProUGUI>();

        // Theme font/outline w/ fallback
        if (promptFont != null) promptText.font = promptFont;
        if (promptMaterial != null) promptText.fontSharedMaterial = promptMaterial;

        // Centered text
        promptText.fontSize = promptFontSize;
        promptText.color = promptTextColor;
        promptText.alignment = TextAlignmentOptions.Center;
        promptText.raycastTarget = false;

        // Fill panel
        RectTransform tr = promptText.rectTransform;
        tr.anchorMin = Vector2.zero;
        tr.anchorMax = Vector2.one;
        tr.offsetMin = tr.offsetMax = Vector2.zero;

        // Hidden until LateUpdate shows it
        promptRoot.SetActive(false);
    }
}
