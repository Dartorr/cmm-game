using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Настройка проекта, создание сцен и выпечка уровней.
public static class ProjectSetup
{
    static readonly string[] scenes = { "MainMenu", "Level_01", "Level_02" };

    // Настройки проекта. Сцены создаёт только если их ещё нет — выпеченные не трогает.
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

        for (int i = 0; i < scenes.Length; i++)
        {
            string path = "Assets/Scenes/" + scenes[i] + ".unity";
            if (!File.Exists(path)) MakeEmpty(path, i);
        }

        SetBuildSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("SETUP DONE");
    }

    // Выпечка: старые сцены уезжают в Scenes_bak, новые собираются тем же кодом,
    // что работал в рантайме, и сохраняются обычными объектами.
    [MenuItem("Tools/Bake Scenes")]
    public static void BakeAll()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Scenes_bak");

        Bootstrap.SetPackMaterials(MakePackMaterials());

        BakeOne("MainMenu", 0);
        BakeOne("Level_01", 1);
        BakeOne("Level_02", 2);

        SetBuildSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("BAKE DONE");
    }

    static void BakeOne(string name, int index)
    {
        string scenePath = "Assets/Scenes/" + name + ".unity";
        string backupPath = "Assets/Scenes_bak/" + name + ".unity";

        if (File.Exists(scenePath) && !File.Exists(backupPath))
        {
            AssetDatabase.CopyAsset(scenePath, backupPath);
        }

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var root = new GameObject("Bootstrap");
        var bootstrap = root.AddComponent<Bootstrap>();
        bootstrap.scene = index;
        bootstrap.BuildNow();
        Object.DestroyImmediate(root);

        EditorSceneManager.SaveScene(scene, scenePath);
        Debug.Log("BAKED " + name);
    }

    // Общие текстуры наборов сохраняем как обычные материалы-ассеты,
    // иначе они осели бы внутри файла сцены.
    static Dictionary<string, Material> MakePackMaterials()
    {
        Directory.CreateDirectory("Assets/Materials");

        var map = new Dictionary<string, Material>();
        map["town_colormap"] = MakeMaterial("town", "Assets/Resources/Textures/town_colormap.png");
        map["castle_colormap"] = MakeMaterial("castle", "Assets/Resources/Textures/castle_colormap.png");
        map["char_boy"] = MakeMaterial("char_boy", "Assets/Resources/Textures/char_boy.png");
        map["char_gardener"] = MakeMaterial("char_gardener", "Assets/Resources/Textures/char_gardener.png");
        map["char_elder"] = MakeMaterial("char_elder", "Assets/Resources/Textures/char_elder.png");
        return map;
    }

    static Material MakeMaterial(string name, string texturePath)
    {
        string path = "Assets/Materials/" + name + ".mat";

        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;

        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        var material = new Material(shader);
        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        if (texture != null) material.mainTexture = texture;

        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    static void SetBuildSettings()
    {
        var list = new List<EditorBuildSettingsScene>();
        foreach (var name in scenes) list.Add(new EditorBuildSettingsScene("Assets/Scenes/" + name + ".unity", true));
        EditorBuildSettings.scenes = list.ToArray();
    }

    static void MakeEmpty(string path, int scene)
    {
        var current = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var go = new GameObject("Bootstrap");
        go.AddComponent<Bootstrap>().scene = scene;
        EditorSceneManager.SaveScene(current, path);
    }

    // Включает URP: ассет рендерера + ассет пайплайна, назначенный проекту.
    static void SetupUrp()
    {
        if (!Directory.Exists("Assets/Settings")) Directory.CreateDirectory("Assets/Settings");

        const string rendererPath = "Assets/Settings/URP_Renderer.asset";
        var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
        if (renderer == null)
        {
            renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(renderer, rendererPath);
        }

        const string path = "Assets/Settings/URP.asset";
        var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
        if (asset == null)
        {
            asset = UniversalRenderPipelineAsset.Create();
            AssetDatabase.CreateAsset(asset, path);
        }

        var so = new SerializedObject(asset);
        var list = so.FindProperty("m_RendererDataList");
        list.arraySize = 1;
        list.GetArrayElementAtIndex(0).objectReferenceValue = renderer;
        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(asset);

        GraphicsSettings.defaultRenderPipeline = asset;
        QualitySettings.renderPipeline = asset;
    }
}
