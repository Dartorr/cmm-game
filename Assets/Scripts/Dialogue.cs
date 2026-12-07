using System;
using UnityEngine;
using UnityEngine.UI;

// Окно диалога: реплики по очереди и выбор варианта ответа цифрами.
public class Dialogue : MonoBehaviour
{
    public static Dialogue I;
    public static bool IsOpen { get { return I != null && I.open; } }

    GameObject panel;
    Text speakerText;
    Text bodyText;
    Text optionsText;

    bool open;
    string[] lines;
    int index;
    Action onDone;
    int openFrame;

    string[] choices;
    Action<int> onChoice;

    public static void Say(string speaker, string[] lines, Action onDone = null)
    {
        I.EnsureBuilt();
        Sound.Beep();
        I.panel.SetActive(true);
        I.open = true;
        I.openFrame = Time.frameCount;
        I.lines = lines;
        I.index = 0;
        I.onDone = onDone;
        I.choices = null;
        I.onChoice = null;
        I.speakerText.text = speaker;
        I.optionsText.text = "";
        I.ShowLine();
        I.SetCursor(true);
    }

    public static void Ask(string speaker, string question, string[] options, Action<int> onChoice)
    {
        I.EnsureBuilt();
        Sound.Beep();
        I.panel.SetActive(true);
        I.open = true;
        I.openFrame = Time.frameCount;
        I.lines = new[] { question };
        I.index = 0;
        I.onDone = null;
        I.choices = options;
        I.onChoice = onChoice;
        I.speakerText.text = speaker;
        I.bodyText.text = question;

        string text = "";
        for (int i = 0; i < options.Length; i++) text += (i + 1) + ") " + options[i] + "\n";
        I.optionsText.text = text;

        I.SetCursor(true);
    }

    void Awake()
    {
        I = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (!open) return;
        // В кадр открытия не реагируем: иначе та же клавиша E сразу листает реплику.
        if (Time.frameCount == openFrame) return;

        if (choices != null)
        {
            int max = Mathf.Min(choices.Length, 9);
            for (int i = 0; i < max; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                {
                    int picked = i;
                    var callback = onChoice;
                    Close();
                    if (callback != null) callback(picked);
                    return;
                }
            }
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Close();
            return;
        }

        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0))
        {
            Next();
        }
    }

    void Next()
    {
        index++;
        if (index >= lines.Length)
        {
            var callback = onDone;
            Close();
            if (callback != null) callback();
            return;
        }
        ShowLine();
    }

    void ShowLine()
    {
        bodyText.text = lines[index];
    }

    void Close()
    {
        open = false;
        lines = null;
        choices = null;
        onDone = null;
        onChoice = null;
        if (panel != null) panel.SetActive(false);
        SetCursor(false);
    }

    void SetCursor(bool visible)
    {
        Cursor.lockState = visible ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = visible;
    }

    void EnsureBuilt()
    {
        if (panel != null) return;

        var canvas = UiSprites.Canvas("DialogueCanvas", transform, 10);

        panel = new GameObject("Panel");
        panel.transform.SetParent(canvas.transform, false);
        UiSprites.Picture(panel, "dialog-panel", Color.white);

        // панель во всю ширину снизу; отступы по краям оставляют орнамент видимым
        var rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 0f);
        rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.sizeDelta = new Vector2(-260f, 400f);
        rect.anchoredPosition = new Vector2(0f, 20f);

        // имя говорящего на отдельной плашке, как кнопка
        var speakerCard = UiSprites.Card(panel.transform, "SpeakerCard", "panel-button", new Vector2(430f, 110f), Vector2.zero);
        var speakerRect = speakerCard.GetComponent<RectTransform>();
        speakerRect.anchorMin = new Vector2(0f, 1f);
        speakerRect.anchorMax = new Vector2(0f, 1f);
        speakerRect.pivot = new Vector2(0f, 1f);
        speakerRect.anchoredPosition = new Vector2(150f, -14f);

        speakerText = MakeText(speakerCard.transform, 28, TextAnchor.MiddleCenter, UiSprites.Teal);
        UiSprites.Stretch(speakerText.rectTransform, 60f, 16f, 60f, 16f);

        bodyText = MakeText(panel.transform, 26, TextAnchor.UpperLeft, UiSprites.Ink);
        UiSprites.Stretch(bodyText.rectTransform, 210f, 175f, 210f, 130f);

        optionsText = MakeText(panel.transform, 26, TextAnchor.LowerLeft, UiSprites.InkSoft);
        optionsText.rectTransform.anchorMin = new Vector2(0f, 0f);
        optionsText.rectTransform.anchorMax = new Vector2(1f, 0f);
        optionsText.rectTransform.pivot = new Vector2(0.5f, 0f);
        optionsText.rectTransform.sizeDelta = new Vector2(-420f, 130f);
        optionsText.rectTransform.anchoredPosition = new Vector2(0f, 58f);

        var hint = MakeText(panel.transform, 18, TextAnchor.LowerCenter, new Color(0.46f, 0.37f, 0.27f));
        hint.text = "Пробел — продолжить   ·   цифры 1–4 или клик — выбор ответа   ·   Esc — закрыть";
        hint.rectTransform.anchorMin = new Vector2(0f, 0f);
        hint.rectTransform.anchorMax = new Vector2(1f, 0f);
        hint.rectTransform.pivot = new Vector2(0.5f, 0f);
        hint.rectTransform.sizeDelta = new Vector2(-420f, 30f);
        hint.rectTransform.anchoredPosition = new Vector2(0f, 16f);

        panel.SetActive(false);
    }

    static Text MakeText(Transform parent, int size, TextAnchor anchor, Color color)
    {
        var go = new GameObject("Text");
        go.transform.SetParent(parent, false);
        var text = go.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.alignment = anchor;
        text.color = color;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.lineSpacing = 1.1f;
        text.raycastTarget = false;
        return text;
    }

    // Создаёт объект диалога при первом обращении.
    public static void Ensure()
    {
        if (I != null) return;
        new GameObject("Dialogue").AddComponent<Dialogue>();
    }
}
