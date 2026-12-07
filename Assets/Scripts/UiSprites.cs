using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Спрайты интерфейса из Resources/UI. Грузятся один раз и кэшируются.
public static class UiSprites
{
    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    public static Sprite Get(string name)
    {
        if (cache.ContainsKey(name)) return cache[name];

        var texture = Resources.Load<Texture2D>("UI/" + name);
        if (texture == null)
        {
            cache[name] = null;
            return null;
        }

        var sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        cache[name] = sprite;
        return sprite;
    }

    // Вешает картинку на объект. Если спрайта нет — остаётся ровный прямоугольник.
    public static Image Picture(GameObject target, string name, Color tint)
    {
        var image = target.GetComponent<Image>();
        if (image == null) image = target.AddComponent<Image>();

        var sprite = Get(name);
        if (sprite != null) image.sprite = sprite;
        image.color = tint;
        return image;
    }

    public static readonly Color Ink = new Color(0.23f, 0.14f, 0.08f);
    public static readonly Color InkSoft = new Color(0.35f, 0.25f, 0.16f);
    public static readonly Color Teal = new Color(0.06f, 0.34f, 0.32f);
    public static readonly Color Cream = new Color(0.97f, 0.94f, 0.86f);
    public static readonly Color Coral = new Color(0.85f, 0.42f, 0.30f);
}
