using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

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

        Scene menuScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        new GameObject("MainMenu").AddComponent<MainMenu>();
        EditorSceneManager.SaveScene(menuScene, MenuScenePath);

        Scene gameScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        GameObject managerObject = new GameObject("GameManager");
        managerObject.AddComponent<GameManager>();
        managerObject.AddComponent<LevelBuilder>();
        EditorSceneManager.SaveScene(gameScene, GameScenePath);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MenuScenePath, true),
            new EditorBuildSettingsScene(GameScenePath, true)
        };

        AssetDatabase.SaveAssets();
        Debug.Log("Coin Rush: created MainMenu and Game scenes and added them to Build Settings.");
    }
}
