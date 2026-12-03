using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Собирает уровень из моделей и примитивов в момент запуска.
// Сцена содержит только этот объект.
public class Bootstrap : MonoBehaviour
{
    public int scene; // 0 — меню, 1 — Level_01, 2 — Level_02

    static Canvas canvas;
    static Dictionary<string, Material> materials = new Dictionary<string, Material>();
    static Dictionary<Color, Material> colorMaterials = new Dictionary<Color, Material>();

    void Awake()
    {
        Application.targetFrameRate = 60;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // В выпеченных сценах Bootstrap нет вообще, этот путь нужен только для
        // старых резервных сцен из Scenes_bak.
        if (Application.isPlaying) BuildNow();
    }

    // Собирает уровень. Вызывается из Awake в игре и из редакторного скрипта при выпечке.
    public void BuildNow()
    {
        if (scene == 0)
        {
            Game.Reset();
            BuildMenu();
        }
        else if (scene == 1)
        {
            BuildLevel1();
        }
        else
        {
            BuildLevel2();
        }
    }

    // Материалы из ассетов, которые подставляет скрипт выпечки.
    public static void SetPackMaterials(Dictionary<string, Material> fromAssets)
    {
        materials = fromAssets;
    }

    // Объект с системами (HUD, меню, уровень), чтобы не вешать их на Bootstrap.
    static GameObject Systems()
    {
        var go = GameObject.Find("Systems");
        if (go == null) go = new GameObject("Systems");
        return go;
    }

    // ---------- общие помощники ----------

