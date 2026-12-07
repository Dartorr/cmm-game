using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Единые спрайты и помощники интерфейса: один масштаб, одни отступы, один стиль.
public static class UiSprites
{
    // Опорное разрешение для всех Canvas. Без него Unity считает по 800x600
    // и весь интерфейс выглядит растянутым.
    public static readonly Vector2 Reference = new Vector2(1920f, 1080f);

    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    public static readonly Color Ink = new Color(0.23f, 0.14f, 0.08f);
    public static readonly Color InkSoft = new Color(0.36f, 0.26f, 0.17f);
    public static readonly Color Teal = new Color(0.06f, 0.34f, 0.32f);
    public static readonly Color Cream = new Color(0.97f, 0.94f, 0.86f);
    public static readonly Color Coral = new Color(0.85f, 0.42f, 0.30f);

    public static Sprite Get(string name)
    {
        if (cache.ContainsKey(name)) return cache[name];

        var texture = Resources.Load<Texture2D>("UI/" + name);
        if (texture == null)
        {
            Debug.LogWarning("Нет картинки интерфейса: Resources/UI/" + name);
            cache[name] = null;
            return null;
        }

        // 9-slice только для больших панелей-свитков: у них сумма границ меньше
        // минимального размера панели (1320x470), поэтому нарезка работает.
        var border = BorderFor(name);
        var sprite = border == Vector4.zero
            ? Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f))
            : Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f),
                            100f, 0, SpriteMeshType.FullRect, border);

        cache[name] = sprite;
        return sprite;
    }

    // Границы в пикселях: слева, снизу, справа, сверху.
    static Vector4 BorderFor(string name)
    {
        if (name == "dialog-panel") return new Vector4(260f, 100f, 260f, 100f);
        return Vector4.zero;
    }

    // Канвас с правильным масштабом и Raycaster по умолчанию.
    public static Canvas Canvas(string name, Transform parent, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);

        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;

        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = Reference;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        go.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    public static Image Picture(GameObject target, string name, Color tint)
    {
        var image = target.GetComponent<Image>();
        if (image == null) image = target.AddComponent<Image>();

        var sprite = Get(name);
        if (sprite != null)
        {
            image.sprite = sprite;
            image.type = sprite.border == Vector4.zero ? Image.Type.Simple : Image.Type.Sliced;
        }
        image.color = tint;
        return image;
    }

    // Панель с картинкой, по центру, заданного размера.
    public static GameObject Card(Transform parent, string name, string sprite, Vector2 size, Vector2 position)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Picture(go, sprite, Color.white);

        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        return go;
    }

    public static Text Label(Transform parent, string name, int size, TextAnchor align, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);

        var text = go.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.alignment = align;
        text.color = color;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        return text;
    }

    // Растягивает элемент по родителю с отступами.
    public static void Stretch(RectTransform rect, float left, float bottom, float right, float top)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
    }

    // Кнопка: картинка + подпись.
    public static Button Button(Transform parent, string label, Vector2 size, Vector2 position, UnityAction action, int fontSize = 26, float padding = 60f)
    {
        var go = new GameObject("Button " + label);
        go.transform.SetParent(parent, false);
        Picture(go, "panel-button", Color.white);

        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        var button = go.AddComponent<Button>();
        button.onClick.AddListener(action);

        var colors = button.colors;
        colors.highlightedColor = new Color(1f, 0.87f, 0.82f);
        colors.pressedColor = new Color(0.94f, 0.76f, 0.68f);
        button.colors = colors;

        var text = Label(go.transform, "Label", fontSize, TextAnchor.MiddleCenter, Ink);
        text.text = label;
        Stretch(text.rectTransform, padding, 6f, padding, 6f);

        return button;
    }
}
