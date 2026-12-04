using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Переводит модели персонажей на legacy-анимацию и расставляет их в выпеченных сценах.
// Legacy выбран потому, что ему не нужен Avatar: у Generic-рига с пустым аватаром
// Mecanim просто ничего не проигрывает.
public static class CharacterSetup
{
    const string maleB = "Assets/Resources/Models/character-male-b.fbx";
    const string maleF = "Assets/Resources/Models/character-male-f.fbx";
    const string femaleB = "Assets/Resources/Models/character-female-b.fbx";

    [MenuItem("Tools/Swap Characters")]
    public static void Run()
    {
        SetLegacy(maleF);
        SetLegacy(maleB);
        SetLegacy(femaleB);

        EditScene("Assets/Scenes/Level_01.unity", root =>
        {
            var player = FindByComponent<Player>(root);
            if (player != null) Replace(player.gameObject, maleF, 1.7f, null, "idle", "walk", "jump");

            var gardener = FindByComponent<Gardener>(root);
            if (gardener != null) Replace(gardener.gameObject, maleB, 1.7f, "idle", "idle");
        });

        EditScene("Assets/Scenes/Level_02.unity", root =>
        {
            var player = FindByComponent<Player>(root);
            if (player != null) Replace(player.gameObject, maleF, 1.7f, null, "idle", "walk", "jump");

            var owner = FindByComponent<Owner>(root);
            if (owner != null) Replace(owner.gameObject, femaleB, 2.2f, "idle", "idle");
        });

        AssetDatabase.SaveAssets();
        Debug.Log("CHARS DONE");
    }

    // Legacy-режим импорта: Unity сама создаёт Animation с клипами, Avatar не нужен.
    static void SetLegacy(string path)
    {
        var importer = AssetImporter.GetAtPath(path) as ModelImporter;
        if (importer == null) return;
        if (importer.animationType == ModelImporterAnimationType.Legacy) return;

        importer.animationType = ModelImporterAnimationType.Legacy;
        importer.SaveAndReimport();
        Debug.Log("LEGACY " + path);
    }

    static void Replace(GameObject root, string fbx, float height, string defaultState, params string[] clipNames)
    {
        for (int i = root.transform.childCount - 1; i >= 0; i--)
        {
            Object.DestroyImmediate(root.transform.GetChild(i).gameObject);
        }

        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(fbx);
        if (prefab == null)
        {
            Debug.LogError("Нет модели: " + fbx);
            return;
        }

        var model = (GameObject)PrefabUtility.InstantiatePrefab(prefab, root.transform);
        model.transform.localPosition = Vector3.zero;
        model.transform.localRotation = Quaternion.identity;
        model.transform.localScale = Vector3.one;

        var bounds = Bounds(model);
        if (bounds.size.y > 0.001f) model.transform.localScale = Vector3.one * (height / bounds.size.y);

        bounds = Bounds(model);
        if (bounds.size.y > 0.001f) model.transform.position += Vector3.up * (root.transform.position.y - bounds.min.y);

        SetupAnimation(model, fbx);

        var anim = root.GetComponent<CharacterAnim>();
        if (anim == null) anim = root.AddComponent<CharacterAnim>();
        anim.defaultState = defaultState;
        anim.clips = PickClips(fbx, clipNames);
    }

    // Берём только нужные клипы, чтобы не тащить в сцену все тридцать.
    static AnimationClip[] PickClips(string fbx, string[] names)
    {
        var all = LoadClips(fbx);
        var result = new List<AnimationClip>();
        foreach (var name in names)
        {
            var clip = all.Find(c => c.name == name);
            if (clip == null) Debug.LogWarning("Нет клипа " + name + " в " + fbx);
            else result.Add(clip);
        }
        return result.ToArray();
    }

    // Компонент Animation в сцену не сохраняется (префаб-инстанс), поэтому
    // просто убираем Animator, а клипы отдаём CharacterAnim ссылками.
    static void SetupAnimation(GameObject model, string fbx)
    {
        var animator = model.GetComponentInChildren<Animator>();
        if (animator != null) Object.DestroyImmediate(animator);
    }

    static List<AnimationClip> LoadClips(string fbx)
    {
        var result = new List<AnimationClip>();
        foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(fbx))
        {
            var clip = asset as AnimationClip;
            if (clip != null && !clip.name.StartsWith("__preview__")) result.Add(clip);
        }
        return result;
    }

    static Bounds Bounds(GameObject go)
    {
        var renderers = go.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.zero);

        var bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
        return bounds;
    }

    static void EditScene(string path, System.Action<Scene> edit)
    {
        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        edit(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("SCENE CHANGED " + path);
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
