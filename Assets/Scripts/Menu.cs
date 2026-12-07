using UnityEngine;
using UnityEngine.UI;

// Главное меню: картинка на фоне, заголовок и кнопки.
public class Menu : MonoBehaviour
{
    void Start()
    {
        Game.Reset();
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Build();
    }

    void Build()
    {
        // подсказку из старой сцены убираем, кнопки рисуем сами
        var oldHint = GameObject.Find("Hint");
        if (oldHint != null) Destroy(oldHint);

        var canvas = GameObject.Find("Canvas");
        if (canvas == null)
        {
            UiSprites.Canvas("Canvas", null, 0);
            canvas = GameObject.Find("Canvas");
        }

        // приводим существующую канву к общему масштабу
        var scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = canvas.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = UiSprites.Reference;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        Game.Reset();

        MakeBackground(canvas.transform);
        MakeTitle(canvas.transform);

        var root = canvas.transform;
        UiSprites.Button(root, "Новая игра", new Vector2(520f, 104f), new Vector2(-520f, 60f), StartGame, 30);
        UiSprites.Button(root, "Управление", new Vector2(520f, 104f), new Vector2(-520f, -70f), Controls.Show, 30);
        UiSprites.Button(root, "Выход", new Vector2(520f, 104f), new Vector2(-520f, -200f), Quit, 30);

        Bootstrap.EnsureEventSystem();
    }

    // Заголовок на светлой картинке: тёмный цвет и светлая тень, иначе не читается.
    static void MakeTitle(Transform canvas)
    {
        var title = GameObject.Find("Title");
        if (title == null) return;

        var text = title.GetComponent<Text>();
        if (text != null)
        {
            text.color = UiSprites.Cream;
            text.fontSize = 96;
        }

        if (title.GetComponent<Shadow>() == null)
        {
            var shadow = title.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.12f, 0.2f, 0.25f, 0.75f);
            shadow.effectDistance = new Vector2(3f, -3f);
        }

        var rect = title.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.sizeDelta = new Vector2(0f, 220f);
        rect.anchoredPosition = new Vector2(0f, -90f);

        var label = title.GetComponent<Text>();
        if (label != null) label.alignment = TextAnchor.UpperCenter;
    }

    // Картинка на весь экран вместо трёхмерной сцены.
    static void MakeBackground(Transform canvas)
    {
        var old = GameObject.Find("Background");
        if (old != null) return;

        var go = new GameObject("Background");
        go.transform.SetParent(canvas, false);
        go.transform.SetAsFirstSibling();

        var image = UiSprites.Picture(go, "menu-bg", Color.white);
        image.raycastTarget = false;
        UiSprites.Stretch(image.rectTransform, 0f, 0f, 0f, 0f);
    }

    void Update()
    {
        if (Controls.IsOpen || Intro.IsOpen) return;

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)) StartGame();
        if (Input.GetKeyDown(KeyCode.Escape)) Quit();
    }

    void StartGame()
    {
        Sound.Beep();
        Intro.Show();
    }

    void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