    static Transform MakeCamera(Vector3 at)
    {
        var go = new GameObject("Main Camera");
        go.tag = "MainCamera";
        var cam = go.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.53f, 0.72f, 0.92f);
        cam.farClipPlane = 400f;
        go.AddComponent<AudioListener>();
        go.transform.position = at;
        go.transform.rotation = Quaternion.Euler(15f, 0f, 0f);
        return go.transform;
    }

    static void MakeSun()
    {
        var go = new GameObject("Sun");
        var light = go.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        light.shadows = LightShadows.Soft;
        go.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
    }

    static Material Mat(Color color)
    {
        if (colorMaterials.ContainsKey(color)) return colorMaterials[color];

        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var mat = new Material(shader);
        mat.color = color;
        colorMaterials[color] = mat;
        return mat;
    }

    // Материал с текстурой набора Kenney. Один на весь набор.
    static Material PackMat(string texture)
    {
        if (materials.ContainsKey(texture)) return materials[texture];

        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var mat = new Material(shader);
        var tex = Resources.Load<Texture2D>("Textures/" + texture);
        if (tex != null) mat.mainTexture = tex;
        materials[texture] = mat;
        return mat;
    }

    // Материал с прозрачностью для URP (у Lit это отдельный режим).
    static Material TransparentMat(Color color)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var mat = new Material(shader);
        mat.SetOverrideTag("RenderType", "Transparent");
        mat.SetFloat("_Surface", 1f);
        mat.SetFloat("_Blend", 0f);
        mat.SetFloat("_ZWrite", 0f);
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = 3000;
        mat.color = color;
        return mat;
    }

    static GameObject Box(string name, Vector3 position, Vector3 size, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = position;
        go.transform.localScale = size;
        go.GetComponent<Renderer>().sharedMaterial = Mat(color);
        return go;
    }

    static GameObject Cyl(string name, Vector3 position, float radius, float height, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        go.transform.position = position;
        go.transform.localScale = new Vector3(radius * 2f, height * 0.5f, radius * 2f);
        go.GetComponent<Renderer>().sharedMaterial = Mat(color);
        return go;
    }

    static GameObject Ball(string name, Vector3 position, float radius, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = name;
        go.transform.position = position;
        go.transform.localScale = Vector3.one * radius * 2f;
        go.GetComponent<Renderer>().sharedMaterial = Mat(color);
        return go;
    }

    // Ставит модель низом на точку at. Возвращает объект.
    static GameObject ModelObj(string path, Vector3 at, float scale, float rotY, string texture)
    {
        var prefab = Resources.Load<GameObject>("Models/" + path);
        if (prefab == null)
        {
            Debug.LogWarning("Нет модели: " + path);
            return null;
        }

        var go = Instantiate(prefab, at, Quaternion.Euler(0f, rotY, 0f));
        go.name = System.IO.Path.GetFileName(path);
        go.transform.localScale = Vector3.one * scale;

        var mat = PackMat(texture);
        foreach (var r in go.GetComponentsInChildren<Renderer>()) r.sharedMaterial = mat;

        var mesh = go.GetComponentInChildren<Renderer>();
        if (mesh != null) go.transform.position += Vector3.up * (at.y - mesh.bounds.min.y);
        return go;
    }

    // То же самое, но возвращает высоту верхней точки — удобно ставить башню друг на друга.
    static float Model(string path, Vector3 at, float scale, float rotY, string texture)
    {
        var go = ModelObj(path, at, scale, rotY, texture);
        if (go == null) return at.y;
        var mesh = go.GetComponentInChildren<Renderer>();
        return mesh != null ? mesh.bounds.max.y : at.y;
    }

    static void AddBox(GameObject go, Vector3 center, Vector3 size)
    {
        var box = go.AddComponent<BoxCollider>();
        box.center = center;
        box.size = size;
    }

    static GameObject MakePlayer(Vector3 at)
    {
        var go = new GameObject("Player");
        go.transform.position = at;

        var cc = go.AddComponent<CharacterController>();
        cc.height = 1.7f;
        cc.radius = 0.3f;
        cc.center = new Vector3(0f, 0.85f, 0f);

        var boy = Resources.Load<GameObject>("Models/chars/boy");
        if (boy != null)
        {
            var model = Instantiate(boy, at, Quaternion.identity);
            model.name = "Boy";
            model.transform.localScale = Vector3.one * 1.7f;
            foreach (var r in model.GetComponentsInChildren<Renderer>()) r.sharedMaterial = PackMat("char_boy");
            var mesh = model.GetComponentInChildren<Renderer>();
            if (mesh != null) model.transform.position += Vector3.up * (at.y - mesh.bounds.min.y);
            model.transform.SetParent(go.transform, true);
        }

        go.AddComponent<Player>();
        return go;
    }

    static GameObject MakeNpc(string modelName, string texture, Vector3 at, float height)
    {
        var go = new GameObject(System.IO.Path.GetFileName(modelName));
        go.transform.position = at;

        var prefab = Resources.Load<GameObject>("Models/" + modelName);
        if (prefab != null)
        {
            var model = Instantiate(prefab, at, Quaternion.identity);
            model.transform.localScale = Vector3.one * height;
            foreach (var r in model.GetComponentsInChildren<Renderer>()) r.sharedMaterial = PackMat(texture);
            var mesh = model.GetComponentInChildren<Renderer>();
            if (mesh != null) model.transform.position += Vector3.up * (at.y - mesh.bounds.min.y);
            model.transform.SetParent(go.transform, true);
        }

        var capsule = go.AddComponent<CapsuleCollider>();
        capsule.height = height;
        capsule.radius = 0.4f;
        capsule.center = new Vector3(0f, height * 0.5f, 0f);
        return go;
    }

    // ---------- меню ----------

    void BuildMenu()
    {
        MakeCamera(new Vector3(0f, 2f, -6f));
        MakeSun();
        Box("Ground", new Vector3(0f, -0.5f, 6f), new Vector3(60f, 1f, 60f), new Color(0.35f, 0.55f, 0.3f));
        Model("town/tree-high", new Vector3(-6f, 0f, 4f), 3f, 20f, "town_colormap");
        Model("town/tree", new Vector3(7f, 0f, 2f), 2.5f, 0f, "town_colormap");

        var title = Label("Title", "КНИГА ПУТИ", 60, TextAnchor.UpperCenter);
        title.rectTransform.anchoredPosition = new Vector2(0f, -70f);

        var hint = Label("Hint", "Enter — новая игра,  Esc — выход", 28, TextAnchor.UpperCenter);
        hint.rectTransform.anchoredPosition = new Vector2(0f, -180f);

        Systems().AddComponent<Menu>();
    }

    // ---------- первый уровень ----------

    void BuildLevel1()
    {
        MakeSun();

        Box("Ground", new Vector3(0f, -0.5f, 10f), new Vector3(140f, 1f, 140f), new Color(0.34f, 0.55f, 0.3f));
        Box("Road", new Vector3(4f, 0.03f, 12f), new Vector3(6f, 0.06f, 40f), new Color(0.55f, 0.45f, 0.32f));

        // деревня
        MakeHouse(new Vector3(-9f, 0f, 17f), "door");
        MakeHouse(new Vector3(-18f, 0f, 8f), "window");
        MakeHouse(new Vector3(-8f, 0f, 1f), "door");
        MakeHouse(new Vector3(-20f, 0f, -6f), "window");

        // старая башня
        MakeTower(new Vector3(24f, 0f, 12f));

        // арка перехода на второй уровень
        Box("ArchLeft", new Vector3(30f, 2.5f, 12f), new Vector3(1.2f, 5f, 1.2f), new Color(0.7f, 0.68f, 0.65f));
        Box("ArchRight", new Vector3(35f, 2.5f, 12f), new Vector3(1.2f, 5f, 1.2f), new Color(0.7f, 0.68f, 0.65f));
        Box("ArchTop", new Vector3(32.5f, 5.4f, 12f), new Vector3(6f, 0.8f, 1.2f), new Color(0.7f, 0.68f, 0.65f));

        // портал: виден только после того, как зажжены чаши
        var portal = GameObject.CreatePrimitive(PrimitiveType.Cube);
        portal.name = "Portal";
        portal.transform.position = new Vector3(32.5f, 2.7f, 12f);
        portal.transform.localScale = new Vector3(5f, 5f, 0.06f);
        var portalCollider = portal.GetComponent<Collider>();
        if (portalCollider != null) portalCollider.enabled = false;
        portal.GetComponent<Renderer>().sharedMaterial = TransparentMat(new Color(0.25f, 0.55f, 1f, 0.45f));
        portal.AddComponent<Portal>();

        // забор вдоль дороги
        for (float z = -2f; z <= 26f; z += 3f) Model("town/fence", new Vector3(9f, 0f, z), 3f, 0f, "town_colormap");

        // деревья по краям
        Model("town/tree-high", new Vector3(-26f, 0f, 20f), 3f, 0f, "town_colormap");
        Model("town/tree", new Vector3(-26f, 0f, 4f), 3f, 45f, "town_colormap");
        Model("town/tree", new Vector3(12f, 0f, -6f), 2.6f, 10f, "town_colormap");
        Model("town/rock-large", new Vector3(14f, 0f, 22f), 2f, 30f, "town_colormap");

        // калитка: закрыта, пока садовник не получит фонарь
        var gate = ModelObj("town/fence-gate", new Vector3(4f, 0f, 8f), 6f, 90f, "town_colormap");
        if (gate != null)
        {
            AddBox(gate, new Vector3(0f, 0.19f, 0f), new Vector3(0.2f, 0.38f, 1f));
            gate.AddComponent<Gate>();
        }
        Model("town/pillar-wood", new Vector3(1f, 0f, 8f), 3.2f, 0f, "town_colormap");
        Model("town/pillar-wood", new Vector3(7f, 0f, 8f), 3.2f, 0f, "town_colormap");

        // садовник у дороги
        var gardener = MakeNpc("chars/gardener", "char_gardener", new Vector3(1.6f, 0f, 15f), 1.7f);
        gardener.AddComponent<Gardener>();

        // фонарь лежит у домов
        var lanternGo = ModelObj("town/lantern", new Vector3(-2f, 0f, 19f), 1.4f, 0f, "town_colormap");
        if (lanternGo != null)
        {
            AddBox(lanternGo, new Vector3(0f, 0.5f, 0f), new Vector3(0.6f, 1f, 0.6f));
            lanternGo.AddComponent<Lantern>();
        }

        // головоломка: три чаши у башни (левая, средняя, правая)
        var cups = new Cup[3];
        cups[0] = MakeCup(0, new Vector3(19f, 0f, 8f));
        cups[1] = MakeCup(1, new Vector3(24f, 0f, 8f));
        cups[2] = MakeCup(2, new Vector3(29f, 0f, 8f));

        var puzzleGo = new GameObject("CupPuzzle");
        var puzzle = puzzleGo.AddComponent<CupPuzzle>();
        puzzle.cups = cups;

        // арка на второй уровень
        var arch = new GameObject("ArchZone");
        arch.transform.position = new Vector3(32.5f, 2.5f, 12f);
        var archBox = arch.AddComponent<BoxCollider>();
        archBox.size = new Vector3(5f, 5f, 2f);
        archBox.isTrigger = true;
        arch.AddComponent<ArchZone>();

        if (Application.isPlaying) Dialogue.Ensure();

        // зона сразу за калиткой: после неё меняется текущее задание
        var pass = new GameObject("GateZone");
        pass.transform.position = new Vector3(4f, 2f, 9.5f);
        var passBox = pass.AddComponent<BoxCollider>();
        passBox.size = new Vector3(6f, 4f, 1.5f);
        passBox.isTrigger = true;
        pass.AddComponent<GateZone>();

        // второй квест: рычаг, метка пути и зона у башни
        var lever = Box("Lever", new Vector3(1.2f, 1f, 9.6f), new Vector3(0.2f, 2f, 0.2f), new Color(0.3f, 0.22f, 0.14f));
        lever.AddComponent<Lever>();

        var marker = Box("Marker", new Vector3(8f, 0.4f, 6f), new Vector3(0.6f, 0.6f, 0.6f), new Color(0.85f, 0.75f, 0.25f));
        marker.AddComponent<Marker>();

        var zone = new GameObject("TowerZone");
        zone.transform.position = new Vector3(24f, 2f, 12f);
        var zoneBox = zone.AddComponent<BoxCollider>();
        zoneBox.size = new Vector3(14f, 6f, 14f);
        zoneBox.isTrigger = true;
        zone.AddComponent<TowerZone>();

        MakePlayer(new Vector3(0f, 0.3f, 24f));
        MakeCamera(new Vector3(0f, 3f, 28f));
        Systems().AddComponent<Hud>();
    }

    // Дом из четырёх стеновых панелей и плоской крыши.
    // У панели Kenney толщина по X, а ширина по Z — поэтому переднюю и заднюю
    // стену поворачиваем на 90 градусов, боковые ставим как есть.
    void MakeHouse(Vector3 at, string front)
    {
        const float size = 6f;
        float half = size * 0.5f;

        var root = new GameObject("House");
        root.transform.position = at;
        AddBox(root, new Vector3(0f, size * 0.5f, 0f), new Vector3(size, size, size));

        string frontPiece = front == "door" ? "town/wall-door" : "town/wall-window-shutters";
        Model(frontPiece, at + new Vector3(0f, 0f, half), size, 90f, "town_colormap");
        Model("town/wall", at + new Vector3(0f, 0f, -half), size, 90f, "town_colormap");
        Model("town/wall", at + new Vector3(-half, 0f, 0f), size, 0f, "town_colormap");
        Model("town/wall-window-shutters", at + new Vector3(half, 0f, 0f), size, 0f, "town_colormap");
        Model("town/roof-flat", at + new Vector3(0f, size, 0f), size, 0f, "town_colormap");
    }

    void MakeTower(Vector3 at)
    {
        float y = Model("castle/tower-square-base", at, 5f, 0f, "castle_colormap");
        y = Model("castle/tower-square-mid", new Vector3(at.x, y, at.z), 5f, 0f, "castle_colormap");
        y = Model("castle/tower-square-mid", new Vector3(at.x, y, at.z), 5f, 0f, "castle_colormap");
        y = Model("castle/tower-square-top", new Vector3(at.x, y, at.z), 5f, 0f, "castle_colormap");
        Model("castle/tower-square-roof", new Vector3(at.x, y, at.z), 5f, 0f, "castle_colormap");

        var body = new GameObject("TowerBody");
        body.transform.position = at;
        AddBox(body, new Vector3(0f, 7f, 0f), new Vector3(5f, 14f, 5f));
    }

    // Чаша головоломки: чаша-цилиндр и огонёк, который включается при успехе.
    Cup MakeCup(int index, Vector3 at)
    {
        var bowl = Cyl("Cup" + index, at + Vector3.up * 0.45f, 0.55f, 0.9f, new Color(0.75f, 0.6f, 0.25f));

        var flame = Ball("Flame", at + Vector3.up * 1.35f, 0.32f, new Color(1f, 0.55f, 0.15f));
        var flameCollider = flame.GetComponent<Collider>();
        if (flameCollider != null) flameCollider.enabled = false;

        var light = new GameObject("CupLight");
        light.transform.position = at + Vector3.up * 1.6f;
        var point = light.AddComponent<Light>();
        point.type = LightType.Point;
        point.range = 7f;
        point.intensity = 3f;
        point.color = new Color(1f, 0.65f, 0.25f);
        light.transform.SetParent(flame.transform, true);

        var cup = bowl.AddComponent<Cup>();
        cup.index = index;
        cup.flame = flame;
        flame.SetActive(false);
        return cup;
    }

    // ---------- второй уровень ----------

    void BuildLevel2()
    {
        MakeSun();

        var startPos = new Vector3(0f, 0.5f, 0f);

        Color stone = new Color(0.7f, 0.72f, 0.75f);
        Color cloud = new Color(0.92f, 0.94f, 0.98f);

        Platform(new Vector3(0f, 0f, 0f), new Vector3(14f, 1f, 14f), stone);

        // ряд платформ, поднимающихся к верхней площадке
        Platform(new Vector3(0f, 1f, 8f), new Vector3(6f, 1f, 6f), stone);
        Platform(new Vector3(0f, 2f, 15f), new Vector3(6f, 1f, 6f), stone);
        Platform(new Vector3(3f, 3f, 21f), new Vector3(6f, 1f, 6f), stone);
        Platform(new Vector3(0f, 4f, 27f), new Vector3(6f, 1f, 6f), stone);
        Platform(new Vector3(-3f, 5f, 33f), new Vector3(6f, 1f, 6f), stone);
        Platform(new Vector3(0f, 6f, 39f), new Vector3(6f, 1f, 6f), stone);

        // верхняя площадка
        Platform(new Vector3(0f, 7f, 46f), new Vector3(18f, 1f, 18f), stone);

        // облака вокруг
        Ball("Cloud", new Vector3(-14f, 6f, 20f), 4f, cloud);
        Ball("Cloud", new Vector3(13f, 9f, 30f), 5f, cloud);
        Ball("Cloud", new Vector3(0f, 4f, 52f), 6f, cloud);
        Ball("Cloud", new Vector3(-10f, 12f, 42f), 4.5f, cloud);

        // хозяин книги
        var owner = MakeNpc("chars/elder", "char_elder", new Vector3(0f, 7f, 48f), 2.2f);
        owner.AddComponent<Owner>();

        if (Application.isPlaying) Dialogue.Ensure();
        MakePlayer(startPos);
        MakeCamera(new Vector3(0f, 4f, -6f));

        var systems = Systems();
        systems.AddComponent<Hud>();
        systems.AddComponent<Level2>().start = startPos;
    }

    static void Platform(Vector3 topPosition, Vector3 size, Color color)
    {
        Box("Platform", topPosition + new Vector3(0f, -size.y * 0.5f, 0f), size, color);
    }

    // ---------- интерфейс ----------

    // Корневой объект интерфейса. Создаётся при первом обращении.
    public static Transform UIRoot()
    {
        if (canvas == null) Label("Warmup", "", 1, TextAnchor.UpperLeft);
        return canvas.transform;
    }

    // Создаёт EventSystem вместе с input-модулем. Без модуля кнопки не нажимаются.
    public static void EnsureEventSystem()
    {
        var existing = Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>();
        if (existing == null)
        {
            existing = new GameObject("EventSystem").AddComponent<UnityEngine.EventSystems.EventSystem>();
        }
        if (existing.GetComponent<UnityEngine.EventSystems.StandaloneInputModule>() == null)
        {
            existing.gameObject.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }
    }

    public static Text Label(string name, string text, int size, TextAnchor anchor)
    {
        if (canvas == null)
        {
            var go = new GameObject("Canvas");
            canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            go.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            go.AddComponent<GraphicRaycaster>();
            EnsureEventSystem();
        }

        var obj = new GameObject(name);
        obj.transform.SetParent(canvas.transform, false);
        var label = obj.AddComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.text = text;
        label.fontSize = size;
        label.alignment = anchor;
        label.color = Color.white;
        label.horizontalOverflow = HorizontalWrapMode.Overflow;
        var rect = label.rectTransform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.sizeDelta = new Vector2(0f, 200f);
        return label;
    }
}
