/***************************************************************
*file: GameManager.cs
*author: Octavio Munoz
*class: CS 4700 – Game Development
*assignment: program 4
*date last modified: 12/05/2026
*
*purpose: Coordinator responsible for tracking shared states and values that many other scripts rely on. 
*         Always loaded regardless of active scenes (in its own persistent scene)
****************************************************************/
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


// enum: GameState
// purpose: The various states the game can be in.
public enum GameState
{
    MainMenu,
    Loading,
    Play,
    Paused,
    GameOver
}


[RequireComponent(typeof(ResourceInventory))]
[RequireComponent(typeof(MusicPlayer))]
public class GameManager : MonoBehaviour
{


    // variable: Instance
    // purpose: Provides access to the GameManager instance.
    public static GameManager Instance { get; private set; }

    // variable: resInventory
    // purpose: Stores the players resource inventory.
    public ResourceInventory resInventory { get; private set; }



    // variable: CurrentState
    // purpose: Stores current GameState.
    public GameState CurrentState { get; private set; }


    // event: OnGameStateChanged
    // purpose: Notifies other systems when the game state changes.
    public event System.Action<GameState> OnGameStateChanged;



    // variable: gameOverCoroutine
    // purpose: Tracks the delayed Game Over coroutine to stop it when changing scenes
    private Coroutine gameOverCoroutine;

    // variable: Music
    // purpose: Plays music and the boss alarm
    public MusicPlayer Music { get; private set; }

    // variables: Kills and BossKills
    // purpose: Score for this run (shown on game over)
    public int Kills { get; private set; }
    public int BossKills { get; private set; }

    // function: InitializeGameManager
    // purpose: Creates GameManager automatically when game starts, regardless of scene.
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InitializeGameManager()
    {
        if (Instance != null)
            return;

        GameObject managerObject = new GameObject("GameManager");
        managerObject.AddComponent<GameManager>();
    }



    // function: Awake
    // purpose: Ensures that only one GameManager exists and keeps it
    // active when Unity changes scenes.
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        resInventory = GetComponent<ResourceInventory>();
        Music = GetComponent<MusicPlayer>();
        EnemyHealth.OnEnemyKilled += CountKill;
    }

    // function: OnDestroy
    // purpose: Unsubscribes from kill event
    private void OnDestroy()
    {
        if (Instance == this) EnemyHealth.OnEnemyKilled -= CountKill;
    }

    // function: CountKill
    // purpose: Counts... kills... during play (for score at the end)
    private void CountKill(EnemyData data, Vector3 pos)
    {
        if (CurrentState != GameState.Play) return;
        if (data != null && data.isBoss) BossKills++;
        else Kills++;
    }

    // function: ResetScore
    // purpose: Zeroes score for a new run
    private void ResetScore()
    {
        Kills = 0;
        BossKills = 0;
    }


    // function: Start
    // purpose: Sets initial game state
    private void Start()
    {
        CurrentState = GameState.MainMenu;
    }



    // function: ChangeState
    // purpose: Changes the current state of the game.
    private void ChangeState(GameState newState)
    {
        if (CurrentState == newState)
            return;

        CurrentState = newState;

        Debug.Log("Game state changed to: " + CurrentState);

        OnGameStateChanged?.Invoke(CurrentState);
    }



    // only added for testing
#if UNITY_EDITOR
    public void TestEnterPlayState()
    {
        ChangeState(GameState.Play);
    }
#endif



    // function: LoadMainMenu
    // purpose: Loads the main menu scene.
    public void LoadMainMenu()
    {
        CancelDelayedGameOver();

        Time.timeScale = 1f;
        Music.Stop();
        ChangeState(GameState.MainMenu);
        SceneManager.LoadScene("MainMenuScene");
    }



    // function: StartGame
    // purpose: Loads the gameplay scene.
    public void StartGame()
    {
        CancelDelayedGameOver();
        resInventory.clear();
        ResetScore();

        Time.timeScale = 1f;
        ChangeState(GameState.Loading);
        SceneManager.LoadScene("Play");

        // Temporary until proper loading is implemented.
        ChangeState(GameState.Play);
        Music.Stop(); // spawner picks the mood
    }



    // function: RestartGame
    // purpose: Restarts the current gameplay session.
    public void RestartGame()
    {
        CancelDelayedGameOver();
        resInventory.clear();
        ResetScore();

        Time.timeScale = 1f;
        ChangeState(GameState.Loading);

        SceneManager.LoadScene("Play");

        // Temporary until proper loading is implemented.
        ChangeState(GameState.Play);
        Music.Stop(); // spawner picks the mood
    }



    // function: PauseGame
    // purpose: Pauses gameplay.
    public void PauseGame()
    {
        if (CurrentState == GameState.Play)
        {
            ChangeState(GameState.Paused);
            Time.timeScale = 0f;
        }
    }



    // function: ResumeGame
    // purpose: Resumes gameplay.
    public void ResumeGame()
    {
        if (CurrentState == GameState.Paused)
        {
            Time.timeScale = 1f;
            ChangeState(GameState.Play);
        }
    }



    // function: HandleBaseHealthChanged
    // purpose: Receives player's base health and triggers GameOver when depleted.
    public void HandleBaseHealthChanged(float currentHealth)
    {
        if (CurrentState == GameState.Play && currentHealth <= 0f)
        {
            EndGame();
        }
    }



    // function: EndGame
    // purpose: Switches game to GameOver state.
    public void EndGame()
    {
        if (CurrentState == GameState.GameOver)
            return;

        Time.timeScale = 1f;
        Music.Stop(); // cut for game over sound (again, IF I HAD ONE!!)
        ChangeState(GameState.GameOver);

        gameOverCoroutine = StartCoroutine(DelayedGameOver());
    }



    // function: DelayedGameOver
    // purpose: Delays the gameover game pause for a few seconds.
    private IEnumerator DelayedGameOver()
    {
        yield return new WaitForSeconds(3f);

        Time.timeScale = 0f;

    }


    // function: CancelDelayedGameOver
    // purpose: Stops the delayed Game Over freeze when the game changes scenes
    private void CancelDelayedGameOver()
    {
        if (gameOverCoroutine != null)
        {
            StopCoroutine(gameOverCoroutine);
            gameOverCoroutine = null;

        }
    }


}
