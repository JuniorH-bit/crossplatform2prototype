using UnityEngine;

/// <summary>
/// Builds the whole Coin Rush level from code: platforms, spikes, pit, five coins,
/// exit door, player, camera and HUD. Attach this (with GameManager) to ONE empty
/// GameObject in the Game scene - no other setup is needed.
///
/// Level layout (x positions, ground top is y = 0):
///   Ground 1  -10 .. 8      Ground 2  11 .. 24     stone 25.5 .. 27.5 (y 1.5)
///   Ground 3   29 .. 41     Ground 4  45 .. 59     exit door at x = 56
/// </summary>
[DefaultExecutionOrder(-50)] // After GameManager (-100), before everything else.
public class LevelBuilder : MonoBehaviour
{
    [SerializeField] private bool buildOnAwake = true;
    [SerializeField] private float cameraSize = 6f;

    private static readonly Color Sky = new Color(0.45f, 0.75f, 1f);
    private static readonly Color Dirt = new Color(0.45f, 0.3f, 0.18f);
    private static readonly Color Grass = new Color(0.25f, 0.7f, 0.25f);

    public PlayerController Player { get; private set; }

    private void Awake()
    {
        if (buildOnAwake)
        {
            Build();
        }
    }

    /// <summary>Creates every object in the level (all become children of this GameObject).</summary>
    public void Build()
    {
        // Safety net: the level needs a GameManager.
        if (GameManager.Instance == null)
        {
            gameObject.AddComponent<GameManager>();
        }

        BuildClouds();
        BuildTerrain();
        BuildHazards();
        BuildCoins();
        BuildExit();
        Player = BuildPlayer(new Vector2(-8f, 1f));
        SetupCamera();

        GameObject hud = new GameObject("HUD");
        hud.transform.SetParent(transform, false);
        hud.AddComponent<GameHUD>();
    }

    // ---------------------------------------------------------------- terrain

    private void BuildTerrain()
    {
        CreatePlatform("Ground 1", -1f, 0f, 18f, 4f);
        CreatePlatform("Ground 2", 17.5f, 0f, 13f, 4f);
        CreatePlatform("Stepping Stone", 26.5f, 1.5f, 2f, 0.8f);
        CreatePlatform("Ground 3", 35f, 0f, 12f, 4f);
        CreatePlatform("Ground 4", 52f, 0f, 14f, 4f);

        CreatePlatform("Floating Platform 1", 19f, 2.2f, 3f, 0.4f);
        CreatePlatform("Floating Platform 2", 35f, 2.2f, 3f, 0.4f);

        // Invisible walls so the player cannot walk off either end of the level.
        CreateWall("Left Wall", -10.5f);
        CreateWall("Right Wall", 59.5f);
    }

    private void BuildHazards()
    {
        CreateSpike("Spike 1", 16f, 0f);
        CreateSpike("Spike 2", 32f, 0f);
        CreateSpike("Spike 3", 38f, 0f);
        CreateSpike("Spike 4", 50f, 0f);

        // Bottomless pit: a big trigger below the level that kills instantly.
        GameObject pit = new GameObject("Pit Kill Zone");
        pit.transform.SetParent(transform, false);
        pit.transform.position = new Vector3(25f, -7f, 0f);
        BoxCollider2D col = pit.AddComponent<BoxCollider2D>();
        col.size = new Vector2(120f, 2f);
        col.isTrigger = true;
        pit.AddComponent<Hazard>().Configure(3, true);
    }

    private void BuildCoins()
    {
        CreateCoin(3f, 1.4f);
        CreateCoin(19f, 3.4f);
        CreateCoin(26.5f, 2.7f);
        CreateCoin(35f, 3.4f);
        CreateCoin(43f, 2.2f);
    }

    private void BuildExit()
    {
        GameObject door = new GameObject("Exit Door");
        door.transform.SetParent(transform, false);
        door.transform.position = new Vector3(56f, 1f, 0f);

        BoxCollider2D col = door.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1.2f, 2f);
        col.isTrigger = true;

        CreateSprite("Door Sprite", door.transform, SpriteFactory.Square, Vector3.zero,
                     new Vector2(1.2f, 2f), Color.red, 2);
        CreateSprite("Door Knob", door.transform, SpriteFactory.Circle, new Vector3(0.3f, -0.1f, 0f),
                     new Vector2(0.2f, 0.2f), new Color(1f, 0.9f, 0.3f), 3);

