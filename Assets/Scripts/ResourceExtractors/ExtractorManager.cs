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

public class ExtractorManager : MonoBehaviour
{
    [Header("References")]
    public GameObject creationPrompt;
    public Button optionYes;
    public Button optionNo;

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
            GameObject node = Instantiate(prefab, tile.position, Quaternion.identity, worldGeneration.transform);
            node.name = prefab.name; // BuildExtractor matches on name prefix
            ClickBehavior click = node.GetComponent<ClickBehavior>();
            if (click != null)
                click.popupManager = this;
            spawned++;
        }
        Debug.Log("Spawned resource nodes: " + spawned);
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
    }

    void BuildExtractor()
    {
        if (creationPrompt != null)
        {
            // Add new extractor types here, just copy and past and follow format
            if (targetName.StartsWith("Ore Node"))
            {
                Debug.Log("Built Ore Extractor!");
                GameObject extractor = Instantiate(oreExtractor, target.transform.position, target.transform.rotation, target.transform.parent);
                Destroy(target);
            }
            else if (targetName.StartsWith("Wood Node"))
            {
                Debug.Log("Built Wood Extractor!");
                GameObject extractor = Instantiate(woodExtractor, target.transform.position, target.transform.rotation, target.transform.parent);
                Destroy(target);
            }
            creationPrompt.SetActive(false);
        }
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
