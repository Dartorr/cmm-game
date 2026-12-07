using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Пазл «Обложка книги»: 3x3 кусочка, клик поворачивает на 90 градусов.
public class CoverPuzzle : MonoBehaviour
{
    public static CoverPuzzle I;
    public static bool IsOpen { get { return I != null && I.open; } }

    const int size = 3;

    GameObject panel;
    readonly Image[] tiles = new Image[size * size];
    readonly int[] turns = new int[size * size];
    bool open;

    public static void Show()
    {
        if (I == null)
        {
            var go = new GameObject("CoverPuzzle");
            Object.DontDestroyOnLoad(go);
            I = go.AddComponent<CoverPuzzle>();
            I.Build();
        }
        I.Open();
    }

    void Update()
    {
        if (open && Input.GetKeyDown(KeyCode.Escape)) Close();
    }

    void Open()
    {
        if (Game.puzzleSolved)
        {
            Toast.Show("Указатель уже собран");
            return;
        }

        open = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        panel.SetActive(true);
        Shuffle();
    }

    void Close()
    {
        open = false;
        panel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Перемешиваем так, чтобы пазл не оказался собран сразу.
    void Shuffle()
    {
        bool anyTurned = false;
        for (int i = 0; i < turns.Length; i++)
        {
            turns[i] = Random.Range(0, 4);
            if (turns[i] != 0) anyTurned = true;
        }
        if (!anyTurned) turns[0] = 1;

        for (int i = 0; i < tiles.Length; i++) Apply(i);
    }

    void Rotate(int index)
    {
        turns[index] = (turns[index] + 1) % 4;
        Apply(index);
        Sound.Beep();
        Check();
    }

    void Apply(int index)
    {
        if (tiles[index] == null) return;
        tiles[index].rectTransform.localEulerAngles = new Vector3(0f, 0f, -90f * turns[index]);
    }

    void Check()
    {
        for (int i = 0; i < turns.Length; i++)
        {
            if (turns[i] != 0) return;
        }

        Close();
        Puzzle.StartPuzzle();
    }

    void Build()
    {
        var canvasGo = new GameObject("PuzzleCanvas");
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 45;
        canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGo.AddComponent<GraphicRaycaster>();

        panel = new GameObject("Panel");
        panel.transform.SetParent(canvasGo.transform, false);
        UiSprites.Picture(panel, "dialog-panel", Color.white);

        var panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(760f, 760f);
        panelRect.anchoredPosition = Vector2.zero;

        var title = MakeText("Title", panel.transform, 26, TextAnchor.UpperCenter, UiSprites.Teal);
        title.text = "Собери картинку с указателя";
        title.rectTransform.anchorMin = new Vector2(0f, 1f);
        title.rectTransform.anchorMax = new Vector2(1f, 1f);
        title.rectTransform.pivot = new Vector2(0.5f, 1f);
        title.rectTransform.sizeDelta = new Vector2(-120f, 40f);
        title.rectTransform.anchoredPosition = new Vector2(0f, -26f);

        var hint = MakeText("Hint", panel.transform, 18, TextAnchor.LowerCenter, UiSprites.InkSoft);
        hint.text = "Клик по кусочку — поворот на 90°   ·   Esc — закрыть";
        hint.rectTransform.anchorMin = new Vector2(0f, 0f);
        hint.rectTransform.anchorMax = new Vector2(1f, 0f);
        hint.rectTransform.pivot = new Vector2(0.5f, 0f);
        hint.rectTransform.sizeDelta = new Vector2(-120f, 30f);
        hint.rectTransform.anchoredPosition = new Vector2(0f, 22f);

        var grid = new GameObject("Grid");
        grid.transform.SetParent(panel.transform, false);
        var gridRect = grid.AddComponent<RectTransform>();
        gridRect.anchorMin = new Vector2(0.5f, 0.5f);
        gridRect.anchorMax = new Vector2(0.5f, 0.5f);
        gridRect.pivot = new Vector2(0.5f, 0.5f);
        gridRect.sizeDelta = new Vector2(540f, 540f);
        gridRect.anchoredPosition = new Vector2(0f, -6f);

        var texture = Resources.Load<Texture2D>("UI/book-cover");
        if (texture == null)
        {
            Debug.LogWarning("Нет картинки обложки: Resources/UI/book-cover");
            panel.SetActive(false);
            return;
        }

        float width = texture.width / (float)size;
        float height = texture.height / (float)size;

        for (int row = 0; row < size; row++)
        {
            for (int col = 0; col < size; col++)
            {
                int index = row * size + col;

                var tileGo = new GameObject("Tile " + index);
                tileGo.transform.SetParent(grid.transform, false);

                var rect = new Rect(col * width, texture.height - (row + 1) * height, width, height);
                var sprite = Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f));

                var image = tileGo.AddComponent<Image>();
                image.sprite = sprite;
                image.color = Color.white;

                var tileRect = image.rectTransform;
                tileRect.anchorMin = new Vector2(0f, 1f);
                tileRect.anchorMax = new Vector2(0f, 1f);
                tileRect.pivot = new Vector2(0.5f, 0.5f);
                tileRect.sizeDelta = new Vector2(176f, 176f);
                tileRect.anchoredPosition = new Vector2(90f + col * 180f, -(90f + row * 180f));

                var button = tileGo.AddComponent<Button>();
                int captured = index;
                button.onClick.AddListener(new UnityAction(() => Rotate(captured)));

                tiles[index] = image;
            }
        }

        panel.SetActive(false);
    }

    static Text MakeText(string name, Transform parent, int size, TextAnchor anchor, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var text = go.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.alignment = anchor;
        text.color = color;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        return text;
    }
}
