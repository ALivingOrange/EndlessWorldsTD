
/***************************************************************
* file: TowerPlacement.cs
* author: Dylan Diaz
* class: CS 4700 - Game Development
* assignment: Endless Worlds TD
* date last modified: 11/27/2026
*
* purpose: Handles selecting map tiles for tower placement.
*          Will later connect selected tiles to tower crafting,
*          inventory, and construction systems.
****************************************************************/

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class TowerPlacement : MonoBehaviour
{
    [SerializeField] private WorldGeneration worldGeneration;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private GameObject towerPlacementPanel;

    // occupiedTiles marks tiles taken up by towers or the player base
    private HashSet<WorldTiles> occupiedTiles = new HashSet<WorldTiles>();
    private WorldTiles selectedTileForPlacement;
    // function: Update
    // purpose: Detects mouse clicks and selects a world tile.
    private void Update()
    {
        // No towers until the base is down
        if (BasePlacement.BlocksInput)
        {
            return;
        }
        if (towerPlacementPanel != null && towerPlacementPanel.activeSelf)
        {
            return;
        }
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        // Prevent clicking through UI elements.
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (worldGeneration == null || mainCamera == null)
        {
            return;
        }

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        // Converts the mouse position to a world position.
        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(
            new Vector3(mousePosition.x, mousePosition.y,
            -mainCamera.transform.position.z));

        WorldTiles selectedTile =
            worldGeneration.GetTileAt(new Vector2(worldPosition.x, worldPosition.y));

        if (selectedTile == null)
        {
            Debug.Log("Clicked outside the map.");
            return;
        }


        if (!canPlaceTower(selectedTile))
        {
            Debug.Log("Cannot place tower here. Terrain: " +
                      selectedTile.terrainType);
            return;
        }

        Debug.Log("Valid tower placement tile: " +
            selectedTile.position +
            " | Terrain: " + selectedTile.terrainType);
        selectedTileForPlacement = selectedTile;
        towerPlacementPanel.SetActive(true);

    }

    // function: canPlaceTower
    // purpose: Checks whether a selected tile allows tower placement.
    private bool canPlaceTower(WorldTiles tile)
    {
        if (tile == null) // can't place on nonexistent
        {
            return false;
        }

        if (tile.terrainType == TerrainType.Water ||
            tile.terrainType == TerrainType.Cliff) // can't place on water or impassable
        {
            return false;
        }

        if (tile.hasResource) // can't place on resource tiles
        {
            return false;
        }

        if (occupiedTiles.Contains(tile)) // can't place on occupied tiles
        {
            return false;
        }

        return true;
    }
    // function: getSelectedTile
    // purpose: Returns the tile currently selected for tower placement.
    public WorldTiles getSelectedTile()
    {
        return selectedTileForPlacement;
    }
    // function: isSelectedTileValid
    // purpose: Verifies the selected tile still permits tower placement.
    public bool isSelectedTileValid()
    {
        return canPlaceTower(selectedTileForPlacement);
    }
    // function: confirmPlacement
    // purpose: Occupies the selected tile until the new tower dies.
    public void confirmPlacement(TowerBaseManager tower)
    {
        if (selectedTileForPlacement != null)
        {
            WorldTiles tile = selectedTileForPlacement;
            occupiedTiles.Add(tile);
            tower.Died += () => occupiedTiles.Remove(tile);
            selectedTileForPlacement = null;
        }
    }

    // function: markOccupied
    // purpose: Blocks towers on a tile used by something else (e.g. the player's base).
    public void markOccupied(WorldTiles tile)
    {
        if (tile != null)
        {
            occupiedTiles.Add(tile);
        }
    }

    // function: cancelPlacement
    // purpose: Clears the selected tile without placing a tower.
    public void cancelPlacement()
    {
        selectedTileForPlacement = null;
        towerPlacementPanel.SetActive(false);
    }
}
