
/***************************************************************
* file: TowerPlacementUI.cs
* author: Dylan Diaz
* class: CS 4700 - Game Development
* assignment: Endless Worlds TD
* date last modified: 12/02/2026
*
* purpose: Displays owned tower components and allows the
*          player to select a Base, Core, and Head for placement.
****************************************************************/

using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
public class TowerPlacementUI : MonoBehaviour
{
    [SerializeField] private TowerPartInventory towerPartInventory;
    [SerializeField] private TextMeshProUGUI selectionTitle;
    [SerializeField] private Image placementBackground;
    [SerializeField] private TowerPlacement towerPlacement;
    [SerializeField] private TowerFactory towerFactory;
    [SerializeField] private Button placeTowerButton;
    [Header("Selection UI")]
    [SerializeField] private GameObject placementMenuContent;
    [SerializeField] private GameObject partSelectionPanel;
    [SerializeField] private Transform selectionContent;
    [SerializeField] private PartSelectionEntryUI selectionEntryPrefab;
    [Header("Selection Buttons")]
    [SerializeField] private Button baseSelectButton;
    [SerializeField] private Button coreSelectButton;
    [SerializeField] private Button headSelectButton;
    [Header("Construction Audio")]
    [Header("Tower Range Preview")]
    [SerializeField] private TowerRangePreview towerRangePreview;
    [SerializeField] private AudioSource constructionAudio;
    [SerializeField] private AudioClip hammerSound;
    [SerializeField] private AudioClip screwGunSound1;
    [SerializeField] private AudioClip screwGunSound2;
    [SerializeField] private AudioClip completionSound;

    private TowerBaseData selectedBase;
    private TowerCoreData selectedCore;
    private TowerHeadData selectedHead;
    private TowerBaseManager orientingTower;
    private bool isChoosingOrientation = false;


    // function: OnEnable
    // purpose: Restores the placement menu and automatically
    //          displays available bases when the menu opens.
    private void OnEnable()
    {
        if (placementMenuContent != null)
        {
            placementMenuContent.SetActive(true);
        }

        if (placementBackground != null)
        {
            placementBackground.enabled = true;
        }

        // Clear selections from any previous placement.
        selectedBase = null;
        selectedCore = null;
        selectedHead = null;

        // Automatically open the Base selection list.
        if (towerPartInventory != null &&
            partSelectionPanel != null &&
            selectionContent != null &&
            selectionEntryPrefab != null)
        {
            showBases();
        }
    }
    private enum PartCategory
    {
        Base,
        Core,
        Head
    }

    // function: Awake
    // purpose: Connects the selection buttons and hides the list.
    private void Awake()
    {
        baseSelectButton.onClick.AddListener(showBases);
        coreSelectButton.onClick.AddListener(showCores);
        headSelectButton.onClick.AddListener(showHeads);
        placeTowerButton.onClick.AddListener(placeTower);
        partSelectionPanel.SetActive(false);
    }

    // function: showBases
    // purpose: Displays all owned tower bases.
    private void showBases()
    {
        if (selectionTitle != null)
        {
            selectionTitle.text = "Choose a Base";
        }
        clearEntries();

        foreach (var entry in towerPartInventory.getAllBases())
        {
            if (entry.Value > 0)
            {
                createEntry(entry.Key, entry.Value);
            }
        }

        partSelectionPanel.SetActive(true);
    }

    // function: showCores
    // purpose: Displays all owned tower cores.
    private void showCores()
    {
        if (selectionTitle != null)
        {
            selectionTitle.text = "Choose a Core";
        }
        clearEntries();

        foreach (var entry in towerPartInventory.getAllCores())
        {
            if (entry.Value > 0)
            {
                createEntry(entry.Key, entry.Value);
            }
        }

        partSelectionPanel.SetActive(true);
    }

    // function: showHeads
    // purpose: Displays all owned tower heads.
    private void showHeads()
    {
        if (selectionTitle != null)
        {
            selectionTitle.text = "Choose a Head";
        }
        clearEntries();

        foreach (var entry in towerPartInventory.getAllHeads())
        {
            if (entry.Value > 0)
            {
                createEntry(entry.Key, entry.Value);
            }
        }

        partSelectionPanel.SetActive(true);
    }

    // function: createEntry
    // purpose: Creates one selection button for a crafted part.
    private void createEntry(TowerPartData part, int quantity)
    {
        PartSelectionEntryUI entry =
            Instantiate(selectionEntryPrefab, selectionContent);

        entry.setPart(part, quantity, selectPart);
    }

    // function: selectPart
    // purpose: Stores the selected tower component.

    // function: selectPart
    // purpose: Selects tower parts in Base, Core, Head order.
    private void selectPart(TowerPartData part)
    {
        if (part is TowerBaseData baseData)
        {
            selectedBase = baseData;
            selectedCore = null;
            selectedHead = null;

            Debug.Log("Selected Base: " +
                      baseData.getDisplayName());

            if (constructionAudio != null && hammerSound != null)
            {
                constructionAudio.PlayOneShot(hammerSound);
            }

            // Automatically display available cores.
            showCores();
        }
        else if (part is TowerCoreData coreData)
        {
            selectedCore = coreData;
            selectedHead = null;

            Debug.Log("Selected Core: " +
                      coreData.getDisplayName());

            AudioClip screwSound = Random.value < 0.5f
                ? screwGunSound1
                : screwGunSound2;

            if (constructionAudio != null && screwSound != null)
            {
                constructionAudio.PlayOneShot(screwSound);
            }

            // Automatically display available heads.
            showHeads();
        }
        else if (part is TowerHeadData headData)
        {
            selectedHead = headData;

            Debug.Log("Selected Head: " +
                      headData.getDisplayName());

            if (constructionAudio != null && completionSound != null)
            {
                constructionAudio.PlayOneShot(completionSound);
            }

            // All three components have been selected.
            partSelectionPanel.SetActive(false);
        }
    }

