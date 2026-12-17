using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Миникарта в правом верхнем углу: отдельная камера сверху рендерит в текстуру,
// поверх неё — точки основных элементов мира.
public class Minimap : MonoBehaviour
{
    const float frameSize = 292f;
    const float innerSize = 276f;

    Camera cam;
    RenderTexture texture;
    RawImage view;
    Transform target;
    Transform frame;
    Image playerPin;
    readonly List<Pin> pins = new List<Pin>();

    // Точка на карте: картинка и объект, за которым она ходит.
    class Pin
    {
        public Image icon;
        public Type type;
        public Component owner;
    }

    void Start()
    {
        Build();
        BuildPins();
    }

    void Build()
    {
        var root = Bootstrap.UIRoot();

        var frameGo = new GameObject("MinimapFrame");
        frameGo.transform.SetParent(root, false);
        var frameImage = frameGo.AddComponent<Image>();
        frameImage.color = new Color(0.06f, 0.22f, 0.22f, 0.95f);
        frameImage.raycastTarget = false;

        var frameRect = frameImage.rectTransform;
        frameRect.anchorMin = new Vector2(1f, 1f);
        frameRect.anchorMax = new Vector2(1f, 1f);
        frameRect.pivot = new Vector2(1f, 1f);
        frameRect.sizeDelta = new Vector2(frameSize, frameSize);
        frameRect.anchoredPosition = new Vector2(-24f, -24f);
        frame = frameGo.transform;

        var viewGo = new GameObject("MinimapView");
        viewGo.transform.SetParent(frame, false);
        view = viewGo.AddComponent<RawImage>();
        view.raycastTarget = false;

        var viewRect = view.rectTransform;
        viewRect.anchorMin = Vector2.zero;
        viewRect.anchorMax = Vector2.one;
        viewRect.offsetMin = new Vector2(8f, 8f);
        viewRect.offsetMax = new Vector2(-8f, -8f);

        texture = new RenderTexture(256, 256, 16);
        texture.filterMode = FilterMode.Bilinear;
        view.texture = texture;

        var camGo = new GameObject("MinimapCamera");
        cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 42f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 200f;
        cam.targetTexture = texture;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.10f, 0.16f, 0.18f);
        cam.depth = -10;
        cam.allowHDR = false;
        cam.allowMSAA = false;

        // сам игрок — светлая точка в центре
        playerPin = Dot(new Color(0.97f, 0.94f, 0.86f), 18f);
    }

    // Что показываем: садовника, фонарь, калитку, башню, чаши и портал.
    void BuildPins()
    {
        AddPin<Gardener>(new Color(0.95f, 0.62f, 0.25f), 14f);
        AddPin<Lantern>(new Color(0.98f, 0.86f, 0.35f), 14f);
        AddPin<GateZone>(new Color(0.72f, 0.55f, 0.35f), 12f);
        AddPin<TowerZone>(new Color(0.45f, 0.70f, 0.85f), 12f);
        AddPin<CupPuzzle>(new Color(0.45f, 0.80f, 0.50f), 12f);
        AddPin<Portal>(new Color(0.80f, 0.45f, 0.85f), 14f);
    }

    void AddPin<T>(Color color, float size) where T : Component
    {
        pins.Add(new Pin { type = typeof(T), icon = Dot(color, size) });
    }

    Image Dot(Color color, float size)
    {
        var go = new GameObject("Pin");
        go.transform.SetParent(frame, false);

        var image = go.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;

        var rect = image.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(size, size);
        rect.anchoredPosition = Vector2.zero;
        return image;
    }

    void LateUpdate()
    {
        if (target == null && Player.I != null) target = Player.I.transform;
        if (target == null || cam == null) return;

        cam.transform.position = target.position + Vector3.up * 80f;
        cam.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

        if (playerPin != null) playerPin.rectTransform.anchoredPosition = Vector2.zero;

        for (int i = 0; i < pins.Count; i++)
        {
            var pin = pins[i];
            if (pin.owner == null) pin.owner = Find(pin.type);

            bool show = pin.owner != null && Visible(pin.type);
            if (pin.icon.enabled != show) pin.icon.enabled = show;
            if (!show) continue;

            pin.icon.rectTransform.anchoredPosition = ToMap(pin.owner.transform.position);
        }
    }

    // Фонарь виден на карте только пока за него не взялись и пока он не подобран.
    static bool Visible(Type type)
    {
        if (type == typeof(Lantern)) return Game.lanternQuest == 1 && !Game.hasLantern;
        return true;
    }

    static Component Find(Type type)
    {
        var found = UnityEngine.Object.FindObjectsByType(type, FindObjectsInactive.Include);
        return found.Length > 0 ? found[0] as Component : null;
    }

    // Позиция в пикселях от центра карты, с прижатием к краю.
    Vector2 ToMap(Vector3 world)
    {
        Vector3 delta = world - target.position;
        float half = cam.orthographicSize; // половина видимой высоты камеры
        float pixelsPerUnit = innerSize * 0.5f / half;

        Vector2 point = new Vector2(delta.x * pixelsPerUnit, delta.z * pixelsPerUnit);
        float limit = innerSize * 0.5f - 8f;
        point.x = Mathf.Clamp(point.x, -limit, limit);
        point.y = Mathf.Clamp(point.y, -limit, limit);
        return point;
    }

    void OnDestroy()
    {
        if (texture != null) texture.Release();
    }
}
