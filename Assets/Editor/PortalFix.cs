using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Убирает старую зону перехода и вешает триггер на сам портал.
public static class PortalFix
{
    [MenuItem("Tools/Fix Portal")]
    public static void Run()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Level_01.unity", OpenSceneMode.Single);

        var removed = 0;
        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var zone in root.GetComponentsInChildren<ArchZone>(true))
            {
                Object.DestroyImmediate(zone.gameObject);
                removed++;
            }
        }

        Transform portal = null;
        foreach (var root in scene.GetRootGameObjects())
        {
            portal = Find(root.transform, "Portal");
            if (portal != null) break;
        }

        if (portal != null)
        {
            var box = portal.GetComponent<BoxCollider>();
            if (box == null) box = portal.gameObject.AddComponent<BoxCollider>();
            box.enabled = true;
            box.isTrigger = true;
            box.size = new Vector3(1f, 1f, 12f);
            box.center = Vector3.zero;
        }
        else
        {
            Debug.LogWarning("Не найден объект Portal");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("PORTAL FIXED removedZones=" + removed);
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
