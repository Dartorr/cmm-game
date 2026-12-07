using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Главное меню: заголовок, кнопки «Новая игра» и «Выход».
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
            canvas = new GameObject("Canvas");
            var c = canvas.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvas.AddComponent<GraphicRaycaster>();
        }

        MakeBackground(canvas.transform);
        MakeTitle(canvas.transform);
        MakeButton(canvas.transform, "Новая игра", new Vector2(0f, -20f), StartGame);
        MakeButton(canvas.transform, "Управление", new Vector2(0f, -90f), Controls.Show);
        MakeButton(canvas.transform, "Выход", new Vector2(0f, -160f), Quit);

        Bootstrap.EnsureEventSystem();
    }

    // Заголовок на светлой картинке: тёмный цвет и тень, иначе не читается.
    static void MakeTitle(Transform canvas)
    {
        var title = GameObject.Find("Title");
        if (title == null) return;

        var text = title.GetComponent<Text>();
        if (text != null) text.color = new Color(0.12f, 0.16f, 0.26f);

        if (title.GetComponent<Shadow>() == null)
        {
            var shadow = title.AddComponent<Shadow>();
            shadow.effectColor = new Color(1f, 1f, 1f, 0.5f);
            shadow.effectDistance = new Vector2(2f, -2f);
        }
    }

    // Картинка на весь экран вместо трёхмерной сцены.
    static void MakeBackground(Transform canvas)
    {
        var texture = Resources.Load<Texture2D>("UI/menu-bg");
        if (texture == null)
        {
            Debug.LogWarning("Нет картинки меню: Resources/UI/menu-bg");
            return;
        }

        var go = new GameObject("Background");
        go.transform.SetParent(canvas, false);
        go.transform.SetAsFirstSibling();

        var image = go.AddComponent<Image>();
        image.sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        image.color = Color.white;
        image.raycastTarget = false;

        var rect = image.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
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

    static void MakeButton(Transform parent, string label, Vector2 position, UnityEngine.Events.UnityAction action)
    {
        var go = new GameObject("Button " + label);
        go.transform.SetParent(parent, false);
        UiSprites.Picture(go, "panel-button", Color.white);

        var image = go.GetComponent<Image>();
        var rect = image.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(340f, 56f);
        rect.anchoredPosition = position;

        var button = go.AddComponent<Button>();
        button.onClick.AddListener(action);
        var colors = button.colors;
        colors.highlightedColor = new Color(1f, 0.86f, 0.8f);
        colors.pressedColor = new Color(0.95f, 0.78f, 0.7f);
        button.colors = colors;

        var textGo = new GameObject("Label");
        textGo.transform.SetParent(go.transform, false);
        var text = textGo.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = label;
        text.fontSize = 24;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = UiSprites.Ink;

        var textRect = text.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(40f, 4f);
        textRect.offsetMax = new Vector2(-40f, -4f);
    }
}
