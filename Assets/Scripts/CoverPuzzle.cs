using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Пазл «Обложка книги»: 3x3 кусочка, клик поворачивает на 90 градусов.
// Собирается на развороте книги — в том же стиле, что и остальной интерфейс.
public class CoverPuzzle : MonoBehaviour
{
    public static CoverPuzzle I;
    public static bool IsOpen { get { return I != null && I.open; } }

    const int size = 3;
    const float tileSize = 168f;

    GameObject root;
    readonly Image[] tiles = new Image[size * size];
    readonly int[] turns = new int[size * size];
    bool open;
    bool solved;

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
        if (open && !solved && Input.GetKeyDown(KeyCode.Escape)) Close();
    }

    void Open()
    {
        if (Game.puzzleSolved)
        {
            Toast.Show("Указатель уже собран");
            return;
        }

        open = true;
        solved = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        root.SetActive(true);
        Shuffle();
    }

    void Close()
    {
        open = false;
        root.SetActive(false);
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
        if (solved) return;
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

        // Даём секунду посмотреть на собранную картинку, потом закрываем книгу.
        solved = true;
        StartCoroutine(Finish());
    }

    IEnumerator Finish()
    {
        yield return new WaitForSeconds(1f);
        Close();
        Puzzle.StartPuzzle();
    }

    void Build()
    {
        var canvas = UiSprites.Canvas("PuzzleCanvas", transform, 45);

        // корень: затемнение + книга. Скрываем целиком, чтобы не оставалось тёмного экрана.
        root = new GameObject("PuzzleRoot");
        root.transform.SetParent(canvas.transform, false);
        var rootRect = root.AddComponent<RectTransform>();
        UiSprites.Stretch(rootRect, 0f, 0f, 0f, 0f);

        var backdrop = new GameObject("Backdrop");
        backdrop.transform.SetParent(root.transform, false);
        var dark = backdrop.AddComponent<Image>();
        dark.color = new Color(0f, 0f, 0f, 0.6f);
        UiSprites.Stretch(dark.rectTransform, 0f, 0f, 0f, 0f);

        var book = UiSprites.Card(root.transform, "Book", "book-spread", new Vector2(1600f, 900f), Vector2.zero);

        var title = UiSprites.Label(book.transform, "Title", 32, TextAnchor.MiddleCenter, UiSprites.Teal);
        title.text = "Указатель сломан.\nСобери картинку,\nчтобы увидеть дорогу";
        title.rectTransform.anchorMin = new Vector2(0.11f, 0.34f);
        title.rectTransform.anchorMax = new Vector2(0.45f, 0.72f);
        title.rectTransform.offsetMin = Vector2.zero;
        title.rectTransform.offsetMax = Vector2.zero;

        var hint = UiSprites.Label(book.transform, "Hint", 22, TextAnchor.LowerCenter, UiSprites.InkSoft);
        hint.text = "Клик по кусочку — поворот на 90°      ·      Esc — закрыть";
        hint.rectTransform.anchorMin = new Vector2(0f, 0f);
        hint.rectTransform.anchorMax = new Vector2(1f, 0f);
        hint.rectTransform.pivot = new Vector2(0.5f, 0f);
        hint.rectTransform.sizeDelta = new Vector2(-200f, 36f);
        hint.rectTransform.anchoredPosition = new Vector2(0f, 30f);

        // сетка 3x3 на правой странице: фиксированный квадрат по центру страницы
        var grid = new GameObject("Grid");
        grid.transform.SetParent(book.transform, false);
        var gridRect = grid.AddComponent<RectTransform>();
        gridRect.anchorMin = new Vector2(0.72f, 0.50f);
        gridRect.anchorMax = new Vector2(0.72f, 0.50f);
        gridRect.pivot = new Vector2(0.5f, 0.5f);
        gridRect.sizeDelta = new Vector2(tileSize * size, tileSize * size);
        gridRect.anchoredPosition = Vector2.zero;

        int created = 0;

        for (int row = 0; row < size; row++)
        {
            for (int col = 0; col < size; col++)
            {
                int index = row * size + col;

                // каждая плитка — отдельная картинка из Resources/UI, без нарезки в рантайме
                var texture = Resources.Load<Texture2D>("UI/puzzle-" + index);
                if (texture == null)
                {
                    Debug.LogWarning("Нет плитки пазла: UI/puzzle-" + index);
                    continue;
                }

                var tileGo = new GameObject("Tile " + index);
                tileGo.transform.SetParent(grid.transform, false);

                var sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));

                var image = tileGo.AddComponent<Image>();
                image.sprite = sprite;
                image.color = Color.white;

                var tileRect = image.rectTransform;
                tileRect.anchorMin = new Vector2(0f, 1f);
                tileRect.anchorMax = new Vector2(0f, 1f);
                // пивот по центру, чтобы клик поворачивал кусочек вокруг себя
                tileRect.pivot = new Vector2(0.5f, 0.5f);
                tileRect.sizeDelta = new Vector2(tileSize, tileSize);
                tileRect.anchoredPosition = new Vector2(
                    col * tileSize + tileSize * 0.5f,
                    -(row * tileSize + tileSize * 0.5f));

                var button = tileGo.AddComponent<Button>();
                int captured = index;
                button.onClick.AddListener(new UnityAction(() => Rotate(captured)));

                tiles[index] = image;
                created++;
            }
        }

        Debug.Log("PUZZLE tiles=" + created);

        UiSprites.Button(book.transform, "Назад", new Vector2(300f, 110f), new Vector2(-560f, -390f), Close, 24, 40f);
        root.SetActive(false);
    }
}
