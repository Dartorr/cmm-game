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

    void Back()
    {
        if (page > 0)
        {
            page--;
            ShowPage();
        }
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

        // корень: затемнение + книга. Скрываем корень целиком, иначе затемнение
        // остаётся висеть после закрытия книги.
        panel = new GameObject("IntroRoot");
        panel.transform.SetParent(canvas.transform, false);
        var rootRect = panel.AddComponent<RectTransform>();
        UiSprites.Stretch(rootRect, 0f, 0f, 0f, 0f);

        var backdrop = new GameObject("Backdrop");
        backdrop.transform.SetParent(panel.transform, false);
        var dark = backdrop.AddComponent<Image>();
        dark.color = new Color(0.05f, 0.04f, 0.06f, 0.95f);
        UiSprites.Stretch(dark.rectTransform, 0f, 0f, 0f, 0f);

        var book = UiSprites.Card(panel.transform, "Book", "book-spread", new Vector2(1720f, 980f), Vector2.zero);

        leftPage = UiSprites.Label(book.transform, "Left", UiLayout.IntroFontSize, TextAnchor.UpperLeft, UiSprites.Ink);
        leftPage.rectTransform.anchorMin = UiLayout.IntroLeftMin;
        leftPage.rectTransform.anchorMax = UiLayout.IntroLeftMax;
        leftPage.rectTransform.offsetMin = Vector2.zero;
        leftPage.rectTransform.offsetMax = Vector2.zero;

        rightPage = UiSprites.Label(book.transform, "Right", UiLayout.IntroFontSize, TextAnchor.UpperLeft, UiSprites.Ink);
        rightPage.rectTransform.anchorMin = UiLayout.IntroRightMin;
        rightPage.rectTransform.anchorMax = UiLayout.IntroRightMax;
        rightPage.rectTransform.offsetMin = Vector2.zero;
        rightPage.rectTransform.offsetMax = Vector2.zero;

        var button = UiSprites.Button(book.transform, "Далее", new Vector2(400f, 150f), Vector2.zero, Next, 26);
        var buttonRect = button.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.68f, 0.10f);
        buttonRect.anchorMax = new Vector2(0.68f, 0.10f);
        buttonRect.pivot = new Vector2(0.5f, 0.5f);
        buttonRect.anchoredPosition = Vector2.zero;

        buttonLabel = button.GetComponentInChildren<Text>();

        var backButton = UiSprites.Button(book.transform, "Назад", new Vector2(300f, 120f), Vector2.zero, Back, 24);
        var backRect = backButton.GetComponent<RectTransform>();
        backRect.anchorMin = new Vector2(0.30f, 0.10f);
        backRect.anchorMax = new Vector2(0.30f, 0.10f);
        backRect.pivot = new Vector2(0.5f, 0.5f);
        backRect.anchoredPosition = Vector2.zero;

        panel.SetActive(false);
    }
}