        door.AddComponent<ExitDoor>();
    }

    // ---------------------------------------------------------------- player & camera

    private PlayerController BuildPlayer(Vector2 position)
    {
        GameObject playerObject = new GameObject("Player");
        playerObject.transform.SetParent(transform, false);
        playerObject.transform.position = position;

        // Visuals are children so the collider keeps its exact size.
        // They are created BEFORE the scripts so PlayerHealth can find them in Awake (for blinking).
        CreateSprite("Body", playerObject.transform, SpriteFactory.Square, Vector3.zero,
                     new Vector2(0.8f, 1f), new Color(1f, 0.55f, 0.1f), 5);
        CreateSprite("Left Eye", playerObject.transform, SpriteFactory.Square, new Vector3(-0.15f, 0.22f, 0f),
                     new Vector2(0.2f, 0.2f), Color.white, 6);
        CreateSprite("Right Eye", playerObject.transform, SpriteFactory.Square, new Vector3(0.15f, 0.22f, 0f),
                     new Vector2(0.2f, 0.2f), Color.white, 6);
        CreateSprite("Left Pupil", playerObject.transform, SpriteFactory.Square, new Vector3(-0.12f, 0.22f, 0f),
                     new Vector2(0.09f, 0.09f), Color.black, 7);
        CreateSprite("Right Pupil", playerObject.transform, SpriteFactory.Square, new Vector3(0.18f, 0.22f, 0f),
                     new Vector2(0.09f, 0.09f), Color.black, 7);

        // RequireComponent automatically adds Rigidbody2D, BoxCollider2D and PlayerHealth.
        PlayerController controller = playerObject.AddComponent<PlayerController>();
        playerObject.GetComponent<BoxCollider2D>().size = new Vector2(0.8f, 1f);
        return controller;
    }

    private void SetupCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObject = new GameObject("Main Camera");
            camObject.tag = "MainCamera";
            camObject.transform.SetParent(transform, false);
            cam = camObject.AddComponent<Camera>();
            camObject.AddComponent<AudioListener>();
        }

        cam.orthographic = true;
        cam.orthographicSize = cameraSize;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Sky;
        cam.transform.position = new Vector3(0f, 3f, -10f);

        CameraFollow follow = cam.GetComponent<CameraFollow>();
        if (follow == null)
        {
            follow = cam.gameObject.AddComponent<CameraFollow>();
        }

        follow.target = Player.transform;
        follow.Snap();
    }

    // ---------------------------------------------------------------- helpers

    private SpriteRenderer CreateSprite(string objectName, Transform parent, Sprite sprite, Vector3 localPosition,
                                        Vector2 scale, Color color, int sortingOrder)
    {
        GameObject go = new GameObject(objectName);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPosition;
        go.transform.localScale = new Vector3(scale.x, scale.y, 1f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = sortingOrder;
        return sr;
    }

    /// <summary>A solid platform whose TOP surface is at topY. Brown body with a green grass strip.</summary>
    private void CreatePlatform(string objectName, float centerX, float topY, float width, float height)
    {
        GameObject platform = new GameObject(objectName);
        platform.transform.SetParent(transform, false);
        platform.transform.position = new Vector3(centerX, topY - height * 0.5f, 0f);

        BoxCollider2D col = platform.AddComponent<BoxCollider2D>();
        col.size = new Vector2(width, height);

        CreateSprite("Dirt", platform.transform, SpriteFactory.Square, Vector3.zero,
                     new Vector2(width, height), Dirt, 1);
        CreateSprite("Grass", platform.transform, SpriteFactory.Square, new Vector3(0f, height * 0.5f - 0.125f, 0f),
                     new Vector2(width, 0.25f), Grass, 2);
    }

    private void CreateWall(string objectName, float centerX)
    {
        GameObject wall = new GameObject(objectName);
        wall.transform.SetParent(transform, false);
        wall.transform.position = new Vector3(centerX, 10f, 0f);
        wall.AddComponent<BoxCollider2D>().size = new Vector2(1f, 40f);
    }

    private void CreateSpike(string objectName, float centerX, float groundY)
    {
        GameObject spike = new GameObject(objectName);
        spike.transform.SetParent(transform, false);
        spike.transform.position = new Vector3(centerX, groundY + 0.4f, 0f);

        BoxCollider2D col = spike.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.9f, 0.5f);
        col.offset = new Vector2(0f, -0.1f);
        col.isTrigger = true;

        CreateSprite("Spike Sprite", spike.transform, SpriteFactory.Triangle, Vector3.zero,
                     new Vector2(1.4f, 0.8f), new Color(0.75f, 0.75f, 0.8f), 2);

        spike.AddComponent<Hazard>().Configure(1, false);
    }

    private void CreateCoin(float x, float y)
    {
        GameObject coin = new GameObject("Coin");
        coin.transform.SetParent(transform, false);
        coin.transform.position = new Vector3(x, y, 0f);

        CircleCollider2D col = coin.AddComponent<CircleCollider2D>();
        col.radius = 0.35f;
        col.isTrigger = true;

        CreateSprite("Coin Sprite", coin.transform, SpriteFactory.Circle, Vector3.zero,
                     new Vector2(0.7f, 0.7f), new Color(1f, 0.85f, 0.1f), 4);

        coin.AddComponent<Coin>();
    }

    private void BuildClouds()
    {
        float[,] clouds =
        {
            { -4f, 7f }, { 8f, 9f }, { 22f, 7.5f }, { 34f, 9.5f }, { 46f, 7f }, { 56f, 9f }
        };

        for (int i = 0; i < clouds.GetLength(0); i++)
        {
            GameObject cloud = new GameObject("Cloud");
            cloud.transform.SetParent(transform, false);
            cloud.transform.position = new Vector3(clouds[i, 0], clouds[i, 1], 0f);

            Color white = new Color(1f, 1f, 1f, 0.9f);
            CreateSprite("Puff A", cloud.transform, SpriteFactory.Circle, new Vector3(-0.9f, 0f, 0f), new Vector2(1.6f, 1.6f), white, -10);
            CreateSprite("Puff B", cloud.transform, SpriteFactory.Circle, new Vector3(0f, 0.3f, 0f), new Vector2(2.2f, 2.2f), white, -10);
            CreateSprite("Puff C", cloud.transform, SpriteFactory.Circle, new Vector3(1f, 0f, 0f), new Vector2(1.6f, 1.6f), white, -10);
        }
    }
}
