using UnityEngine;
using UnityEngine.UI;

// Всплывающее сообщение по центру экрана: «порядок другой», «подобрано» и т.п.
public class Toast : MonoBehaviour
{
    static Toast instance;

    GameObject panel;
    Text label;
    float until;

    public static void Show(string text, float seconds = 2.5f)
    {
        if (instance == null)
        {
            var go = new GameObject("Toast");
            Object.DontDestroyOnLoad(go);
            instance = go.AddComponent<Toast>();
            instance.Build();
        }

        instance.label.text = text;
        instance.panel.SetActive(true);
        instance.until = Time.unscaledTime + seconds;
    }

    void Build()
    {
        var canvas = UiSprites.Canvas("ToastCanvas", transform, 40);

        panel = UiSprites.Card(canvas.transform, "Panel", "hint-pill", new Vector2(1000f, 128f), new Vector2(0f, 210f));

        label = UiSprites.Label(panel.transform, "Label", 28, TextAnchor.MiddleCenter, UiSprites.Cream);
        UiSprites.Stretch(label.rectTransform, 150f, 22f, 150f, 22f);

        panel.SetActive(false);
    }

    void Update()
    {
        if (panel != null && panel.activeSelf && Time.unscaledTime > until) panel.SetActive(false);
    }
}
