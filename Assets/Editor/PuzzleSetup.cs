using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Готовит второй уровень: строит цепочку платформ от игрока к Старцу,
// прячет промежуточные до решения пазла и ставит указатель.
public static class PuzzleSetup
{
    [MenuItem("Tools/Setup Puzzle")]
    public static void Run()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Level_02.unity", OpenSceneMode.Single);

        var player = Find(scene, "Player");
        var owner = FindByComponent<Owner>(scene);

        Vector3 start = player != null ? player.position : new Vector3(0f, 0.5f, 0f);
        Vector3 finish = owner != null ? owner.transform.position : new Vector3(0f, 7f, 46f);

        Debug.Log("PUZZLE POS start=" + start + " owner=" + finish);

        // стартовая площадка под игроком и верхняя под Старцем
        MakePlatform("StartPlatform", new Vector3(start.x, start.y - 0.5f, start.z), new Vector3(14f, 1f, 14f), false);
        MakePlatform("TopPlatform", new Vector3(finish.x, finish.y - 0.5f, finish.z), new Vector3(16f, 1f, 16f), false);

        // шесть промежуточных, они и прячутся
        const int steps = 6;
        for (int i = 1; i <= steps; i++)
        {
            float k = i / (float)(steps + 1);
            Vector3 point = Vector3.Lerp(new Vector3(start.x, start.y + 0.6f, start.z),
                                        new Vector3(finish.x, finish.y - 1.2f, finish.z), k);

            // зигзаг по X, чтобы путь не был прямой линией
            point.x += (i % 2 == 0 ? 2.5f : -2.5f);

            MakePlatform("Platform " + i, point, new Vector3(6f, 1f, 6f), true);
        }

        // старые платформы, если остались, тоже прячем
        int hidden = 0;
        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t.name != "Platform") continue;
                if (t.localScale.x >= 10f) continue;
                if (t.GetComponent<PuzzlePlatform>() == null)
                {
                    t.gameObject.AddComponent<PuzzlePlatform>();
                    hidden++;
                }
            }
        }

        if (Find(scene, "PuzzleSign") == null) MakeSign(new Vector3(start.x + 3.5f, start.y, start.z + 3.5f));

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("PUZZLE DONE hidden=" + hidden);
    }

    static void MakePlatform(string name, Vector3 position, Vector3 size, bool hidden)
    {
        GameObject go = null;

        foreach (var existing in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include))
        {
            if (existing.name == name) { go = existing.gameObject; break; }
        }

        if (go == null)
        {
            go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = position;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = StoneMaterial();
        }

        if (hidden && go.GetComponent<PuzzlePlatform>() == null) go.AddComponent<PuzzlePlatform>();
    }

    static Material StoneMaterial()
    {
        const string path = "Assets/Materials/PlatformStone.mat";
        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;

        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var material = new Material(shader);
        material.color = new Color(0.72f, 0.74f, 0.78f);
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    static void MakeSign(Vector3 at)
    {
        var material = SignMaterial();

        var sign = new GameObject("PuzzleSign");
        sign.transform.position = at;

        var post = GameObject.CreatePrimitive(PrimitiveType.Cube);
        post.name = "Post";
        post.transform.SetParent(sign.transform, false);
        post.transform.localPosition = new Vector3(0f, 1f, 0f);
        post.transform.localScale = new Vector3(0.22f, 2f, 0.22f);
        Object.DestroyImmediate(post.GetComponent<Collider>());
        post.GetComponent<Renderer>().sharedMaterial = material;

        var board = GameObject.CreatePrimitive(PrimitiveType.Cube);
        board.name = "Board";
        board.transform.SetParent(sign.transform, false);
        board.transform.localPosition = new Vector3(0f, 1.9f, 0f);
        board.transform.localScale = new Vector3(1.7f, 1.05f, 0.12f);
        Object.DestroyImmediate(board.GetComponent<Collider>());
        board.GetComponent<Renderer>().sharedMaterial = material;

        var box = sign.AddComponent<BoxCollider>();
        box.center = new Vector3(0f, 1.3f, 0f);
        box.size = new Vector3(1.8f, 2.6f, 0.6f);

        sign.AddComponent<PuzzleSign>();
    }

    static Material SignMaterial()
    {
        const string path = "Assets/Materials/PuzzleSign.mat";
        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;

        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var material = new Material(shader);
        material.color = new Color(0.55f, 0.38f, 0.22f);
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    static Transform Find(Scene scene, string name)
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            var found = Find(root.transform, name);
            if (found != null) return found;
        }
        return null;
    }

    static Transform Find(Transform root, string name)
    {
        if (root.name == name) return root;
        foreach (Transform child in root)
        {
            var found = Find(child, name);
            if (found != null) return found;
        }
        return null;
    }

    static T FindByComponent<T>(Scene scene) where T : Component
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            var found = root.GetComponentInChildren<T>(true);
            if (found != null) return found;
        }
        return null;
    }
}
