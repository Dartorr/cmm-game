using UnityEngine;
using UnityEngine.UI;

// Экранный интерфейс. Пока только подсказка взаимодействия и текст задания.
public class Hud : MonoBehaviour
{
    public static Hud I;

    Text quest;
    Text hint;

    void Awake()
    {
        I = this;
    }

    void Start()
    {
        quest = Bootstrap.Label("Quest", "", 22, TextAnchor.UpperLeft);
        quest.rectTransform.anchoredPosition = new Vector2(20f, -20f);
        quest.alignment = TextAnchor.UpperLeft;

        hint = Bootstrap.Label("Hint", "", 22, TextAnchor.LowerCenter);
        hint.rectTransform.anchoredPosition = new Vector2(0f, 40f);
    }

    public void SetHint(string text)
    {
        if (hint != null) hint.text = text;
    }

    public void SetQuest(string text)
    {
        if (quest != null) quest.text = text;
    }
}
