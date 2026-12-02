
/***************************************************************
* file: TowerPlacementUI.cs
* author: Dylan Diaz
* class: CS 4700 - Game Development
* assignment: Endless Worlds TD
* date last modified: 11/28/2026
*
* purpose: Displays owned tower components and allows the
*          player to select a Base, Core, and Head for placement.
****************************************************************/

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerPlacementUI : MonoBehaviour
{
    [SerializeField] private TowerPartInventory towerPartInventory;
    [SerializeField] private TowerPlacement towerPlacement;
    [SerializeField] private TowerFactory towerFactory;
    [SerializeField] private Button placeTowerButton;
    [Header("Selection UI")]
    [SerializeField] private GameObject partSelectionPanel;
    [SerializeField] private Transform selectionContent;
    [SerializeField] private PartSelectionEntryUI selectionEntryPrefab;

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

    private TowerBaseData selectedBase;
    private TowerCoreData selectedCore;
    private TowerHeadData selectedHead;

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
    private void selectPart(TowerPartData part)
    {
        if (part is TowerBaseData baseData)
        {
            selectedBase = baseData;
            Debug.Log("Selected Base: " + baseData.getDisplayName());
            constructionAudio.PlayOneShot(hammerSound);
        }
        else if (part is TowerCoreData coreData)
        {
            selectedCore = coreData;
            Debug.Log("Selected Core: " + coreData.getDisplayName());
            AudioClip screwSound = Random.value < 0.5f
                ? screwGunSound1
                : screwGunSound2;

            constructionAudio.PlayOneShot(screwSound);
        }
        else if (part is TowerHeadData headData)
        {
            selectedHead = headData;
            Debug.Log("Selected Head: " + headData.getDisplayName());
            constructionAudio.PlayOneShot(completionSound);
        }

        partSelectionPanel.SetActive(false);
    }

    // function: placeTower
    // purpose: Creates a tower using owned components at
    //          the selected map tile.
    private void placeTower()
    {
        // Make sure all three components have been selected.
        if (selectedBase == null ||
            selectedCore == null ||
            selectedHead == null)
        {
            Debug.LogWarning(
                "Select a Base, Core, and Head first.");
            return;
        }

        // Make sure the player still owns the selected parts.
        if (towerPartInventory.getBaseCount(selectedBase) < 1 ||
            towerPartInventory.getCoreCount(selectedCore) < 1 ||
            towerPartInventory.getHeadCount(selectedHead) < 1)
        {
            Debug.LogWarning(
                "You do not own all selected tower parts.");
            return;
        }

        // Confirm the selected tile is still valid.
        if (!towerPlacement.isSelectedTileValid())
        {
            Debug.LogWarning(
                "The selected tile is no longer available.");
            return;
        }

        // Check the prefabs required by TowerFactory.
        if (selectedBase.basePrefab == null ||
            selectedCore.corePrefab == null ||
            selectedHead.headPrefab == null)
        {
            Debug.LogWarning(
                "One or more tower part prefabs are missing.");
            return;
        }

        // Make sure each prefab has its required manager.
        if (selectedBase.basePrefab.GetComponent<TowerBaseManager>() == null ||
            selectedCore.corePrefab.GetComponent<TowerCoreManager>() == null ||
            selectedHead.headPrefab.GetComponent<TowerHeadManager>() == null)
        {
            Debug.LogWarning(
                "One or more tower prefabs are missing their manager components.");
            return;
        }

        WorldTiles tile = towerPlacement.getSelectedTile();

        Vector3 spawnPosition = new Vector3(
            tile.position.x,
            tile.position.y,
            0f);

        // Create the tower using Greg's TowerFactory.
        TowerBaseManager tower =
            towerFactory.CreateTower(
                selectedBase,
                selectedCore,
                selectedHead,
                spawnPosition);

        if (tower == null)
        {
            Debug.LogError("Tower construction failed.");
            return;
        }

        // Deduct one of each crafted component.
        towerPartInventory.spendBase(selectedBase, 1);
        towerPartInventory.spendCore(selectedCore, 1);
        towerPartInventory.spendHead(selectedHead, 1);

        // Mark the tile as occupied.
        towerPlacement.confirmPlacement();

        Debug.Log("Tower successfully placed at " +
                  spawnPosition);

        // Clear selected parts for the next tower.
        selectedBase = null;
        selectedCore = null;
        selectedHead = null;

        partSelectionPanel.SetActive(false);
        towerPlacement.gameObject.SetActive(true);

        // Close the placement menu.
        gameObject.SetActive(false);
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