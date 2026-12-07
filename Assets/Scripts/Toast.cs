using System.Collections.Generic;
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
        var canvasGo = new GameObject("ToastCanvas");
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 40;
        canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGo.AddComponent<GraphicRaycaster>();

        panel = new GameObject("Panel");
        panel.transform.SetParent(canvasGo.transform, false);
        UiSprites.Picture(panel, "hint-pill", Color.white);

        var rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(620f, 110f);
        rect.anchoredPosition = new Vector2(0f, 130f);

        var labelGo = new GameObject("Label");
        labelGo.transform.SetParent(panel.transform, false);
        label = labelGo.AddComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = 24;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = UiSprites.Cream;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;

        var labelRect = label.rectTransform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(40f, 12f);
        labelRect.offsetMax = new Vector2(-40f, -12f);

        panel.SetActive(false);
    }

    void Update()
    {
        if (panel != null && panel.activeSelf && Time.unscaledTime > until) panel.SetActive(false);
    }
}
