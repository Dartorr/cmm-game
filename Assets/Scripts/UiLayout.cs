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
    public const int ControlsFontSize = 23;

    public const float ControlsLeft = 300f;
    public const float ControlsBottom = 160f;
    public const float ControlsRight = 300f;
    public const float ControlsTop = 130f;

    public const float ControlsTitleBottom = 566f;
    public const float ControlsTitleLeft = 280f;
    public const float ControlsTitleRight = 280f;

    // ─── Общее ──────────────────────────────────────────────────────────
    public static readonly Color Backdrop = new Color(0f, 0f, 0f, 0.55f);
}
