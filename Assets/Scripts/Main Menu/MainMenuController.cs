
/***************************************************************
* file: MainMenuController.cs
* author: Dylan Diaz
* class: CS 4700 - Game Development
* assignment: Endless Worlds TD
* date last modified: 11/29/2026
*
* purpose: Controls the main menu buttons, allowing players
*          to start the game or exit the application.
****************************************************************/

using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "PlacementTestScene";

    // function: playGame
    // purpose: Loads the selected gameplay scene.
    public void playGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    // function: quitGame
    // purpose: Exits the application.
    public void quitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }
}