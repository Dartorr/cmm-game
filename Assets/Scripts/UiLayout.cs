using UnityEngine;

// Все отступы интерфейса в одном месте — правь здесь, не трогая логику.
// Значения в пикселях при опорном разрешении 1920x1080.
public static class UiLayout
{
    // ─── Книга-предыстория ───────────────────────────────────────────────
    // Границы страниц заданы в долях от размера книги (0 — левый/нижний край, 1 — правый/верхний).
    // Отступ от краёв увеличен, чтобы текст не лежал на орнаменте, как в пазле.
    public const int IntroFontSize = 26;

    public static readonly Vector2 IntroLeftMin = new Vector2(0.15f, 0.28f);
    public static readonly Vector2 IntroLeftMax = new Vector2(0.45f, 0.78f);

    public static readonly Vector2 IntroRightMin = new Vector2(0.55f, 0.28f);
    public static readonly Vector2 IntroRightMax = new Vector2(0.85f, 0.78f);

    // ─── Окно «Управление» ──────────────────────────────────────────────
    // Координаты от левого верхнего угла панели: x вправо, y вниз (поэтому отрицательный).
    public const int ControlsFontSize = 23;

    public const float ControlsTitleX = 290f;
    public const float ControlsTitleY = -140f;
    public const float ControlsTitleW = 980f;
    public const float ControlsTitleH = 60f;

    public const float ControlsTextX = 300f;
    public const float ControlsTextY = -220f;
    public const float ControlsTextW = 960f;
    public const float ControlsTextH = 320f;

    // ─── Общее ──────────────────────────────────────────────────────────
    public static readonly Color Backdrop = new Color(0f, 0f, 0f, 0.55f);
}
