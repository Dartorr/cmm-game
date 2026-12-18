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
    GameObject questPanel;
    GameObject hintPanel;
    Text journalText;
    GameObject journalPanel;
    GameObject journalBack;
    GameObject pausePanel;
    GameObject pauseBack;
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

        // панель задания слева сверху
        var questGo = UiSprites.Card(root, "QuestPanel", "panel-button", new Vector2(560f, 200f), Vector2.zero);
        questPanel = questGo;
        var questRect = questGo.GetComponent<RectTransform>();
        questRect.anchorMin = new Vector2(0f, 1f);
        questRect.anchorMax = new Vector2(0f, 1f);
        questRect.pivot = new Vector2(0f, 1f);
        questRect.anchoredPosition = new Vector2(24f, -24f);

        quest = UiSprites.Label(questGo.transform, "Quest", 24, TextAnchor.MiddleLeft, UiSprites.Ink);
        UiSprites.Stretch(quest.rectTransform, 110f, 34f, 110f, 34f);

        // подсказка взаимодействия по центру сверху
        var hintGo = UiSprites.Card(root, "HintPanel", "hint-pill", new Vector2(780f, 280f), Vector2.zero);
        hintPanel = hintGo;
        var hintRect = hintGo.GetComponent<RectTransform>();
        hintRect.anchorMin = new Vector2(0.5f, 1f);
        hintRect.anchorMax = new Vector2(0.5f, 1f);
        hintRect.pivot = new Vector2(0.5f, 1f);
        hintRect.anchoredPosition = new Vector2(0f, -16f);

        hint = UiSprites.Label(hintGo.transform, "Hint", 26, TextAnchor.MiddleCenter, UiSprites.Cream);
        UiSprites.Stretch(hint.rectTransform, 130f, 70f, 130f, 70f);

        BuildJournal(root);
        BuildPause(root);
        Controls.Prepare();

        if (GetComponent<Minimap>() == null) gameObject.AddComponent<Minimap>();

        // короткая памятка при входе на уровень
        Toast.Show("Shift — бег   ·   Tab — трекер   ·   J — журнал   ·   F1 — управление", 2f);
    }

    void Update()
    {
        if (quest != null) quest.text = Game.QuestText();
        if (questPanel != null) questPanel.SetActive(trackerOn);
        if (journalOpen && journalText != null) journalText.text = Game.JournalText();

        if (Input.GetKeyDown(KeyCode.J)) ToggleJournal();
        if (Input.GetKeyDown(KeyCode.Tab)) trackerOn = !trackerOn;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (journalOpen) ToggleJournal();
            else if (Controls.IsOpen) Controls.Hide();
            else if (CoverPuzzle.IsOpen || LanternPuzzle.IsOpen) { }
            else if (!Intro.IsOpen) TogglePause();
        }
    }

    public void SetHint(string text)
    {
        if (hint != null) hint.text = text;
        // когда взаимодействовать не с чем — плашку прячем целиком
        if (hintPanel != null) hintPanel.SetActive(!string.IsNullOrEmpty(text));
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
        if (journalBack != null) journalBack.SetActive(journalOpen);
    }

    void TogglePause()
    {
        paused = !paused;
        if (pausePanel != null) pausePanel.SetActive(paused);
        if (pauseBack != null) pauseBack.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = paused;
    }

    void BuildJournal(Transform root)
    {
        journalBack = Back(root, "JournalBack");
        journalPanel = UiSprites.Card(root, "Journal", "dialog-panel", new Vector2(1320f, 560f), Vector2.zero);

        var title = UiSprites.Label(journalPanel.transform, "Title", 30, TextAnchor.UpperLeft, UiSprites.Teal);
        title.text = "ЖУРНАЛ ЗАДАНИЙ";
        Place(title.rectTransform, 290f, -150f, 740f, 50f);

        journalText = UiSprites.Label(journalPanel.transform, "JournalText", 24, TextAnchor.UpperLeft, UiSprites.Ink);
        Place(journalText.rectTransform, 290f, -215f, 740f, 270f);

        journalText.text = Game.JournalText();
        journalPanel.SetActive(false);
        journalBack.SetActive(false);
    }

    void BuildPause(Transform root)
    {
        // простое затенение и кнопки, без пергамента
        pauseBack = Back(root, "PauseBack");

        pausePanel = new GameObject("Pause");
        pausePanel.transform.SetParent(root, false);
        var pauseRect = pausePanel.AddComponent<RectTransform>();
        pauseRect.anchorMin = new Vector2(0.5f, 0.5f);
        pauseRect.anchorMax = new Vector2(0.5f, 0.5f);
        pauseRect.pivot = new Vector2(0.5f, 0.5f);
        pauseRect.sizeDelta = new Vector2(900f, 520f);
        pauseRect.anchoredPosition = Vector2.zero;

        var title = UiSprites.Label(pausePanel.transform, "PauseTitle", 56, TextAnchor.UpperCenter, UiSprites.Cream);
        title.text = "ПАУЗА";
        var titleRect = title.rectTransform;
        titleRect.anchorMin = new Vector2(0f, 1f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.sizeDelta = new Vector2(0f, 90f);
        titleRect.anchoredPosition = new Vector2(0f, -20f);

        var shadow = title.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
        shadow.effectDistance = new Vector2(2f, -2f);

        UiSprites.Button(pausePanel.transform, "Продолжить", new Vector2(460f, 140f), new Vector2(0f, 30f), TogglePause, 28, 50f);
        UiSprites.Button(pausePanel.transform, "Управление", new Vector2(460f, 140f), new Vector2(0f, -130f), Controls.Show, 28, 50f);
        UiSprites.Button(pausePanel.transform, "В главное меню", new Vector2(460f, 140f), new Vector2(0f, -290f), () =>
        {
            Time.timeScale = 1f;
            Loading.Load("MainMenu");
        }, 24, 45f);

        pausePanel.SetActive(false);
        pauseBack.SetActive(false);
    }

    // Раскладка от верхнего левого угла панели, с учётом полей орнамента.
    static void Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = new Vector2(x, y);
    }

    // Затемнение на весь экран под окном, чтобы мир не мешал читать.
    static GameObject Back(Transform root, string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root, false);
        var image = go.AddComponent<Image>();
        image.color = new Color(0f, 0f, 0f, 0.45f);
        image.raycastTarget = false;
        UiSprites.Stretch(image.rectTransform, 0f, 0f, 0f, 0f);
        return go;
    }
}
