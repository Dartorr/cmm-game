using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Главное меню: заголовок, кнопки «Новая игра» и «Выход».
public class Menu : MonoBehaviour
{
    void Start()
    {
        Game.Reset();
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Build();
    }

    void Build()
    {
        // подсказку из старой сцены убираем, кнопки рисуем сами
        var oldHint = GameObject.Find("Hint");
        if (oldHint != null) Destroy(oldHint);

        var canvas = GameObject.Find("Canvas");
        if (canvas == null)
        {
            canvas = new GameObject("Canvas");
            var c = canvas.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvas.AddComponent<GraphicRaycaster>();
        }

        MakeButton(canvas.transform, "Новая игра", new Vector2(0f, -40f), StartGame);
        MakeButton(canvas.transform, "Выход", new Vector2(0f, -110f), Quit);

        Bootstrap.EnsureEventSystem();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)) StartGame();
        if (Input.GetKeyDown(KeyCode.Escape)) Quit();
    }

    void StartGame()
    {
        Sound.Beep();
        Loading.Load("Level_01");
    }

    void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    static void MakeButton(Transform parent, string label, Vector2 position, UnityEngine.Events.UnityAction action)
    {
        var go = new GameObject("Button " + label);
        go.transform.SetParent(parent, false);

        var image = go.AddComponent<Image>();
        image.color = new Color(0.18f, 0.2f, 0.28f, 0.95f);

        var rect = image.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(320f, 52f);
        rect.anchoredPosition = position;

        var button = go.AddComponent<Button>();
        button.onClick.AddListener(action);

        var textGo = new GameObject("Label");
        textGo.transform.SetParent(go.transform, false);
        var text = textGo.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = label;
        text.fontSize = 24;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;

        var textRect = text.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
    }
}
