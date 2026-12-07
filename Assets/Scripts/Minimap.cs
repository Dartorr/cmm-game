using UnityEngine;
using UnityEngine.UI;

// Миникарта в правом верхнем углу: отдельная камера сверху рендерит в текстуру.
public class Minimap : MonoBehaviour
{
    Camera cam;
    RenderTexture texture;
    RawImage view;
    Transform target;

    void Start()
    {
        Build();
    }

    void Build()
    {
        var root = Bootstrap.UIRoot();

        // рамка
        var frame = new GameObject("MinimapFrame");
        frame.transform.SetParent(root, false);
        var frameImage = frame.AddComponent<Image>();
        frameImage.color = new Color(0.06f, 0.22f, 0.22f, 0.95f);
        frameImage.raycastTarget = false;

        var frameRect = frameImage.rectTransform;
        frameRect.anchorMin = new Vector2(1f, 1f);
        frameRect.anchorMax = new Vector2(1f, 1f);
        frameRect.pivot = new Vector2(1f, 1f);
        frameRect.sizeDelta = new Vector2(292f, 292f);
        frameRect.anchoredPosition = new Vector2(-24f, -24f);

        var viewGo = new GameObject("MinimapView");
        viewGo.transform.SetParent(frame.transform, false);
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
    }

    void LateUpdate()
    {
        if (target == null && Player.I != null) target = Player.I.transform;
        if (target == null || cam == null) return;

        cam.transform.position = target.position + Vector3.up * 80f;
        cam.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }

    void OnDestroy()
    {
        if (texture != null) texture.Release();
    }
}
