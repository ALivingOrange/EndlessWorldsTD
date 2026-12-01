
/***************************************************************
* file: GameOverUI.cs
* author: Dylan Diaz
* class: CS 4700 - Game Development
* assignment: Endless Worlds TD
* date last modified: 11/29/2026
*
* purpose: Controls the Game Over screen, allowing the player
*          to restart the game or return to the main menu.
****************************************************************/

using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    // function: retryGame
    // purpose: Restarts the currently active gameplay scene.
    public void retryGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // function: returnToMainMenu
    // purpose: Loads the main menu scene.
    public void returnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }

    // function: Start
    // purpose: Connects the Game Over UI to the GameManager.
    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged += onGameStateChanged;
            onGameStateChanged(GameManager.Instance.CurrentState);
        }
    }

    // function: onGameStateChanged
    // purpose: Shows the Game Over screen when the game ends.
    private void onGameStateChanged(GameState newState)
    {
        if (newState == GameState.GameOver)
        {
            gameObject.SetActive(true);
        }
    }

    // function: OnDestroy
    // purpose: Removes the event listener when this UI is destroyed.
    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged -= onGameStateChanged;
        }
    }

}