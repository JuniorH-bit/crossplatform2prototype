using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds and updates the in-game UI: score, coins, health, hint messages,
/// and the Victory / Game Over screens (each with Restart and Main Menu buttons).
/// It only DISPLAYS state - the rules live in GameManager and PlayerHealth.
/// </summary>
public class GameHUD : MonoBehaviour
{
    private Text scoreText;
    private Text coinsText;
    private Text healthText;
    private Text hintText;
    private Text victorySummary;
    private Text gameOverSummary;
    private GameObject victoryPanel;
    private GameObject gameOverPanel;

    private GameManager manager;
    private PlayerHealth playerHealth;
    private float hintHideTime;

    private void Start()
    {
        UIFactory.EnsureEventSystem();

        Canvas canvas = UIFactory.CreateCanvas("HUD Canvas", transform, 10);
        BuildHud(canvas.transform);
        victoryPanel = BuildEndScreen(canvas.transform, "Victory Screen", "YOU WIN!",
                                      new Color(0.1f, 0.4f, 0.15f, 0.92f), out victorySummary);
        gameOverPanel = BuildEndScreen(canvas.transform, "Game Over Screen", "GAME OVER",
                                       new Color(0.45f, 0.05f, 0.05f, 0.92f), out gameOverSummary);
        victoryPanel.SetActive(false);
        gameOverPanel.SetActive(false);

        manager = GameManager.Instance;
        if (manager != null)
        {
            manager.ScoreChanged += RefreshStats;
            manager.ExitUnlocked += OnExitUnlocked;
            manager.ExitLockedTouched += OnExitLockedTouched;
            manager.GameWon += OnGameWon;
            manager.GameLost += OnGameLost;
        }

        playerHealth = FindFirstObjectByType<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.HealthChanged += RefreshStats;
        }

        RefreshStats();
    }

    private void OnDestroy()
    {
        if (manager != null)
        {
            manager.ScoreChanged -= RefreshStats;
            manager.ExitUnlocked -= OnExitUnlocked;
            manager.ExitLockedTouched -= OnExitLockedTouched;
            manager.GameWon -= OnGameWon;
            manager.GameLost -= OnGameLost;
        }

        if (playerHealth != null)
        {
            playerHealth.HealthChanged -= RefreshStats;
        }
    }

    private void Update()
    {
        // Hide the hint message once its time is up (unscaled so it works while paused).
        if (hintText != null && hintText.gameObject.activeSelf && Time.unscaledTime > hintHideTime)
        {
            hintText.gameObject.SetActive(false);
        }
    }

    // ---------------------------------------------------------------- building

    private void BuildHud(Transform parent)
    {
        Vector2 topLeft = new Vector2(0f, 1f);
        Vector2 topCenter = new Vector2(0.5f, 1f);
        Vector2 topRight = new Vector2(1f, 1f);

        scoreText = UIFactory.CreateText(parent, "Score Text", "Score: 0", 52, TextAnchor.UpperLeft, Color.white);
        UIFactory.SetRect(scoreText.rectTransform, topLeft, topLeft, new Vector2(30f, -20f), new Vector2(500f, 70f));

        coinsText = UIFactory.CreateText(parent, "Coins Text", "Coins: 0 / 5", 52, TextAnchor.UpperCenter,
                                         new Color(1f, 0.9f, 0.2f));
        UIFactory.SetRect(coinsText.rectTransform, topCenter, topCenter, new Vector2(0f, -20f), new Vector2(600f, 70f));

        healthText = UIFactory.CreateText(parent, "Health Text", "Health: 3 / 3", 52, TextAnchor.UpperRight,
                                          new Color(1f, 0.45f, 0.45f));
        UIFactory.SetRect(healthText.rectTransform, topRight, topRight, new Vector2(-30f, -20f), new Vector2(500f, 70f));

        hintText = UIFactory.CreateText(parent, "Hint Text", "", 56, TextAnchor.UpperCenter, Color.white);
        UIFactory.SetRect(hintText.rectTransform, topCenter, topCenter, new Vector2(0f, -110f), new Vector2(1400f, 80f));
        hintText.gameObject.SetActive(false);

        Text controls = UIFactory.CreateText(parent, "Controls Text",
                                             "A / D or Arrow Keys: Move     Space: Jump", 34,
                                             TextAnchor.LowerCenter, Color.white);
        UIFactory.SetRect(controls.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                          new Vector2(0f, 20f), new Vector2(1400f, 50f));
    }

    private GameObject BuildEndScreen(Transform parent, string name, string title, Color panelColor, out Text summary)
    {
        GameObject panel = UIFactory.CreatePanel(parent, name, panelColor);

        Text titleText = UIFactory.CreateText(panel.transform, "Title", title, 130, TextAnchor.MiddleCenter, Color.white);
        UIFactory.SetRect(titleText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                          new Vector2(0f, 220f), new Vector2(1400f, 180f));

        summary = UIFactory.CreateText(panel.transform, "Summary", "", 54, TextAnchor.MiddleCenter, Color.white);
        UIFactory.SetRect(summary.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                          new Vector2(0f, 90f), new Vector2(1400f, 100f));

        UIFactory.CreateButton(panel.transform, "Restart Button", "Restart", new Vector2(0f, -50f),
                               new Vector2(480f, 110f), new Color(0.15f, 0.55f, 0.85f), OnRestartClicked);
        UIFactory.CreateButton(panel.transform, "Main Menu Button", "Main Menu", new Vector2(0f, -190f),
                               new Vector2(480f, 110f), new Color(0.35f, 0.35f, 0.4f), OnMainMenuClicked);

        return panel;
    }

    // ---------------------------------------------------------------- updating

    private void RefreshStats()
    {
        if (manager != null)
        {
            scoreText.text = "Score: " + manager.Score;
            coinsText.text = "Coins: " + manager.CoinsCollected + " / " + manager.CoinsRequired;
        }

        if (playerHealth != null)
        {
            healthText.text = "Health: " + playerHealth.CurrentHealth + " / " + playerHealth.MaxHealth;
        }
    }

    private void ShowHint(string message, float seconds)
    {
        hintText.text = message;
        hintText.gameObject.SetActive(true);
        hintHideTime = Time.unscaledTime + seconds;
    }

    private void OnExitUnlocked()
    {
        ShowHint("Exit unlocked! Reach the green door!", 4f);
    }

    private void OnExitLockedTouched()
    {
        ShowHint("Collect all " + manager.CoinsRequired + " coins first!", 2f);
    }

    private void OnGameWon()
    {
        victorySummary.text = "Final score: " + manager.Score;
        victoryPanel.SetActive(true);
    }

    private void OnGameLost()
    {
        gameOverSummary.text = "Coins collected: " + manager.CoinsCollected + " / " + manager.CoinsRequired
                               + "    Score: " + manager.Score;
        RefreshStats();
        gameOverPanel.SetActive(true);
    }

    // ---------------------------------------------------------------- buttons

    private void OnRestartClicked()
    {
        if (manager != null) manager.RestartGame();
    }

    private void OnMainMenuClicked()
    {
        if (manager != null) manager.LoadMainMenu();
    }
}
