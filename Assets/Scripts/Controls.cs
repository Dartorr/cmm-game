using UnityEngine;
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
        Bootstrap.EnsureEventSystem();
    }

    void Close()
    {
        open = false;
        Time.timeScale = previousTimeScale <= 0f ? 1f : previousTimeScale;
        panel.SetActive(false);
    }

    void Build()
    {
        var canvas = UiSprites.Canvas("ControlsCanvas", transform, 60);

        // затемнение, чтобы игра на фоне не мешала
        var back = new GameObject("Backdrop");
        back.transform.SetParent(canvas.transform, false);
        var dark = back.AddComponent<Image>();
        dark.color = new Color(0f, 0f, 0f, 0.55f);
        UiSprites.Stretch(dark.rectTransform, 0f, 0f, 0f, 0f);

        panel = UiSprites.Card(canvas.transform, "Panel", "dialog-panel", new Vector2(1560f, 660f), Vector2.zero);

        var title = UiSprites.Label(panel.transform, "Title", 36, TextAnchor.UpperCenter, UiSprites.Teal);
        title.text = "УПРАВЛЕНИЕ";
        UiSprites.Stretch(title.rectTransform, 280f, 566f, 280f, 0f);

        var body = UiSprites.Label(panel.transform, "Body", 23, TextAnchor.UpperLeft, UiSprites.Ink);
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
        UiSprites.Stretch(body.rectTransform, 300f, 160f, 300f, 130f);

        UiSprites.Button(panel.transform, "Назад", new Vector2(400f, 130f), new Vector2(0f, -240f), Close, 24, 45f);

        panel.SetActive(false);
    }
}
