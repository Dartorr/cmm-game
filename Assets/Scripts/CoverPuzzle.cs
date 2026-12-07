using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Пазл «Обложка книги»: 3x3 кусочка, клик поворачивает на 90 градусов.
public class CoverPuzzle : MonoBehaviour
{
    public static CoverPuzzle I;
    public static bool IsOpen { get { return I != null && I.open; } }

    const int size = 3;
    const float tileSize = 190f;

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
        Bootstrap.EnsureEventSystem();
        Shuffle();
    }

    void Close()
    {
        open = false;
        panel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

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
        var canvas = UiSprites.Canvas("PuzzleCanvas", transform, 45);

        // затемнение, чтобы сцена не мешала
        var backdrop = new GameObject("Backdrop");
        backdrop.transform.SetParent(canvas.transform, false);
        var dark = backdrop.AddComponent<Image>();
        dark.color = new Color(0.05f, 0.04f, 0.06f, 0.75f);
        UiSprites.Stretch(dark.rectTransform, 0f, 0f, 0f, 0f);

        // простая тёмная карточка: список из девяти картинок, без растягивания пергамента
        panel = new GameObject("Panel");
        panel.transform.SetParent(canvas.transform, false);
        var background = panel.AddComponent<Image>();
        background.color = new Color(0.10f, 0.14f, 0.17f, 0.97f);

        var panelRect = background.rectTransform;
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(900f, 900f);
        panelRect.anchoredPosition = Vector2.zero;

        var title = UiSprites.Label(panel.transform, "Title", 32, TextAnchor.UpperCenter, UiSprites.Cream);
        title.text = "Собери картинку с указателя";
        UiSprites.Stretch(title.rectTransform, 60f, 830f, 60f, 0f);

        var hint = UiSprites.Label(panel.transform, "Hint", 22, TextAnchor.LowerCenter, new Color(0.85f, 0.82f, 0.74f));
        hint.text = "Клик по кусочку — поворот на 90°   ·   Esc — закрыть";
        hint.rectTransform.anchorMin = new Vector2(0f, 0f);
        hint.rectTransform.anchorMax = new Vector2(1f, 0f);
        hint.rectTransform.pivot = new Vector2(0.5f, 0f);
        hint.rectTransform.sizeDelta = new Vector2(-120f, 36f);
        hint.rectTransform.anchoredPosition = new Vector2(0f, 40f);

        var grid = new GameObject("Grid");
        grid.transform.SetParent(panel.transform, false);
        var gridRect = grid.AddComponent<RectTransform>();
        gridRect.anchorMin = new Vector2(0.5f, 0.5f);
        gridRect.anchorMax = new Vector2(0.5f, 0.5f);
        gridRect.pivot = new Vector2(0.5f, 0.5f);
        gridRect.sizeDelta = new Vector2(tileSize * size, tileSize * size);
        gridRect.anchoredPosition = new Vector2(0f, 0f);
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
                tileRect.anchorMin = new Vector2(0.5f, 0.5f);
                tileRect.anchorMax = new Vector2(0.5f, 0.5f);
                tileRect.pivot = new Vector2(0.5f, 0.5f);
                tileRect.sizeDelta = new Vector2(tileSize, tileSize);
                tileRect.anchoredPosition = new Vector2(
                    (col - 1) * (tileSize + 4f),
                    (1 - row) * (tileSize + 4f));

                var button = tileGo.AddComponent<Button>();
                int captured = index;
                button.onClick.AddListener(new UnityAction(() => Rotate(captured)));

                tiles[index] = image;
            }
        }

        panel.SetActive(false);
    }
}
