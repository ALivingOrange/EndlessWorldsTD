/***************************************************************
* file: TowerPlacementUI.cs
* author: Dylan Diaz
* class: CS 4700 - Game Development
* assignment: Endless Worlds TD
* date last modified: 12/03/2026
*
* purpose: Displays owned tower parts in a circular selection
*          wheel. Allows players to select a Base, Core, and
*          Head, then automatically begin tower orientation.
*          Handles construction sounds, hover tooltips,
*          placement validation, and range preview.
*
****************************************************************/

using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class TowerPlacementUI : MonoBehaviour
{
    [Header("Tower References")]
    [SerializeField] private TowerPartInventory towerPartInventory;
    [SerializeField] private TowerPlacement towerPlacement;
    [SerializeField] private TowerFactory towerFactory;

    [Header("Selection UI")]
    [SerializeField] private GameObject partSelectionPanel;
    [SerializeField] private RectTransform wheelContent;
    [SerializeField] private Transform selectionContent;
    [SerializeField] private PartSelectionEntryUI selectionEntryPrefab;
    [SerializeField] private TextMeshProUGUI selectionTitle;

    [Header("Placement Menu")]
    [SerializeField] private GameObject placementMenuContent;
    [SerializeField] private Image placementBackground;
    [SerializeField] private Button placeTowerButton;

    [Header("Selection Buttons")]
    [SerializeField] private Button baseSelectButton;
    [SerializeField] private Button coreSelectButton;
    [SerializeField] private Button headSelectButton;

    [Header("Construction Audio")]
    [SerializeField] private AudioSource constructionAudio;
    [SerializeField] private AudioClip hammerSound;
    [SerializeField] private AudioClip screwGunSound1;
    [SerializeField] private AudioClip screwGunSound2;
    [SerializeField] private AudioClip completionSound;

    [Header("Tower Range Preview")]
    [SerializeField] private TowerRangePreview towerRangePreview;

    [Header("Tower Part Tooltip")]
    [SerializeField] private GameObject towerPartTooltip;
    [SerializeField] private TextMeshProUGUI tooltipText;
    [Header("Placement Input")]
    [SerializeField] private InputAction cancelPlacementAction =
    new InputAction("Cancel Placement", InputActionType.Button);
    [Header("Other Menus")]
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private GameObject craftingPanel;
    [SerializeField] private GameObject pausePanel;

    private TowerBaseData selectedBase;
    private TowerCoreData selectedCore;
    private TowerHeadData selectedHead;
    private TowerBaseManager orientingTower;
    private bool isChoosingOrientation = false;
    private int orientationStartFrame = -1;

    // variable: ignoreOpeningClick
    // purpose: Prevents the click that opened the wheel from canceling it.
    private bool ignoreOpeningClick = false;

    // variable: wheelOpenedFrame
    // purpose: Tracks when the placement wheel first opened.
    private int wheelOpenedFrame = -1;

    // function: Awake
    // purpose: Connects selection buttons and hover callbacks.
    private void Awake()
    {
        if (baseSelectButton != null)
        {
            baseSelectButton.onClick.AddListener(showBases);
        }

        if (coreSelectButton != null)
        {
            coreSelectButton.onClick.AddListener(showCores);
        }

        if (headSelectButton != null)
        {
            headSelectButton.onClick.AddListener(showHeads);
        }

        if (placeTowerButton != null)
        {
            placeTowerButton.onClick.AddListener(placeTower);
        }

        PartSelectionEntryUI.setHoverCallbacks(
            showPartTooltip,
            hidePartTooltip
        );

        hidePartTooltip();
    }

    // function: OnEnable
    // purpose: Restores the placement menu and automatically
    //          displays owned bases when a tile is selected.
    private void OnEnable()
    {
        // Ignore the mouse click that originally opened the wheel.
        ignoreOpeningClick =
            Mouse.current != null && Mouse.current.leftButton.isPressed;
        wheelOpenedFrame = Time.frameCount;

        cancelPlacementAction.Enable();
        if (placementMenuContent != null)
        {
            placementMenuContent.SetActive(true);
        }

        selectedBase = null;
        selectedCore = null;
        selectedHead = null;

        isChoosingOrientation = false;
        orientingTower = null;

        hidePartTooltip();

        if (towerPartInventory != null &&
            partSelectionPanel != null &&
            selectionContent != null &&
            selectionEntryPrefab != null)
        {
            showBases();
            positionWheelAtSelectedTile();
        }
    }

    // function: showBases
    // purpose: Displays all owned tower bases in the wheel.
    private void showBases()
    {
        hidePartTooltip();
        clearEntries();

        if (selectionTitle != null)
        {
            selectionTitle.text = "Choose a Base";
        }

        if (towerPartInventory == null)
        {
            return;
        }

        foreach (var entry in towerPartInventory.getAllBases())
        {
            if (entry.Key != null && entry.Value > 0)
            {
                createEntry(entry.Key, entry.Value);
            }
        }

        if (partSelectionPanel != null)
        {
            partSelectionPanel.SetActive(true);
        }
    }

    // function: showCores
    // purpose: Displays all owned tower cores in the wheel.
    private void showCores()
    {
        hidePartTooltip();
        clearEntries();

        if (selectionTitle != null)
        {
            selectionTitle.text = "Choose a Core";
        }

        if (towerPartInventory == null)
        {
            return;
        }

        foreach (var entry in towerPartInventory.getAllCores())
        {
            if (entry.Key != null && entry.Value > 0)
            {
                createEntry(entry.Key, entry.Value);
            }
        }

        if (partSelectionPanel != null)
        {
            partSelectionPanel.SetActive(true);
        }
    }

    // function: showHeads
    // purpose: Displays all owned tower heads in the wheel.
    private void showHeads()
    {
        hidePartTooltip();
        clearEntries();

        if (selectionTitle != null)
        {
            selectionTitle.text = "Choose a Head";
        }

        if (towerPartInventory == null)
        {
            return;
        }

        foreach (var entry in towerPartInventory.getAllHeads())
        {
            if (entry.Key != null && entry.Value > 0)
            {
                createEntry(entry.Key, entry.Value);
            }
        }

        if (partSelectionPanel != null)
        {
            partSelectionPanel.SetActive(true);
        }
    }

    // function: createEntry
    // purpose: Creates a selectable tower part icon.
    private void createEntry(TowerPartData part, int quantity)
    {
        if (selectionEntryPrefab == null ||
            selectionContent == null)
        {
            return;
        }

        PartSelectionEntryUI entry =
            Instantiate(selectionEntryPrefab, selectionContent);

        entry.setPart(part, quantity, selectPart);
    }

    // function: selectPart
    // purpose: Automatically advances through Base, Core,
    //          and Head selection before starting orientation.
    private void selectPart(TowerPartData part)
    {

    if (part is TowerBaseData baseData)
    {
        // Verify the player owns this Base.
        if (towerPartInventory == null ||
            towerPartInventory.getBaseCount(baseData) < 1)
        {
            Debug.LogWarning("You do not own this tower Base.");
            return;
        }

        // Verify the selected tile is available.
        if (towerPlacement == null ||
            !towerPlacement.isSelectedTileValid())
        {
            Debug.LogWarning("Invalid tower placement tile.");
            return;
        }

        // Prevent creating another Base during construction.
        if (orientingTower != null)
        {
            Debug.LogWarning("A tower is already being constructed.");
            return;
        }

        WorldTiles tile = towerPlacement.getSelectedTile();

        Vector3 spawnPosition = new Vector3(
            tile.position.x,
            tile.position.y,
            0f
        );

        // Create the Base without a Core or Head.
        TowerBaseManager newBase =
            towerFactory.CreateTowerBase(baseData, spawnPosition);

        if (newBase == null)
        {
            Debug.LogError("Failed to create tower Base.");
            return;
        }

        orientingTower = newBase;

        // Recenter the wheel over the newly placed Base.
        positionWheelAtSelectedTile();

        selectedBase = baseData;
        selectedCore = null;
        selectedHead = null;

        Debug.Log(
            "Placed Base: " + baseData.getDisplayName()
        );

        playConstructionSound(hammerSound);

        // Automatically display available Cores.
        showCores();
    }


        else if (part is TowerCoreData coreData)
        {
            // Verify that a Base has already been created.
            if (orientingTower == null || selectedBase == null)
            {
                Debug.LogWarning("Select a tower Base first.");
                return;
            }

            // Verify the player owns the selected Core.
            if (towerPartInventory == null ||
                towerPartInventory.getCoreCount(coreData) < 1)
            {
                Debug.LogWarning("You do not own this tower Core.");
                return;
            }

            // Attach the Core to the existing Base.
            bool attached = towerFactory.AttachTowerCore(
                orientingTower,
                coreData
            );

            if (!attached)
            {
                Debug.LogError("Failed to attach tower Core.");
                return;
            }

            selectedCore = coreData;
            selectedHead = null;

            Debug.Log(
                "Attached Core: " + coreData.getDisplayName()
            );

            AudioClip screwSound = Random.value < 0.5f
                ? screwGunSound1
                : screwGunSound2;

            playConstructionSound(screwSound);

            // Automatically display available Heads.
            showHeads();
        }

        else if (part is TowerHeadData headData)
        {
            // Verify that the Base and Core are already attached.
            if (orientingTower == null ||
                selectedBase == null ||
                selectedCore == null ||
                orientingTower.attachedCore == null)
            {
                Debug.LogWarning(
                    "A Base and Core must be attached first."
                );
                return;
            }

            // Verify the player owns the selected Head.
            if (towerPartInventory == null ||
                towerPartInventory.getHeadCount(headData) < 1)
            {
                Debug.LogWarning(
                    "You do not own this tower Head."
                );
                return;
            }

            // Attach the Head to the existing tower.
            bool attached = towerFactory.AttachTowerHead(
                orientingTower,
                headData
            );

            if (!attached)
            {
                Debug.LogError("Failed to attach tower Head.");
                return;
            }

            selectedHead = headData;

            Debug.Log(
                "Attached Head: " + headData.getDisplayName()
            );

            hidePartTooltip();

            // Begin orientation using the completed tower.
            placeTower();
        }
    }

    // function: playConstructionSound
    // purpose: Plays a construction sound when available.
    private void playConstructionSound(AudioClip clip)
    {
        if (constructionAudio != null && clip != null)
        {
            constructionAudio.PlayOneShot(clip);
        }
    }


    // function: placeTower
    // purpose: Begins orientation after all three tower
    //          components have been physically attached.
    private void placeTower()
    {
        if (isChoosingOrientation)
        {
            return;
        }

        if (towerPartInventory == null ||
            towerPlacement == null ||
            towerFactory == null ||
            orientingTower == null)
        {
            Debug.LogWarning(
                "Tower construction is not ready."
            );
            return;
        }

        // Make sure all components have been selected.
        if (selectedBase == null ||
            selectedCore == null ||
            selectedHead == null)
        {
            Debug.LogWarning(
                "Select a Base, Core, and Head first."
            );
            return;
        }

        // Verify that the physical tower is complete.
        if (!orientingTower.IsTowerComplete())
        {
            Debug.LogWarning(
                "The tower is missing a Core or Head."
            );
            return;
        }

        // Verify ownership before finishing construction.
        if (towerPartInventory.getBaseCount(selectedBase) < 1 ||
            towerPartInventory.getCoreCount(selectedCore) < 1 ||
            towerPartInventory.getHeadCount(selectedHead) < 1)
        {
            Debug.LogWarning(
                "You do not own all selected tower parts."
            );
            return;
        }

        // Verify the selected tile is still available.
        if (!towerPlacement.isSelectedTileValid())
        {
            Debug.LogWarning(
                "The selected tile is no longer available."
            );
            return;
        }

        // Keep the tower inactive while choosing direction.
        towerFactory.BeginTowerOrientation(orientingTower);

        isChoosingOrientation = true;

        // Prevent the Head-selection click from also
        // confirming orientation in the same frame.
        orientationStartFrame = Time.frameCount;

        // Display the tower's attack range.
        if (towerRangePreview != null)
        {
            towerRangePreview.showPreview(orientingTower);
        }

        // Hide the selection wheel during orientation.
        if (placementMenuContent != null)
        {
            placementMenuContent.SetActive(false);
        }

        if (placementBackground != null)
        {
            placementBackground.enabled = false;
        }

        hidePartTooltip();

        // Prevent another tile from being selected.
        towerPlacement.enabled = false;

        Debug.Log(
            "Tower complete. Move your mouse to aim, " +
            "then left-click to confirm orientation."
        );
    }

    // function: OnDisable
    // purpose: Disables the configurable cancellation input.
    private void OnDisable()
    {
        cancelPlacementAction.Disable();
    }

    // function: isAnotherMenuOpen
    // purpose: Checks whether Inventory, Crafting, or Pause is open.
    private bool isAnotherMenuOpen()
    {
        return
            (inventoryPanel != null && inventoryPanel.activeSelf) ||
            (craftingPanel != null && craftingPanel.activeSelf) ||
            (pausePanel != null && pausePanel.activeSelf);
    }


    // function: checkOutsideWheelClick
    // purpose: Cancels unfinished construction when the player
    //          clicks outside the circular selection wheel.
    private void checkOutsideWheelClick()
    {
        if (isChoosingOrientation ||
            Mouse.current == null ||
            wheelContent == null ||
            !Mouse.current.leftButton.wasReleasedThisFrame)
        {
            return;
        }

        // Ignore the click that originally opened the wheel.
        if (ignoreOpeningClick)
        {
            ignoreOpeningClick = false;
            return;
        }

        if (Time.frameCount == wheelOpenedFrame)
        {
            return;
        }

        Canvas canvas = wheelContent.GetComponentInParent<Canvas>();

        if (canvas == null)
        {
            return;
        }

        Camera uiCamera =
            canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            wheelContent,
            mousePosition,
            uiCamera,
            out Vector2 localPosition))
        {
            return;
        }

        // Determine whether the pointer is outside the circle.
        Vector2 centerOffset =
            localPosition - wheelContent.rect.center;

        float radius = Mathf.Min(
            wheelContent.rect.width,
            wheelContent.rect.height
        ) * 0.5f;

        if (centerOffset.sqrMagnitude > radius * radius)
        {
            cancelTowerConstruction();
        }
    }

    // function: Update
    // purpose: Rotates the tower head toward the cursor
    //          and confirms orientation with a left-click.
    private void Update()
    {
        // Cancel unfinished construction when another menu opens.
        if (isAnotherMenuOpen())
        {
            cancelTowerConstruction();
            return;
        }

        // Cancel construction using the Inspector-assigned binding.
        if (cancelPlacementAction.WasPressedThisFrame())
        {
            cancelTowerConstruction();
            return;
        }

        // Cancel when clicking outside the circular selection wheel.
        checkOutsideWheelClick();
        
        if (!isChoosingOrientation ||
            orientingTower == null ||
            Mouse.current == null ||
            Camera.main == null ||
            towerFactory == null)
        {
            return;
        }

        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        Vector3 cursorPosition =
            Camera.main.ScreenToWorldPoint(
                new Vector3(
                    mousePosition.x,
                    mousePosition.y,
                    -Camera.main.transform.position.z
                )
            );

        cursorPosition.z = 0f;

        towerFactory.RotateTower(
            orientingTower,
            cursorPosition
        );

        if (Time.frameCount <= orientationStartFrame)
        {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            confirmOrientation();
        }
    }


    // function: cancelTowerConstruction
    // purpose: Removes unfinished tower parts, clears the
    //          selection, and restores normal tile placement.
    public void cancelTowerConstruction()
    {
        // Hide the tower's attack range preview.
        if (towerRangePreview != null)
        {
            towerRangePreview.hidePreview();
        }

        // Remove the unfinished Base and any attached parts.
        if (orientingTower != null)
        {
            Destroy(orientingTower.gameObject);
            orientingTower = null;
        }

        // Reset the construction state.
        selectedBase = null;
        selectedCore = null;
        selectedHead = null;

        isChoosingOrientation = false;
        orientationStartFrame = -1;

        hidePartTooltip();

        if (partSelectionPanel != null)
        {
            partSelectionPanel.SetActive(false);
        }

        // Restore tile selection and clear the selected tile.
        if (towerPlacement != null)
        {
            towerPlacement.enabled = true;
            towerPlacement.cancelPlacement();
        }

        // No inventory refund is necessary because parts
        // are deducted only after orientation is confirmed.
        gameObject.SetActive(false);

        Debug.Log("Tower construction canceled.");
    }

    // function: confirmOrientation
    // purpose: Finalizes tower direction, deducts components,
    //          and marks the selected tile as occupied.
    private void confirmOrientation()
    {
        if (!isChoosingOrientation ||
            orientingTower == null)
        {
            return;
        }

        towerFactory.ConfirmTowerOrientation(orientingTower);

        if (towerRangePreview != null)
        {
            towerRangePreview.hidePreview();
        }

        towerPartInventory.spendBase(selectedBase, 1);
        towerPartInventory.spendCore(selectedCore, 1);
        towerPartInventory.spendHead(selectedHead, 1);

        towerPlacement.confirmPlacement(orientingTower);

        playConstructionSound(completionSound);

        Debug.Log("Tower orientation confirmed.");

        orientingTower = null;
        isChoosingOrientation = false;
        orientationStartFrame = -1;

        selectedBase = null;
        selectedCore = null;
        selectedHead = null;

        hidePartTooltip();

        if (partSelectionPanel != null)
        {
            partSelectionPanel.SetActive(false);
        }

        towerPlacement.enabled = true;

        gameObject.SetActive(false);
    }

    // function: showPartTooltip
    // purpose: Displays the hovered tower part's name.
    private void showPartTooltip(TowerPartData part)
    {
        if (part == null ||
            towerPartTooltip == null ||
            tooltipText == null)
        {
            return;
        }

        tooltipText.text = part.getDisplayName();

        towerPartTooltip.SetActive(true);
    }

    // function: hidePartTooltip
    // purpose: Hides the tooltip when the pointer
    //          leaves a tower part icon.
    private void hidePartTooltip()
    {
        if (towerPartTooltip != null)
        {
            towerPartTooltip.SetActive(false);
        }
    }

    // function: positionWheelAtSelectedTile
    // purpose: Positions the selection wheel near the
    //          mouse cursor while keeping it on screen.
    private void positionWheelAtSelectedTile()
    {
        if (wheelContent == null || Mouse.current == null)
        {
            return;
        }

        Canvas canvas =
            wheelContent.GetComponentInParent<Canvas>();

        if (canvas == null)
        {
            return;
        }

        RectTransform canvasRect =
            canvas.transform as RectTransform;

        RectTransform parent =
            wheelContent.parent as RectTransform;

        if (canvasRect == null || parent == null)
        {
            return;
        }

        Camera uiCamera =
            canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;

        // Center the wheel over the physical tower Base.
        // Before a Base exists, use the selected tile's center.
        Vector3 targetPosition;

        if (orientingTower != null)
        {
            targetPosition = orientingTower.transform.position;
        }
        else
        {
            WorldTiles tile = towerPlacement.getSelectedTile();

            if (tile == null)
            {
                return;
            }

            targetPosition = new Vector3(
                tile.position.x,
                tile.position.y,
                0f
            );
        }

        Vector2 mousePosition =
            RectTransformUtility.WorldToScreenPoint(
                Camera.main,
                targetPosition
            );

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            mousePosition,
            uiCamera,
            out Vector2 canvasPosition))
        {
            return;
        }

        TowerWheelLayout layout =
            wheelContent.GetComponent<TowerWheelLayout>();

        float wheelRadius = layout != null
            ? layout.GetRequiredRadius()
            : 140f;

        float margin = wheelRadius + 10f;

        float minX = canvasRect.rect.xMin + margin;
        float maxX = canvasRect.rect.xMax - margin;
        float minY = canvasRect.rect.yMin + margin;
        float maxY = canvasRect.rect.yMax - margin;

        canvasPosition.x = minX <= maxX
            ? Mathf.Clamp(canvasPosition.x, minX, maxX)
            : canvasRect.rect.center.x;

        canvasPosition.y = minY <= maxY
            ? Mathf.Clamp(canvasPosition.y, minY, maxY)
            : canvasRect.rect.center.y;

        Vector3 worldPosition =
            canvasRect.TransformPoint(canvasPosition);

        Vector3 parentPosition =
            parent.InverseTransformPoint(worldPosition);

        wheelContent.anchorMin = new Vector2(0.5f, 0.5f);
        wheelContent.anchorMax = new Vector2(0.5f, 0.5f);
        wheelContent.pivot = new Vector2(0.5f, 0.5f);

        wheelContent.anchoredPosition =
            new Vector2(
                parentPosition.x,
                parentPosition.y
            ) - parent.rect.center;

        // Keep the tooltip above the wheel.
        if (towerPartTooltip != null)
        {
            RectTransform tooltipRect =
                towerPartTooltip.GetComponent<RectTransform>();

            if (tooltipRect != null)
            {
                Vector3 wheelCenter =
                    wheelContent.TransformPoint(
                        wheelContent.rect.center
                    );

                tooltipRect.position = wheelCenter +
                    new Vector3(
                        0f,
                        240f * canvas.scaleFactor,
                        0f
                    );
            }
        }
    }


    // function: clearEntries
    // purpose: Removes old tower part icons while preserving
    //          the wheel's center title and other UI objects.
    private void clearEntries()
    {
        if (selectionContent == null)
        {
            return;
        }

        foreach (Transform child in selectionContent)
        {
            if (child.GetComponent<PartSelectionEntryUI>() == null)
            {
                continue;
            }

            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
    }

    // function: OnDestroy
    // purpose: Removes button listeners and hover callbacks.
    private void OnDestroy()
    {
        if (baseSelectButton != null)
        {
            baseSelectButton.onClick.RemoveListener(showBases);
        }

        if (coreSelectButton != null)
        {
            coreSelectButton.onClick.RemoveListener(showCores);
        }

        if (headSelectButton != null)
        {
            headSelectButton.onClick.RemoveListener(showHeads);
        }

        if (placeTowerButton != null)
        {
            placeTowerButton.onClick.RemoveListener(placeTower);
        }

        PartSelectionEntryUI.setHoverCallbacks(null, null);
    }
}