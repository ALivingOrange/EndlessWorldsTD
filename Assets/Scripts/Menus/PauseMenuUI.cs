/***************************************************************
* file: PauseMenuUI.cs
* author: Dylan Diaz
* class: CS 4700 – Game Development
* assignment: program 4
* date last modified: 12/03/2026
*
* purpose: Controls the pause menu using a configurable input
*          binding. Allows the player to pause, resume, restart,
*          or return to the main menu.
****************************************************************/

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;


// class: PauseMenuUI
// purpose: Manages the pause menu and communicates with GameManager.
public class PauseMenuUI : MonoBehaviour
{
    // variable: pausePanel
    // purpose: References the pause menu panel.
    [SerializeField] private GameObject pausePanel;

    // variable: resumeButton
    // purpose: References the Resume button.
    [SerializeField] private Button resumeButton;

    // variable: restartButton
    // purpose: References the Restart button.
    [SerializeField] private Button restartButton;

    // variable: mainMenuButton
    // purpose: References the Main Menu button.
    [SerializeField] private Button mainMenuButton;
    // variable: inventoryPanel
    // purpose: Tracks whether the inventory menu is open.
    [SerializeField] private GameObject inventoryPanel;

    // variable: craftingPanel
    // purpose: Tracks whether the crafting menu is open.
    [SerializeField] private GameObject craftingPanel;
    // variable: gameMenuController
    // purpose: Closes Inventory or Crafting when pause input is pressed.
    [SerializeField] private GameMenuController gameMenuController;

    // variable: pauseAction
    // purpose: Allows the pause key to be assigned in the Inspector.
    [SerializeField] private InputAction pauseAction =
        new InputAction("Pause", InputActionType.Button);


    // function: Awake
    // purpose: Connects the buttons and hides the pause panel.
    private void Awake()
    {
        if (resumeButton != null)
        {
            resumeButton.onClick.AddListener(ResumeGame);
        }

        if (restartButton != null)
        {
            restartButton.onClick.AddListener(RestartGame);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.AddListener(LoadMainMenu);
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }


    // function: OnEnable
    // purpose: Enables the configurable pause input.
    private void OnEnable()
    {
        pauseAction.Enable();
    }

    #if UNITY_EDITOR
        // function: Start
        // purpose: Allows direct Play scene testing in the Unity Editor.
        private void Start()
        {
            if (GameManager.Instance != null &&
                GameManager.Instance.CurrentState == GameState.MainMenu &&
                UnityEngine.SceneManagement.SceneManager
                    .GetActiveScene().name == "Play")
            {
                GameManager.Instance.TestEnterPlayState();
            }
        }
    #endif
    // function: Update
    // purpose: Detects the assigned pause input and toggles the menu.

    // function: Update
    // purpose: Handles pause input without interfering with inventory.
    private void Update()
    {
        if (!pauseAction.WasPressedThisFrame() ||
            GameManager.Instance == null)
        {
            return;
        }

        // Do not allow Escape to resume gameplay while
        // Inventory or Crafting is controlling the pause.
        bool inventoryOpen =
            inventoryPanel != null && inventoryPanel.activeSelf;

        bool craftingOpen =
            craftingPanel != null && craftingPanel.activeSelf;

        // Close Inventory or Crafting instead of opening the Pause Menu.
        if (inventoryOpen || craftingOpen)
        {
            if (gameMenuController != null)
            {
                gameMenuController.closeAllMenus();
            }

            return;
        }

        GameState state = GameManager.Instance.CurrentState;

        if (state == GameState.Play)
        {
            GameManager.Instance.PauseGame();

            if (pausePanel != null)
            {
                pausePanel.SetActive(true);
            }
        }
        else if (state == GameState.Paused)
        {
            // Only resume if the actual Pause Menu is open.
            if (pausePanel != null && pausePanel.activeSelf)
            {
                ResumeGame();
            }
        }
    }

    // function: ResumeGame
    // purpose: Resumes gameplay and hides the pause panel.
    private void ResumeGame()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        GameManager.Instance.ResumeGame();

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }


    // function: RestartGame
    // purpose: Restarts the current gameplay session.
    private void RestartGame()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        GameManager.Instance.RestartGame();
    }


    // function: LoadMainMenu
    // purpose: Returns the player to the main menu.
    private void LoadMainMenu()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        GameManager.Instance.LoadMainMenu();
    }


    // function: OnDisable
    // purpose: Disables the pause input when the controller is inactive.
    private void OnDisable()
    {
        pauseAction.Disable();
    }


    // function: OnDestroy
    // purpose: Removes button listeners and releases the input action.
    private void OnDestroy()
    {
        if (resumeButton != null)
        {
            resumeButton.onClick.RemoveListener(ResumeGame);
        }

        if (restartButton != null)
        {
            restartButton.onClick.RemoveListener(RestartGame);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.RemoveListener(LoadMainMenu);
        }

        pauseAction.Dispose();
    }
}
