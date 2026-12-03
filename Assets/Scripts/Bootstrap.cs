using UnityEngine;
using UnityEngine.UI;

// Собирает уровень из примитивов в момент запуска. Сцена содержит только этот объект.
public class Bootstrap : MonoBehaviour
{
    public int scene; // 0 — меню, 1 — Level_01, 2 — Level_02

    static Canvas canvas;

    void Awake()
    {
        Application.targetFrameRate = 60;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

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

    // ---------- общие помощники ----------

    static Transform MakeCamera(Vector3 at)
    {
        var go = new GameObject("Main Camera");
        go.tag = "MainCamera";
        var cam = go.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.53f, 0.72f, 0.92f);
        cam.farClipPlane = 300f;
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
        go.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
    }

    // Материал под текущий рендер-пайплайн: URP, если он включён, иначе обычный.
    static Material Mat(Color color)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var mat = new Material(shader);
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

    static GameObject MakePlayer(Vector3 at)
    {
        var go = new GameObject("Player");
        go.transform.position = at;

        var cc = go.AddComponent<CharacterController>();
        cc.height = 1.7f;
        cc.radius = 0.3f;
        cc.center = new Vector3(0f, 0.85f, 0f);

        var body = Ball("Body", Vector3.zero, 0.45f, new Color(0.85f, 0.45f, 0.25f));
        Destroy(body.GetComponent<Collider>());
        body.transform.SetParent(go.transform, false);
        body.transform.localPosition = new Vector3(0f, 0.75f, 0f);

        var head = Ball("Head", Vector3.zero, 0.3f, new Color(0.95f, 0.82f, 0.66f));
        Destroy(head.GetComponent<Collider>());
        head.transform.SetParent(go.transform, false);
        head.transform.localPosition = new Vector3(0f, 1.45f, 0f);

        go.AddComponent<Player>();
        return go;
    }

    // ---------- меню ----------

    void BuildMenu()
    {
        MakeCamera(new Vector3(0f, 2f, -6f));
        MakeSun();
        Box("Ground", new Vector3(0f, -0.5f, 6f), new Vector3(40f, 1f, 40f), new Color(0.35f, 0.55f, 0.3f));

        var title = Label("Title", "КНИГА ПУТИ", 60, TextAnchor.UpperCenter);
        title.rectTransform.anchoredPosition = new Vector2(0f, -80f);

        var hint = Label("Hint", "Enter — новая игра,  Esc — выход", 28, TextAnchor.UpperCenter);
        hint.rectTransform.anchoredPosition = new Vector2(0f, -200f);

        gameObject.AddComponent<Menu>();
    }

    // ---------- первый уровень ----------

    void BuildLevel1()
    {
        MakeSun();

        // земля и дорожка
        Box("Ground", new Vector3(0f, -0.5f, 0f), new Vector3(90f, 1f, 90f), new Color(0.34f, 0.55f, 0.3f));
        Box("Road", new Vector3(4f, 0.02f, 12f), new Vector3(6f, 0.04f, 36f), new Color(0.55f, 0.45f, 0.32f));

        // деревня: несколько домов
        Color wall = new Color(0.82f, 0.75f, 0.62f);
        Color roof = new Color(0.55f, 0.25f, 0.2f);
        BuildHouse(new Vector3(-8f, 0f, 16f), wall, roof);
        BuildHouse(new Vector3(-14f, 0f, 8f), wall, roof);
        BuildHouse(new Vector3(-6f, 0f, 2f), wall, roof);
        BuildHouse(new Vector3(-16f, 0f, -6f), wall, roof);

        // старая башня
        Cyl("Tower", new Vector3(22f, 7f, 12f), 4f, 14f, new Color(0.62f, 0.6f, 0.58f));
        Cyl("TowerTop", new Vector3(22f, 14.5f, 12f), 4.6f, 1f, new Color(0.45f, 0.44f, 0.42f));

        // арка перехода
        Box("ArchLeft", new Vector3(30f, 2.5f, 12f), new Vector3(1.2f, 5f, 1.2f), new Color(0.7f, 0.68f, 0.65f));
        Box("ArchRight", new Vector3(34f, 2.5f, 12f), new Vector3(1.2f, 5f, 1.2f), new Color(0.7f, 0.68f, 0.65f));
        Box("ArchTop", new Vector3(32f, 5.4f, 12f), new Vector3(6f, 0.8f, 1.2f), new Color(0.7f, 0.68f, 0.65f));

        // забор вдоль дороги
        Box("Fence", new Vector3(7.5f, 0.7f, 18f), new Vector3(0.3f, 1.4f, 20f), new Color(0.5f, 0.35f, 0.22f));

        // калитка: закрыта, пока садовник не получит фонарь
        Box("GatePostLeft", new Vector3(1f, 1.6f, 8f), new Vector3(0.4f, 3.2f, 0.4f), new Color(0.45f, 0.32f, 0.2f));
        Box("GatePostRight", new Vector3(7f, 1.6f, 8f), new Vector3(0.4f, 3.2f, 0.4f), new Color(0.45f, 0.32f, 0.2f));
        var gate = Box("Gate", new Vector3(4f, 1.4f, 8f), new Vector3(6f, 2.8f, 0.3f), new Color(0.42f, 0.3f, 0.18f));
        gate.AddComponent<Gate>();

        // садовник у дороги
        var gardener = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        gardener.name = "Gardener";
        gardener.transform.position = new Vector3(1.6f, 1f, 15f);
        gardener.GetComponent<Renderer>().sharedMaterial = Mat(new Color(0.35f, 0.5f, 0.28f));
        var gardenerHead = Ball("Head", Vector3.zero, 0.28f, new Color(0.95f, 0.82f, 0.66f));
        Destroy(gardenerHead.GetComponent<Collider>());
        gardenerHead.transform.SetParent(gardener.transform, false);
        gardenerHead.transform.localPosition = new Vector3(0f, 0.55f, 0f);
        gardener.AddComponent<Gardener>();

        // фонарь лежит у домов
        var lantern = Cyl("Lantern", new Vector3(-2f, 0.35f, 19f), 0.25f, 0.7f, new Color(0.9f, 0.75f, 0.3f));
        lantern.AddComponent<Lantern>();

        Dialogue.Ensure();

        MakePlayer(new Vector3(0f, 0.3f, 24f));
        MakeCamera(new Vector3(0f, 3f, 28f));

        gameObject.AddComponent<Hud>();
    }

    void BuildHouse(Vector3 at, Color wall, Color roof)
    {
        Box("House", at + new Vector3(0f, 1.6f, 0f), new Vector3(5f, 3.2f, 5f), wall);
        Box("Roof", at + new Vector3(0f, 3.6f, 0f), new Vector3(5.6f, 1.2f, 5.6f), roof);
    }

    // ---------- второй уровень ----------

    void BuildLevel2()
    {
        MakeSun();
        Box("Start", new Vector3(0f, -0.5f, 0f), new Vector3(12f, 1f, 12f), new Color(0.6f, 0.72f, 0.5f));
        MakePlayer(new Vector3(0f, 0.5f, 0f));
        MakeCamera(new Vector3(0f, 3f, -6f));
    }

    // ---------- интерфейс ----------

    public static Text Label(string name, string text, int size, TextAnchor anchor)
    {
        if (canvas == null)
        {
            var go = new GameObject("Canvas");
            canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            go.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            go.AddComponent<GraphicRaycaster>();
            new GameObject("EventSystem").AddComponent<UnityEngine.EventSystems.EventSystem>();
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
        rect.sizeDelta = new Vector2(0f, 200f);
        return label;
    }
}
