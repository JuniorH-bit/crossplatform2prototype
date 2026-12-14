using System;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>The three states the game can be in.</summary>
public enum GameState
{
    Playing,
    Won,
    Lost
}

/// <summary>
/// Owns the rules of the game: score, coin count, exit unlocking and win/lose state.
/// It contains NO visuals or input - other classes (HUD, Coin, ExitDoor, PlayerHealth)
/// talk to it through public methods and listen to it through events.
/// This separation of responsibilities also makes it easy to unit test.
/// </summary>
[DefaultExecutionOrder(-100)] // Runs before other scripts so Instance is ready for them.
public class GameManager : MonoBehaviour
{
    // Scene names. They MUST match the scene file names and be in Build Settings.
    public const string MainMenuScene = "MainMenu";
    public const string GameScene = "Game";

    /// <summary>Simple singleton so other scripts can find the manager easily.</summary>
    public static GameManager Instance { get; private set; }

    [Header("Rules")]
    [SerializeField] private int coinsRequired = 5;

    // ---- Read-only state (encapsulation: only this class can change these) ----
    public int CoinsRequired => coinsRequired;
    public int Score { get; private set; }
    public int CoinsCollected { get; private set; }
    public bool IsExitUnlocked { get; private set; }
    public GameState State { get; private set; } = GameState.Playing;
    public bool IsPlaying => State == GameState.Playing;

    // ---- Events: other scripts subscribe instead of the manager knowing about them ----
    public event Action ScoreChanged;
    public event Action ExitUnlocked;
    public event Action ExitLockedTouched;
    public event Action GameWon;
    public event Action GameLost;

    private void Awake()
    {
        // Only one manager may exist.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f; // Make sure a restart never begins frozen.
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    /// <summary>Called by Coin when it is collected. Adds score and may unlock the exit.</summary>
    public void AddCoin(int points)
    {
        if (!IsPlaying)
        {
            return;
        }

        CoinsCollected++;
        Score += points;
        ScoreChanged?.Invoke();

        if (!IsExitUnlocked && CoinsCollected >= coinsRequired)
        {
            IsExitUnlocked = true;
            ExitUnlocked?.Invoke();
        }
    }

    /// <summary>
    /// Called by ExitDoor. Returns true (and triggers victory) only if the exit is unlocked.
    /// </summary>
    public bool TryWin()
    {
        if (!IsPlaying)
        {
            return false;
        }

        if (!IsExitUnlocked)
        {
            ExitLockedTouched?.Invoke(); // lets the HUD show a hint
            return false;
        }

        State = GameState.Won;
        Time.timeScale = 0f; // Freeze gameplay behind the victory screen.
        GameWon?.Invoke();
        return true;
    }

    /// <summary>Called by PlayerHealth when health reaches zero.</summary>
    public void PlayerDied()
    {
        if (!IsPlaying)
        {
            return;
        }

        State = GameState.Lost;
        Time.timeScale = 0f;
        GameLost?.Invoke();
    }

    /// <summary>Reloads the current scene. Used by the Restart buttons.</summary>
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>Loads the main menu scene. Used by the Main Menu buttons.</summary>
    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(MainMenuScene);
    }
}
