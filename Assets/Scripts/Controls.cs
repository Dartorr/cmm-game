using UnityEngine;
using UnityEngine.UI;

// Окно «Управление»: список клавиш. Открывается по F1, из паузы и из главного меню.
public class Controls : MonoBehaviour
{
    public static Controls I;
    public static bool IsOpen { get { return I != null && I.open; } }

    GameObject root;
    bool open;
    float previousTimeScale = 1f;

    // Создаёт объект заранее, чтобы клавиша F1 работала в любой момент.
    public static void Prepare()
    {
        if (I != null) return;

        var go = new GameObject("Controls");
        Object.DontDestroyOnLoad(go);
        I = go.AddComponent<Controls>();
        I.Build();
    }

    public static void Show()
    {
        Prepare();
        I.Open();
    }

    public static void Hide()
    {
        if (I != null) I.Close();
    }

    public static void Toggle()
    {
        if (IsOpen) Hide();
        else Show();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1)) Toggle();
        if (open && Input.GetKeyDown(KeyCode.Escape)) Close();
    }

    void Open()
    {
        open = true;
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        root.SetActive(true);
        Bootstrap.EnsureEventSystem();
    }

    void Close()
    {
        open = false;
        Time.timeScale = previousTimeScale <= 0f ? 1f : previousTimeScale;
        root.SetActive(false);
    }

    void Build()
    {
        var canvas = UiSprites.Canvas("ControlsCanvas", transform, 60);

        // корень: затемнение и панель. Скрываем целиком, иначе затемнение остаётся.
        root = new GameObject("ControlsRoot");
        root.transform.SetParent(canvas.transform, false);
        var rootRect = root.AddComponent<RectTransform>();
        UiSprites.Stretch(rootRect, 0f, 0f, 0f, 0f);

        var backdrop = new GameObject("Backdrop");
        backdrop.transform.SetParent(root.transform, false);
        var dark = backdrop.AddComponent<Image>();
        dark.color = UiLayout.Backdrop;
        UiSprites.Stretch(dark.rectTransform, 0f, 0f, 0f, 0f);

        var panel = UiSprites.Card(root.transform, "Panel", "dialog-panel", new Vector2(1560f, 840f), Vector2.zero);

        var title = UiSprites.Label(panel.transform, "Title", 36, TextAnchor.UpperLeft, UiSprites.Teal);
        title.text = "УПРАВЛЕНИЕ";
        Place(title.rectTransform, UiLayout.ControlsTitleX, UiLayout.ControlsTitleY, UiLayout.ControlsTitleW, UiLayout.ControlsTitleH);

        var body = UiSprites.Label(panel.transform, "Body", UiLayout.ControlsFontSize, TextAnchor.UpperLeft, UiSprites.Ink);
        body.text =
            "Движение\n" +
            "      WASD — ходьба      Shift — бег (с ним легче прыгать)      Пробел — прыжок\n" +
            "      Мышь — поворот камеры, она сама встаёт за спину\n\n" +
            "Действия\n" +
            "      E — поговорить, подобрать предмет, активировать объект\n\n" +
            "Диалог\n" +
            "      Цифры 1–4 или клик мышью — выбрать ответ\n" +
            "      Пробел / Enter — продолжить      Esc — закрыть разговор\n\n" +
            "Задания\n" +
            "      Tab — скрыть или показать трекер      J — полный журнал заданий\n\n" +
            "Меню\n" +
            "      Esc — пауза      F1 — это окно";
        Place(body.rectTransform, UiLayout.ControlsTextX, UiLayout.ControlsTextY, UiLayout.ControlsTextW, UiLayout.ControlsTextH);

        // кнопка вне панели, под ней — чтобы не перекрывать текст
        UiSprites.Button(root.transform, "Назад", new Vector2(400f, 120f), new Vector2(0f, -490f), Close, 24, 45f);

        root.SetActive(false);
    }

    // Раскладка от верхнего левого угла панели.
    static void Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = new Vector2(x, y);
    }
}
