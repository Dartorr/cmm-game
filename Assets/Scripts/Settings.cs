using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Окно настроек из главного меню: звук, качество картинки, разрешение и полный экран.
// Всё хранится в PlayerPrefs и применяется сразу, без перезапуска.
public class Settings : MonoBehaviour
{
    public static Settings I;
    public static bool IsOpen { get { return I != null && I.open; } }

    const string KeyVolume = "cmm.volume";
    const string KeyQuality = "cmm.quality";
    const string KeyWidth = "cmm.width";
    const string KeyHeight = "cmm.height";
    const string KeyFull = "cmm.fullscreen";

    static readonly float[] volumes = { 0f, 0.25f, 0.5f, 0.75f, 1f };
    static readonly string[] volumeNames = { "выкл", "25%", "50%", "75%", "100%" };

    readonly List<Resolution> sizes = new List<Resolution>();

    GameObject root;
    Text volumeValue;
    Text qualityValue;
    Text sizeValue;
    Text fullValue;
    int volumeStep;
    int quality;
    int sizeIndex;
    bool fullscreen;
    bool open;

    public static void Show()
    {
        if (I == null)
        {
            var go = new GameObject("Settings");
            Object.DontDestroyOnLoad(go);
            I = go.AddComponent<Settings>();
            I.Build();
        }
        I.Open();
    }

    public static void Hide()
    {
        if (I != null) I.Close();
    }

    // Применяет сохранённые настройки при старте игры.
    public static void ApplySaved()
    {
        AudioListener.volume = volumes[Mathf.Clamp(PlayerPrefs.GetInt(KeyVolume, 4), 0, volumes.Length - 1)];
        QualitySettings.SetQualityLevel(PlayerPrefs.GetInt(KeyQuality, QualitySettings.GetQualityLevel()), true);

        bool full = PlayerPrefs.GetInt(KeyFull, Screen.fullScreen ? 1 : 0) == 1;
        int w = PlayerPrefs.GetInt(KeyWidth, Screen.currentResolution.width);
        int h = PlayerPrefs.GetInt(KeyHeight, Screen.currentResolution.height);
        if (w > 0 && h > 0) Screen.SetResolution(w, h, full);
    }

    void Update()
    {
        if (open && Input.GetKeyDown(KeyCode.Escape)) Close();
    }

    void Open()
    {
        open = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        root.SetActive(true);
        Refresh();
        Bootstrap.EnsureEventSystem();
    }

    void Close()
    {
        open = false;
        root.SetActive(false);
        PlayerPrefs.Save();
    }

    void CollectSizes()
    {
        sizes.Clear();
        foreach (var res in Screen.resolutions)
        {
            bool known = false;
            for (int i = 0; i < sizes.Count; i++)
            {
                if (sizes[i].width == res.width && sizes[i].height == res.height) known = true;
            }
            if (!known) sizes.Add(res);
        }

        if (sizes.Count == 0) sizes.Add(new Resolution { width = 1920, height = 1080 });
    }

    void Refresh()
    {
        volumeStep = Mathf.Clamp(PlayerPrefs.GetInt(KeyVolume, 4), 0, volumes.Length - 1);
        quality = Mathf.Clamp(PlayerPrefs.GetInt(KeyQuality, QualitySettings.GetQualityLevel()), 0, QualitySettings.names.Length - 1);
        fullscreen = PlayerPrefs.GetInt(KeyFull, Screen.fullScreen ? 1 : 0) == 1;

        CollectSizes();
        int w = PlayerPrefs.GetInt(KeyWidth, Screen.width);
        int h = PlayerPrefs.GetInt(KeyHeight, Screen.height);
        sizeIndex = 0;
        for (int i = 0; i < sizes.Count; i++)
        {
            if (sizes[i].width == w && sizes[i].height == h) sizeIndex = i;
        }

        Apply();
    }

    void Apply()
    {
        AudioListener.volume = volumes[volumeStep];
        QualitySettings.SetQualityLevel(quality, true);

        var size = sizes[Mathf.Clamp(sizeIndex, 0, sizes.Count - 1)];
        Screen.SetResolution(size.width, size.height, fullscreen);

        volumeValue.text = volumeNames[volumeStep];
        qualityValue.text = QualitySettings.names[quality];
        sizeValue.text = size.width + "×" + size.height;
        fullValue.text = fullscreen ? "включён" : "окно";

        PlayerPrefs.SetInt(KeyVolume, volumeStep);
        PlayerPrefs.SetInt(KeyQuality, quality);
        PlayerPrefs.SetInt(KeyWidth, size.width);
        PlayerPrefs.SetInt(KeyHeight, size.height);
        PlayerPrefs.SetInt(KeyFull, fullscreen ? 1 : 0);
    }

    void NextVolume()
    {
        volumeStep = (volumeStep + 1) % volumes.Length;
        Apply();
    }

    void NextQuality()
    {
        quality = (quality + 1) % QualitySettings.names.Length;
        Apply();
    }

    void NextSize()
    {
        sizeIndex = (sizeIndex + 1) % sizes.Count;
        Apply();
    }

    void ToggleFullscreen()
    {
        fullscreen = !fullscreen;
        Apply();
    }

    void Build()
    {
        var canvas = UiSprites.Canvas("SettingsCanvas", transform, 62);

        root = new GameObject("SettingsRoot");
        root.transform.SetParent(canvas.transform, false);
        var rootRect = root.AddComponent<RectTransform>();
        UiSprites.Stretch(rootRect, 0f, 0f, 0f, 0f);

        var backdrop = new GameObject("Backdrop");
        backdrop.transform.SetParent(root.transform, false);
        var dark = backdrop.AddComponent<Image>();
        dark.color = UiLayout.Backdrop;
        UiSprites.Stretch(dark.rectTransform, 0f, 0f, 0f, 0f);

        var panel = UiSprites.Card(root.transform, "Panel", "dialog-panel", new Vector2(1560f, 840f), Vector2.zero);

        var title = UiSprites.Label(panel.transform, "Title", 32, TextAnchor.UpperLeft, UiSprites.Teal);
        title.text = "НАСТРОЙКИ";
        Place(title.rectTransform, 250f, -120f, 600f, 50f);

        volumeValue = Row(panel.transform, "Звук", -210f, NextVolume);
        qualityValue = Row(panel.transform, "Качество картинки", -305f, NextQuality);
        sizeValue = Row(panel.transform, "Размер экрана", -400f, NextSize);
        fullValue = Row(panel.transform, "Полный экран", -495f, ToggleFullscreen);

        UiSprites.Button(root.transform, "Назад", new Vector2(400f, 120f), new Vector2(0f, -500f), Close, 24, 45f);

        root.SetActive(false);
    }

    // Строка настроек: подпись слева и кнопка-переключатель справа.
    Text Row(Transform panel, string caption, float y, UnityEngine.Events.UnityAction action)
    {
        var label = UiSprites.Label(panel, "Caption", 30, TextAnchor.MiddleLeft, UiSprites.Ink);
        label.text = caption;
        Place(label.rectTransform, 250f, y, 720f, 60f);

        var button = UiSprites.Button(panel, "", new Vector2(380f, 95f), Vector2.zero, action, 24, 45f);
        var rect = button.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(1010f, y + 17f);

        var value = button.GetComponentInChildren<Text>();
        value.text = "—";
        return value;
    }

    // Раскладка от верхнего левого угла панели.
    static void Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = new Vector2(x, y);
    }
}
