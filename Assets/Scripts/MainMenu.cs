using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Main menu scene logic: game title, Play Game button and Quit Game button.
/// The UI is built in code (see UIFactory), so there is nothing to wire up in the Inspector.
/// PlayGame() and QuitGame() are public so you can ALSO hook them to editor-made buttons
/// (untick "Build Ui At Runtime" if you do that).
/// </summary>
public class MainMenu : MonoBehaviour
{
    [SerializeField] private bool buildUiAtRuntime = true;

    private static readonly Color Sky = new Color(0.25f, 0.55f, 0.9f);

    private void Start()
    {
        Time.timeScale = 1f; // Coming back from a win/lose screen leaves time frozen otherwise.

        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Sky;
        }

        if (buildUiAtRuntime)
        {
            BuildUi();
        }
    }

    /// <summary>Loads the game scene. Connected to the Play Game button.</summary>
    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(GameManager.GameScene);
    }

    /// <summary>Quits the application. Connected to the Quit Game button.</summary>
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Quit() does nothing inside the editor.
#else
        Application.Quit();
#endif
    }

    private void BuildUi()
    {
        UIFactory.EnsureEventSystem();

        Canvas canvas = UIFactory.CreateCanvas("Main Menu Canvas", transform, 0);
        UIFactory.CreatePanel(canvas.transform, "Background", Sky);

        Text title = UIFactory.CreateText(canvas.transform, "Title", "COIN RUSH", 150,
                                          TextAnchor.MiddleCenter, new Color(1f, 0.85f, 0.1f));
        UIFactory.SetRect(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                          new Vector2(0f, 270f), new Vector2(1400f, 200f));

        Text subtitle = UIFactory.CreateText(canvas.transform, "Subtitle",
                                             "Collect 5 coins, then reach the exit door!", 48,
                                             TextAnchor.MiddleCenter, Color.white);
        UIFactory.SetRect(subtitle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                          new Vector2(0f, 140f), new Vector2(1400f, 80f));

        UIFactory.CreateButton(canvas.transform, "Play Button", "Play Game", new Vector2(0f, 0f),
                               new Vector2(480f, 110f), new Color(0.15f, 0.65f, 0.25f), PlayGame);

        // Application.Quit does nothing in a browser, so hide the Quit button on WebGL.
        if (Application.platform != RuntimePlatform.WebGLPlayer)
        {
            UIFactory.CreateButton(canvas.transform, "Quit Button", "Quit Game", new Vector2(0f, -140f),
                                   new Vector2(480f, 110f), new Color(0.8f, 0.2f, 0.2f), QuitGame);
        }

        Text controls = UIFactory.CreateText(canvas.transform, "Controls",
                                             "A / D or Arrow Keys: Move     Space: Jump", 40,
                                             TextAnchor.MiddleCenter, Color.white);
        UIFactory.SetRect(controls.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                          new Vector2(0f, 60f), new Vector2(1400f, 70f));
    }
}
