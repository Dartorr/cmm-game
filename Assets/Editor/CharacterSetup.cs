using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Собирает контроллеры анимации и подменяет модели персонажей в выпеченных сценах.
// Расстановка объектов не трогается: меняются только дочерние модели.
public static class CharacterSetup
{
    const string maleB = "Assets/Resources/Models/character-male-b.fbx";
    const string maleF = "Assets/Resources/Models/character-male-f.fbx";
    const string femaleB = "Assets/Resources/Models/character-female-b.fbx";

    [MenuItem("Tools/Swap Characters")]
    public static void Run()
    {
        var playerController = BuildController("Assets/Animators/Player.controller", maleF, true, "idle", "walk", "jump");
        var npcController = BuildController("Assets/Animators/Npc.controller", maleB, true, "idle");
        var elderController = BuildController("Assets/Animators/Elder.controller", femaleB, true, "idle");

        EditScene("Assets/Scenes/Level_01.unity", root =>
        {
            var player = FindByComponent<Player>(root);
            if (player != null) Replace(player.gameObject, maleF, playerController, 1.7f);

            var gardener = FindByComponent<Gardener>(root);
            if (gardener != null) Replace(gardener.gameObject, maleB, npcController, 1.7f);
        });

        EditScene("Assets/Scenes/Level_02.unity", root =>
        {
            var owner = FindByComponent<Owner>(root);
            if (owner != null) Replace(owner.gameObject, femaleB, elderController, 2.2f);
        });

        AssetDatabase.SaveAssets();
        Debug.Log("CHARS DONE");
    }

    // ---------- контроллеры ----------

    static AnimatorController BuildController(string path, string fbx, bool loop, params string[] states)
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

            if (loop && (name == "idle" || name == "walk")) SetLoop(clip);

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

    static void SetLoop(AnimationClip clip)
    {
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        if (settings.loopTime) return;
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
    }

    // ---------- подмена модели ----------

    static void Replace(GameObject root, string fbx, AnimatorController controller, float height)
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

        // подгоняем рост по границам меша
        var bounds = Bounds(model);
        if (bounds.size.y > 0.001f)
        {
            float scale = height / bounds.size.y;
            model.transform.localScale = Vector3.one * scale;
        }

        // ставим ступни на уровень root
        bounds = Bounds(model);
        if (bounds.size.y > 0.001f)
        {
            float shift = root.transform.position.y - bounds.min.y;
            model.transform.position += Vector3.up * shift;
        }

        var animator = model.GetComponentInChildren<Animator>();
        if (animator == null) animator = model.AddComponent<Animator>();

        var avatar = LoadAvatar(fbx);
        if (avatar != null) animator.avatar = avatar;
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

        if (root.GetComponent<CharacterAnim>() == null) root.AddComponent<CharacterAnim>();
    }

    static Bounds Bounds(GameObject go)
    {
        var renderers = go.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.zero);

        var bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
        return bounds;
    }

    static Avatar LoadAvatar(string fbx)
    {
        foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(fbx))
        {
            var avatar = asset as Avatar;
            if (avatar != null) return avatar;
        }
        return null;
    }

    // ---------- сцены ----------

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
