using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Окно «Управление»: список клавиш. Открывается по F1, из паузы и из главного меню.
public class Controls : MonoBehaviour
{
    public static Controls I;
    public static bool IsOpen { get { return I != null && I.open; } }

    GameObject panel;
    bool open;
    float previousTimeScale = 1f;

    public static void Show()
    {
        if (I == null)
        {
            var go = new GameObject("Controls");
            Object.DontDestroyOnLoad(go);
            I = go.AddComponent<Controls>();
            I.Build();
        }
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
        panel.SetActive(true);
    }

    void Close()
    {
        open = false;
        Time.timeScale = previousTimeScale <= 0f ? 1f : previousTimeScale;
        panel.SetActive(false);
    }

    void Build()
    {
        var canvasGo = new GameObject("ControlsCanvas");
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 60;
        canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGo.AddComponent<GraphicRaycaster>();

        panel = new GameObject("Panel");
        panel.transform.SetParent(canvasGo.transform, false);
        UiSprites.Picture(panel, "panel-button", Color.white);

        var rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(860f, 520f);
        rect.anchoredPosition = Vector2.zero;

        var title = Text("Title", panel.transform, 30, TextAnchor.UpperCenter, UiSprites.Teal);
        title.text = "УПРАВЛЕНИЕ";
        title.rectTransform.anchorMin = new Vector2(0f, 1f);
        title.rectTransform.anchorMax = new Vector2(1f, 1f);
        title.rectTransform.pivot = new Vector2(0.5f, 1f);
        title.rectTransform.sizeDelta = new Vector2(-60f, 46f);
        title.rectTransform.anchoredPosition = new Vector2(0f, -22f);

        var body = Text("Body", panel.transform, 22, TextAnchor.UpperLeft, UiSprites.Ink);
        body.text =
            "Движение\n" +
            "   WASD — ходьба,   Shift — бег (с ним легче прыгать),   Пробел — прыжок\n" +
            "   Мышь — поворот камеры, она сама встаёт за спину\n\n" +
            "Действия\n" +
            "   E — поговорить, подобрать предмет, активировать объект\n\n" +
            "Диалог\n" +
            "   Цифры 1–4 или клик мышью — выбрать ответ\n" +
            "   Пробел / Enter — продолжить,   Esc — закрыть разговор\n\n" +
            "Задания\n" +
            "   Tab — скрыть или показать трекер,   J — полный журнал заданий\n\n" +
            "Меню\n" +
            "   Esc — пауза,   F1 — это окно";
        body.rectTransform.anchorMin = new Vector2(0f, 0f);
        body.rectTransform.anchorMax = new Vector2(1f, 1f);
        body.rectTransform.offsetMin = new Vector2(48f, 80f);
        body.rectTransform.offsetMax = new Vector2(-48f, -70f);
        body.horizontalOverflow = HorizontalWrapMode.Wrap;

        var backGo = new GameObject("Back");
        backGo.transform.SetParent(panel.transform, false);
        UiSprites.Picture(backGo, "panel-button", Color.white);

        var backRect = backGo.GetComponent<RectTransform>();
        backRect.anchorMin = new Vector2(0.5f, 0f);
        backRect.anchorMax = new Vector2(0.5f, 0f);
        backRect.pivot = new Vector2(0.5f, 0f);
        backRect.sizeDelta = new Vector2(280f, 52f);
        backRect.anchoredPosition = new Vector2(0f, 16f);

        var click = backGo.AddComponent<Button>();
        click.onClick.AddListener(new UnityAction(Close));

        var button = Text("BackLabel", backGo.transform, 22, TextAnchor.MiddleCenter, UiSprites.Ink);
        button.text = "Назад";
        button.rectTransform.anchorMin = Vector2.zero;
        button.rectTransform.anchorMax = Vector2.one;
        button.rectTransform.offsetMin = new Vector2(40f, 4f);
        button.rectTransform.offsetMax = new Vector2(-40f, -4f);

        panel.SetActive(false);
    }

    static Text Text(string name, Transform parent, int size, TextAnchor anchor, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var text = go.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.alignment = anchor;
        text.color = color;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }
}
