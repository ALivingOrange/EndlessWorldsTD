/***************************************************************
* file: GameMenuController.cs
* author: Dylan Diaz
* class: CS 4700 - Game Development
* assignment: Endless Worlds TD
* date last modified: 12/04/2026
*
* purpose: Opens and closes the inventory and crafting menus
*          using configurable input bindings. Pauses gameplay
*          while either menu is open and manages the resource HUD.
****************************************************************/

using UnityEngine;
using UnityEngine.InputSystem;

// class: GameMenuController
// purpose: Controls inventory, crafting, and their pause state.
public class GameMenuController : MonoBehaviour
{
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private GameObject craftingPanel;
    [SerializeField] private GameObject resourceText;
    // variable: menuDarkOverlay
    // purpose: Darkens the gameplay background while a menu is open.
    [SerializeField] private GameObject menuDarkOverlay;
    [SerializeField] private InputAction toggleInventoryAction;
    [SerializeField] private InputAction toggleCraftingAction;

    // variable: menusPausedGame
    // purpose: Tracks whether these menus initiated the pause.
    private bool menusPausedGame = false;


    // function: Awake
    // purpose: Starts with both menus hidden.
    private void Awake()
    {
        closeAllMenus();
    }


    // function: OnEnable
    // purpose: Enables the configurable input actions.
    private void OnEnable()
    {
        toggleInventoryAction.Enable();
        toggleCraftingAction.Enable();
    }


    // function: OnDisable
    // purpose: Disables input and releases a menu-owned pause.
    private void OnDisable()
    {
        toggleInventoryAction.Disable();
        toggleCraftingAction.Disable();

        closeAllMenus();
    }


    // function: Update
    // purpose: Detects input for opening and closing menus.
    private void Update()
    {
        if (toggleInventoryAction.WasPressedThisFrame())
        {
            toggleInventory();
        }

        if (toggleCraftingAction.WasPressedThisFrame())
        {
            toggleCrafting();
        }
    }


    // function: toggleInventory
    // purpose: Opens or closes the inventory menu.
    public void toggleInventory()
    {
        if (inventoryPanel == null)
        {
            return;
        }

        if (inventoryPanel.activeSelf)
        {
            closeAllMenus();
        }
        else
        {
            openMenu(inventoryPanel);
        }
    }


    // function: toggleCrafting
    // purpose: Opens or closes the crafting menu.
    public void toggleCrafting()
    {
        if (craftingPanel == null)
        {
            return;
        }

        if (craftingPanel.activeSelf)
        {
            closeAllMenus();
        }
        else
        {
            openMenu(craftingPanel);
        }
    }


    // function: openMenu
    // purpose: Displays the chosen menu and pauses gameplay.
    private void openMenu(GameObject menuToOpen)
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        // Do not open menus during an unrelated pause,
        // Game Over, or the Main Menu.
        if (!menusPausedGame &&
            GameManager.Instance.CurrentState != GameState.Play)
        {
            return;
        }

        // Hide both menus before displaying the requested one.
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }

        if (craftingPanel != null)
        {
            craftingPanel.SetActive(false);
        }

        menuToOpen.SetActive(true);
        updateResourceHUD();

        // Only pause once, even when switching menus.
        if (!menusPausedGame)
        {
            GameManager.Instance.PauseGame();

            menusPausedGame =
                GameManager.Instance.CurrentState == GameState.Paused;
        }
    }


    // function: closeAllMenus
    // purpose: Closes both menus and resumes only a pause
    //          initiated by this controller.
    public void closeAllMenus()
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }

        if (craftingPanel != null)
        {
            craftingPanel.SetActive(false);
        }

        updateResourceHUD();

        if (menusPausedGame)
        {
            menusPausedGame = false;

            if (GameManager.Instance != null &&
                GameManager.Instance.CurrentState == GameState.Paused)
            {
                GameManager.Instance.ResumeGame();
            }
        }
    }



    // function: updateResourceHUD
    // purpose: Hides the resource HUD and displays the dark
    //          overlay while Inventory or Crafting is open.
    private void updateResourceHUD()
    {
        bool menuOpen =
            (inventoryPanel != null && inventoryPanel.activeSelf) ||
            (craftingPanel != null && craftingPanel.activeSelf);

        // Hide the resource counter while a menu is open.
        if (resourceText != null)
        {
            resourceText.SetActive(!menuOpen);
        }

        // Darken gameplay behind the open menu.
        if (menuDarkOverlay != null)
        {
            menuDarkOverlay.SetActive(menuOpen);
        }
    }
}
