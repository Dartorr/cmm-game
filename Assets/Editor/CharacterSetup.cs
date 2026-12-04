using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Настройка анимаций персонажей: Generic-риг, зацикленные idle/walk, контроллеры
// и расстановка моделей в выпеченных сценах.
public static class CharacterSetup
{
    const string maleB = "Assets/Resources/Models/character-male-b.fbx";
    const string maleF = "Assets/Resources/Models/character-male-f.fbx";
    const string femaleB = "Assets/Resources/Models/character-female-b.fbx";

    [MenuItem("Tools/Swap Characters")]
    public static void Run()
    {
        // idle и walk обязаны быть зациклены, иначе персонаж замирает на последнем кадре
        SetGeneric(maleF);
        SetGeneric(maleB);
        SetGeneric(femaleB);

        var playerController = BuildController("Assets/Animators/Player.controller", maleF, "idle", "walk", "jump");
        var npcController = BuildController("Assets/Animators/Npc.controller", maleB, "idle");
        var elderController = BuildController("Assets/Animators/Elder.controller", femaleB, "idle");

        EditScene("Assets/Scenes/Level_01.unity", root =>
        {
            var player = FindByComponent<Player>(root);
            if (player != null) Replace(player.gameObject, maleF, 1.7f, playerController, null);

            var gardener = FindByComponent<Gardener>(root);
            if (gardener != null) Replace(gardener.gameObject, maleB, 1.7f, npcController, "idle");
        });

        EditScene("Assets/Scenes/Level_02.unity", root =>
        {
            var player = FindByComponent<Player>(root);
            if (player != null) Replace(player.gameObject, maleF, 1.7f, playerController, null);

            var owner = FindByComponent<Owner>(root);
            if (owner != null) Replace(owner.gameObject, femaleB, 2.2f, elderController, "idle");
        });

        AssetDatabase.SaveAssets();
        Debug.Log("CHARS DONE");
    }

    // Generic-риг плюс зацикливание idle и walk на уровне импорта.
    static void SetGeneric(string path)
    {
        var importer = AssetImporter.GetAtPath(path) as ModelImporter;
        if (importer == null) return;

        bool changed = false;

        if (importer.animationType != ModelImporterAnimationType.Generic)
        {
            importer.animationType = ModelImporterAnimationType.Generic;
            changed = true;
        }

        var clips = importer.defaultClipAnimations;
        foreach (var clip in clips)
        {
            bool loop = clip.name == "idle" || clip.name == "walk";
            if (clip.loopTime != loop)
            {
                clip.loopTime = loop;
                changed = true;
            }
        }

        if (changed)
        {
            importer.clipAnimations = clips;
            importer.SaveAndReimport();
            Debug.Log("IMPORT FIXED " + path);
        }
    }

    static AnimatorController BuildController(string path, string fbx, params string[] states)
    {
        if (!Directory.Exists("Assets/Animators")) AssetDatabase.CreateFolder("Assets", "Animators");
        if (File.Exists(path)) AssetDatabase.DeleteAsset(path);

        var controller = AnimatorController.CreateAnimatorControllerAtPath(path);
        var clips = LoadClips(fbx);
        AnimatorState first = null;

        foreach (var name in states)
        {
            var clip = clips.Find(c => c.name == name);
            if (clip == null)
            {
                Debug.LogWarning("Нет клипа " + name + " в " + fbx);
                continue;
            }
            var state = controller.AddMotion(clip) as AnimatorState;
            if (first == null) first = state;
        }

        if (first != null) controller.layers[0].stateMachine.defaultState = first;
        AssetDatabase.SaveAssets();
        return controller;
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

    static void Replace(GameObject root, string fbx, float height, AnimatorController controller, string defaultState)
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

        var animator = model.GetComponentInChildren<Animator>();
        if (animator == null) animator = model.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

        var anim = root.GetComponent<CharacterAnim>();
        if (anim == null) anim = root.AddComponent<CharacterAnim>();
        anim.defaultState = defaultState;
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
