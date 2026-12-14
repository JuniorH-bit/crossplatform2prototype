using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// One-click helper: menu "Coin Rush > Create Scenes And Build Settings".
/// Creates the MainMenu and Game scenes, adds the needed scripts, and registers both
/// scenes in Build Settings (MainMenu first). Editor-only; never included in builds.
/// </summary>
public static class CoinRushSetup
{
    private const string ScenesFolder = "Assets/Scenes";
    private const string MenuScenePath = "Assets/Scenes/MainMenu.unity";
    private const string GameScenePath = "Assets/Scenes/Game.unity";

    [MenuItem("Coin Rush/Create Scenes And Build Settings")]
    public static void CreateScenes()
    {
        if (!Directory.Exists(ScenesFolder))
        {
            Directory.CreateDirectory(ScenesFolder);
        }

        // ---- Main menu scene ----
        Scene menuScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        new GameObject("MainMenu").AddComponent<MainMenu>();
        EditorSceneManager.SaveScene(menuScene, MenuScenePath);

        // ---- Game scene ----
        Scene gameScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        GameObject managerObject = new GameObject("GameManager");
        managerObject.AddComponent<GameManager>();
        managerObject.AddComponent<LevelBuilder>();
        EditorSceneManager.SaveScene(gameScene, GameScenePath);

        // ---- Build settings: MainMenu = index 0, Game = index 1 ----
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MenuScenePath, true),
            new EditorBuildSettingsScene(GameScenePath, true)
        };

        AssetDatabase.SaveAssets();
        Debug.Log("Coin Rush: created MainMenu and Game scenes and added them to Build Settings.");
    }
}
