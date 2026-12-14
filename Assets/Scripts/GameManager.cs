using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Playing,
    Won,
    Lost
}

[DefaultExecutionOrder(-100)] 
public class GameManager : MonoBehaviour
{
    public const string MainMenuScene = "MainMenu";
    public const string GameScene = "Game";

    public static GameManager Instance { get; private set; }

    [Header("Rules")]
    [SerializeField] private int coinsRequired = 5;

    public int CoinsRequired => coinsRequired;
    public int Score { get; private set; }
    public int CoinsCollected { get; private set; }
    public bool IsExitUnlocked { get; private set; }
    public GameState State { get; private set; } = GameState.Playing;
    public bool IsPlaying => State == GameState.Playing;

    public event Action ScoreChanged;
    public event Action ExitUnlocked;
    public event Action ExitLockedTouched;
    public event Action GameWon;
    public event Action GameLost;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f; 
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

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

    public bool TryWin()
    {
        if (!IsPlaying)
        {
            return false;
        }

        if (!IsExitUnlocked)
        {
            ExitLockedTouched?.Invoke(); 
            return false;
        }

        State = GameState.Won;
        Time.timeScale = 0f; 
        GameWon?.Invoke();
        return true;
    }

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

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(MainMenuScene);
    }
}
