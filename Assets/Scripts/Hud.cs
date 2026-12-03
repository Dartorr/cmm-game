using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Весь экранный интерфейс: здоровье, задание, подсказка, репутация,
// характеристики, журнал по J, трекер по Tab, пауза по Esc.
public class Hud : MonoBehaviour
{
    public static Hud I;
    public static bool IsPaused { get { return I != null && I.paused; } }

    Text hint;
    Text quest;
    Text reputation;
    Text stats;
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

        // полоска здоровья
        var barBack = MakeImage(root, new Vector2(20f, -20f), new Vector2(240f, 22f), new Color(0f, 0f, 0f, 0.5f));
        var fill = MakeImage(barBack.transform, Vector2.zero, Vector2.zero, new Color(0.75f, 0.25f, 0.2f));
        Fill(fill.rectTransform);

        var healthCaption = MakeText("HealthLabel", root, 16, TextAnchor.UpperLeft);
        healthCaption.text = "Здоровье";
        healthCaption.rectTransform.anchoredPosition = new Vector2(20f, -46f);

        quest = MakeText("Quest", root, 20, TextAnchor.UpperLeft);
        quest.rectTransform.anchoredPosition = new Vector2(20f, -80f);
        quest.horizontalOverflow = HorizontalWrapMode.Wrap;
        quest.rectTransform.sizeDelta = new Vector2(700f, 120f);

        reputation = MakeText("Reputation", root, 20, TextAnchor.UpperRight);
        reputation.rectTransform.anchoredPosition = new Vector2(-20f, -20f);

        stats = MakeText("Stats", root, 18, TextAnchor.UpperRight);
        stats.rectTransform.anchoredPosition = new Vector2(-20f, -50f);
        stats.horizontalOverflow = HorizontalWrapMode.Wrap;
        stats.rectTransform.sizeDelta = new Vector2(420f, 100f);

        hint = MakeText("Hint", root, 22, TextAnchor.LowerCenter);
        hint.rectTransform.anchorMin = new Vector2(0f, 0f);
        hint.rectTransform.anchorMax = new Vector2(1f, 0f);
        hint.rectTransform.pivot = new Vector2(0.5f, 0f);
        hint.rectTransform.anchoredPosition = new Vector2(0f, 40f);
        hint.rectTransform.sizeDelta = new Vector2(0f, 60f);

        BuildJournal(root);
        BuildPause(root);
    }

    void Update()
    {
        if (quest != null) quest.text = trackerOn ? Game.QuestText() : "";
        if (reputation != null) reputation.text = "Репутация: " + Game.reputation + " (" + Game.ReputationRank() + ")";

        if (stats != null)
        {
            string gear = Game.EquipmentText();
            stats.text = "Атака: " + Game.attack + "    Защита: " + Game.defense + "\n" +
                         (gear.Length > 0 ? "Экипировка: " + gear : "Экипировка: нет");
        }

        if (journalOpen && journalText != null) journalText.text = Game.JournalText();

        if (Input.GetKeyDown(KeyCode.J)) ToggleJournal();
        if (Input.GetKeyDown(KeyCode.Tab)) trackerOn = !trackerOn;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (journalOpen) ToggleJournal();
            else TogglePause();
        }
    }

    public void SetHint(string text)
    {
        if (hint != null) hint.text = text;
    }

    // Оставлено для совместимости: текст задания теперь считается из состояния игры.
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
        var image = MakeImage(root, Vector2.zero, new Vector2(760f, 420f), new Color(0f, 0f, 0f, 0.85f));
        journalPanel = image.gameObject;
        var rect = image.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;

        journalText = MakeText("JournalText", journalPanel.transform, 22, TextAnchor.UpperLeft);
        Fill(journalText.rectTransform, 30f, 20f);
        journalText.text = Game.JournalText();
        journalPanel.SetActive(false);
    }

    void BuildPause(Transform root)
    {
        var image = MakeImage(root, Vector2.zero, new Vector2(420f, 260f), new Color(0f, 0f, 0f, 0.9f));
        pausePanel = image.gameObject;
        var rect = image.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;

        var title = MakeText("PauseTitle", pausePanel.transform, 28, TextAnchor.UpperCenter);
        title.text = "ПАУЗА";
        title.rectTransform.anchorMin = new Vector2(0f, 1f);
        title.rectTransform.anchorMax = new Vector2(1f, 1f);
        title.rectTransform.pivot = new Vector2(0.5f, 1f);
        title.rectTransform.sizeDelta = new Vector2(0f, 50f);
        title.rectTransform.anchoredPosition = new Vector2(0f, -18f);

        MakeButton(pausePanel.transform, "Продолжить", new Vector2(0f, 30f), TogglePause);
        MakeButton(pausePanel.transform, "В главное меню", new Vector2(0f, -30f), () =>
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        });

        pausePanel.SetActive(false);
    }

    // ---------- мелкие помощники интерфейса ----------

    static void Fill(RectTransform rect, float padX = 0f, float padY = 0f)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(padX, padY);
        rect.offsetMax = new Vector2(-padX, -padY);
    }

    static Image MakeImage(Transform parent, Vector2 position, Vector2 size, Color color)
    {
        var go = new GameObject("Image");
        go.transform.SetParent(parent, false);
        var image = go.AddComponent<Image>();
        image.color = color;
        var rect = image.rectTransform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        return image;
    }

    static Text MakeText(string name, Transform parent, int size, TextAnchor anchor)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var text = go.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.alignment = anchor;
        text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        var rect = text.rectTransform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.sizeDelta = new Vector2(600f, 120f);
        return text;
    }

    static void MakeButton(Transform parent, string label, Vector2 position, UnityAction action)
    {
        var go = new GameObject("Button");
        go.transform.SetParent(parent, false);
        var image = go.AddComponent<Image>();
        image.color = new Color(0.25f, 0.25f, 0.3f, 1f);
        var rect = image.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(280f, 46f);
        rect.anchoredPosition = position;

        var button = go.AddComponent<Button>();
        button.onClick.AddListener(action);

        var text = MakeText("Label", go.transform, 22, TextAnchor.MiddleCenter);
        text.text = label;
        text.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        Fill(text.rectTransform);
        text.rectTransform.anchoredPosition = Vector2.zero;
    }
}
