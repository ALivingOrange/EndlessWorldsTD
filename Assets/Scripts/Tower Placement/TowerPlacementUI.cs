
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

    private TowerBaseData selectedBase;
    private TowerCoreData selectedCore;
    private TowerHeadData selectedHead;

    private TowerBaseManager orientingTower;
    private bool isChoosingOrientation = false;
    private int orientationStartFrame = -1;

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
            selectedBase = baseData;
            selectedCore = null;
            selectedHead = null;

            Debug.Log(
                "Selected Base: " + baseData.getDisplayName()
            );

            playConstructionSound(hammerSound);

            showCores();
        }
        else if (part is TowerCoreData coreData)
        {
            if (selectedBase == null)
            {
                return;
            }

            selectedCore = coreData;
            selectedHead = null;

            Debug.Log(
                "Selected Core: " + coreData.getDisplayName()
            );

            AudioClip screwSound = Random.value < 0.5f
                ? screwGunSound1
                : screwGunSound2;

            playConstructionSound(screwSound);

            showHeads();
        }
        else if (part is TowerHeadData headData)
        {
            if (selectedBase == null ||
                selectedCore == null)
            {
                return;
            }

            selectedHead = headData;

            Debug.Log(
                "Selected Head: " + headData.getDisplayName()
            );

            hidePartTooltip();

            // The final part has been selected.
            // Automatically create the tower and begin aiming.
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
    // purpose: Validates owned parts and the selected tile,
    //          creates the tower, and begins orientation.
    private void placeTower()
    {
        if (isChoosingOrientation)
        {
            return;
        }

        if (towerPartInventory == null ||
            towerPlacement == null ||
            towerFactory == null)
        {
            Debug.LogWarning(
                "Tower placement references are missing."
            );
            return;
        }

        if (selectedBase == null ||
            selectedCore == null ||
            selectedHead == null)
        {
            Debug.LogWarning(
                "Select a Base, Core, and Head first."
            );
            return;
        }

        if (towerPartInventory.getBaseCount(selectedBase) < 1 ||
            towerPartInventory.getCoreCount(selectedCore) < 1 ||
            towerPartInventory.getHeadCount(selectedHead) < 1)
        {
            Debug.LogWarning(
                "You do not own all selected tower parts."
            );
            return;
        }

        if (!towerPlacement.isSelectedTileValid())
        {
            Debug.LogWarning(
                "The selected tile is no longer available."
            );
            return;
        }

        if (selectedBase.basePrefab == null ||
            selectedCore.corePrefab == null ||
            selectedHead.headPrefab == null)
        {
            Debug.LogWarning(
                "One or more tower part prefabs are missing."
            );
            return;
        }

        if (selectedBase.basePrefab.GetComponent<TowerBaseManager>() == null ||
            selectedCore.corePrefab.GetComponent<TowerCoreManager>() == null ||
            selectedHead.headPrefab.GetComponent<TowerHeadManager>() == null)
        {
            Debug.LogWarning(
                "One or more tower manager components are missing."
            );
            return;
        }

        WorldTiles tile = towerPlacement.getSelectedTile();

        if (tile == null)
        {
            Debug.LogWarning("No tile selected.");
            return;
        }

        Vector3 spawnPosition = new Vector3(
            tile.position.x,
            tile.position.y,
            0f
        );

        TowerBaseManager tower = towerFactory.CreateTower(
            selectedBase,
            selectedCore,
            selectedHead,
            spawnPosition
        );

        if (tower == null)
        {
            Debug.LogError("Tower construction failed.");
            return;
        }

        orientingTower = tower;

        towerFactory.BeginTowerOrientation(orientingTower);

        isChoosingOrientation = true;

        // Prevent the Head selection click from also
        // confirming the tower orientation immediately.
        orientationStartFrame = Time.frameCount;

        if (towerRangePreview != null)
        {
            towerRangePreview.showPreview(orientingTower);
        }

        if (placementMenuContent != null)
        {
            placementMenuContent.SetActive(false);
        }

        if (placementBackground != null)
        {
            placementBackground.enabled = false;
        }

        hidePartTooltip();

        towerPlacement.enabled = false;

        Debug.Log(
            "Move the mouse to rotate the tower. " +
            "Left-click to confirm orientation."
        );
    }

    // function: Update
    // purpose: Rotates the tower head toward the cursor
    //          and confirms orientation with a left-click.
    private void Update()
    {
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

        towerPlacement.confirmPlacement();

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

        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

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
                        170f * canvas.scaleFactor,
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