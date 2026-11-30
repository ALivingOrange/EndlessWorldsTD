
/***************************************************************
* file: GameOverController.cs
* author: Dylan Diaz
* class: CS 4700 - Game Development
* assignment: Endless Worlds TD
* date last modified: 11/29/2026
*
* purpose: Listens for GameManager state changes and displays
*          the Game Over screen when the game ends.
****************************************************************/

using UnityEngine;

public class GameOverController : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;

    // function: Start
    // purpose: Subscribes to GameManager state changes.
    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged += onGameStateChanged;
            onGameStateChanged(GameManager.Instance.CurrentState);
        }
    }

    // function: onGameStateChanged
    // purpose: Displays the Game Over UI when the game ends.
    private void onGameStateChanged(GameState newState)
    {
        if (newState == GameState.GameOver)
        {
            gameOverPanel.SetActive(true);
        }
        else
        {
            gameOverPanel.SetActive(false);
        }
    }

    // function: OnDestroy
    // purpose: Unsubscribes to prevent duplicate event listeners.
    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged -= onGameStateChanged;
        }
    }
}