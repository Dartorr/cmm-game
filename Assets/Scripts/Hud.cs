using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Экранный интерфейс: панель задания, подсказка взаимодействия,
// журнал по J, трекер по Tab, пауза по Esc.
public class Hud : MonoBehaviour
{
    public static Hud I;
    public static bool IsPaused { get { return I != null && I.paused; } }

    Text hint;
    Text quest;
    Text journalText;
    GameObject journalPanel;
    GameObject pausePanel;
    bool paused;
    bool journalOpen;
    bool trackerOn = true;

    void Awake()
    {
        I = this;
    }

    void Start()
    {
        var root = Bootstrap.UIRoot();
        Bootstrap.EnsureEventSystem();

        // панель задания — лист пергамента
        var questGo = new GameObject("QuestPanel");
        questGo.transform.SetParent(root, false);
        UiSprites.Picture(questGo, "panel-button", Color.white);
        var questRect = questGo.GetComponent<RectTransform>();
        questRect.anchorMin = new Vector2(0f, 1f);
        questRect.anchorMax = new Vector2(0f, 1f);
        questRect.pivot = new Vector2(0f, 1f);
        questRect.sizeDelta = new Vector2(560f, 116f);
        questRect.anchoredPosition = new Vector2(18f, -16f);

        quest = Text("Quest", questGo.transform, 21, TextAnchor.MiddleLeft, UiSprites.Ink);
        quest.rectTransform.anchorMin = Vector2.zero;
        quest.rectTransform.anchorMax = Vector2.one;
        quest.rectTransform.offsetMin = new Vector2(46f, 16f);
        quest.rectTransform.offsetMax = new Vector2(-46f, -16f);

        // подсказка взаимодействия — тёмная пилюля сверху по центру
        var hintGo = new GameObject("HintPanel");
        hintGo.transform.SetParent(root, false);
        UiSprites.Picture(hintGo, "hint-pill", Color.white);
        var hintRect = hintGo.GetComponent<RectTransform>();
        hintRect.anchorMin = new Vector2(0.5f, 1f);
        hintRect.anchorMax = new Vector2(0.5f, 1f);
        hintRect.pivot = new Vector2(0.5f, 1f);
        hintRect.sizeDelta = new Vector2(520f, 92f);
        hintRect.anchoredPosition = new Vector2(0f, -14f);

        hint = Text("Hint", hintGo.transform, 23, TextAnchor.MiddleCenter, UiSprites.Cream);
        hint.rectTransform.anchorMin = Vector2.zero;
        hint.rectTransform.anchorMax = Vector2.one;
        hint.rectTransform.offsetMin = new Vector2(44f, 14f);
        hint.rectTransform.offsetMax = new Vector2(-44f, -14f);

        BuildJournal(root);
        BuildPause(root);

        // короткая памятка при входе на уровень
        Toast.Show("Shift — бег   ·   Tab — трекер   ·   J — журнал   ·   F1 — управление", 6f);
    }

    void Update()
    {
        if (quest != null) quest.text = trackerOn ? Game.QuestText() : "";
        if (journalOpen && journalText != null) journalText.text = Game.JournalText();

        if (Input.GetKeyDown(KeyCode.J)) ToggleJournal();
        if (Input.GetKeyDown(KeyCode.Tab)) trackerOn = !trackerOn;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (journalOpen) ToggleJournal();
            else if (Controls.IsOpen) Controls.Hide();
            else if (CoverPuzzle.IsOpen) { }
            else if (!Intro.IsOpen) TogglePause();
        }
    }

    public void SetHint(string text)
    {
        if (hint != null) hint.text = text;
    }

    // Оставлено для совместимости: текст задания считается из состояния игры.
    public void SetQuest(string text)
    {
        if (quest != null) quest.text = text;
    }

    void ToggleJournal()
    {
        journalOpen = !journalOpen;
        if (journalPanel != null) journalPanel.SetActive(journalOpen);
    }

    void TogglePause()
    {
        paused = !paused;
        if (pausePanel != null) pausePanel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = paused;
    }

    void BuildJournal(Transform root)
    {
        journalPanel = new GameObject("Journal");
        journalPanel.transform.SetParent(root, false);
        UiSprites.Picture(journalPanel, "dialog-panel", Color.white);

        var rect = journalPanel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(880f, 420f);
        rect.anchoredPosition = Vector2.zero;

        journalText = Text("JournalText", journalPanel.transform, 22, TextAnchor.UpperLeft, UiSprites.Ink);
        var journalRect = journalText.rectTransform;
        journalRect.anchorMin = Vector2.zero;
        journalRect.anchorMax = Vector2.one;
        journalRect.offsetMin = new Vector2(110f, 46f);
        journalRect.offsetMax = new Vector2(-110f, -46f);

        journalText.text = Game.JournalText();
        journalPanel.SetActive(false);
    }

    void BuildPause(Transform root)
    {
        pausePanel = new GameObject("Pause");
        pausePanel.transform.SetParent(root, false);
        UiSprites.Picture(pausePanel, "panel-button", Color.white);

        var rect = pausePanel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(460f, 330f);
        rect.anchoredPosition = Vector2.zero;

        var title = Text("PauseTitle", pausePanel.transform, 30, TextAnchor.UpperCenter, UiSprites.Teal);
        title.text = "ПАУЗА";
        title.rectTransform.anchorMin = new Vector2(0f, 1f);
        title.rectTransform.anchorMax = new Vector2(1f, 1f);
        title.rectTransform.pivot = new Vector2(0.5f, 1f);
        title.rectTransform.sizeDelta = new Vector2(-40f, 44f);
        title.rectTransform.anchoredPosition = new Vector2(0f, -18f);

        MakeButton(pausePanel.transform, "Продолжить", new Vector2(0f, 34f), TogglePause);
        MakeButton(pausePanel.transform, "Управление", new Vector2(0f, -26f), Controls.Show);
        MakeButton(pausePanel.transform, "В главное меню", new Vector2(0f, -86f), () =>
        {
            Time.timeScale = 1f;
            Loading.Load("MainMenu");
        });

        pausePanel.SetActive(false);
    }

    // ---------- помощники ----------

    static Text Text(string name, Transform parent, int size, TextAnchor anchor, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var text = go.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.alignment = anchor;
        text.color = color;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    static void MakeButton(Transform parent, string label, Vector2 position, UnityAction action)
    {
        var go = new GameObject("Button " + label);
        go.transform.SetParent(parent, false);
        UiSprites.Picture(go, "panel-button", Color.white);

        var image = go.GetComponent<Image>();
        var rect = image.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(330f, 52f);
        rect.anchoredPosition = position;

        var button = go.AddComponent<Button>();
        button.onClick.AddListener(action);
        var colors = button.colors;
        colors.highlightedColor = new Color(1f, 0.86f, 0.8f);
        colors.pressedColor = new Color(0.95f, 0.78f, 0.7f);
        button.colors = colors;

        var text = Text("Label", go.transform, 23, TextAnchor.MiddleCenter, UiSprites.Ink);
        text.text = label;
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = new Vector2(40f, 4f);
        text.rectTransform.offsetMax = new Vector2(-40f, -4f);
    }
}
