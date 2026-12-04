using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Ставит скайбоксы: день для меню и первого уровня, «чужой» для второго.
// Заодно переключает камеры на скайбокс и подкрашивает свет под цвет неба.
public static class SkySetup
{
    const string dayTexture = "Assets/Skyboxes/skybox-day.jpg";
    const string alienTexture = "Assets/Skyboxes/skybox-alien.jpg";
    const string dayMaterial = "Assets/Materials/SkyboxDay.mat";
    const string alienMaterial = "Assets/Materials/SkyboxAlien.mat";

    [MenuItem("Tools/Setup Skyboxes")]
    public static void Run()
    {
        FixTexture(dayTexture);
        FixTexture(alienTexture);

        var day = MakeSky(dayMaterial, dayTexture, 1.2f);
        var alien = MakeSky(alienMaterial, alienTexture, 1.1f);
        if (day == null || alien == null) return;

        Apply("Assets/Scenes/MainMenu.unity", day, new Color(1f, 0.95f, 0.86f));
        Apply("Assets/Scenes/Level_01.unity", day, new Color(1f, 0.95f, 0.86f));
        Apply("Assets/Scenes/Level_02.unity", alien, new Color(0.82f, 0.78f, 1f));

        AssetDatabase.SaveAssets();
        Debug.Log("SKY DONE");
    }

    static void FixTexture(string path)
    {
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;

        importer.wrapMode = TextureWrapMode.Clamp;
        importer.maxTextureSize = 2048;
        importer.SaveAndReimport();
    }

    static Material MakeSky(string materialPath, string texturePath, float exposure)
    {
        var shader = Shader.Find("Skybox/Panoramic");
        if (shader == null)
        {
            Debug.LogError("Не найден шейдер Skybox/Panoramic");
            return null;
        }

        if (AssetDatabase.LoadAssetAtPath<Material>(materialPath) != null) AssetDatabase.DeleteAsset(materialPath);

        var material = new Material(shader);
        material.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath));
        material.SetFloat("_Mapping", 1f);   // Latitude Longitude — для панорам 2:1
        material.SetFloat("_ImageType", 0f); // обычная текстура, не кубмап
        material.SetFloat("_Exposure", exposure);
        material.SetFloat("_Rotation", 0f);

        AssetDatabase.CreateAsset(material, materialPath);
        return material;
    }

    static void Apply(string scenePath, Material sky, Color sunColor)
    {
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        RenderSettings.skybox = sky;
        // освещение берётся из скайбокса — цвет окружения сам подстроится под небо
        RenderSettings.ambientMode = AmbientMode.Skybox;
        RenderSettings.ambientIntensity = 1f;

        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var camera in root.GetComponentsInChildren<Camera>(true))
            {
                camera.clearFlags = CameraClearFlags.Skybox;
            }

            foreach (var light in root.GetComponentsInChildren<Light>(true))
            {
                if (light.type == LightType.Directional) light.color = sunColor;
            }
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("SKY APPLIED " + scenePath);
    }
}
