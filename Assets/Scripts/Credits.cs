using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Титры после финального диалога, затем возврат в главное меню.
public class Credits : MonoBehaviour
{
    public static void Show()
    {
        // на время титров интерфейс выключаем, чтобы Esc не открывал паузу
        if (Hud.I != null) Hud.I.enabled = false;
        var go = new GameObject("Credits");
        go.AddComponent<Credits>().Build();
    }

    Text text;
    float timer;

    void Build()
    {
        var canvasGo = new GameObject("CreditsCanvas");
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGo.AddComponent<GraphicRaycaster>();

        var image = new GameObject("Black").AddComponent<Image>();
        image.transform.SetParent(canvasGo.transform, false);
        image.color = new Color(0f, 0f, 0f, 0.92f);
        var rect = image.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        var labelGo = new GameObject("Label");
        labelGo.transform.SetParent(image.transform, false);
        text = labelGo.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 30;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.text = "\n\nКНИГА ПУТИ\n\n\nДар нельзя забрать.\nЕго несут, когда помогают другим.\n\n\nСпасибо за игру.\n\n\nEsc — в главное меню";
        var textRect = text.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        // фон титров плавно проявляется
        image.color = new Color(0f, 0f, 0f, 0f);
    }

    void Update()
    {
        timer += Time.unscaledDeltaTime;

        var background = GetComponentInChildren<Image>();
        if (background != null)
        {
            float alpha = Mathf.Clamp01(timer / 2f) * 0.92f;
            background.color = new Color(0f, 0f, 0f, alpha);
        }

        if (timer > 2f && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Return)))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }
    }
}
