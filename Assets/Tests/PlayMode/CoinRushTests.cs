using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;

/// <summary>
/// Automated Unity Test Framework (PlayMode) tests for Coin Rush.
/// Category names in the comments: UNIT, REGRESSION, ACCEPTANCE.
/// Run them in Window > General > Test Runner > PlayMode > Run All.
/// </summary>
public class CoinRushTests
{
    private readonly List<GameObject> spawned = new List<GameObject>();

    // ------------------------------------------------------------------ setup / helpers

    [SetUp]
    public void SetUp()
    {
        Time.timeScale = 1f;
    }

    [TearDown]
    public void TearDown()
    {
        // Destroy in reverse order; DestroyImmediate so GameManager.Instance is cleared before the next test.
        for (int i = spawned.Count - 1; i >= 0; i--)
        {
            if (spawned[i] != null)
            {
                Object.DestroyImmediate(spawned[i]);
            }
        }

        spawned.Clear();

        foreach (EventSystem es in Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None))
        {
            Object.DestroyImmediate(es.gameObject);
        }

        Time.timeScale = 1f;
    }

    private GameObject Make(string objectName)
    {
        GameObject go = new GameObject(objectName);
        spawned.Add(go);
        return go;
    }

    private GameManager CreateGameManager()
    {
        return Make("GameManager").AddComponent<GameManager>();
    }

    private void CreateGround(Vector2 center, Vector2 size)
    {
        GameObject ground = Make("Ground");
        ground.transform.position = center;
        ground.AddComponent<BoxCollider2D>().size = size;
    }

    private PlayerController CreatePlayer(Vector2 position)
    {
        GameObject go = Make("Player");
        go.transform.position = position;
        PlayerController player = go.AddComponent<PlayerController>();
        go.GetComponent<BoxCollider2D>().size = new Vector2(0.8f, 1f);
        player.UseKeyboardInput = false; // Tests drive the player through code, not the keyboard.
        return player;
    }

    private Coin CreateCoin(Vector2 position)
    {
        GameObject go = Make("Coin");
        go.transform.position = position;
        go.AddComponent<CircleCollider2D>().radius = 0.4f; // Collider first: Coin requires one.
        return go.AddComponent<Coin>();
    }

    private ExitDoor CreateExit(Vector2 position)
    {
        GameObject go = Make("Exit");
        go.transform.position = position;
        go.AddComponent<BoxCollider2D>().size = new Vector2(1.2f, 2f);
        return go.AddComponent<ExitDoor>();
    }

    private Hazard CreateHazard(Vector2 position, int damage, bool kill)
    {
        GameObject go = Make("Hazard");
        go.transform.position = position;
        go.AddComponent<BoxCollider2D>().size = new Vector2(1f, 1f);
        Hazard hazard = go.AddComponent<Hazard>();
        hazard.Configure(damage, kill);
        return hazard;
    }

    private void CollectFiveCoins(GameManager gm)
    {
        for (int i = 0; i < gm.CoinsRequired; i++)
        {
            gm.AddCoin(10);
        }
    }

    // ------------------------------------------------------------------ 1. COIN COLLECTION -> SCORE

    // UNIT
    [Test]
    public void Coin_Collect_IncreasesScore()
    {
        GameManager gm = CreateGameManager();
        Coin coin = CreateCoin(Vector2.zero);

        Assert.AreEqual(0, gm.Score);
        Assert.IsTrue(coin.Collect());

        Assert.AreEqual(coin.ScoreValue, gm.Score);
        Assert.AreEqual(1, gm.CoinsCollected);
    }

    // REGRESSION: a coin must never be counted twice.
    [Test]
    public void Coin_CollectedTwice_OnlyScoresOnce()
    {
        GameManager gm = CreateGameManager();
        Coin coin = CreateCoin(Vector2.zero);

        Assert.IsTrue(coin.Collect());
        Assert.IsFalse(coin.Collect());

        Assert.AreEqual(1, gm.CoinsCollected);
        Assert.AreEqual(coin.ScoreValue, gm.Score);
    }

    // ------------------------------------------------------------------ 2. DAMAGE -> HEALTH

    // UNIT
    [Test]
    public void PlayerHealth_TakeDamage_DecreasesHealth()
    {
        CreateGameManager();
        PlayerHealth health = CreatePlayer(Vector2.zero).GetComponent<PlayerHealth>();

        Assert.AreEqual(3, health.CurrentHealth);
        Assert.IsTrue(health.TakeDamage(1));
        Assert.AreEqual(2, health.CurrentHealth);
    }

    // REGRESSION: after a hit the player is briefly invulnerable.
    [Test]
    public void PlayerHealth_SecondHitDuringInvulnerability_IsIgnored()
    {
        CreateGameManager();
        PlayerHealth health = CreatePlayer(Vector2.zero).GetComponent<PlayerHealth>();

        health.TakeDamage(1);
        Assert.IsFalse(health.TakeDamage(1));
        Assert.AreEqual(2, health.CurrentHealth);
    }

    // REGRESSION: health never goes below zero and zero health = game over.
    [Test]
    public void PlayerHealth_ReachingZero_TriggersGameOver()
    {
        GameManager gm = CreateGameManager();
        PlayerHealth health = CreatePlayer(Vector2.zero).GetComponent<PlayerHealth>();
        health.InvulnerabilityDuration = 0f;

        health.TakeDamage(1);
        health.TakeDamage(1);
        Assert.AreEqual(GameState.Playing, gm.State);

        health.TakeDamage(1);
        Assert.AreEqual(0, health.CurrentHealth);
        Assert.IsTrue(health.IsDead);
        Assert.AreEqual(GameState.Lost, gm.State);

        Assert.IsFalse(health.TakeDamage(1));
        Assert.AreEqual(0, health.CurrentHealth);
    }

    // ACCEPTANCE: touching a spike in the physics world hurts the player.
    [UnityTest]
    public IEnumerator Acceptance_TouchingSpike_DamagesPlayer()
    {
        CreateGameManager();
        PlayerController player = CreatePlayer(new Vector2(0f, 50f));
        player.GetComponent<Rigidbody2D>().gravityScale = 0f;
        CreateHazard(new Vector2(0f, 50f), 1, false);

        yield return new WaitForSecondsRealtime(0.3f);

        Assert.AreEqual(2, player.GetComponent<PlayerHealth>().CurrentHealth);
    }

    // ACCEPTANCE: the bottomless pit ends the game.
    [UnityTest]
    public IEnumerator Acceptance_BottomlessPit_CausesGameOver()
    {
        GameManager gm = CreateGameManager();
        PlayerController player = CreatePlayer(new Vector2(0f, 50f));
        player.GetComponent<Rigidbody2D>().gravityScale = 0f;
        CreateHazard(new Vector2(0f, 50f), 3, true);

        yield return new WaitForSecondsRealtime(0.3f);

        Assert.AreEqual(GameState.Lost, gm.State);
    }

    // ------------------------------------------------------------------ 3. MOVEMENT AND JUMPING

    // UNIT
    [UnityTest]
    public IEnumerator Player_MovesRight_WhenInputIsRight()
    {
        CreateGround(new Vector2(0f, -0.5f), new Vector2(60f, 1f)); // top surface at y = 0
        PlayerController player = CreatePlayer(new Vector2(0f, 0.6f));
        yield return new WaitForSecondsRealtime(0.4f);              // let the player land

        float startX = player.transform.position.x;
        player.SetHorizontalInput(1f);
        yield return new WaitForSecondsRealtime(0.5f);

        Assert.Greater(player.transform.position.x, startX + 2f);
    }

    // UNIT
    [UnityTest]
    public IEnumerator Player_MovesLeft_WhenInputIsLeft()
    {
        CreateGround(new Vector2(0f, -0.5f), new Vector2(60f, 1f));
        PlayerController player = CreatePlayer(new Vector2(0f, 0.6f));
        yield return new WaitForSecondsRealtime(0.4f);

        float startX = player.transform.position.x;
        player.SetHorizontalInput(-1f);
        yield return new WaitForSecondsRealtime(0.5f);

        Assert.Less(player.transform.position.x, startX - 2f);
    }

    // UNIT / REGRESSION: jumping works on the ground but never in mid-air.
    [UnityTest]
    public IEnumerator Player_Jump_OnlyWorksWhenGrounded()
    {
        CreateGround(new Vector2(0f, -0.5f), new Vector2(60f, 1f));
        PlayerController player = CreatePlayer(new Vector2(0f, 0.6f));
        yield return new WaitForSecondsRealtime(0.5f);

        Physics2D.SyncTransforms();
        Assert.IsTrue(player.IsGrounded(), "Player should be standing on the ground.");

        float startY = player.transform.position.y;
        Assert.IsTrue(player.TryJump(), "Jump should work while grounded.");
        yield return new WaitForSecondsRealtime(0.2f);

        Assert.Greater(player.transform.position.y, startY + 0.5f, "Player should have risen.");
        Assert.IsFalse(player.IsGrounded(), "Player is in the air.");
        Assert.IsFalse(player.TryJump(), "No jumping in mid-air.");
    }

    // REGRESSION: a player with nothing underneath cannot jump.
    [UnityTest]
    public IEnumerator Player_InAir_CannotJump()
    {
        PlayerController player = CreatePlayer(new Vector2(0f, 50f));
        yield return new WaitForFixedUpdate();

        Assert.IsFalse(player.TryJump());
    }

    // ------------------------------------------------------------------ 4. FIVE COINS UNLOCK EXIT

    // UNIT
    [Test]
    public void GameManager_FiveCoins_UnlocksExit()
    {
        GameManager gm = CreateGameManager();
        bool unlockedEventRaised = false;
        gm.ExitUnlocked += () => unlockedEventRaised = true;

        for (int i = 0; i < gm.CoinsRequired - 1; i++)
        {
            gm.AddCoin(10);
        }

        Assert.IsFalse(gm.IsExitUnlocked, "Four coins must not unlock the exit.");
        Assert.IsFalse(unlockedEventRaised);

        gm.AddCoin(10);

        Assert.IsTrue(gm.IsExitUnlocked, "Five coins unlock the exit.");
        Assert.IsTrue(unlockedEventRaised);
        Assert.AreEqual(50, gm.Score);
    }

    // ------------------------------------------------------------------ 5. EXIT WITH FIVE COINS = VICTORY

    // REGRESSION: the exit must not work early.
    [Test]
    public void ExitDoor_WhileLocked_DoesNotTriggerVictory()
    {
        GameManager gm = CreateGameManager();
        ExitDoor exit = CreateExit(Vector2.zero);

        gm.AddCoin(10);
        gm.AddCoin(10);

        Assert.IsFalse(exit.TryEnter());
        Assert.AreEqual(GameState.Playing, gm.State);
    }

    // UNIT
    [Test]
    public void ExitDoor_WithFiveCoins_TriggersVictory()
    {
        GameManager gm = CreateGameManager();
        ExitDoor exit = CreateExit(Vector2.zero);
        bool wonEventRaised = false;
        gm.GameWon += () => wonEventRaised = true;

        CollectFiveCoins(gm);

        Assert.IsTrue(exit.TryEnter());
        Assert.AreEqual(GameState.Won, gm.State);
        Assert.IsTrue(wonEventRaised);
    }

    // ACCEPTANCE: the whole win path using real physics triggers:
    // touch five coins -> exit unlocks -> walk into the exit -> victory.
    [UnityTest]
    public IEnumerator Acceptance_CollectFiveCoinsThenReachExit_Wins()
    {
        GameManager gm = CreateGameManager();
        PlayerController player = CreatePlayer(new Vector2(0f, 50f));
        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        body.gravityScale = 0f; // Hold the player still in mid-air for a predictable test.

        for (int i = 0; i < 5; i++)
        {
            CreateCoin(new Vector2(0f, 50f)); // Five coins overlapping the player.
        }

        CreateExit(new Vector2(20f, 50f));

        yield return new WaitForSecondsRealtime(0.3f);

        Assert.AreEqual(5, gm.CoinsCollected, "All five coins should be collected by touching them.");
        Assert.IsTrue(gm.IsExitUnlocked);
        Assert.AreEqual(GameState.Playing, gm.State);

        body.position = new Vector2(20f, 50f); // Move the player into the exit.
        body.WakeUp();

        yield return new WaitForSecondsRealtime(0.3f);

        Assert.AreEqual(GameState.Won, gm.State, "Touching the unlocked exit should win the game.");
    }

    // ------------------------------------------------------------------ LEVEL

    // REGRESSION: the generated level must contain exactly enough coins to unlock the exit.
    [UnityTest]
    public IEnumerator LevelBuilder_CreatesFiveCoinsAndOneExit()
    {
        GameObject root = Make("Level Root");
        GameManager gm = root.AddComponent<GameManager>();
        root.AddComponent<LevelBuilder>(); // Builds the level in Awake.

        yield return null;

        Assert.AreEqual(gm.CoinsRequired, Object.FindObjectsByType<Coin>(FindObjectsSortMode.None).Length);
        Assert.AreEqual(1, Object.FindObjectsByType<ExitDoor>(FindObjectsSortMode.None).Length);
        Assert.AreEqual(1, Object.FindObjectsByType<PlayerController>(FindObjectsSortMode.None).Length);
    }
}
