/***************************************************************
*file: ExtractorManager.cs
*author: J. Johnson & Ethan Buff
*class: CS 4700 – Game Development
*assignment: Endless Worlds TD
*date last modified: 12/05/2026
*
*purpose: Manages resource node and extractor popup and instantiation.
*
****************************************************************/
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Text;
using TMPro;

public class ExtractorManager : MonoBehaviour
{
    [Header("References")]
    public GameObject creationPrompt;
    public Button optionYes;
    public Button optionNo;
    [SerializeField] private TMP_Text promptText; // PromptTitle
    [Header("Build Costs")]
    [SerializeField] private ResourceCost[] oreExtractorCost;
    [SerializeField] private ResourceCost[] woodExtractorCost;

    [Header("Extractor Types")]
    public GameObject oreExtractor;
    public GameObject woodExtractor;

    [Header("Node Spawning")]
    [SerializeField] private WorldGeneration worldGeneration;
    public GameObject oreNode;
    public GameObject woodNode;

    private GameObject target;
    private string targetName;

    public static ExtractorManager Popup;

    void Awake()
    {
        Popup = this;
    }

    void OnEnable()
    {
        if (worldGeneration == null)
            return;
        worldGeneration.Generated += SpawnNodes;
        // Catch a world generated before we subscribed
        if (worldGeneration.Tiles.Count > 0)
            SpawnNodes();
    }

    void OnDisable()
    {
        if (worldGeneration != null)
            worldGeneration.Generated -= SpawnNodes;
    }

    void OnDestroy()
    {
        if (Popup == this)
            Popup = null;
    }

    // Spawns a random node on each resource tile
    void SpawnNodes()
    {
        if (oreNode == null || woodNode == null)
        {
            Debug.LogError("ExtractorPopupManager is missing node prefabs.");
            return;
        }
        int spawned = 0;
        foreach (WorldTiles tile in worldGeneration.Tiles)
        {
            if (!tile.hasResource)
                continue;
            GameObject prefab = Random.value < 0.5f ? oreNode : woodNode;
            SpawnNode(prefab, tile.position, worldGeneration.transform);
            spawned++;
        }
        Debug.Log("Spawned resource nodes: " + spawned);
    }

    // function: SpawnNode
    // purpose: Places a clickable node; also used when an extractor dies
    public GameObject SpawnNode(GameObject prefab, Vector3 position, Transform parent)
    {
        GameObject node = Instantiate(prefab, position, Quaternion.identity, parent);
        node.name = prefab.name; // BuildExtractor matches on name prefix
        ClickBehavior click = node.GetComponent<ClickBehavior>();
        if (click != null)
            click.popupManager = this;
        return node;
    }

    void Start()
    {
        if (creationPrompt != null)
        {
            creationPrompt.SetActive(false);
        }
        // Determines what occurs on click of each option
        optionYes.onClick.AddListener(BuildExtractor);
        optionNo.onClick.AddListener(CancelCreation);
    }

    public void Appear(GameObject selected)
    {
        // Code for the popup appearing and making sure the selected node is the one that is being the target
        target = selected;
        targetName = target.name;
        Debug.Log(target.name + " Selected!");
        if (creationPrompt != null)
        {
            creationPrompt.SetActive(true);
        }
        SetPromptText("Create an Extractor Here?");
    }

    // function: SetPromptText
    // purpose: Prompt message plus cost line
    void SetPromptText(string message)
    {
        if (promptText == null)
            return;
        string cost = CostText(CostFor(targetName));
        promptText.text = cost.Length > 0 ? message + "\nCost: " + cost : message;
    }

    // function: CostFor
    // purpose: Build cost for a node name
    ResourceCost[] CostFor(string nodeName)
    {
        if (nodeName == null) return null;
        if (nodeName.StartsWith("Ore Node")) return oreExtractorCost;
        if (nodeName.StartsWith("Wood Node")) return woodExtractorCost;
        return null;
    }

    // function: CostText
    // purpose: "Ore 3, Wood 2" style list
    string CostText(ResourceCost[] costs)
    {
        if (costs == null) return "";
        StringBuilder sb = new StringBuilder();
        foreach (ResourceCost c in costs)
        {
            if (c == null || c.getResource() == null || c.getAmount() <= 0) continue;
            if (sb.Length > 0) sb.Append(", ");
            sb.Append(c.getResource().getDisplayName()).Append(' ').Append(c.getAmount());
        }
        return sb.ToString();
    }

    // function: TrySpend
    // purpose: Spends all costs only if every one is affordable
    bool TrySpend(ResourceCost[] costs)
    {
        if (costs == null) return true;
        ResourceInventory inv = GameManager.Instance != null ? GameManager.Instance.resInventory : null;
        if (inv == null) return true; // no inventory (test scene): free
        foreach (ResourceCost c in costs)
            if (c != null && c.getResource() != null && inv.getResource(c.getResource()) < c.getAmount())
                return false;
        foreach (ResourceCost c in costs)
            if (c != null && c.getResource() != null && c.getAmount() > 0)
                inv.spendResource(c.getResource(), c.getAmount());
        return true;
    }

    void BuildExtractor()
    {
        if (creationPrompt == null || target == null)
            return;

        GameObject extractorPrefab = null;
        GameObject nodePrefab = null;
        // New extractor types would be added here like these
        if (targetName.StartsWith("Ore Node")) { extractorPrefab = oreExtractor; nodePrefab = oreNode; }
        else if (targetName.StartsWith("Wood Node")) { extractorPrefab = woodExtractor; nodePrefab = woodNode; }
        if (extractorPrefab == null)
            return;

        if (!TrySpend(CostFor(targetName)))
        {
            Debug.Log("Not enough resources for extractor.");
            SetPromptText("Not enough resources!");
            return; // keep prompt open
        }

        GameObject extractor = Instantiate(extractorPrefab, target.transform.position, target.transform.rotation, target.transform.parent);
        RescourceGeneration gen = extractor.GetComponent<RescourceGeneration>();
        if (gen != null)
            gen.nodePrefab = nodePrefab;
        Debug.Log("Built " + extractorPrefab.name + "!");
        Destroy(target);
        creationPrompt.SetActive(false);
    }

    void CancelCreation()
    {
        // Cancels prompt if no is clicked
        if (creationPrompt != null)
        {
            Debug.Log("Cancelled!");
            creationPrompt.SetActive(false);
        }
    }

    void Update()
    {

    }
}
