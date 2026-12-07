using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Помечает платформы второго уровня как скрытые до решения пазла.
// Стартовая площадка (ближайшая к игроку) остаётся на месте.
public static class PuzzleSetup
{
    [MenuItem("Tools/Setup Puzzle Platforms")]
    public static void Run()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Level_02.unity", OpenSceneMode.Single);

        var player = Find(scene, "Player");
        Vector3 start = player != null ? player.position : Vector3.zero;

        var platforms = new List<Transform>();
        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                string name = t.name.ToLower();
                if (name != "platform" && !name.StartsWith("platform ")) continue;

                // снимаем прошлую разметку, чтобы пересобрать заново
                var old = t.GetComponent<PuzzlePlatform>();
                if (old != null) Object.DestroyImmediate(old);

                platforms.Add(t);
            }
        }

        // стартовая — та, что ближе всего к игроку
        Transform spawn = null;
        float best = float.MaxValue;
        foreach (var p in platforms)
        {
            float d = Vector3.Distance(p.position, start);
            if (d < best) { best = d; spawn = p; }
        }

        int marked = 0;
        foreach (var p in platforms)
        {
            if (p == spawn) continue;
            p.gameObject.AddComponent<PuzzlePlatform>();
            marked++;
            Debug.Log("PUZZLE PLATFORM " + p.name + " at " + p.position);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("PUZZLE PLATFORMS marked=" + marked + " spawn=" + (spawn != null ? spawn.name : "нет"));
    }

    static Transform Find(UnityEngine.SceneManagement.Scene scene, string name)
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
}
