/***************************************************************
* file: StarterParts.cs
* author: Dylan Diaz
* class: CS 4700 - Game Development
* assignment: Endless Worlds TD
* date last modified: 12/05/2026
*
* purpose: Gives the player starting tower parts.
*
****************************************************************/

using UnityEngine;

public class StarterParts : MonoBehaviour
{
    [SerializeField]
    private TowerPartInventory towerPartInventory;

    [SerializeField]
    private TowerBaseData starterBase;

    [SerializeField]
    private TowerCoreData starterCore;

    [SerializeField]
    private TowerHeadData starterHead;

    [SerializeField]
    private int baseCount = 5;

    [SerializeField]
    private int coreCount = 5;

    [SerializeField]
    private int headCount = 5;

    // function: Start
    // purpose: Adds starter parts to inventory
    private void Start()
    {
        if (towerPartInventory == null)
        {
            Debug.LogWarning("Tower Part Inventory is not assigned.");
            return;
        }

        if (starterBase != null)
        {
            towerPartInventory.addBase(starterBase, baseCount);
        }

        if (starterCore != null)
        {
            towerPartInventory.addCore(starterCore, coreCount);
        }

        if (starterHead != null)
        {
            towerPartInventory.addHead(starterHead, headCount);
        }
    }
}
