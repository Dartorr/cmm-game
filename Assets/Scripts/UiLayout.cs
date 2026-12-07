using UnityEngine;

// Все отступы интерфейса в одном месте — правь здесь, не трогая логику.
// Значения в пикселях при опорном разрешении 1920x1080.
public static class UiLayout
{
    // ─── Книга-предыстория ───────────────────────────────────────────────
    // Границы страниц заданы в долях от размера книги (0 — левый/нижний край, 1 — правый/верхний).
    public const int IntroFontSize = 26;

    public static readonly Vector2 IntroLeftMin = new Vector2(0.10f, 0.26f);
    public static readonly Vector2 IntroLeftMax = new Vector2(0.47f, 0.80f);

    public static readonly Vector2 IntroRightMin = new Vector2(0.53f, 0.26f);
    public static readonly Vector2 IntroRightMax = new Vector2(0.90f, 0.80f);

    // ─── Окно «Управление» ──────────────────────────────────────────────
    // Координаты от левого верхнего угла панели: x вправо, y вниз (поэтому отрицательный).
    public const int ControlsFontSize = 23;

    public const float ControlsTitleX = 290f;
    public const float ControlsTitleY = -110f;
    public const float ControlsTitleW = 980f;
    public const float ControlsTitleH = 60f;

    public const float ControlsTextX = 300f;
    public const float ControlsTextY = -190f;
    public const float ControlsTextW = 960f;
    public const float ControlsTextH = 350f;

    // ─── Общее ──────────────────────────────────────────────────────────
    public static readonly Color Backdrop = new Color(0f, 0f, 0f, 0.55f);
}