    // function: placeTower
    // purpose: Creates a tower, allows the player to choose
    //          its orientation, and confirms placement.
    private void placeTower()
    {
        // Second click: confirm tower orientation.
        if (isChoosingOrientation)
        {
            if (isChoosingOrientation)
            {
                return;
            }

            towerFactory.ConfirmTowerOrientation(orientingTower);

            // Deduct the three components.
            towerPartInventory.spendBase(selectedBase, 1);
            towerPartInventory.spendCore(selectedCore, 1);
            towerPartInventory.spendHead(selectedHead, 1);

            // Mark the tile as occupied.
            towerPlacement.confirmPlacement();

            Debug.Log("Tower orientation confirmed.");

            orientingTower = null;
            isChoosingOrientation = false;

            selectedBase = null;
            selectedCore = null;
            selectedHead = null;

            partSelectionPanel.SetActive(false);

            towerPlacement.enabled = true;

            // Close the placement menu.
            gameObject.SetActive(false);
            return;
        }

        // First click: validate the selected parts.
        if (selectedBase == null ||
            selectedCore == null ||
            selectedHead == null)
        {
            Debug.LogWarning(
                "Select a Base, Core, and Head first.");
            return;
        }

        // Verify the player owns the components.
        if (towerPartInventory.getBaseCount(selectedBase) < 1 ||
            towerPartInventory.getCoreCount(selectedCore) < 1 ||
            towerPartInventory.getHeadCount(selectedHead) < 1)
        {
            Debug.LogWarning(
                "You do not own all selected tower parts.");
            return;
        }

        // Validate the selected tile.
        if (!towerPlacement.isSelectedTileValid())
        {
            Debug.LogWarning(
                "The selected tile is no longer available.");
            return;
        }

        // Verify prefabs and managers.
        if (selectedBase.basePrefab == null ||
            selectedCore.corePrefab == null ||
            selectedHead.headPrefab == null)
        {
            Debug.LogWarning("Missing tower part prefab.");
            return;
        }

        if (selectedBase.basePrefab.GetComponent<TowerBaseManager>() == null ||
            selectedCore.corePrefab.GetComponent<TowerCoreManager>() == null ||
            selectedHead.headPrefab.GetComponent<TowerHeadManager>() == null)
        {
            Debug.LogWarning("Missing tower manager component.");
            return;
        }

        WorldTiles tile = towerPlacement.getSelectedTile();

        Vector3 spawnPosition = new Vector3(
            tile.position.x,
            tile.position.y,
            0f
        );

        // Create the complete tower.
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

        // Begin orientation before enabling normal behavior.
        orientingTower = tower;
        towerFactory.BeginTowerOrientation(orientingTower);

        isChoosingOrientation = true;
        
        // Display the attack range while choosing orientation.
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
        // Prevent selecting another map tile while rotating.
        towerPlacement.enabled = false;

        Debug.Log(
            "Move your mouse to rotate the tower. " +
            "Click Place Tower again to confirm."
        );
    }
    
    // function: clearEntries
    // purpose: Removes previously generated selection buttons.
    private void clearEntries()
    {
        foreach (Transform child in selectionContent)
        {
            Destroy(child.gameObject);
        }
    }

    // function: confirmOrientation
    // purpose: Finalizes the tower's direction and placement.
    private void confirmOrientation()
    {
        if (!isChoosingOrientation || orientingTower == null)
        {
            return;
        }

        towerFactory.ConfirmTowerOrientation(orientingTower);
        // Remove the range preview after confirming placement.
        if (towerRangePreview != null)
        {
            towerRangePreview.hidePreview();
        }
        towerPartInventory.spendBase(selectedBase, 1);
        towerPartInventory.spendCore(selectedCore, 1);
        towerPartInventory.spendHead(selectedHead, 1);

        towerPlacement.confirmPlacement();

        Debug.Log("Tower orientation confirmed.");

        orientingTower = null;
        isChoosingOrientation = false;

        selectedBase = null;
        selectedCore = null;
        selectedHead = null;

        partSelectionPanel.SetActive(false);
        towerPlacement.enabled = true;

        gameObject.SetActive(false);
    }

    // function: Update
    // purpose: Aims the tower head at the cursor and
    //          confirms orientation with a left-click.
    private void Update()
    {
        if (!isChoosingOrientation ||
            orientingTower == null ||
            Mouse.current == null ||
            Camera.main == null)
        {
            return;
        }

        Vector2 mousePosition = Mouse.current.position.ReadValue();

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

        // Confirm using a left-click instead of the UI button.
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            confirmOrientation();
        }
    }


    // function: OnDestroy
    // purpose: Removes button listeners during cleanup.
    private void OnDestroy()
    {
        if (baseSelectButton != null)
            baseSelectButton.onClick.RemoveListener(showBases);

        if (coreSelectButton != null)
            coreSelectButton.onClick.RemoveListener(showCores);

        if (headSelectButton != null)
            headSelectButton.onClick.RemoveListener(showHeads);
        if (placeTowerButton != null)
        {
            placeTowerButton.onClick.RemoveListener(placeTower);
        }
    }
}