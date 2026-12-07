using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Предыстория после «Новая игра»: три разворота книги от лица Старца.
public class Intro : MonoBehaviour
{
    public static Intro I;
    public static bool IsOpen { get { return I != null && I.open; } }

    static readonly string[][] pages =
    {
        new[]
        {
            "Меня называют Старцем. Я живу высоко над облаками, там, где кончается земля. " +
            "Это моя книга. Много лет я записывал в неё всех, кто проходил мимо моего дома.",

            "Однажды ночью поднялся сильный ветер. Он вырвал книгу из моих рук и унёс вниз, " +
            "сквозь облака. Сам спуститься за ней я не могу."
        },
        new[]
        {
            "Если ты читаешь эти строки — значит, книга нашла тебя. Она сама выбирает, к кому упасть.",

            "Прошу тебя: верни её мне. Путь идёт через деревню, мимо старой башни и выше облаков."
        },
        new[]
        {
            "Тому, кто принесёт книгу, я подарю дар — такой, который нельзя потерять.",

            "Только не спеши. Если по дороге кто-то попросит о помощи — не проходи мимо. " +
            "Я буду ждать.\n\n— Старец"
        }
    };

    GameObject panel;
    Text leftPage;
    Text rightPage;
    Text buttonLabel;
    int page;
    bool open;

    public static void Show()
    {
        if (I == null)
        {
            var go = new GameObject("Intro");
            Object.DontDestroyOnLoad(go);
            I = go.AddComponent<Intro>();
            I.Build();
        }
        I.Open();
    }

    void Update()
    {
        if (!open) return;

        if (Input.GetKeyDown(KeyCode.Escape)) Finish();
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)) Next();
    }

    void Open()
    {
        open = true;
        page = 0;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        panel.SetActive(true);
        ShowPage();
    }

    void Next()
    {
        if (page < pages.Length - 1)
        {
            page++;
            ShowPage();
            return;
        }
        Finish();
    }

    void Finish()
    {
        open = false;
        panel.SetActive(false);
        Time.timeScale = 1f;
        Loading.Load("Level_01");
    }

    void ShowPage()
    {
        leftPage.text = pages[page][0];
        rightPage.text = pages[page][1];
        buttonLabel.text = page < pages.Length - 1 ? "Далее" : "Начать путь";
    }

    void Build()
    {
        var canvasGo = new GameObject("IntroCanvas");
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 55;
        canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGo.AddComponent<GraphicRaycaster>();

        panel = new GameObject("Panel");
        panel.transform.SetParent(canvasGo.transform, false);
        UiSprites.Picture(panel, "book-spread", Color.white);

        var rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(60f, 60f);
        rect.offsetMax = new Vector2(-60f, -60f);

        leftPage = Page("Left", new Vector2(0.06f, 0.16f), new Vector2(0.48f, 0.86f));
        rightPage = Page("Right", new Vector2(0.52f, 0.16f), new Vector2(0.94f, 0.86f));

        var button = new GameObject("Next");
        button.transform.SetParent(panel.transform, false);
        UiSprites.Picture(button, "panel-button", Color.white);
        var buttonRect = button.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.58f, 0.02f);
        buttonRect.anchorMax = new Vector2(0.92f, 0.13f);
        buttonRect.offsetMin = Vector2.zero;
        buttonRect.offsetMax = Vector2.zero;

        var click = button.AddComponent<Button>();
        click.onClick.AddListener(new UnityAction(Next));

        buttonLabel = Text(button.transform, 26, TextAnchor.MiddleCenter, UiSprites.Teal);
        buttonLabel.text = "Далее";
        buttonLabel.rectTransform.anchorMin = Vector2.zero;
        buttonLabel.rectTransform.anchorMax = Vector2.one;
        buttonLabel.rectTransform.offsetMin = Vector2.zero;
        buttonLabel.rectTransform.offsetMax = Vector2.zero;

        panel.SetActive(false);
    }

    Text Page(string name, Vector2 min, Vector2 max)
    {
        var text = Text(panel.transform, 22, TextAnchor.UpperLeft, UiSprites.Ink);
        text.gameObject.name = name;
        text.rectTransform.anchorMin = min;
        text.rectTransform.anchorMax = max;
        text.rectTransform.offsetMin = Vector2.zero;
        text.rectTransform.offsetMax = Vector2.zero;
        return text;
    }

    static Text Text(Transform parent, int size, TextAnchor anchor, Color color)
    {
        var go = new GameObject("Text");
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
