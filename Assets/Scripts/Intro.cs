using UnityEngine;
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
        var canvas = UiSprites.Canvas("IntroCanvas", transform, 55);

        // затемнение на весь экран, чтобы меню не просвечивало
        var backdrop = new GameObject("Backdrop");
        backdrop.transform.SetParent(canvas.transform, false);
        var dark = backdrop.AddComponent<Image>();
        dark.color = new Color(0.05f, 0.04f, 0.06f, 0.92f);
        UiSprites.Stretch(dark.rectTransform, 0f, 0f, 0f, 0f);

        panel = UiSprites.Card(canvas.transform, "Book", "book-spread", new Vector2(1720f, 980f), Vector2.zero);

        leftPage = UiSprites.Label(panel.transform, "Left", 28, TextAnchor.UpperLeft, UiSprites.Ink);
        leftPage.rectTransform.anchorMin = new Vector2(0.10f, 0.24f);
        leftPage.rectTransform.anchorMax = new Vector2(0.47f, 0.80f);
        leftPage.rectTransform.offsetMin = Vector2.zero;
        leftPage.rectTransform.offsetMax = Vector2.zero;

        rightPage = UiSprites.Label(panel.transform, "Right", 28, TextAnchor.UpperLeft, UiSprites.Ink);
        rightPage.rectTransform.anchorMin = new Vector2(0.53f, 0.24f);
        rightPage.rectTransform.anchorMax = new Vector2(0.90f, 0.80f);
        rightPage.rectTransform.offsetMin = Vector2.zero;
        rightPage.rectTransform.offsetMax = Vector2.zero;

        var button = UiSprites.Button(panel.transform, "Далее", new Vector2(400f, 84f), Vector2.zero, Next, 28);
        var buttonRect = button.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.60f, 0.08f);
        buttonRect.anchorMax = new Vector2(0.60f, 0.08f);
        buttonRect.pivot = new Vector2(0.5f, 0.5f);
        buttonRect.anchoredPosition = Vector2.zero;

        buttonLabel = button.GetComponentInChildren<Text>();

        panel.SetActive(false);
    }
}
