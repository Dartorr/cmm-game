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

        // панель задания слева сверху
        var questGo = UiSprites.Card(root, "QuestPanel", "panel-button", new Vector2(560f, 200f), Vector2.zero);
        var questRect = questGo.GetComponent<RectTransform>();
        questRect.anchorMin = new Vector2(0f, 1f);
        questRect.anchorMax = new Vector2(0f, 1f);
        questRect.pivot = new Vector2(0f, 1f);
        questRect.anchoredPosition = new Vector2(24f, -24f);

        quest = UiSprites.Label(questGo.transform, "Quest", 24, TextAnchor.MiddleLeft, UiSprites.Ink);
        UiSprites.Stretch(quest.rectTransform, 110f, 34f, 110f, 34f);

        // подсказка взаимодействия по центру сверху
        var hintGo = UiSprites.Card(root, "HintPanel", "hint-pill", new Vector2(780f, 280f), Vector2.zero);
        var hintRect = hintGo.GetComponent<RectTransform>();
        hintRect.anchorMin = new Vector2(0.5f, 1f);
        hintRect.anchorMax = new Vector2(0.5f, 1f);
        hintRect.pivot = new Vector2(0.5f, 1f);
        hintRect.anchoredPosition = new Vector2(0f, -16f);

        hint = UiSprites.Label(hintGo.transform, "Hint", 26, TextAnchor.MiddleCenter, UiSprites.Cream);
        UiSprites.Stretch(hint.rectTransform, 130f, 70f, 130f, 70f);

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
        journalPanel = UiSprites.Card(root, "Journal", "dialog-panel", new Vector2(1320f, 470f), Vector2.zero);

        var title = UiSprites.Label(journalPanel.transform, "Title", 30, TextAnchor.UpperCenter, UiSprites.Teal);
        title.text = "ЖУРНАЛ ЗАДАНИЙ";
        UiSprites.Stretch(title.rectTransform, 220f, 400f, 220f, 0f);

        journalText = UiSprites.Label(journalPanel.transform, "JournalText", 24, TextAnchor.UpperLeft, UiSprites.Ink);
        UiSprites.Stretch(journalText.rectTransform, 220f, 55f, 220f, 80f);

        journalText.text = Game.JournalText();
        journalPanel.SetActive(false);
    }

    void BuildPause(Transform root)
    {
        // широкая панель-свиток, кнопки в один ряд — так пропорции картинки сохраняются
        pausePanel = UiSprites.Card(root, "Pause", "dialog-panel", new Vector2(1320f, 470f), Vector2.zero);

        var title = UiSprites.Label(pausePanel.transform, "PauseTitle", 40, TextAnchor.UpperCenter, UiSprites.Teal);
        title.text = "ПАУЗА";
        UiSprites.Stretch(title.rectTransform, 220f, 372f, 220f, 0f);

        UiSprites.Button(pausePanel.transform, "Продолжить", new Vector2(400f, 140f), new Vector2(-420f, -60f), TogglePause, 24);
        UiSprites.Button(pausePanel.transform, "Управление", new Vector2(400f, 140f), new Vector2(0f, -60f), Controls.Show, 24);
        UiSprites.Button(pausePanel.transform, "В главное меню", new Vector2(400f, 140f), new Vector2(420f, -60f), () =>
        {
            Time.timeScale = 1f;
            Loading.Load("MainMenu");
        }, 22);

        pausePanel.SetActive(false);
    }
}
