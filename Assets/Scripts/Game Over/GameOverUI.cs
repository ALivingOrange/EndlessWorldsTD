
/***************************************************************
* file: GameOverUI.cs
* author: Dylan Diaz
* class: CS 4700 - Game Development
* assignment: Endless Worlds TD
* date last modified: 12/05/2026
*
* purpose: Controls the Game Over screen, allowing the player
*          to restart the game or return to the main menu.
*          Shows enemies and bosses killed.
****************************************************************/

using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText; // empty = cloned from title

    // function: retryGame
    // purpose: Tells the game manager to restart the gameplay scene.
    public void retryGame() { GameManager.Instance.RestartGame(); }

    // function: returnToMainMenu
    // purpose: Tells the game manager to load the main menu scene.
    public void returnToMainMenu() { GameManager.Instance.LoadMainMenu(); }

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
            ShowScore();
        }
    }

    // function: OnEnable
    // purpose: Refreshes score when panel shows
    private void OnEnable() { ShowScore(); }

    // function: ShowScore
    // purpose: Writes kill counts to score text
    private void ShowScore()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null) return;
        if (scoreText == null) scoreText = MakeScoreText();
        if (scoreText == null) return;
        scoreText.text = $"Enemies killed: {gm.Kills}\nBosses killed: {gm.BossKills}";
    }

    // function: MakeScoreText
    // purpose: Clones title style into a smaller line below it
    private TMP_Text MakeScoreText()
    {
        Transform title = transform.Find("GameOverTitle");
        if (title == null) return null;

        GameObject obj = Instantiate(title.gameObject, transform);
        obj.name = "ScoreText";
        RectTransform rt = (RectTransform)obj.transform;
        rt.anchoredPosition = new Vector2(0f, 60f); // between title and retry
        rt.sizeDelta = new Vector2(700f, 80f);

        TMP_Text text = obj.GetComponent<TMP_Text>();
        text.fontSize = 32;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        return text;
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