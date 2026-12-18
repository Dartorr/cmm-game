using UnityEngine;
using UnityEngine.UI;

// Главное меню: картинка на фоне, заголовок и кнопки.
public class Menu : MonoBehaviour
{
    void Start()
    {
        Game.Reset();
        Time.timeScale = 1f;
        Settings.ApplySaved();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Build();
    }

    void Build()
    {
        // старую канву из сцены гасим и рисуем меню на своей
        var baked = GameObject.Find("Canvas");
        if (baked != null) baked.SetActive(false);

        var canvas = UiSprites.Canvas("MenuCanvas", null, 1);
        var root = canvas.transform;

        MakeBackground(root);
        MakeTitle(root);

        UiSprites.Button(root, "Новая игра", new Vector2(460f, 130f), new Vector2(-540f, 120f), StartGame, 30, 45f);
        UiSprites.Button(root, "Управление", new Vector2(460f, 130f), new Vector2(-540f, -30f), Controls.Show, 30, 45f);
        UiSprites.Button(root, "Настройки", new Vector2(460f, 130f), new Vector2(-540f, -180f), Settings.Show, 30, 45f);
        UiSprites.Button(root, "Выход", new Vector2(460f, 130f), new Vector2(-540f, -330f), Quit, 30, 45f);

        Bootstrap.EnsureEventSystem();
    }

    // Заголовок поверх картинки: светлый с тенью.
    static void MakeTitle(Transform canvas)
    {
        var title = UiSprites.Label(canvas, "Title", 96, TextAnchor.UpperCenter, UiSprites.Cream);
        title.text = "КНИГА ПУТИ";

        var shadow = title.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0.12f, 0.2f, 0.25f, 0.8f);
        shadow.effectDistance = new Vector2(4f, -4f);

        var rect = title.rectTransform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.sizeDelta = new Vector2(0f, 180f);
        rect.anchoredPosition = new Vector2(0f, -70f);
    }

    // Картинка на весь экран вместо трёхмерной сцены.
    static void MakeBackground(Transform canvas)
    {
        var go = new GameObject("Background");
        go.transform.SetParent(canvas, false);
        go.transform.SetAsFirstSibling();

        var image = UiSprites.Picture(go, "menu-bg", Color.white);
        image.raycastTarget = false;
        UiSprites.Stretch(image.rectTransform, 0f, 0f, 0f, 0f);
    }

    void Update()
    {
        if (Controls.IsOpen || Intro.IsOpen || Settings.IsOpen) return;

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)) StartGame();
        if (Input.GetKeyDown(KeyCode.Escape)) Quit();
    }

    void StartGame()
    {
        Sound.Beep();
        Intro.Show();
    }

    void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
