/***************************************************************
*file: TowerFactory.cs
*author: G. Valdiviez
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 11/14/2026
*
*purpose: Deals with the construction of the towers.
*         Takes in the data of three tower parts and forms them into a singular tower.
*
****************************************************************/
using Unity.VisualScripting;
using UnityEngine;

public class TowerFactory : MonoBehaviour
{
    [Header("Testing Fields")]
    public TowerBaseData towerBase;
    public TowerCoreData towerCore;
    public TowerHeadData towerHead;
    [Header("Testing Options")]
    [SerializeField] private bool spawnTestTower = false;


    // function: CreateTower
    // Purpose: This is the function that'll actually make the tower units.
    //          We make the TowerBaseManager GameObject which takes the TowerBaseData parameter.
    //          After which we also make a core and a head with the TowerCoreData and TowerHeadData objects
    //          We use the TowerBaseManager's AttachCore/AttachHead function to... attach the tower parts, returning the TowerBaseObject when everything's finished.
    public TowerBaseManager CreateTower(TowerBaseData baseData, TowerCoreData coreData, TowerHeadData headData, Vector3 spawnPosition)
    {
        GameObject baseObject = Instantiate(baseData.basePrefab, spawnPosition, Quaternion.identity);

        TowerBaseManager baseManager = baseObject.GetComponent<TowerBaseManager>();
        baseManager.baseData = baseData;

        GameObject coreObject = Instantiate(coreData.corePrefab);
        TowerCoreManager coreManager = coreObject.GetComponent<TowerCoreManager>();
        coreManager.coreData = coreData;
        baseManager.AttachCore(coreManager);

        GameObject headObject = Instantiate(headData.headPrefab);
        TowerHeadManager headManager = headObject.GetComponent<TowerHeadManager>();
        headManager.headData = headData;
        baseManager.AttachHead(headManager);

        return baseManager;
    }

    // Function: BeginTowerOrientation
    // Purpose:  Disables automatic tower behavior while player chooses the head's orientation
    public void BeginTowerOrientation(TowerBaseManager tower)
    {
        if (tower == null)
        {
            return;
        }

        tower.BeginPlacement();
    }

    // Function: RotateTower
    // Purpose:  Rotates the tower head toward a specified world position and updates its default orientation
    //           Falls in line with what direction the player wants it to be in.
    public void RotateTower(TowerBaseManager tower, Vector3 cursorPosition)
    {
        if (tower == null || tower.attachedHead == null || tower.attachedHead.partToRotate == null || !tower.IsPlacing)
        {
            return;
        }

        Vector2 direction = cursorPosition - tower.attachedHead.partToRotate.position;

        if (direction.sqrMagnitude < 0.0001f)
        {
            return;
        }

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        tower.attachedHead.SetOrientation(angle);
    }

    // Function: ConfirmTowerOrientation
    // Purpose:  Finalizes the tower's orientation and enables normal tower behavior
    public void ConfirmTowerOrientation(TowerBaseManager tower)
    {
        if (tower == null || !tower.IsTowerComplete())
        {
            return;
        }

        tower.ConfirmPlacement();
    }


    // function: CreateTowerBase
    // purpose: Creates the base of a tower without
    //          attaching a core or head.
    public TowerBaseManager CreateTowerBase(
        TowerBaseData baseData,
        Vector3 spawnPosition)
    {
        if (baseData == null || baseData.basePrefab == null)
        {
            return null;
        }

        GameObject baseObject = Instantiate(
            baseData.basePrefab,
            spawnPosition,
            Quaternion.identity
        );

        TowerBaseManager baseManager =
            baseObject.GetComponent<TowerBaseManager>();

        if (baseManager == null)
        {
            Destroy(baseObject);
            return null;
        }

        baseManager.baseData = baseData;

        // Keep the unfinished tower inactive.
        BeginTowerOrientation(baseManager);

        return baseManager;
    }

    // function: AttachTowerCore
    // purpose: Attaches a crafted core to an existing
    //          tower base during construction.
    public bool AttachTowerCore(
        TowerBaseManager tower,
        TowerCoreData coreData)
    {
        if (tower == null ||
            coreData == null ||
            coreData.corePrefab == null ||
            tower.attachedCore != null)
        {
            return false;
        }

        GameObject coreObject =
            Instantiate(coreData.corePrefab);

        TowerCoreManager coreManager =
            coreObject.GetComponent<TowerCoreManager>();

        if (coreManager == null)
        {
            Destroy(coreObject);
            return false;
        }

        coreManager.coreData = coreData;

        tower.AttachCore(coreManager);

        if (tower.attachedCore != coreManager)
        {
            Destroy(coreObject);
            return false;
        }

        return true;
    }

    // function: AttachTowerHead
    // purpose: Attaches a crafted head to an existing
    //          tower base during construction.
    public bool AttachTowerHead(
        TowerBaseManager tower,
        TowerHeadData headData)
    {
        if (tower == null ||
            headData == null ||
            headData.headPrefab == null ||
            tower.attachedHead != null)
        {
            return false;
        }

        GameObject headObject =
            Instantiate(headData.headPrefab);

        TowerHeadManager headManager =
            headObject.GetComponent<TowerHeadManager>();

        if (headManager == null)
        {
            Destroy(headObject);
            return false;
        }

        headManager.headData = headData;

        tower.AttachHead(headManager);

        if (tower.attachedHead != headManager)
        {
            Destroy(headObject);
            return false;
        }

        return true;
    }

    // function: Start
    // purpose: Spawns a test tower only when testing is enabled.
    void Start()
    {
        if (spawnTestTower)
        {
            CreateTower(towerBase, towerCore, towerHead, Vector3.zero);
        }
}   

    // Update is called once per frame
    void Update()
    {
        
    }
}
