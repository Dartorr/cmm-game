using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Создаёт сцены и настройки проекта. Запуск: меню Tools -> Setup Project.
public static class ProjectSetup
{
    [MenuItem("Tools/Setup Project")]
    public static void Run()
    {
        PlayerSettings.productName = "Книга пути";
        PlayerSettings.companyName = "Dartorr";
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;

        SetupUrp();

        if (!Directory.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");

        Make("Assets/Scenes/MainMenu.unity", 0);
        Make("Assets/Scenes/Level_01.unity", 1);
        Make("Assets/Scenes/Level_02.unity", 2);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level_01.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level_02.unity", true),
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("SETUP DONE");
    }

    // Включает URP: создаёт ассет рендер-пайплайна и назначает его проекту.
    static void SetupUrp()
    {
        if (!Directory.Exists("Assets/Settings")) Directory.CreateDirectory("Assets/Settings");

        const string path = "Assets/Settings/URP.asset";
        var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
        if (asset == null)
        {
            asset = UniversalRenderPipelineAsset.Create();
            AssetDatabase.CreateAsset(asset, path);
        }

        GraphicsSettings.defaultRenderPipeline = asset;
        QualitySettings.renderPipeline = asset;
    }

    static void Make(string path, int scene)
    {
        var current = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var go = new GameObject("Bootstrap");
        go.AddComponent<Bootstrap>().scene = scene;
        EditorSceneManager.SaveScene(current, path);
    }
}
