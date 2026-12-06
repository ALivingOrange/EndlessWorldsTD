
/***************************************************************
* file: TowerCraftingUI.cs
* author: Dylan Diaz
* class: CS 4700 - Game Development
* assignment: Endless Worlds TD
* date last modified: 12/05/2026
*
* purpose: Generates tower crafting cards and
* connects them to the shared parts inventory
* and tower part details panel.
*
****************************************************************/

using TMPro;
using UnityEngine;

public class TowerCraftingUI : MonoBehaviour
{
    [SerializeField] private TowerPartEntryUI towerPartPrefab;
    [SerializeField] private ResourceInventory resourceInventory;
    [SerializeField] private Transform basesContent;
    [SerializeField] private Transform coresContent;
    [SerializeField] private Transform headsContent;

    // available parts (if not here a part won't show in crafting menu)
    [SerializeField] private TowerBaseData[] availableBases;
    [SerializeField] private TowerCoreData[] availableCores;
    [SerializeField] private TowerHeadData[] availableHeads;

    [SerializeField] private PartDetailsUI partDetailsUI;
    [SerializeField] private TowerPartInventory towerPartInventory;
    [SerializeField] private MonoBehaviour craftingRunner;

    // footer note
    [SerializeField] private string footerNote = "Crafting only progresses while the game is not paused";
    [SerializeField] private float footerBottomMargin = 18f;

    // function: Start
    // purpose: Generates crafting cards when the game starts.
    private void Start()
    {

        if (resourceInventory == null) resourceInventory = GameManager.Instance.resInventory;
        createTowerPartCards();
        createFooterNote();
    }

    // function: createFooterNote
    // purpose: Adds a note at the panel's bottom, styled like CraftingInstructions
    private void createFooterNote()
    {
        if (string.IsNullOrEmpty(footerNote)) return;

        GameObject go = new GameObject("CraftingFooterNote", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(transform, false);
        TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>();

        Transform styleSource = transform.Find("CraftingInstructions");
        TMP_Text src = styleSource != null ? styleSource.GetComponent<TMP_Text>() : null;

        // fallback size if source missing
        text.enableAutoSizing = true;
        text.fontSizeMin = 17f;
        text.fontSizeMax = 24f;

        if (src != null)
        {
            text.font = src.font;
            text.fontSharedMaterial = src.fontSharedMaterial;
            text.color = src.color;
            // match size incl. auto-size range
            text.fontSize = src.fontSize;
            text.enableAutoSizing = src.enableAutoSizing;
            text.fontSizeMin = src.fontSizeMin;
            text.fontSizeMax = src.fontSizeMax;
        }

        text.text = footerNote;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;

        // Bottom-center, full width minus padding
        RectTransform rt = text.rectTransform;
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, footerBottomMargin);
        rt.sizeDelta = new Vector2(-40f, 30f);
    }

    // function: createTowerPartCards
    // purpose: Creates cards for all available tower parts.
    private void createTowerPartCards()
    {
        if (towerPartPrefab == null)
        {
            Debug.LogWarning("Tower part prefab is missing.");
            return;
        }

        if (towerPartInventory == null)
        {
            Debug.LogWarning("Tower Part Inventory is not assigned.");
        }

        // Generate base cards.
        if (basesContent != null && availableBases != null)
        {
            foreach (TowerBaseData data in availableBases)
            {
                if (data == null)
                {
                    continue;
                }

                TowerPartEntryUI entry =
                    Instantiate(towerPartPrefab, basesContent);

                entry.setBase(data);
                entry.setDetailsUI(partDetailsUI);
                entry.setTowerPartInventory(towerPartInventory);
                entry.setResourceInventory(resourceInventory);
                entry.setCraftingRunner(craftingRunner);
            }
        }

        // Generate core cards.
        if (coresContent != null && availableCores != null)
        {
            foreach (TowerCoreData data in availableCores)
            {
                if (data == null)
                {
                    continue;
                }

                TowerPartEntryUI entry =
                    Instantiate(towerPartPrefab, coresContent);

                entry.setCore(data);
                entry.setDetailsUI(partDetailsUI);
                entry.setTowerPartInventory(towerPartInventory);
                entry.setResourceInventory(resourceInventory);
                entry.setCraftingRunner(craftingRunner);
            }
        }

        // Generate head cards.
        if (headsContent != null && availableHeads != null)
        {
            foreach (TowerHeadData data in availableHeads)
            {
                if (data == null)
                {
                    continue;
                }

                TowerPartEntryUI entry =
                    Instantiate(towerPartPrefab, headsContent);

                entry.setHead(data);
                entry.setDetailsUI(partDetailsUI);
                entry.setTowerPartInventory(towerPartInventory);
                entry.setResourceInventory(resourceInventory);
                entry.setCraftingRunner(craftingRunner);
            }
        }
    }
}
