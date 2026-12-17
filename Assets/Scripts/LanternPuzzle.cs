using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Фонарь в книге: шесть карточек рубашкой вверх, три пары — фонарь, огонь, масло.
// Пока все пары не найдены, фонарь остаётся лежать в мире.
public class LanternPuzzle : MonoBehaviour
{
    public static LanternPuzzle I;
    public static bool IsOpen { get { return I != null && I.open; } }

    const int pairs = 3;
    const int count = pairs * 2;
    const float cardWidth = 170f;
    const float cardHeight = 220f;
    const float gap = 26f;

    // Имена картинок в Resources/UI и подписи на случай, если картинки ещё нет.
    static readonly string[] art = { "card-lantern", "card-fire", "card-oil" };
    static readonly string[] words = { "фонарь", "огонь", "масло" };
    static readonly Color[] tint =
    {
        new Color(0.95f, 0.78f, 0.38f),
        new Color(0.86f, 0.42f, 0.28f),
        new Color(0.55f, 0.70f, 0.45f)
    };

    GameObject root;
    readonly Image[] faces = new Image[count];
    readonly Text[] labels = new Text[count];
    readonly int[] value = new int[count];
    readonly bool[] matched = new bool[count];

    GameObject lantern;
    int first = -1;
    bool busy;
    bool open;

    public static void Show(GameObject lanternObject)
    {
        if (I == null)
        {
            var go = new GameObject("LanternPuzzle");
            Object.DontDestroyOnLoad(go);
            I = go.AddComponent<LanternPuzzle>();
            I.Build();
        }
        I.lantern = lanternObject;
        I.Open();
    }

    void Update()
    {
        if (open && !busy && Input.GetKeyDown(KeyCode.Escape)) Close();
    }

    void Open()
    {
        open = true;
        first = -1;
        busy = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        root.SetActive(true);
        Deal();
    }

    void Close()
    {
        open = false;
        root.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Deal()
    {
        // по две карточки каждого вида, затем перемешиваем
        for (int i = 0; i < count; i++)
        {
            value[i] = i / 2;
            matched[i] = false;
        }

        for (int i = count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int tmp = value[i];
            value[i] = value[j];
            value[j] = tmp;
        }

        for (int i = 0; i < count; i++) ShowBack(i);
    }

    void ShowBack(int index)
    {
        faces[index].sprite = UiSprites.Get("card-back");
        faces[index].color = Color.white;
        labels[index].enabled = false;
    }

    void ShowFace(int index)
    {
        var sprite = UiSprites.Get(art[value[index]]);
        if (sprite != null)
        {
            faces[index].sprite = sprite;
            faces[index].color = Color.white;
            labels[index].enabled = false;
        }
        else
        {
            // картинки нет — цветная карточка с подписью, игра всё равно работает
            faces[index].sprite = null;
            faces[index].color = tint[value[index]];
            labels[index].text = words[value[index]];
            labels[index].enabled = true;
        }
    }

    void Pick(int index)
    {
        if (busy || matched[index] || index == first) return;

        ShowFace(index);
        Sound.Beep();

        if (first < 0)
        {
            first = index;
            return;
        }

        if (value[first] == value[index])
        {
            matched[first] = true;
            matched[index] = true;
            first = -1;
            Sound.Pickup();
            Check();
            return;
        }

        busy = true;
        StartCoroutine(HideBoth(first, index));
    }

    IEnumerator HideBoth(int a, int b)
    {
        yield return new WaitForSeconds(0.7f);
        ShowBack(a);
        ShowBack(b);
        first = -1;
        busy = false;
    }

    void Check()
    {
        for (int i = 0; i < count; i++)
        {
            if (!matched[i]) return;
        }

        GameObject taken = lantern;
        lantern = null;
        Close();

        if (taken != null) Destroy(taken);
        Game.hasLantern = true;
        Sound.Pickup();
        Toast.Show("Фонарь у тебя");
    }

    void Build()
    {
        var canvas = UiSprites.Canvas("LanternCanvas", transform, 46);

        root = new GameObject("LanternRoot");
        root.transform.SetParent(canvas.transform, false);
        var rootRect = root.AddComponent<RectTransform>();
        UiSprites.Stretch(rootRect, 0f, 0f, 0f, 0f);

        var backdrop = new GameObject("Backdrop");
        backdrop.transform.SetParent(root.transform, false);
        var dark = backdrop.AddComponent<Image>();
        dark.color = new Color(0f, 0f, 0f, 0.6f);
        UiSprites.Stretch(dark.rectTransform, 0f, 0f, 0f, 0f);

        var book = UiSprites.Card(root.transform, "Book", "book-spread", new Vector2(1600f, 900f), Vector2.zero);

        var title = UiSprites.Label(book.transform, "Title", 30, TextAnchor.MiddleCenter, UiSprites.Teal);
        title.text = "Фонарь заперт в книге.\nНайди три пары:\nфонарь, огонь и капля масла";
        title.rectTransform.anchorMin = new Vector2(0.11f, 0.38f);
        title.rectTransform.anchorMax = new Vector2(0.45f, 0.74f);
        title.rectTransform.offsetMin = Vector2.zero;
        title.rectTransform.offsetMax = Vector2.zero;

        var hint = UiSprites.Label(book.transform, "Hint", 22, TextAnchor.LowerCenter, UiSprites.InkSoft);
        hint.text = "Открывай по две карточки      ·      Esc — закрыть";
        hint.rectTransform.anchorMin = new Vector2(0f, 0f);
        hint.rectTransform.anchorMax = new Vector2(1f, 0f);
        hint.rectTransform.pivot = new Vector2(0.5f, 0f);
        hint.rectTransform.sizeDelta = new Vector2(-200f, 36f);
        hint.rectTransform.anchoredPosition = new Vector2(0f, 30f);

        // 3x2 на правой странице
        var grid = new GameObject("Grid");
        grid.transform.SetParent(book.transform, false);
        var gridRect = grid.AddComponent<RectTransform>();
        gridRect.anchorMin = new Vector2(0.72f, 0.52f);
        gridRect.anchorMax = new Vector2(0.72f, 0.52f);
        gridRect.pivot = new Vector2(0.5f, 0.5f);
        gridRect.sizeDelta = new Vector2(cardWidth * 3f + gap * 2f, cardHeight * 2f + gap);
        gridRect.anchoredPosition = Vector2.zero;

        for (int i = 0; i < count; i++)
        {
            int col = i % 3;
            int row = i / 3;

            var cardGo = new GameObject("Card " + i);
            cardGo.transform.SetParent(grid.transform, false);
            var image = cardGo.AddComponent<Image>();
            image.color = Color.white;

            var rect = image.rectTransform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(cardWidth, cardHeight);
            rect.anchoredPosition = new Vector2(
                col * (cardWidth + gap) + cardWidth * 0.5f,
                -(row * (cardHeight + gap) + cardHeight * 0.5f));

            var button = cardGo.AddComponent<Button>();
            int captured = i;
            button.onClick.AddListener(new UnityAction(() => Pick(captured)));

            var label = UiSprites.Label(cardGo.transform, "Word", 26, TextAnchor.MiddleCenter, UiSprites.Ink);
            UiSprites.Stretch(label.rectTransform, 8f, 8f, 8f, 8f);
            label.enabled = false;

            faces[i] = image;
            labels[i] = label;
            ShowBack(i);
        }

        UiSprites.Button(book.transform, "Назад", new Vector2(300f, 110f), new Vector2(-560f, -390f), Close, 24, 40f);

        root.SetActive(false);
    }
}
