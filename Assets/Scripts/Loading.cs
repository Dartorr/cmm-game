using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Экран загрузки: чёрный фон с надписью, исчезает когда сцена полностью загружена.
public class Loading : MonoBehaviour
{
    static Loading runner;

    GameObject panel;
    Text label;

    public static void Load(string sceneName)
    {
        if (runner == null)
        {
            var go = new GameObject("Loading");
            Object.DontDestroyOnLoad(go);
            runner = go.AddComponent<Loading>();
            runner.Build();
        }

        Time.timeScale = 1f;
        runner.StartCoroutine(runner.Run(sceneName));
    }

    void Build()
    {
        var canvasGo = new GameObject("LoadingCanvas");
        canvasGo.transform.SetParent(transform, false);

        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGo.AddComponent<GraphicRaycaster>();

        var background = new GameObject("Background");
        background.transform.SetParent(canvasGo.transform, false);
        var image = background.AddComponent<Image>();
        image.color = new Color(0.03f, 0.04f, 0.06f, 1f);
        var rect = image.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        var labelGo = new GameObject("Label");
        labelGo.transform.SetParent(background.transform, false);
        label = labelGo.AddComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.text = "Книга пути\nЗагрузка...";
        label.fontSize = 30;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = new Color(0.9f, 0.88f, 0.8f);

        var labelRect = label.rectTransform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        panel = background;
        panel.SetActive(false);
    }

    IEnumerator Run(string sceneName)
    {
        if (panel != null) panel.SetActive(true);

        // один кадр, чтобы экран загрузки успел отрисоваться
        yield return null;

        var operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        while (operation.progress < 0.9f) yield return null;

        operation.allowSceneActivation = true;
        while (!operation.isDone) yield return null;

        // ещё кадр, чтобы Awake и Start новой сцены отработали
        yield return null;
        yield return null;

        if (panel != null) panel.SetActive(false);
    }
}
