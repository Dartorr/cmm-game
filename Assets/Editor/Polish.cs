using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Точечные правки: мужская модель Старца и иконка приложения.
public static class Polish
{
    const string maleB = "Assets/Resources/Models/character-male-b.fbx";
    const string iconPath = "Assets/Resources/UI/icon.png";

    [MenuItem("Tools/Fix Owner And Icon")]
    public static void Run()
    {
        SetMaleOwner();
        SetIcon();
        AssetDatabase.SaveAssets();
        Debug.Log("POLISH DONE");
    }

    // Старец должен быть мужчиной: меняем только его модель в сцене второго уровня.
    static void SetMaleOwner()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Level_02.unity", OpenSceneMode.Single);

        Owner owner = null;
        foreach (var root in scene.GetRootGameObjects())
        {
            owner = root.GetComponentInChildren<Owner>(true);
            if (owner != null) break;
        }

        if (owner == null)
        {
            Debug.LogWarning("Не найден Owner в Level_02");
            return;
        }

        var holder = owner.gameObject;

        // уже нужная модель — не трогаем, чтобы не сбрасывать ручные правки
        bool already = false;
        foreach (Transform child in holder.transform)
        {
            if (child.name.StartsWith("character-male-b")) already = true;
        }
        if (already)
        {
            Debug.Log("OWNER MODEL OK");
            EditorSceneManager.SaveScene(scene);
            return;
        }

        for (int i = holder.transform.childCount - 1; i >= 0; i--)
        {
            Object.DestroyImmediate(holder.transform.GetChild(i).gameObject);
        }

        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(maleB);
        var model = (GameObject)PrefabUtility.InstantiatePrefab(prefab, holder.transform);
        model.transform.localPosition = Vector3.zero;
        model.transform.localRotation = Quaternion.identity;
        model.transform.localScale = Vector3.one;

        var bounds = Bounds(model);
        if (bounds.size.y > 0.001f) model.transform.localScale = Vector3.one * (2.2f / bounds.size.y);

        bounds = Bounds(model);
        if (bounds.size.y > 0.001f) model.transform.position += Vector3.up * (holder.transform.position.y - bounds.min.y);

        var animator = model.GetComponentInChildren<Animator>();
        if (animator == null) animator = model.AddComponent<Animator>();
        animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animators/Npc.controller");
        animator.applyRootMotion = false;

        var anim = holder.GetComponent<CharacterAnim>();
        if (anim == null) anim = holder.AddComponent<CharacterAnim>();
        anim.defaultState = "idle";

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("OWNER MODEL REPLACED");
    }

    static void SetIcon()
    {
        var importer = AssetImporter.GetAtPath(iconPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Default;
            importer.isReadable = true;
            importer.maxTextureSize = 512;
            importer.SaveAndReimport();
        }

        var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(iconPath);
        if (icon == null)
        {
            Debug.LogWarning("Нет иконки: " + iconPath);
            return;
        }

        // «Default Icon» в настройках игрока — это группа Unknown
        PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, new[] { icon });
        PlayerSettings.SetIcons(NamedBuildTarget.Standalone, new[] { icon }, IconKind.Application);
        Debug.Log("ICON SET");
    }

    static Bounds Bounds(GameObject go)
    {
        var renderers = go.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.zero);
        var bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
        return bounds;
    }
}
